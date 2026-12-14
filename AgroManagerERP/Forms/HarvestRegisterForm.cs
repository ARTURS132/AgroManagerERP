using System;
using System.Data;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Облік зібраного врожаю за партіями. Урожайність = маса / засіяна площа.
    /// </summary>
    public partial class HarvestRegisterForm : Form
    {
        private int selectedBatchId = 0;
        private decimal shippedQty = 0;      // уже відвантажено з вибраної партії
        private bool loading = true;

        public HarvestRegisterForm()
        {
            InitializeComponent();
        }

        private void HarvestRegisterForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvHarvest);
            try
            {
                UiStyle.BindCombo(cbHarvestYear,
                    "SELECT DISTINCT harvest_year AS id, CAST(harvest_year AS CHAR) AS title FROM harvest_batches ORDER BY harvest_year DESC",
                    "— Усі роки —");
                UiStyle.BindCrops(cbHarvestCrop, "— Усі культури —");
                UiStyle.BindPlots(cbHarvestPlot, "— Усі поля —");
                UiStyle.BindPlots(cbHvPlot, null);
                UiStyle.BindCrops(cbHvCrop, null);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            ClearFields();
            LoadHarvest();
        }

        private void LoadHarvest()
        {
            if (loading)
                return;
            var p = new[]
            {
                DbConnectionHelper.Param("@year", UiStyle.SelectedId(cbHarvestYear)),
                DbConnectionHelper.Param("@crop", UiStyle.SelectedId(cbHarvestCrop)),
                DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbHarvestPlot))
            };
            try
            {
                // Урожайність рахується від засіяної площі пов'язаного посіву
                dgvHarvest.DataSource = DbConnectionHelper.Select(
                    "SELECT h.batch_id, h.harvest_year AS `Рік`, DATE_FORMAT(h.harvest_date, '%d.%m.%Y') AS `Дата`, " +
                    "CONCAT('№', p.field_no, ' ', p.field_name) AS `Поле`, c.crop_name AS `Культура`, h.gross_t AS `Маса, т`, " +
                    "h.moisture_pct AS `Вологість, %`, h.quality_class AS `Клас`, " +
                    "ROUND(h.gross_t / NULLIF(cs.sown_area_ha, 0), 2) AS `Урожайність, т/га`, " +
                    "h.storage_place AS `Зберігання`, h.available_t AS `Доступно, т` " +
                    "FROM harvest_batches h JOIN land_plots p ON p.plot_id = h.plot_id " +
                    "JOIN crop_catalog c ON c.crop_id = h.crop_id LEFT JOIN crop_seasons cs ON cs.season_id = h.season_id " +
                    "WHERE (@year = 0 OR h.harvest_year = @year) AND (@crop = 0 OR h.crop_id = @crop) AND (@plot = 0 OR h.plot_id = @plot) " +
                    "ORDER BY h.harvest_date DESC, h.batch_id DESC", p);
                UiStyle.HideColumns(dgvHarvest, "batch_id");
                UiStyle.FormatColumns(dgvHarvest, "N3", "Маса, т", "Доступно, т");
                UiStyle.FormatColumns(dgvHarvest, "N2", "Вологість, %", "Урожайність, т/га");
                UiStyle.SelectRow(dgvHarvest, "batch_id", selectedBatchId);

                DataTable totals = DbConnectionHelper.Select(
                    "SELECT COUNT(*) AS batches, COALESCE(SUM(gross_t), 0) AS gross, COALESCE(SUM(available_t), 0) AS available " +
                    "FROM harvest_batches h WHERE (@year = 0 OR h.harvest_year = @year) AND (@crop = 0 OR h.crop_id = @crop) " +
                    "AND (@plot = 0 OR h.plot_id = @plot)",
                    DbConnectionHelper.Param("@year", UiStyle.SelectedId(cbHarvestYear)),
                    DbConnectionHelper.Param("@crop", UiStyle.SelectedId(cbHarvestCrop)),
                    DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbHarvestPlot)));
                DataRow t = totals.Rows[0];
                lblHarvestTotals.Text = "Партій: " + t["batches"] + "   ·   загальний обсяг: " +
                                        Convert.ToDecimal(t["gross"]).ToString("N3") + " т   ·   у наявності: " +
                                        Convert.ToDecimal(t["available"]).ToString("N3") + " т";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void HarvestFilter_Changed(object sender, EventArgs e)
        {
            LoadHarvest();
        }

        private void dgvHarvest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvHarvest, "batch_id");
                DataTable t = DbConnectionHelper.Select("SELECT * FROM harvest_batches WHERE batch_id = @id", DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                loading = true;
                selectedBatchId = id;
                cbHvPlot.SelectedValue = Convert.ToInt32(r["plot_id"]);
                BindSeasons(Convert.ToInt32(r["plot_id"]));
                cbHvSeason.SelectedValue = r["season_id"] == DBNull.Value ? 0 : Convert.ToInt32(r["season_id"]);
                cbHvCrop.SelectedValue = Convert.ToInt32(r["crop_id"]);
                numHvYear.Value = Convert.ToInt32(r["harvest_year"]);
                dtpHarvestDate.Value = Convert.ToDateTime(r["harvest_date"]);
                numGross.Value = Convert.ToDecimal(r["gross_t"]);
                numMoisture.Value = Convert.ToDecimal(r["moisture_pct"]);
                cbQuality.SelectedItem = r["quality_class"].ToString();
                cbStorage.Text = UiStyle.AsText(r["storage_place"]);
                txtHvNotes.Text = UiStyle.AsText(r["notes"]);
                shippedQty = DbConnectionHelper.ScalarDecimal("SELECT COALESCE(SUM(qty_t), 0) FROM harvest_shipments WHERE batch_id = @id",
                    DbConnectionHelper.Param("@id", id));
                loading = false;
                grpHarvest.Text = "Партія врожаю №" + id;
                errorProvider.Clear();
                UpdateYield();
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        private void BindSeasons(int plotId)
        {
            UiStyle.BindCombo(cbHvSeason,
                "SELECT cs.season_id AS id, CONCAT(cs.season_year, ' · ', c.crop_name, ' · ', cs.sown_area_ha, ' га (', cs.season_status, ')') AS title " +
                "FROM crop_seasons cs JOIN crop_catalog c ON c.crop_id = cs.crop_id " +
                "WHERE cs.plot_id = @plot AND cs.season_status <> 'Скасовано' ORDER BY cs.season_year DESC",
                "— виберіть посів —", DbConnectionHelper.Param("@plot", plotId));
        }

        private void cbHvPlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            try
            {
                BindSeasons(UiStyle.SelectedId(cbHvPlot));
                UpdateYield();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Посів визначає культуру і рік партії
        private void cbHvSeason_SelectedIndexChanged(object sender, EventArgs e)
        {
            int season = UiStyle.SelectedId(cbHvSeason);
            if (loading || season == 0)
            {
                UpdateYield();
                return;
            }
            try
            {
                DataTable t = DbConnectionHelper.Select("SELECT crop_id, season_year FROM crop_seasons WHERE season_id = @s",
                    DbConnectionHelper.Param("@s", season));
                cbHvCrop.SelectedValue = Convert.ToInt32(t.Rows[0]["crop_id"]);
                numHvYear.Value = Convert.ToInt32(t.Rows[0]["season_year"]);
                UpdateYield();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void numGross_ValueChanged(object sender, EventArgs e)
        {
            if (!loading)
                UpdateYield();
        }

        private decimal SownArea()
        {
            int season = UiStyle.SelectedId(cbHvSeason);
            return season == 0 ? 0 : DbConnectionHelper.ScalarDecimal("SELECT sown_area_ha FROM crop_seasons WHERE season_id = @s",
                DbConnectionHelper.Param("@s", season));
        }

        // Урожайність = маса партії / засіяна площа посіву; доступна кількість = маса − відвантажено
        private void UpdateYield()
        {
            try
            {
                decimal area = SownArea();
                string yield = area > 0 && numGross.Value > 0
                    ? (numGross.Value / area).ToString("N2") + " т/га (площа " + area.ToString("N2") + " га)"
                    : "— (потрібні маса та посів із площею)";
                lblYield.Text = "Урожайність партії: " + yield + "\nДоступно після збереження: " +
                                (numGross.Value - shippedQty).ToString("N3") + " т" +
                                (shippedQty > 0 ? " (відвантажено " + shippedQty.ToString("N3") + " т)" : "");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ClearFields()
        {
            loading = true;
            selectedBatchId = 0;
            shippedQty = 0;
            cbHvPlot.SelectedIndex = -1;
            cbHvSeason.DataSource = null;
            cbHvCrop.SelectedIndex = -1;
            numHvYear.Value = Math.Max(numHvYear.Minimum, Math.Min(numHvYear.Maximum, DateTime.Today.Year));
            dtpHarvestDate.Value = DateTime.Today;
            numGross.Value = 0;
            numMoisture.Value = 14;
            cbQuality.SelectedIndex = -1;
            cbStorage.Text = "";
            txtHvNotes.Clear();
            loading = false;
            grpHarvest.Text = "Нова партія врожаю";
            lblYield.Text = "Урожайність: —";
            errorProvider.Clear();
        }

        private void btnNewHarvest_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvHarvest.ClearSelection();
            cbHvPlot.Focus();
        }

        private void btnSaveHarvest_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool ok = true;
            int plot = UiStyle.SelectedId(cbHvPlot), season = UiStyle.SelectedId(cbHvSeason), crop = UiStyle.SelectedId(cbHvCrop);
            if (plot == 0) { errorProvider.SetError(cbHvPlot, "Виберіть поле"); ok = false; }
            if (season == 0) { errorProvider.SetError(cbHvSeason, "Виберіть посів, з якого зібрано врожай"); ok = false; }
            if (crop == 0) { errorProvider.SetError(cbHvCrop, "Виберіть культуру"); ok = false; }
            if (numGross.Value <= 0) { errorProvider.SetError(numGross, "Маса повинна бути більшою за нуль"); ok = false; }
            if (numMoisture.Value < 0 || numMoisture.Value > 100) { errorProvider.SetError(numMoisture, "Вологість — від 0 до 100 %"); ok = false; }
            if (cbQuality.SelectedIndex < 0) { errorProvider.SetError(cbQuality, "Виберіть клас якості"); ok = false; }
            if (dtpHarvestDate.Value.Year != (int)numHvYear.Value) { errorProvider.SetError(dtpHarvestDate, "Дата не належить вказаному року"); ok = false; }
            if (dtpHarvestDate.Value.Date > DateTime.Today) { errorProvider.SetError(dtpHarvestDate, "Дата збирання не може бути в майбутньому"); ok = false; }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return;
            }

            try
            {
                // Урожайність не можна розрахувати при нульовій площі
                if (SownArea() <= 0)
                {
                    UiStyle.Warning("У вибраного посіву нульова засіяна площа — розрахувати урожайність неможливо.");
                    return;
                }
                DataTable seasonRow = DbConnectionHelper.Select("SELECT crop_id, season_year FROM crop_seasons WHERE season_id = @s",
                    DbConnectionHelper.Param("@s", season));
                if (Convert.ToInt32(seasonRow.Rows[0]["crop_id"]) != crop || Convert.ToInt32(seasonRow.Rows[0]["season_year"]) != (int)numHvYear.Value)
                {
                    UiStyle.Warning("Культура або рік партії не збігаються з вибраним посівом.");
                    return;
                }
                if (numGross.Value < shippedQty)
                {
                    errorProvider.SetError(numGross, "Менше за відвантажене");
                    UiStyle.Warning("З цієї партії вже відвантажено " + shippedQty.ToString("N3") + " т. Маса не може бути меншою.");
                    return;
                }

                var p = new[]
                {
                    DbConnectionHelper.Param("@plot", plot),
                    DbConnectionHelper.Param("@crop", crop),
                    DbConnectionHelper.Param("@season", season),
                    DbConnectionHelper.Param("@year", (int)numHvYear.Value),
                    DbConnectionHelper.Param("@date", dtpHarvestDate.Value.Date),
                    DbConnectionHelper.Param("@gross", numGross.Value),
                    DbConnectionHelper.Param("@moisture", numMoisture.Value),
                    DbConnectionHelper.Param("@quality", cbQuality.Text),
                    DbConnectionHelper.Param("@storage", UiStyle.NullIfBlank(cbStorage.Text)),
                    DbConnectionHelper.Param("@available", numGross.Value - shippedQty),
                    DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtHvNotes.Text)),
                    DbConnectionHelper.Param("@id", selectedBatchId)
                };
                if (selectedBatchId == 0)
                    selectedBatchId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO harvest_batches (plot_id, crop_id, season_id, harvest_year, harvest_date, gross_t, moisture_pct, " +
                        "quality_class, storage_place, available_t, notes) " +
                        "VALUES (@plot, @crop, @season, @year, @date, @gross, @moisture, @quality, @storage, @available, @notes)", p);
                else
                    // доступна кількість перераховується від фактично відвантаженого (підзапит)
                    DbConnectionHelper.Run(
                        "UPDATE harvest_batches SET plot_id = @plot, crop_id = @crop, season_id = @season, harvest_year = @year, " +
                        "harvest_date = @date, gross_t = @gross, moisture_pct = @moisture, quality_class = @quality, " +
                        "storage_place = @storage, notes = @notes, " +
                        "available_t = @gross - (SELECT COALESCE(SUM(qty_t), 0) FROM harvest_shipments WHERE batch_id = @id) " +
                        "WHERE batch_id = @id", p);

                // Посів, з якого зібрано врожай, отримує статус «Зібрано»
                DbConnectionHelper.Run("UPDATE crop_seasons SET season_status = 'Зібрано' WHERE season_id = @s AND season_status = 'Посіяно'",
                    DbConnectionHelper.Param("@s", season));

                LoadHarvest();
                UiStyle.Info("Партію врожаю збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteHarvest_Click(object sender, EventArgs e)
        {
            if (selectedBatchId == 0)
            {
                UiStyle.Warning("Виберіть партію в таблиці.");
                return;
            }
            if (shippedQty > 0)
            {
                UiStyle.Warning("З партії вже є відвантаження, тому її неможливо видалити.");
                return;
            }
            if (!UiStyle.Ask("Видалити партію врожаю №" + selectedBatchId + "?"))
                return;
            try
            {
                DbConnectionHelper.Run("DELETE FROM harvest_batches WHERE batch_id = @id AND NOT EXISTS " +
                                       "(SELECT 1 FROM harvest_shipments WHERE batch_id = @id)",
                    DbConnectionHelper.Param("@id", selectedBatchId));
                ClearFields();
                LoadHarvest();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
