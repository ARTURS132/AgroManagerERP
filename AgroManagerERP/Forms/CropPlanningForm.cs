using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Планування посівів (річна модель: одне поле — один або кілька посівів у сезоні)
    /// та історія сівозміни по роках.
    /// </summary>
    public partial class CropPlanningForm : Form
    {
        private int selectedSeasonId = 0;
        private bool loading = true;
        // Клітинки «рядок|рік» з повтором культури (підсвічуються у CellFormatting)
        private readonly HashSet<string> repeatCells = new HashSet<string>();

        public CropPlanningForm()
        {
            InitializeComponent();
        }

        private void CropPlanningForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvSeasons);
            UiStyle.PrepareGrid(dgvRotation);
            dgvRotation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            int year = DateTime.Today.Year;
            numFilterYear.Value = year + 1;          // у грудні планують наступний сезон
            numHistoryTo.Value = year + 1;
            try
            {
                UiStyle.BindPlots(cbPlot, null);
                UiStyle.BindCrops(cbCrop, null);
                UiStyle.BindPlots(cbFilterPlot, "— Усі поля —");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            ClearFields();
            LoadSeasons();
            LoadRotationHistory();
        }

        // ============================ ПЛАНУВАННЯ ============================

        private void LoadSeasons()
        {
            if (loading)
                return;
            numFilterYear.Enabled = !chkAllYears.Checked;
            try
            {
                dgvSeasons.DataSource = DbConnectionHelper.Select(
                    "SELECT cs.season_id, cs.season_year AS `Рік`, CONCAT('№', p.field_no, ' ', p.field_name) AS `Поле`, " +
                    "c.crop_name AS `Культура`, DATE_FORMAT(cs.sowing_date, '%d.%m.%Y') AS `Дата посіву`, " +
                    "cs.sown_area_ha AS `Площа, га`, cs.planned_yield_t_ha AS `План, т/га`, cs.season_status AS `Статус`, " +
                    "c.no_repeat_next AS no_repeat, " +
                    // Підзапит: чи була та сама культура на цьому полі в попередньому році (для підсвічування)
                    "(SELECT COUNT(*) FROM crop_seasons prev WHERE prev.plot_id = cs.plot_id AND prev.crop_id = cs.crop_id " +
                    " AND prev.season_year = cs.season_year - 1 AND prev.season_status <> 'Скасовано') AS repeat_count " +
                    "FROM crop_seasons cs JOIN land_plots p ON p.plot_id = cs.plot_id " +
                    "JOIN crop_catalog c ON c.crop_id = cs.crop_id " +
                    "WHERE (@all = 1 OR cs.season_year = @year) AND (@plot = 0 OR cs.plot_id = @plot) " +
                    "ORDER BY cs.season_year DESC, CAST(p.field_no AS UNSIGNED)",
                    DbConnectionHelper.Param("@all", chkAllYears.Checked ? 1 : 0),
                    DbConnectionHelper.Param("@year", (int)numFilterYear.Value),
                    DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbFilterPlot)));
                UiStyle.HideColumns(dgvSeasons, "season_id", "no_repeat", "repeat_count");
                UiStyle.FormatColumns(dgvSeasons, "N2", "Площа, га", "План, т/га");
                UiStyle.SelectRow(dgvSeasons, "season_id", selectedSeasonId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Підсвічування: скасовані — сірим, повтор культури — жовтим
        private void dgvSeasons_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvSeasons.Rows)
            {
                string status = row.Cells["Статус"].Value.ToString();
                if (status == "Скасовано")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                else if (Convert.ToInt32(row.Cells["repeat_count"].Value) > 0)
                    row.DefaultCellStyle.BackColor = UiStyle.Attention;
            }
        }

        private void SeasonFilter_Changed(object sender, EventArgs e)
        {
            LoadSeasons();
        }

        private void dgvSeasons_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvSeasons, "season_id");
                DataTable t = DbConnectionHelper.Select("SELECT * FROM crop_seasons WHERE season_id = @id",
                    DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                loading = true;
                selectedSeasonId = id;
                cbPlot.SelectedValue = Convert.ToInt32(r["plot_id"]);
                cbCrop.SelectedValue = Convert.ToInt32(r["crop_id"]);
                numYear.Value = Convert.ToInt32(r["season_year"]);
                dtpSowing.Checked = r["sowing_date"] != DBNull.Value;
                if (r["sowing_date"] != DBNull.Value)
                    dtpSowing.Value = Convert.ToDateTime(r["sowing_date"]);
                numSownArea.Value = Convert.ToDecimal(r["sown_area_ha"]);
                numPlannedYield.Value = Convert.ToDecimal(r["planned_yield_t_ha"]);
                cbSeasonStatus.SelectedItem = r["season_status"].ToString();
                txtSeasonNotes.Text = UiStyle.AsText(r["notes"]);
                loading = false;
                grpSeason.Text = "Посів (редагування запису №" + id + ")";
                errorProvider.Clear();
                UpdateInfo();
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        private void ClearFields()
        {
            loading = true;
            selectedSeasonId = 0;
            cbPlot.SelectedIndex = -1;
            cbCrop.SelectedIndex = -1;
            numYear.Value = numFilterYear.Value;
            dtpSowing.Checked = false;
            numSownArea.Value = 0;
            numPlannedYield.Value = 0;
            cbSeasonStatus.SelectedIndex = 0;
            txtSeasonNotes.Clear();
            loading = false;
            grpSeason.Text = "Новий посів";
            lblAreaInfo.Text = "";
            lblRotationResult.Text = "";
            errorProvider.Clear();
        }

        private void btnNewSeason_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvSeasons.ClearSelection();
            cbPlot.Focus();
        }

        // Під час зміни поля/культури/року одразу показуються вільна площа та результат сівозміни
        private void SeasonInputs_Changed(object sender, EventArgs e)
        {
            if (!loading)
                UpdateInfo();
        }

        private void UpdateInfo()
        {
            int plot = UiStyle.SelectedId(cbPlot);
            int crop = UiStyle.SelectedId(cbCrop);
            int year = (int)numYear.Value;
            if (plot == 0)
            {
                lblAreaInfo.Text = "";
                lblRotationResult.Text = "";
                return;
            }
            try
            {
                decimal plotArea = DbConnectionHelper.ScalarDecimal("SELECT area_ha FROM land_plots WHERE plot_id = @p",
                    DbConnectionHelper.Param("@p", plot));
                decimal used = RotationChecker.UsedArea(plot, year, selectedSeasonId);
                lblAreaInfo.Text = "Площа поля: " + plotArea.ToString("N2") + " га\nІнші посіви " + year + ": " +
                                   used.ToString("N2") + " га, вільно: " + (plotArea - used).ToString("N2") + " га";
                if (selectedSeasonId == 0 && numSownArea.Value == 0)
                    numSownArea.Value = Math.Max(0, Math.Min(numSownArea.Maximum, plotArea - used));

                if (crop == 0)
                {
                    lblRotationResult.Text = "";
                    return;
                }
                ShowRotationResult(plot, crop, year);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private RotationStatus ShowRotationResult(int plot, int crop, int year)
        {
            string message;
            RotationStatus status = RotationChecker.CheckRotation(plot, crop, year, selectedSeasonId, out message);
            switch (status)
            {
                case RotationStatus.Blocked:
                    lblRotationResult.ForeColor = Color.Firebrick;
                    lblRotationResult.Text = "✖ " + RotationChecker.BlockedMessage;
                    break;
                case RotationStatus.Warning:
                    lblRotationResult.ForeColor = Color.DarkGoldenrod;
                    lblRotationResult.Text = "⚠ Повтор культури після " + (year - 1) + " року: дозволено з попередженням.";
                    break;
                default:
                    lblRotationResult.ForeColor = UiStyle.DarkGreen;
                    lblRotationResult.Text = "✔ Сівозміну дотримано: у " + (year - 1) + " році цієї культури на полі не було.";
                    break;
            }
            return status;
        }

        private void btnCheckRotation_Click(object sender, EventArgs e)
        {
            int plot = UiStyle.SelectedId(cbPlot);
            int crop = UiStyle.SelectedId(cbCrop);
            if (plot == 0 || crop == 0)
            {
                UiStyle.Warning("Виберіть поле та культуру.");
                return;
            }
            try
            {
                string message;
                RotationStatus status = RotationChecker.CheckRotation(plot, crop, (int)numYear.Value, selectedSeasonId, out message);
                ShowRotationResult(plot, crop, (int)numYear.Value);
                if (status == RotationStatus.Blocked)
                    UiStyle.Error(message);
                else if (status == RotationStatus.Warning)
                    UiStyle.Warning("У " + ((int)numYear.Value - 1) + " році на цьому полі вже вирощувалася ця культура. " +
                                    "Повторний посів не заборонено, але не рекомендується.");
                else
                    UiStyle.Info("Порушень сівозміни не виявлено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnSaveSeason_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            int plot = UiStyle.SelectedId(cbPlot);
            int crop = UiStyle.SelectedId(cbCrop);
            int year = (int)numYear.Value;
            bool ok = true;
            if (plot == 0) { errorProvider.SetError(cbPlot, "Виберіть поле"); ok = false; }
            if (crop == 0) { errorProvider.SetError(cbCrop, "Виберіть культуру"); ok = false; }
            if (numSownArea.Value <= 0) { errorProvider.SetError(numSownArea, "Площа посіву має бути більшою за нуль"); ok = false; }
            if (dtpSowing.Checked && dtpSowing.Value.Year != year && dtpSowing.Value.Year != year - 1)
            {
                // озимі сіють восени попереднього року
                errorProvider.SetError(dtpSowing, "Дата посіву має належати сезону " + year + " або осені " + (year - 1));
                ok = false;
            }
            if (cbSeasonStatus.Text == "Посіяно" && !dtpSowing.Checked)
            {
                errorProvider.SetError(dtpSowing, "Для статусу «Посіяно» вкажіть дату посіву");
                ok = false;
            }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return;
            }

            bool cancelled = cbSeasonStatus.Text == "Скасовано";
            try
            {
                if (!cancelled)
                {
                    // 1) площа
                    string areaMessage;
                    if (!RotationChecker.CheckArea(plot, year, numSownArea.Value, selectedSeasonId, out areaMessage))
                    {
                        errorProvider.SetError(numSownArea, "Площа перевищує доступну");
                        UiStyle.Warning(areaMessage);
                        return;
                    }

                    // 2) сівозміна
                    string rotationMessage;
                    RotationStatus status = RotationChecker.CheckRotation(plot, crop, year, selectedSeasonId, out rotationMessage);
                    ShowRotationResult(plot, crop, year);
                    if (status == RotationStatus.Blocked)
                    {
                        UiStyle.Error(rotationMessage);
                        return;
                    }
                    if (status == RotationStatus.Warning && !UiStyle.Ask(rotationMessage))
                        return;
                }

                var p = new[]
                {
                    DbConnectionHelper.Param("@plot", plot),
                    DbConnectionHelper.Param("@crop", crop),
                    DbConnectionHelper.Param("@year", year),
                    DbConnectionHelper.Param("@sowing", dtpSowing.Checked ? (object)dtpSowing.Value.Date : null),
                    DbConnectionHelper.Param("@area", numSownArea.Value),
                    DbConnectionHelper.Param("@yield", numPlannedYield.Value),
                    DbConnectionHelper.Param("@status", cbSeasonStatus.Text),
                    DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtSeasonNotes.Text)),
                    DbConnectionHelper.Param("@id", selectedSeasonId)
                };
                if (selectedSeasonId == 0)
                    selectedSeasonId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO crop_seasons (plot_id, crop_id, season_year, sowing_date, sown_area_ha, planned_yield_t_ha, season_status, notes) " +
                        "VALUES (@plot, @crop, @year, @sowing, @area, @yield, @status, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE crop_seasons SET plot_id = @plot, crop_id = @crop, season_year = @year, sowing_date = @sowing, " +
                        "sown_area_ha = @area, planned_yield_t_ha = @yield, season_status = @status, notes = @notes WHERE season_id = @id", p);

                LoadSeasons();
                LoadRotationHistory();
                UiStyle.Info("Посів збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteSeason_Click(object sender, EventArgs e)
        {
            if (selectedSeasonId == 0)
            {
                UiStyle.Warning("Виберіть посів у таблиці.");
                return;
            }
            try
            {
                decimal harvest = DbConnectionHelper.ScalarDecimal(
                    "SELECT COUNT(*) FROM harvest_batches WHERE season_id = @id", DbConnectionHelper.Param("@id", selectedSeasonId));
                if (harvest > 0)
                {
                    UiStyle.Warning("За цим посівом уже облікований урожай. Видалення неможливе — змініть статус.");
                    return;
                }
                decimal works = DbConnectionHelper.ScalarDecimal(
                    "SELECT COUNT(*) FROM field_operations WHERE season_id = @id AND op_status = 'Завершено'",
                    DbConnectionHelper.Param("@id", selectedSeasonId));
                if (works > 0)
                {
                    UiStyle.Warning("За цим посівом є виконані роботи. Видалення неможливе — використайте статус «Скасовано».");
                    return;
                }
                if (!UiStyle.Ask("Видалити вибраний посів? Заплановані роботи залишаться без прив'язки до посіву."))
                    return;
                DbConnectionHelper.Run("DELETE FROM crop_seasons WHERE season_id = @id", DbConnectionHelper.Param("@id", selectedSeasonId));
                ClearFields();
                LoadSeasons();
                LoadRotationHistory();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // ============================ ІСТОРІЯ СІВОЗМІНИ ============================

        private void RotationFilter_Changed(object sender, EventArgs e)
        {
            if (!loading)
                LoadRotationHistory();
        }

        // Зведена таблиця «поле × рік»: культури за роками (GROUP_CONCAT), скасовані не враховуються
        private void LoadRotationHistory()
        {
            int toYear = (int)numHistoryTo.Value;
            int fromYear = toYear - (int)numHistoryYears.Value + 1;
            try
            {
                DataTable plots = DbConnectionHelper.Select(
                    "SELECT plot_id, CONCAT('№', field_no, ' ', field_name) AS title FROM land_plots ORDER BY CAST(field_no AS UNSIGNED)");
                DataTable seasons = DbConnectionHelper.Select(
                    "SELECT cs.plot_id, cs.season_year, GROUP_CONCAT(c.crop_name ORDER BY c.crop_name SEPARATOR ' + ') AS crops, " +
                    "GROUP_CONCAT(CAST(cs.crop_id AS CHAR) ORDER BY cs.crop_id) AS crop_ids " +
                    "FROM crop_seasons cs JOIN crop_catalog c ON c.crop_id = cs.crop_id " +
                    "WHERE cs.season_status <> 'Скасовано' AND cs.season_year BETWEEN @from AND @to " +
                    "GROUP BY cs.plot_id, cs.season_year",
                    DbConnectionHelper.Param("@from", fromYear - 1),
                    DbConnectionHelper.Param("@to", toYear));

                DataTable pivot = new DataTable();
                pivot.Columns.Add("Поле");
                for (int y = fromYear; y <= toYear; y++)
                    pivot.Columns.Add(y.ToString());

                foreach (DataRow plot in plots.Rows)
                {
                    DataRow row = pivot.NewRow();
                    row["Поле"] = plot["title"];
                    for (int y = fromYear; y <= toYear; y++)
                    {
                        DataRow[] found = seasons.Select("plot_id = " + Convert.ToInt32(plot["plot_id"]) + " AND season_year = " + y);
                        row[y.ToString()] = found.Length > 0 ? found[0]["crops"].ToString() : "—";
                    }
                    pivot.Rows.Add(row);
                }

                dgvRotation.DataSource = pivot;
                dgvRotation.Columns["Поле"].FillWeight = 140;

                // Повтор культури на тому самому полі два роки поспіль запам'ятовується для підсвічування
                repeatCells.Clear();
                for (int i = 0; i < plots.Rows.Count; i++)
                {
                    int plotId = Convert.ToInt32(plots.Rows[i]["plot_id"]);
                    for (int y = fromYear; y <= toYear; y++)
                    {
                        if (HasRepeat(seasons, plotId, y))
                            repeatCells.Add(i + "|" + y);
                    }
                }
                dgvRotation.Invalidate();
                dgvRotation.ClearSelection();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Колір клітинки задається під час відмальовування, тому не втрачається після перепривʼязки таблиці
        private void dgvRotation_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1)
                return;
            if (repeatCells.Contains(e.RowIndex + "|" + dgvRotation.Columns[e.ColumnIndex].Name))
            {
                e.CellStyle.BackColor = UiStyle.LowStock;
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }

        private static bool HasRepeat(DataTable seasons, int plotId, int year)
        {
            DataRow[] now = seasons.Select("plot_id = " + plotId + " AND season_year = " + year);
            DataRow[] before = seasons.Select("plot_id = " + plotId + " AND season_year = " + (year - 1));
            if (now.Length == 0 || before.Length == 0)
                return false;
            string[] previous = before[0]["crop_ids"].ToString().Split(',');
            foreach (string id in now[0]["crop_ids"].ToString().Split(','))
            {
                if (Array.IndexOf(previous, id) >= 0)
                    return true;
            }
            return false;
        }
    }
}
