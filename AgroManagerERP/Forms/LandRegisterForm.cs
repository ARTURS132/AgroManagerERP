using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;
using MySql.Data.MySqlClient;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Реєстр земельних ділянок і документи поля (карти, схеми, договори в LONGBLOB).
    /// </summary>
    public partial class LandRegisterForm : Form
    {
        private const long MaxFileBytes = 20L * 1024 * 1024;   // 20 МБ

        private int selectedPlotId = 0;
        private bool loading = false;

        // Документ, вибраний на диску, але ще не збережений у базі
        private byte[] pendingBytes;
        private string pendingFileName;
        private string pendingExtension;

        // Документ, відкритий з бази
        private int selectedDocumentId = 0;
        private byte[] openedBytes;
        private string openedFileName;
        private Image previewImage;

        public LandRegisterForm()
        {
            InitializeComponent();
        }

        private void LandRegisterForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvPlots);
            UiStyle.PrepareGrid(dgvDocuments);
            cbTenureFilter.SelectedIndex = 0;
            btnDeletePlot.Enabled = CurrentUser.IsAdministrator;      // видаляти поля може лише адміністратор
            btnPassport.Visible = CurrentUser.IsAdministrator;
            ClearPlotFields();
            LoadPlots();

            loading = true;
            try
            {
                UiStyle.BindPlots(cbDocPlot, null);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
        }

        // =============================== РЕЄСТР ПОЛІВ ===============================

        private void LoadPlots()
        {
            string search = txtSearch.Text.Trim();
            string tenure = cbTenureFilter.SelectedIndex > 0 ? cbTenureFilter.Text : "";
            try
            {
                dgvPlots.DataSource = DbConnectionHelper.Select(
                    "SELECT plot_id, field_no AS `№`, field_name AS `Назва`, cadastral_no AS `Кадастровий номер`, " +
                    "area_ha AS `Площа, га`, tenure_type AS `Користування`, owner_name AS `Власник`, soil_type AS `Ґрунт` " +
                    "FROM land_plots " +
                    "WHERE (@search = '' OR field_name LIKE @like OR cadastral_no LIKE @like) " +
                    "AND (@tenure = '' OR tenure_type = @tenure) " +
                    "ORDER BY CAST(field_no AS UNSIGNED), field_no",
                    DbConnectionHelper.Param("@search", search),
                    DbConnectionHelper.Param("@like", "%" + search + "%"),
                    DbConnectionHelper.Param("@tenure", tenure));
                UiStyle.HideColumns(dgvPlots, "plot_id");
                UiStyle.FormatColumns(dgvPlots, "N2", "Площа, га");
                if (dgvPlots.Columns.Contains("№"))
                    dgvPlots.Columns["№"].FillWeight = 30;
                UiStyle.SelectRow(dgvPlots, "plot_id", selectedPlotId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPlots();
        }

        private void cbTenureFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPlots();
        }

        private void dgvPlots_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowPlot(UiStyle.CurrentRowId(dgvPlots, "plot_id"));
        }

        private void ShowPlot(int plotId)
        {
            try
            {
                DataTable table = DbConnectionHelper.Select("SELECT * FROM land_plots WHERE plot_id = @id",
                    DbConnectionHelper.Param("@id", plotId));
                if (table.Rows.Count == 0)
                    return;

                DataRow r = table.Rows[0];
                selectedPlotId = plotId;
                txtFieldNo.Text = r["field_no"].ToString();
                txtFieldName.Text = r["field_name"].ToString();
                mtbCadastral.Text = r["cadastral_no"].ToString();
                numArea.Value = Convert.ToDecimal(r["area_ha"]);
                txtLocation.Text = UiStyle.AsText(r["location_text"]);
                cbSoil.Text = UiStyle.AsText(r["soil_type"]);
                txtOwner.Text = r["owner_name"].ToString();
                cbTenure.SelectedItem = r["tenure_type"].ToString();
                SetLeaseDate(dtpLeaseStart, r["lease_start"]);
                SetLeaseDate(dtpLeaseEnd, r["lease_end"]);
                txtPlotNotes.Text = UiStyle.AsText(r["notes"]);
                grpPlot.Text = "Картка земельної ділянки — поле №" + r["field_no"];
                errorProvider.Clear();
                ShowPlotInfo(r);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private static void SetLeaseDate(DateTimePicker picker, object value)
        {
            picker.Checked = value != DBNull.Value;
            if (value != DBNull.Value)
                picker.Value = Convert.ToDateTime(value);
        }

        // Детальна інформація про поле справа від таблиці
        private void ShowPlotInfo(DataRow plot)
        {
            int id = Convert.ToInt32(plot["plot_id"]);
            StringBuilder text = new StringBuilder();
            text.AppendLine("Поле №" + plot["field_no"] + " «" + plot["field_name"] + "»");
            text.AppendLine();
            text.AppendLine("Площа: " + Convert.ToDecimal(plot["area_ha"]).ToString("N2") + " га");
            text.AppendLine("Кадастровий №: " + plot["cadastral_no"]);
            text.AppendLine("Ґрунт: " + UiStyle.AsText(plot["soil_type"]));
            text.AppendLine("Власник: " + plot["owner_name"]);
            text.AppendLine("Користування: " + plot["tenure_type"]);

            if (plot["lease_end"] != DBNull.Value)
            {
                DateTime end = Convert.ToDateTime(plot["lease_end"]);
                int days = (end - DateTime.Today).Days;
                text.AppendLine("Оренда до " + end.ToString("dd.MM.yyyy") +
                                (days >= 0 ? " (залишилось " + days + " дн.)" : " (ОРЕНДУ ЗАВЕРШЕНО)"));
            }

            decimal documents = DbConnectionHelper.ScalarDecimal(
                "SELECT COUNT(*) FROM land_documents WHERE plot_id = @id", DbConnectionHelper.Param("@id", id));
            text.AppendLine("Документів: " + documents.ToString("N0"));
            text.AppendLine();
            text.AppendLine("Посіви за останні роки:");

            DataTable seasons = DbConnectionHelper.Select(
                "SELECT cs.season_year, cc.crop_name, cs.sown_area_ha, cs.season_status FROM crop_seasons cs " +
                "JOIN crop_catalog cc ON cc.crop_id = cs.crop_id WHERE cs.plot_id = @id " +
                "ORDER BY cs.season_year DESC LIMIT 6", DbConnectionHelper.Param("@id", id));
            if (seasons.Rows.Count == 0)
                text.AppendLine("  посівів немає");
            foreach (DataRow s in seasons.Rows)
                text.AppendLine("  " + s["season_year"] + " — " + s["crop_name"] + ", " +
                                Convert.ToDecimal(s["sown_area_ha"]).ToString("N2") + " га (" + s["season_status"] + ")");

            rtbPlotInfo.Text = text.ToString();
        }

        private void ClearPlotFields()
        {
            selectedPlotId = 0;
            txtFieldNo.Clear();
            txtFieldName.Clear();
            mtbCadastral.Clear();
            numArea.Value = 0;
            txtLocation.Clear();
            cbSoil.Text = "";
            txtOwner.Clear();
            cbTenure.SelectedIndex = 0;
            dtpLeaseStart.Checked = false;
            dtpLeaseEnd.Checked = false;
            txtPlotNotes.Clear();
            rtbPlotInfo.Clear();
            grpPlot.Text = "Картка земельної ділянки — нове поле";
            errorProvider.Clear();
        }

        // Для власних земель дати оренди не потрібні
        private void cbTenure_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool lease = cbTenure.Text == "Оренда";
            dtpLeaseStart.Enabled = lease;
            dtpLeaseEnd.Enabled = lease;
            if (lease && !dtpLeaseStart.Checked)
            {
                dtpLeaseStart.Value = DateTime.Today;
                dtpLeaseEnd.Value = DateTime.Today.AddYears(7);
                dtpLeaseStart.Checked = true;
                dtpLeaseEnd.Checked = true;
            }
        }

        private void btnNewPlot_Click(object sender, EventArgs e)
        {
            ClearPlotFields();
            dgvPlots.ClearSelection();
            txtFieldNo.Focus();
        }

        private bool ValidatePlot()
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtFieldNo.Text.Trim() == "") { errorProvider.SetError(txtFieldNo, "Вкажіть номер поля"); ok = false; }
            if (txtFieldName.Text.Trim() == "") { errorProvider.SetError(txtFieldName, "Вкажіть назву поля"); ok = false; }
            if (!mtbCadastral.MaskCompleted) { errorProvider.SetError(mtbCadastral, "Кадастровий номер: 0000000000:00:000:0000"); ok = false; }
            if (numArea.Value <= 0) { errorProvider.SetError(numArea, "Площа повинна бути більшою за нуль"); ok = false; }
            if (txtOwner.Text.Trim() == "") { errorProvider.SetError(txtOwner, "Вкажіть власника"); ok = false; }

            if (cbTenure.Text == "Оренда")
            {
                if (!dtpLeaseStart.Checked || !dtpLeaseEnd.Checked)
                {
                    errorProvider.SetError(dtpLeaseEnd, "Для оренди вкажіть дати початку та завершення");
                    ok = false;
                }
                else if (dtpLeaseEnd.Value.Date <= dtpLeaseStart.Value.Date)
                {
                    errorProvider.SetError(dtpLeaseEnd, "Дата завершення має бути пізнішою за дату початку");
                    ok = false;
                }
            }

            // Площа поля не може бути меншою за вже заплановані на ньому посіви
            if (ok && selectedPlotId > 0)
            {
                decimal maxSown = DbConnectionHelper.ScalarDecimal(
                    "SELECT COALESCE(MAX(total), 0) FROM (SELECT SUM(sown_area_ha) AS total FROM crop_seasons " +
                    "WHERE plot_id = @id AND season_status <> 'Скасовано' GROUP BY season_year) t",
                    DbConnectionHelper.Param("@id", selectedPlotId));
                if (numArea.Value < maxSown)
                {
                    errorProvider.SetError(numArea, "Площа менша за площу посівів одного із сезонів (" + maxSown.ToString("N2") + " га)");
                    ok = false;
                }
            }

            if (!ok)
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
            return ok;
        }

        private void btnSavePlot_Click(object sender, EventArgs e)
        {
            if (!ValidatePlot())
                return;

            bool lease = cbTenure.Text == "Оренда";
            MySqlParameter[] p =
            {
                DbConnectionHelper.Param("@no", txtFieldNo.Text.Trim()),
                DbConnectionHelper.Param("@name", txtFieldName.Text.Trim()),
                DbConnectionHelper.Param("@cad", mtbCadastral.Text),
                DbConnectionHelper.Param("@area", numArea.Value),
                DbConnectionHelper.Param("@loc", UiStyle.NullIfBlank(txtLocation.Text)),
                DbConnectionHelper.Param("@soil", UiStyle.NullIfBlank(cbSoil.Text)),
                DbConnectionHelper.Param("@owner", txtOwner.Text.Trim()),
                DbConnectionHelper.Param("@tenure", cbTenure.Text),
                DbConnectionHelper.Param("@start", lease ? (object)dtpLeaseStart.Value.Date : null),
                DbConnectionHelper.Param("@end", lease ? (object)dtpLeaseEnd.Value.Date : null),
                DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtPlotNotes.Text)),
                DbConnectionHelper.Param("@id", selectedPlotId)
            };

            try
            {
                if (selectedPlotId == 0)
                {
                    selectedPlotId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO land_plots (field_no, field_name, cadastral_no, area_ha, location_text, soil_type, owner_name, " +
                        "tenure_type, lease_start, lease_end, notes) VALUES (@no, @name, @cad, @area, @loc, @soil, @owner, @tenure, @start, @end, @notes)", p);
                }
                else
                {
                    DbConnectionHelper.Run(
                        "UPDATE land_plots SET field_no = @no, field_name = @name, cadastral_no = @cad, area_ha = @area, " +
                        "location_text = @loc, soil_type = @soil, owner_name = @owner, tenure_type = @tenure, lease_start = @start, " +
                        "lease_end = @end, notes = @notes WHERE plot_id = @id", p);
                }
                LoadPlots();
                ShowPlot(selectedPlotId);
                UiStyle.Info("Дані земельної ділянки збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Видалення лише за відсутності пов'язаних посівів, робіт, урожаю та руху матеріалів
        private void btnDeletePlot_Click(object sender, EventArgs e)
        {
            if (selectedPlotId == 0)
            {
                UiStyle.Warning("Виберіть поле в таблиці.");
                return;
            }

            try
            {
                DataTable links = DbConnectionHelper.Select(
                    "SELECT (SELECT COUNT(*) FROM crop_seasons WHERE plot_id = @id) AS seasons, " +
                    "(SELECT COUNT(*) FROM field_operations WHERE plot_id = @id) AS operations, " +
                    "(SELECT COUNT(*) FROM harvest_batches WHERE plot_id = @id) AS harvest, " +
                    "(SELECT COUNT(*) FROM stock_transactions WHERE plot_id = @id) AS movements",
                    DbConnectionHelper.Param("@id", selectedPlotId));
                DataRow r = links.Rows[0];
                long total = Convert.ToInt64(r["seasons"]) + Convert.ToInt64(r["operations"]) +
                             Convert.ToInt64(r["harvest"]) + Convert.ToInt64(r["movements"]);
                if (total > 0)
                {
                    UiStyle.Warning("Поле неможливо видалити, бо з ним пов'язані записи:\n" +
                                    "посівів — " + r["seasons"] + ", робіт — " + r["operations"] +
                                    ", партій урожаю — " + r["harvest"] + ", операцій складу — " + r["movements"] + ".");
                    return;
                }

                if (!UiStyle.Ask("Видалити поле «" + txtFieldName.Text + "»? Документи поля також буде видалено."))
                    return;

                DbConnectionHelper.Run("DELETE FROM land_plots WHERE plot_id = @id", DbConnectionHelper.Param("@id", selectedPlotId));
                ClearPlotFields();
                LoadPlots();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnPassport_Click(object sender, EventArgs e)
        {
            using (FieldPassportForm passport = new FieldPassportForm(selectedPlotId))
            {
                passport.ShowDialog(this);
            }
        }

        // =============================== ДОКУМЕНТИ ПОЛЯ ===============================

        private void cbDocPlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ClearPreview();
            ClearPendingFile();
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            try
            {
                dgvDocuments.DataSource = DbConnectionHelper.Select(
                    "SELECT document_id, doc_title AS `Назва`, doc_type AS `Тип`, file_name AS `Файл`, " +
                    "ROUND(file_size / 1024, 1) AS `КБ`, DATE_FORMAT(uploaded_at, '%d.%m.%Y') AS `Завантажено` " +
                    "FROM land_documents WHERE plot_id = @plot ORDER BY uploaded_at DESC",
                    DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbDocPlot)));
                UiStyle.HideColumns(dgvDocuments, "document_id");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Вибір файлу: перевірка розширення, розміру та вмісту
        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            if (UiStyle.SelectedId(cbDocPlot) == 0)
            {
                UiStyle.Warning("Спочатку виберіть поле.");
                return;
            }
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            string error;
            byte[] bytes = ReadDocumentFile(openFileDialog.FileName, out error);
            if (bytes == null)
            {
                UiStyle.Warning(error);
                return;
            }

            pendingBytes = bytes;
            pendingFileName = Path.GetFileName(openFileDialog.FileName);
            pendingExtension = Path.GetExtension(openFileDialog.FileName).ToLowerInvariant();
            lblSelectedFile.Text = pendingFileName + " (" + (bytes.Length / 1024) + " КБ) — ще не збережено";
            if (txtDocTitle.Text.Trim() == "")
                txtDocTitle.Text = Path.GetFileNameWithoutExtension(pendingFileName);
            if (cbDocType.SelectedIndex < 0)
                cbDocType.SelectedIndex = pendingExtension == ".pdf" ? 2 : 0;

            dgvDocuments.ClearSelection();
            selectedDocumentId = 0;
            ShowPreview(bytes, pendingExtension, "Новий файл: " + pendingFileName);
        }

        private static byte[] ReadDocumentFile(string path, out string error)
        {
            error = "";
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".pdf")
            {
                error = "Підтримуються лише файли JPG, JPEG, PNG та PDF.";
                return null;
            }

            long size = new FileInfo(path).Length;
            if (size == 0 || size > MaxFileBytes)
            {
                error = size == 0 ? "Файл порожній." : "Розмір файлу перевищує 20 МБ.";
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);
            if (ext == ".pdf")
            {
                // PDF-файл завжди починається з підпису «%PDF»
                if (bytes.Length < 4 || Encoding.ASCII.GetString(bytes, 0, 4) != "%PDF")
                {
                    error = "Файл має розширення .pdf, але не є PDF-документом.";
                    return null;
                }
                return bytes;
            }

            try
            {
                using (MemoryStream stream = new MemoryStream(bytes))
                using (Image.FromStream(stream, false, true))
                {
                }
                return bytes;
            }
            catch (ArgumentException)
            {
                error = "Не вдалося прочитати зображення. Файл пошкоджений або має інший формат.";
                return null;
            }
        }

        // Збереження документа в базі: байти файлу передаються параметром типу LONGBLOB
        private void btnSaveDocument_Click(object sender, EventArgs e)
        {
            int plotId = UiStyle.SelectedId(cbDocPlot);
            if (plotId == 0 || pendingBytes == null)
            {
                UiStyle.Warning("Виберіть поле та файл документа.");
                return;
            }
            if (txtDocTitle.Text.Trim() == "" || cbDocType.SelectedIndex < 0)
            {
                UiStyle.Warning("Вкажіть назву та тип документа.");
                return;
            }

            try
            {
                MySqlParameter data = new MySqlParameter("@data", MySqlDbType.LongBlob);
                data.Value = pendingBytes;

                DbConnectionHelper.Run(
                    "INSERT INTO land_documents (plot_id, doc_title, doc_type, file_name, file_ext, file_size, uploaded_at, file_data) " +
                    "VALUES (@plot, @title, @type, @file, @ext, @size, NOW(), @data)",
                    DbConnectionHelper.Param("@plot", plotId),
                    DbConnectionHelper.Param("@title", txtDocTitle.Text.Trim()),
                    DbConnectionHelper.Param("@type", cbDocType.Text),
                    DbConnectionHelper.Param("@file", pendingFileName),
                    DbConnectionHelper.Param("@ext", pendingExtension),
                    DbConnectionHelper.Param("@size", pendingBytes.Length),
                    data);

                ClearPendingFile();
                LoadDocuments();
                UiStyle.Info("Документ збережено в базі даних.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Відкриття документа з бази
        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvDocuments, "document_id");
                DataTable table = DbConnectionHelper.Select(
                    "SELECT doc_title, doc_type, file_name, file_ext, file_size, uploaded_at, file_data FROM land_documents WHERE document_id = @id",
                    DbConnectionHelper.Param("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow r = table.Rows[0];
                ClearPendingFile();
                selectedDocumentId = id;
                openedBytes = (byte[])r["file_data"];
                openedFileName = r["file_name"].ToString();
                txtDocTitle.Text = r["doc_title"].ToString();
                cbDocType.SelectedItem = r["doc_type"].ToString();
                ShowPreview(openedBytes, r["file_ext"].ToString(),
                    r["doc_type"] + ": " + openedFileName + " · " + (Convert.ToInt32(r["file_size"]) / 1024) + " КБ · " +
                    Convert.ToDateTime(r["uploaded_at"]).ToString("dd.MM.yyyy HH:mm"));
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ShowPreview(byte[] bytes, string extension, string info)
        {
            ClearPreview();
            lblPreviewInfo.Text = info;
            if (extension == ".pdf")
            {
                pictureDocument.Visible = false;
                lblPreviewInfo.Text += "   (PDF: збережіть копію або відкрийте стандартною програмою Windows)";
                return;
            }

            using (MemoryStream stream = new MemoryStream(bytes))
            using (Image image = Image.FromStream(stream))
            {
                previewImage = new Bitmap(image);   // копія не залежить від потоку
            }
            pictureDocument.Image = previewImage;
            pictureDocument.Visible = true;
            ApplyZoom();
        }

        // Підлаштування під вікно або масштаб у відсотках (Panel з AutoScroll дає прокрутку)
        private void ApplyZoom()
        {
            numZoom.Enabled = !chkFitToWindow.Checked;
            if (previewImage == null)
                return;

            if (chkFitToWindow.Checked)
            {
                pictureDocument.Dock = DockStyle.Fill;
            }
            else
            {
                pictureDocument.Dock = DockStyle.None;
                pictureDocument.Location = new Point(0, 0);
                pictureDocument.Size = new Size((int)(previewImage.Width * numZoom.Value / 100),
                                                (int)(previewImage.Height * numZoom.Value / 100));
            }
        }

        private void chkFitToWindow_CheckedChanged(object sender, EventArgs e) { ApplyZoom(); }
        private void numZoom_ValueChanged(object sender, EventArgs e) { ApplyZoom(); }

        private void ClearPreview()
        {
            pictureDocument.Image = null;
            if (previewImage != null)
            {
                previewImage.Dispose();
                previewImage = null;
            }
            lblPreviewInfo.Text = "Документ не вибрано";
        }

        private void ClearPendingFile()
        {
            pendingBytes = null;
            pendingFileName = null;
            pendingExtension = null;
            selectedDocumentId = 0;
            openedBytes = null;
            lblSelectedFile.Text = "Файл не вибрано";
        }

        // Збереження копії документа з бази на диск
        private void btnExportDocument_Click(object sender, EventArgs e)
        {
            if (openedBytes == null)
            {
                UiStyle.Warning("Виберіть документ у таблиці.");
                return;
            }
            saveFileDialog.FileName = openedFileName;
            saveFileDialog.Filter = "Файл (*" + Path.GetExtension(openedFileName) + ")|*" + Path.GetExtension(openedFileName);
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                File.WriteAllBytes(saveFileDialog.FileName, openedBytes);
                UiStyle.Info("Копію документа збережено.");
            }
            catch (IOException ex)
            {
                UiStyle.Error("Не вдалося зберегти файл: " + ex.Message);
            }
        }

        // Відкриття стандартною програмою Windows через тимчасову копію
        private void btnOpenDocument_Click(object sender, EventArgs e)
        {
            if (openedBytes == null)
            {
                UiStyle.Warning("Виберіть документ у таблиці.");
                return;
            }
            try
            {
                string folder = Path.Combine(Path.GetTempPath(), "AgroManagerERP");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, selectedDocumentId + "_" + openedFileName);
                File.WriteAllBytes(path, openedBytes);
                Process.Start(path);
            }
            catch (Exception ex)
            {
                UiStyle.Error("Не вдалося відкрити документ: " + ex.Message);
            }
        }

        private void btnDeleteDocument_Click(object sender, EventArgs e)
        {
            if (selectedDocumentId == 0)
            {
                UiStyle.Warning("Виберіть документ у таблиці.");
                return;
            }
            if (!UiStyle.Ask("Видалити документ «" + txtDocTitle.Text + "» з бази даних?"))
                return;
            try
            {
                DbConnectionHelper.Run("DELETE FROM land_documents WHERE document_id = @id",
                    DbConnectionHelper.Param("@id", selectedDocumentId));
                ClearPreview();
                ClearPendingFile();
                txtDocTitle.Clear();
                LoadDocuments();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearPreview();
            base.OnFormClosed(e);
        }
    }
}
