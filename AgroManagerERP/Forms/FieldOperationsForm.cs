using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Сільськогосподарські роботи: планування, матеріали роботи, підтвердження виконання
    /// (єдиний момент списання зі складу) та калькулятор витрат.
    /// </summary>
    public partial class FieldOperationsForm : Form
    {
        private const string Completed = "Завершено";

        private int selectedOperationId = 0;
        private string selectedStatus = "";
        private bool loading = true;
        private CostResult lastCalculation;

        public FieldOperationsForm()
        {
            InitializeComponent();
        }

        private void FieldOperationsForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvOperations);
            UiStyle.PrepareGrid(dgvOpSupplies);
            numOpFilterYear.Value = DateTime.Today.Year;
            cbOpFilterStatus.SelectedIndex = 0;
            try
            {
                UiStyle.BindPlots(cbOpPlot, null);
                UiStyle.BindPlots(cbOpFilterPlot, "— Усі поля —");
                UiStyle.BindPlots(cbCalcPlot, "— не вибрано —");
                UiStyle.BindCrops(cbCalcCrop, "— не вибрано —");
                BindEquipment(cbOpEquipment, "— без техніки —");
                BindEquipment(cbCalcEquipment, "— не вибрано —");
                BindSupplies(cbOpSupply, null, null);
                BindSupplies(cbCalcSeed, "Насіння", "— не списувати —");
                BindSupplies(cbCalcFert, "Добрива", "— не списувати —");
                BindSupplies(cbCalcFuel, "Пальне", "— не списувати —");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            cbCalcOpType.SelectedIndex = 2;
            loading = false;
            ClearFields();
            LoadOperations();
            Recalculate();
        }

        private static void BindEquipment(ComboBox combo, string firstItem)
        {
            UiStyle.BindCombo(combo,
                "SELECT equipment_id AS id, CONCAT(inventory_no, ' · ', eq_name, IF(tech_state = 'Доступна', '', CONCAT(' [', tech_state, ']'))) AS title " +
                "FROM equipment ORDER BY inventory_no", firstItem);
        }

        private static void BindSupplies(ComboBox combo, string category, string firstItem)
        {
            UiStyle.BindCombo(combo,
                "SELECT supply_id AS id, CONCAT(supply_name, ' (', unit, ', ', FORMAT(unit_price, 2), ' грн)') AS title " +
                "FROM supplies WHERE (@cat = '' OR category = @cat) ORDER BY category, supply_name",
                firstItem, DbConnectionHelper.Param("@cat", category ?? ""));
        }

        // ================================ СПИСОК РОБІТ ================================

        private void LoadOperations()
        {
            if (loading)
                return;
            numOpFilterYear.Enabled = !chkOpAllYears.Checked;
            try
            {
                dgvOperations.DataSource = DbConnectionHelper.Select(
                    "SELECT fo.operation_id, fo.op_year AS `Рік`, CONCAT('№', p.field_no, ' ', p.field_name) AS `Поле`, " +
                    "fo.op_type AS `Робота`, COALESCE(e.eq_name, '—') AS `Техніка`, " +
                    "CONCAT(DATE_FORMAT(fo.start_date, '%d.%m'), '–', DATE_FORMAT(fo.end_date, '%d.%m.%Y')) AS `Терміни`, " +
                    "fo.worked_area_ha AS `Площа, га`, fo.machine_cost AS `Техніка, грн`, fo.other_cost AS `Інші, грн`, " +
                    "fo.op_status AS `Статус`, IF(fo.stock_written_off = 1, 'так', 'ні') AS `Списано` " +
                    "FROM field_operations fo JOIN land_plots p ON p.plot_id = fo.plot_id " +
                    "LEFT JOIN equipment e ON e.equipment_id = fo.equipment_id " +
                    "WHERE (@all = 1 OR fo.op_year = @year) AND (@status = '' OR fo.op_status = @status) " +
                    "AND (@plot = 0 OR fo.plot_id = @plot) ORDER BY fo.start_date DESC",
                    DbConnectionHelper.Param("@all", chkOpAllYears.Checked ? 1 : 0),
                    DbConnectionHelper.Param("@year", (int)numOpFilterYear.Value),
                    DbConnectionHelper.Param("@status", cbOpFilterStatus.SelectedIndex > 0 ? cbOpFilterStatus.Text : ""),
                    DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbOpFilterPlot)));
                UiStyle.HideColumns(dgvOperations, "operation_id");
                UiStyle.FormatColumns(dgvOperations, "N2", "Площа, га", "Техніка, грн", "Інші, грн");
                UiStyle.SelectRow(dgvOperations, "operation_id", selectedOperationId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void dgvOperations_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvOperations.Rows)
            {
                string status = row.Cells["Статус"].Value.ToString();
                if (status == Completed)
                    row.DefaultCellStyle.BackColor = UiStyle.LightGreen;
                else if (status == "Скасовано")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                else if (status == "Виконується")
                    row.DefaultCellStyle.BackColor = UiStyle.Attention;
            }
        }

        private void OpFilter_Changed(object sender, EventArgs e)
        {
            LoadOperations();
        }

        private void dgvOperations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowOperation(UiStyle.CurrentRowId(dgvOperations, "operation_id"));
        }

        private void ShowOperation(int id)
        {
            try
            {
                DataTable t = DbConnectionHelper.Select("SELECT * FROM field_operations WHERE operation_id = @id",
                    DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                loading = true;
                selectedOperationId = id;
                selectedStatus = r["op_status"].ToString();
                cbOpPlot.SelectedValue = Convert.ToInt32(r["plot_id"]);
                BindSeasons(Convert.ToInt32(r["plot_id"]));
                cbOpSeason.SelectedValue = r["season_id"] == DBNull.Value ? 0 : Convert.ToInt32(r["season_id"]);
                numOpYear.Value = Convert.ToInt32(r["op_year"]);
                cbOpType.SelectedItem = r["op_type"].ToString();
                cbOpEquipment.SelectedValue = r["equipment_id"] == DBNull.Value ? 0 : Convert.ToInt32(r["equipment_id"]);
                dtpOpStart.Value = Convert.ToDateTime(r["start_date"]);
                dtpOpEnd.Value = Convert.ToDateTime(r["end_date"]);
                numWorkedArea.Value = Convert.ToDecimal(r["worked_area_ha"]);
                numMachineCost.Value = Convert.ToDecimal(r["machine_cost"]);
                numOtherCost.Value = Convert.ToDecimal(r["other_cost"]);
                txtOpNotes.Text = UiStyle.AsText(r["notes"]);

                // «Завершено» встановлюється лише підтвердженням виконання, тому в списку його немає
                if (cbOpStatus.Items.Contains(Completed))
                    cbOpStatus.Items.Remove(Completed);
                if (selectedStatus == Completed)
                    cbOpStatus.Items.Add(Completed);
                cbOpStatus.SelectedItem = selectedStatus;
                loading = false;

                bool closed = selectedStatus == Completed;
                btnSaveOp.Enabled = !closed;
                btnDeleteOp.Enabled = !closed;
                btnCompleteOp.Enabled = !closed && selectedStatus != "Скасовано";
                btnCompleteFromMaterials.Enabled = btnCompleteOp.Enabled;
                grpOperation.Text = "Робота №" + id + " — " + selectedStatus;
                lblOpInfo.Text = closed
                    ? "Роботу завершено " + Convert.ToDateTime(r["completed_at"]).ToString("dd.MM.yyyy HH:mm") +
                      ". Матеріали списано, редагування недоступне."
                    : "Матеріали за роботою спишуться зі складу лише після кнопки «Підтвердити виконання».";
                errorProvider.Clear();
                LoadOpSupplies();
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        private void BindSeasons(int plotId)
        {
            UiStyle.BindCombo(cbOpSeason,
                "SELECT cs.season_id AS id, CONCAT(cs.season_year, ' · ', c.crop_name, ' (', cs.season_status, ')') AS title " +
                "FROM crop_seasons cs JOIN crop_catalog c ON c.crop_id = cs.crop_id " +
                "WHERE cs.plot_id = @plot ORDER BY cs.season_year DESC",
                "— без прив'язки —", DbConnectionHelper.Param("@plot", plotId));
        }

        private void cbOpPlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            int plot = UiStyle.SelectedId(cbOpPlot);
            try
            {
                BindSeasons(plot);
                if (plot > 0 && selectedOperationId == 0)
                {
                    decimal area = DbConnectionHelper.ScalarDecimal("SELECT area_ha FROM land_plots WHERE plot_id = @p",
                        DbConnectionHelper.Param("@p", plot));
                    numWorkedArea.Value = Math.Min(numWorkedArea.Maximum, area);
                }
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Вартість техніки = площа обробки × тариф техніки (грн/га)
        private void MachineCost_Changed(object sender, EventArgs e)
        {
            if (loading)
                return;
            int eq = UiStyle.SelectedId(cbOpEquipment);
            try
            {
                decimal tariff = eq == 0 ? 0 : DbConnectionHelper.ScalarDecimal(
                    "SELECT cost_per_ha FROM equipment WHERE equipment_id = @id", DbConnectionHelper.Param("@id", eq));
                numMachineCost.Value = Math.Min(numMachineCost.Maximum, Math.Round(numWorkedArea.Value * tariff, 2));
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ClearFields()
        {
            loading = true;
            selectedOperationId = 0;
            selectedStatus = "";
            if (cbOpStatus.Items.Contains(Completed))
                cbOpStatus.Items.Remove(Completed);
            cbOpPlot.SelectedIndex = -1;
            cbOpSeason.DataSource = null;
            numOpYear.Value = Math.Max(numOpYear.Minimum, Math.Min(numOpYear.Maximum, DateTime.Today.Year));
            cbOpType.SelectedIndex = -1;
            cbOpEquipment.SelectedIndex = 0;
            dtpOpStart.Value = DateTime.Today;
            dtpOpEnd.Value = DateTime.Today;
            numWorkedArea.Value = 0;
            numMachineCost.Value = 0;
            numOtherCost.Value = 0;
            cbOpStatus.SelectedIndex = 0;
            txtOpNotes.Clear();
            loading = false;
            btnSaveOp.Enabled = true;
            btnDeleteOp.Enabled = true;
            btnCompleteOp.Enabled = false;
            btnCompleteFromMaterials.Enabled = false;
            grpOperation.Text = "Нова робота";
            lblOpInfo.Text = "Збережіть роботу, після чого додайте матеріали на вкладці «Матеріали роботи».";
            errorProvider.Clear();
            LoadOpSupplies();
        }

        private void btnNewOp_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvOperations.ClearSelection();
            cbOpPlot.Focus();
        }

        private bool ValidateOperation()
        {
            errorProvider.Clear();
            bool ok = true;
            int plot = UiStyle.SelectedId(cbOpPlot);
            if (plot == 0) { errorProvider.SetError(cbOpPlot, "Виберіть поле"); ok = false; }
            if (cbOpType.SelectedIndex < 0) { errorProvider.SetError(cbOpType, "Виберіть вид роботи"); ok = false; }
            if (numWorkedArea.Value <= 0) { errorProvider.SetError(numWorkedArea, "Площа повинна бути більшою за нуль"); ok = false; }
            if (dtpOpEnd.Value.Date < dtpOpStart.Value.Date) { errorProvider.SetError(dtpOpEnd, "Завершення раніше за початок"); ok = false; }
            if (dtpOpStart.Value.Year != (int)numOpYear.Value) { errorProvider.SetError(numOpYear, "Рік не збігається з датою початку"); ok = false; }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return false;
            }

            decimal plotArea = DbConnectionHelper.ScalarDecimal("SELECT area_ha FROM land_plots WHERE plot_id = @p",
                DbConnectionHelper.Param("@p", plot));
            if (numWorkedArea.Value > plotArea)
            {
                errorProvider.SetError(numWorkedArea, "Більше за площу поля");
                UiStyle.Warning("Площа обробки (" + numWorkedArea.Value.ToString("N2") + " га) перевищує площу поля (" +
                                plotArea.ToString("N2") + " га).");
                return false;
            }

            int eq = UiStyle.SelectedId(cbOpEquipment);
            if (eq > 0 && cbOpStatus.Text != "Скасовано")
            {
                // Техніку на обслуговуванні призначати не можна
                DataTable state = DbConnectionHelper.Select("SELECT eq_name, tech_state FROM equipment WHERE equipment_id = @id",
                    DbConnectionHelper.Param("@id", eq));
                if (state.Rows[0]["tech_state"].ToString() == "На обслуговуванні")
                {
                    errorProvider.SetError(cbOpEquipment, "Техніка на обслуговуванні");
                    UiStyle.Warning("Техніка «" + state.Rows[0]["eq_name"] + "» перебуває на обслуговуванні, її неможливо призначити на роботу.");
                    return false;
                }

                // Проста перевірка графіка: періоди активних робіт тієї самої техніки не повинні перетинатися
                DataTable conflict = DbConnectionHelper.Select(
                    "SELECT fo.operation_id, fo.op_type, p.field_no, fo.start_date, fo.end_date FROM field_operations fo " +
                    "JOIN land_plots p ON p.plot_id = fo.plot_id " +
                    "WHERE fo.equipment_id = @eq AND fo.operation_id <> @self AND fo.op_status IN ('Заплановано', 'Виконується') " +
                    "AND fo.start_date <= @end AND fo.end_date >= @start LIMIT 1",
                    DbConnectionHelper.Param("@eq", eq),
                    DbConnectionHelper.Param("@self", selectedOperationId),
                    DbConnectionHelper.Param("@start", dtpOpStart.Value.Date),
                    DbConnectionHelper.Param("@end", dtpOpEnd.Value.Date));
                if (conflict.Rows.Count > 0)
                {
                    DataRow c = conflict.Rows[0];
                    errorProvider.SetError(cbOpEquipment, "Конфлікт графіка");
                    UiStyle.Warning("Конфлікт графіка техніки: у період " + Convert.ToDateTime(c["start_date"]).ToString("dd.MM.yyyy") + "–" +
                                    Convert.ToDateTime(c["end_date"]).ToString("dd.MM.yyyy") + " ця техніка вже призначена на роботу №" +
                                    c["operation_id"] + " («" + c["op_type"] + "», поле №" + c["field_no"] + ").\nОберіть іншу техніку або дати.");
                    return false;
                }
            }
            return true;
        }

        private void btnSaveOp_Click(object sender, EventArgs e)
        {
            if (selectedStatus == Completed)
                return;
            try
            {
                if (!ValidateOperation())
                    return;

                int eq = UiStyle.SelectedId(cbOpEquipment);
                int season = UiStyle.SelectedId(cbOpSeason);
                var p = new[]
                {
                    DbConnectionHelper.Param("@plot", UiStyle.SelectedId(cbOpPlot)),
                    DbConnectionHelper.Param("@season", season == 0 ? null : (object)season),
                    DbConnectionHelper.Param("@year", (int)numOpYear.Value),
                    DbConnectionHelper.Param("@type", cbOpType.Text),
                    DbConnectionHelper.Param("@eq", eq == 0 ? null : (object)eq),
                    DbConnectionHelper.Param("@start", dtpOpStart.Value.Date),
                    DbConnectionHelper.Param("@end", dtpOpEnd.Value.Date),
                    DbConnectionHelper.Param("@area", numWorkedArea.Value),
                    DbConnectionHelper.Param("@status", cbOpStatus.Text),
                    DbConnectionHelper.Param("@machine", numMachineCost.Value),
                    DbConnectionHelper.Param("@other", numOtherCost.Value),
                    DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtOpNotes.Text)),
                    DbConnectionHelper.Param("@id", selectedOperationId)
                };
                if (selectedOperationId == 0)
                    selectedOperationId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO field_operations (plot_id, season_id, op_year, op_type, equipment_id, start_date, end_date, " +
                        "worked_area_ha, op_status, machine_cost, other_cost, notes) " +
                        "VALUES (@plot, @season, @year, @type, @eq, @start, @end, @area, @status, @machine, @other, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE field_operations SET plot_id = @plot, season_id = @season, op_year = @year, op_type = @type, " +
                        "equipment_id = @eq, start_date = @start, end_date = @end, worked_area_ha = @area, op_status = @status, " +
                        "machine_cost = @machine, other_cost = @other, notes = @notes " +
                        "WHERE operation_id = @id AND stock_written_off = 0", p);

                // Стан техніки: «На роботі» під час виконання; повертається в «Доступна», коли активних робіт немає
                if (eq > 0)
                {
                    if (cbOpStatus.Text == "Виконується")
                        DbConnectionHelper.Run("UPDATE equipment SET tech_state = 'На роботі' WHERE equipment_id = @eq AND tech_state = 'Доступна'",
                            DbConnectionHelper.Param("@eq", eq));
                    else
                        DbConnectionHelper.Run(
                            "UPDATE equipment SET tech_state = 'Доступна' WHERE equipment_id = @eq AND tech_state = 'На роботі' " +
                            "AND NOT EXISTS (SELECT 1 FROM field_operations WHERE equipment_id = @eq AND op_status = 'Виконується')",
                            DbConnectionHelper.Param("@eq", eq));
                }

                LoadOperations();
                ShowOperation(selectedOperationId);
                UiStyle.Info("Роботу збережено. Матеріали не списуються до підтвердження виконання.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteOp_Click(object sender, EventArgs e)
        {
            if (selectedOperationId == 0)
            {
                UiStyle.Warning("Виберіть роботу в таблиці.");
                return;
            }
            if (selectedStatus == Completed)
            {
                UiStyle.Warning("Завершену роботу видалити не можна: за нею вже списано матеріали.");
                return;
            }
            if (!UiStyle.Ask("Видалити вибрану роботу разом зі списком запланованих матеріалів?"))
                return;
            try
            {
                DbConnectionHelper.Run("DELETE FROM field_operations WHERE operation_id = @id AND stock_written_off = 0",
                    DbConnectionHelper.Param("@id", selectedOperationId));
                ClearFields();
                LoadOperations();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Підтвердження виконання: списання матеріалів однією транзакцією (повторне списання неможливе)
        private void btnCompleteOp_Click(object sender, EventArgs e)
        {
            if (selectedOperationId == 0)
            {
                UiStyle.Warning("Виберіть роботу.");
                return;
            }
            try
            {
                decimal items = DbConnectionHelper.ScalarDecimal("SELECT COUNT(*) FROM operation_supplies WHERE operation_id = @id",
                    DbConnectionHelper.Param("@id", selectedOperationId));
                string question = items == 0
                    ? "Для роботи не вказано жодного матеріалу. Підтвердити виконання без списання матеріалів?"
                    : "Підтвердити виконання роботи №" + selectedOperationId + "?\nЗі складу буде списано матеріалів: " + items +
                      ". Цю дію не можна скасувати.";
                if (!UiStyle.Ask(question))
                    return;

                string message;
                bool done = WarehouseOperations.CompleteOperation(selectedOperationId, CurrentUser.AccountId, out message);
                if (done)
                    UiStyle.Info(message);
                else
                    UiStyle.Warning(message);
                LoadOperations();
                ShowOperation(selectedOperationId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnOpMaterials_Click(object sender, EventArgs e)
        {
            if (selectedOperationId == 0)
            {
                UiStyle.Warning("Спочатку збережіть або виберіть роботу.");
                return;
            }
            tabOperations.SelectedTab = tabOpMaterials;
        }

        private void tabOperations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabOperations.SelectedTab == tabOpMaterials)
                LoadOpSupplies();
            else if (tabOperations.SelectedTab == tabCalculator)
                FillCalculatorFromOperation();
        }

        // ================================ МАТЕРІАЛИ РОБОТИ ================================

        private void LoadOpSupplies()
        {
            bool editable = selectedOperationId > 0 && selectedStatus != Completed && selectedStatus != "Скасовано";
            btnAddOpSupply.Enabled = editable;
            btnRemoveOpSupply.Enabled = editable;
            lblStockCheck.Text = "";
            if (selectedOperationId == 0)
            {
                lblOpSelected.Text = "Робота не вибрана: виберіть її на вкладці «Роботи»";
                dgvOpSupplies.DataSource = null;
                return;
            }
            lblOpSelected.Text = "Робота №" + selectedOperationId + ": " + cbOpType.Text + ", " + cbOpPlot.Text + " — " + selectedStatus;
            try
            {
                // Для завершеної роботи показуються фактично списані кількості та ціни на момент списання
                dgvOpSupplies.DataSource = DbConnectionHelper.Select(
                    "SELECT os.op_supply_id, os.supply_id, s.supply_name AS `Матеріал`, s.category AS `Категорія`, " +
                    "os.planned_qty AS `Кількість`, s.unit AS `Од.`, " +
                    "COALESCE(tx.price, s.unit_price) AS `Ціна, грн`, " +
                    "ROUND(os.planned_qty * COALESCE(tx.price, s.unit_price), 2) AS `Вартість, грн`, " +
                    "s.stock_qty AS `На складі` " +
                    "FROM operation_supplies os JOIN supplies s ON s.supply_id = os.supply_id " +
                    "LEFT JOIN (SELECT supply_id, MAX(unit_price_at_tx) AS price FROM stock_transactions " +
                    "           WHERE operation_id = @op AND tx_type = 'Списання' GROUP BY supply_id) tx ON tx.supply_id = os.supply_id " +
                    "WHERE os.operation_id = @op ORDER BY s.category, s.supply_name",
                    DbConnectionHelper.Param("@op", selectedOperationId));
                UiStyle.HideColumns(dgvOpSupplies, "op_supply_id", "supply_id");
                UiStyle.FormatColumns(dgvOpSupplies, "N3", "Кількість", "На складі");
                UiStyle.FormatColumns(dgvOpSupplies, "N2", "Ціна, грн", "Вартість, грн");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Рядки, яких не вистачає на складі (лише для незавершених робіт), — світло-червоні
        private void dgvOpSupplies_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (selectedStatus == Completed)
                return;
            foreach (DataGridViewRow row in dgvOpSupplies.Rows)
            {
                if (Convert.ToDecimal(row.Cells["Кількість"].Value) > Convert.ToDecimal(row.Cells["На складі"].Value))
                    row.DefaultCellStyle.BackColor = UiStyle.LowStock;
            }
        }

        private void dgvOpSupplies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            cbOpSupply.SelectedValue = UiStyle.CurrentRowId(dgvOpSupplies, "supply_id");
            numOpSupplyQty.Value = Math.Min(numOpSupplyQty.Maximum, Convert.ToDecimal(dgvOpSupplies.CurrentRow.Cells["Кількість"].Value));
        }

        private void cbOpSupply_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = UiStyle.SelectedId(cbOpSupply);
            if (loading || id == 0)
            {
                lblOpSupplyUnit.Text = "";
                return;
            }
            try
            {
                DataTable t = DbConnectionHelper.Select("SELECT unit FROM supplies WHERE supply_id = @id", DbConnectionHelper.Param("@id", id));
                lblOpSupplyUnit.Text = t.Rows.Count > 0 ? t.Rows[0]["unit"].ToString() : "";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnAddOpSupply_Click(object sender, EventArgs e)
        {
            int supply = UiStyle.SelectedId(cbOpSupply);
            if (supply == 0 || numOpSupplyQty.Value <= 0)
            {
                UiStyle.Warning("Виберіть матеріал і вкажіть кількість більше нуля.");
                return;
            }
            try
            {
                SaveOpSupply(selectedOperationId, supply, numOpSupplyQty.Value);
                LoadOpSupplies();
                ShowStockCheck();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Додавання матеріалу; якщо він уже є в роботі — кількість замінюється
        private static void SaveOpSupply(int operationId, int supplyId, decimal qty)
        {
            DbConnectionHelper.Run(
                "INSERT INTO operation_supplies (operation_id, supply_id, planned_qty) VALUES (@op, @supply, @qty) " +
                "ON DUPLICATE KEY UPDATE planned_qty = VALUES(planned_qty)",
                DbConnectionHelper.Param("@op", operationId),
                DbConnectionHelper.Param("@supply", supplyId),
                DbConnectionHelper.Param("@qty", qty));
        }

        private void btnRemoveOpSupply_Click(object sender, EventArgs e)
        {
            int rowId = UiStyle.CurrentRowId(dgvOpSupplies, "op_supply_id");
            if (rowId == 0)
            {
                UiStyle.Warning("Виберіть матеріал у таблиці.");
                return;
            }
            try
            {
                DbConnectionHelper.Run("DELETE FROM operation_supplies WHERE op_supply_id = @id", DbConnectionHelper.Param("@id", rowId));
                LoadOpSupplies();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnCheckStock_Click(object sender, EventArgs e)
        {
            if (selectedOperationId == 0)
                return;
            try
            {
                string text = ShowStockCheck();
                if (lblStockCheck.ForeColor == Color.Firebrick)
                    UiStyle.Warning(text);
                else
                    UiStyle.Info(text);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Перевірка наявності всіх матеріалів роботи (без списання)
        private string ShowStockCheck()
        {
            DataTable t = DbConnectionHelper.Select(
                "SELECT s.supply_name, s.unit, os.planned_qty, s.stock_qty FROM operation_supplies os " +
                "JOIN supplies s ON s.supply_id = os.supply_id WHERE os.operation_id = @op AND os.planned_qty > s.stock_qty",
                DbConnectionHelper.Param("@op", selectedOperationId));
            if (selectedStatus == Completed)
            {
                lblStockCheck.ForeColor = UiStyle.DarkGreen;
                lblStockCheck.Text = "Роботу завершено, матеріали вже списано.";
            }
            else if (t.Rows.Count == 0)
            {
                lblStockCheck.ForeColor = UiStyle.DarkGreen;
                lblStockCheck.Text = "Усіх матеріалів достатньо на складі.";
            }
            else
            {
                List<string> lines = new List<string>();
                foreach (DataRow r in t.Rows)
                    lines.Add(r["supply_name"] + ": потрібно " + Convert.ToDecimal(r["planned_qty"]).ToString("N3") + ", є " +
                              Convert.ToDecimal(r["stock_qty"]).ToString("N3") + " " + r["unit"]);
                lblStockCheck.ForeColor = Color.Firebrick;
                lblStockCheck.Text = "Недостатньо матеріалів на складі:\n" + string.Join("\n", lines);
            }
            return lblStockCheck.Text;
        }

        // ================================ КАЛЬКУЛЯТОР ВИТРАТ ================================

        // Перенесення даних вибраної роботи в калькулятор
        private void FillCalculatorFromOperation()
        {
            if (selectedOperationId == 0)
                return;
            loading = true;
            try
            {
                cbCalcPlot.SelectedValue = UiStyle.SelectedId(cbOpPlot);
                cbCalcOpType.SelectedItem = cbOpType.Text;
                cbCalcEquipment.SelectedValue = UiStyle.SelectedId(cbOpEquipment);
                numCalcArea.Value = numWorkedArea.Value;
                numCalcOther.Value = numOtherCost.Value;
                int season = UiStyle.SelectedId(cbOpSeason);
                if (season > 0)
                {
                    cbCalcCrop.SelectedValue = Convert.ToInt32(DbConnectionHelper.ScalarDecimal(
                        "SELECT crop_id FROM crop_seasons WHERE season_id = @s", DbConnectionHelper.Param("@s", season)));
                    ApplyCropRates();
                }
                ApplyEquipmentRates();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            Recalculate();
        }

        private void cbCalcPlot_SelectedIndexChanged(object sender, EventArgs e)
        {
            int plot = UiStyle.SelectedId(cbCalcPlot);
            if (loading || plot == 0)
                return;
            try
            {
                numCalcArea.Value = Math.Min(numCalcArea.Maximum, DbConnectionHelper.ScalarDecimal(
                    "SELECT area_ha FROM land_plots WHERE plot_id = @p", DbConnectionHelper.Param("@p", plot)));
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void cbCalcCrop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ApplyCropRates();
        }

        // Норми висіву та добрив — з довідника культур
        private void ApplyCropRates()
        {
            int crop = UiStyle.SelectedId(cbCalcCrop);
            if (crop == 0)
                return;
            DataTable t = DbConnectionHelper.Select("SELECT seed_rate_kg_ha, fert_rate_kg_ha FROM crop_catalog WHERE crop_id = @c",
                DbConnectionHelper.Param("@c", crop));
            if (t.Rows.Count == 0)
                return;
            numCalcSeedRate.Value = Convert.ToDecimal(t.Rows[0]["seed_rate_kg_ha"]);
            numCalcFertRate.Value = Convert.ToDecimal(t.Rows[0]["fert_rate_kg_ha"]);
        }

        private void cbCalcEquipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ApplyEquipmentRates();
        }

        // Норма пального та тариф — з картки техніки
        private void ApplyEquipmentRates()
        {
            int eq = UiStyle.SelectedId(cbCalcEquipment);
            if (eq == 0)
                return;
            DataTable t = DbConnectionHelper.Select("SELECT fuel_rate_l_ha, cost_per_ha FROM equipment WHERE equipment_id = @e",
                DbConnectionHelper.Param("@e", eq));
            if (t.Rows.Count == 0)
                return;
            numCalcFuelRate.Value = Convert.ToDecimal(t.Rows[0]["fuel_rate_l_ha"]);
            numCalcTariff.Value = Convert.ToDecimal(t.Rows[0]["cost_per_ha"]);
        }

        private void cbCalcSeed_SelectedIndexChanged(object sender, EventArgs e) { Recalculate(); }
        private void cbCalcFert_SelectedIndexChanged(object sender, EventArgs e) { Recalculate(); }
        private void cbCalcFuel_SelectedIndexChanged(object sender, EventArgs e) { Recalculate(); }
        private void CalcValues_Changed(object sender, EventArgs e) { Recalculate(); }

        // Ціна матеріалу за одиницю обліку; якщо матеріал обліковується в тоннах — переводимо в ціну за кг
        private static decimal PricePerBaseUnit(int supplyId)
        {
            if (supplyId == 0)
                return 0;
            DataTable t = DbConnectionHelper.Select("SELECT unit, unit_price FROM supplies WHERE supply_id = @id",
                DbConnectionHelper.Param("@id", supplyId));
            if (t.Rows.Count == 0)
                return 0;
            decimal price = Convert.ToDecimal(t.Rows[0]["unit_price"]);
            return t.Rows[0]["unit"].ToString() == "т" ? price / 1000m : price;
        }

        // Автоматичний перерахунок при будь-якій зміні вихідних даних (тип decimal)
        private void Recalculate()
        {
            if (loading)
                return;
            try
            {
                CostInput input = new CostInput
                {
                    Area = numCalcArea.Value,
                    SeedRate = numCalcSeedRate.Value,
                    FertRate = numCalcFertRate.Value,
                    FuelRate = numCalcFuelRate.Value,
                    SeedPrice = PricePerBaseUnit(UiStyle.SelectedId(cbCalcSeed)),
                    FertPrice = PricePerBaseUnit(UiStyle.SelectedId(cbCalcFert)),
                    FuelPrice = PricePerBaseUnit(UiStyle.SelectedId(cbCalcFuel)),
                    MachineTariff = numCalcTariff.Value,
                    OtherCost = numCalcOther.Value
                };
                lastCalculation = CostCalculator.Calculate(input);
                CostResult r = lastCalculation;

                lblCalcSeedQty.Text = r.SeedQty.ToString("N2") + " кг";
                lblCalcFertQty.Text = r.FertQty.ToString("N2") + " кг";
                lblCalcFuelQty.Text = r.FuelQty.ToString("N2") + " л";
                lblCalcSeedCost.Text = r.SeedCost.ToString("N2");
                lblCalcFertCost.Text = r.FertCost.ToString("N2");
                lblCalcFuelCost.Text = r.FuelCost.ToString("N2");
                lblCalcMachineCost.Text = r.MachineCost.ToString("N2");
                lblCalcOtherCost.Text = r.OtherCost.ToString("N2");
                lblCalcTotalCost.Text = r.Total.ToString("N2");
                lblCalcStock.ForeColor = UiStyle.DarkGreen;
                lblCalcStock.Text = "Склад ще не перевірено.";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Кількість у одиницях обліку матеріалу (кг або т)
        private static decimal QtyInSupplyUnit(int supplyId, decimal qtyBase)
        {
            DataTable t = DbConnectionHelper.Select("SELECT unit FROM supplies WHERE supply_id = @id", DbConnectionHelper.Param("@id", supplyId));
            return t.Rows.Count > 0 && t.Rows[0]["unit"].ToString() == "т" ? Math.Round(qtyBase / 1000m, 3) : qtyBase;
        }

        private List<KeyValuePair<int, decimal>> CalculatedMaterials()
        {
            var list = new List<KeyValuePair<int, decimal>>();
            if (lastCalculation == null)
                return list;
            int seed = UiStyle.SelectedId(cbCalcSeed), fert = UiStyle.SelectedId(cbCalcFert), fuel = UiStyle.SelectedId(cbCalcFuel);
            if (seed > 0 && lastCalculation.SeedQty > 0) list.Add(new KeyValuePair<int, decimal>(seed, QtyInSupplyUnit(seed, lastCalculation.SeedQty)));
            if (fert > 0 && lastCalculation.FertQty > 0) list.Add(new KeyValuePair<int, decimal>(fert, QtyInSupplyUnit(fert, lastCalculation.FertQty)));
            if (fuel > 0 && lastCalculation.FuelQty > 0) list.Add(new KeyValuePair<int, decimal>(fuel, QtyInSupplyUnit(fuel, lastCalculation.FuelQty)));
            return list;
        }

        private void btnCalcCheckStock_Click(object sender, EventArgs e)
        {
            try
            {
                var materials = CalculatedMaterials();
                if (materials.Count == 0)
                {
                    lblCalcStock.ForeColor = UiStyle.DarkGreen;
                    lblCalcStock.Text = "Не вибрано жодного складського матеріалу.";
                    return;
                }
                List<string> shortages = new List<string>();
                foreach (var m in materials)
                {
                    DataTable t = DbConnectionHelper.Select("SELECT supply_name, unit, stock_qty FROM supplies WHERE supply_id = @id",
                        DbConnectionHelper.Param("@id", m.Key));
                    decimal stock = Convert.ToDecimal(t.Rows[0]["stock_qty"]);
                    if (m.Value > stock)
                        shortages.Add(t.Rows[0]["supply_name"] + ": потрібно " + m.Value.ToString("N2") + ", є " +
                                      stock.ToString("N2") + " " + t.Rows[0]["unit"]);
                }
                lblCalcStock.ForeColor = shortages.Count == 0 ? UiStyle.DarkGreen : Color.Firebrick;
                lblCalcStock.Text = shortages.Count == 0
                    ? "Усіх розрахованих матеріалів достатньо на складі."
                    : "Недостатньо матеріалів на складі:\n" + string.Join("\n", shortages);
                if (shortages.Count > 0)
                    UiStyle.Warning(lblCalcStock.Text);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Запис розрахованих матеріалів у вибрану роботу (як план; списання — лише при підтвердженні)
        private void btnCalcApply_Click(object sender, EventArgs e)
        {
            if (selectedOperationId == 0 || selectedStatus == Completed || selectedStatus == "Скасовано")
            {
                UiStyle.Warning("Виберіть на вкладці «Роботи» заплановану (не завершену) роботу.");
                return;
            }
            var materials = CalculatedMaterials();
            if (materials.Count == 0)
            {
                UiStyle.Warning("Виберіть хоча б один матеріал (насіння, добрива або пальне).");
                return;
            }
            if (!UiStyle.Ask("Записати " + materials.Count + " матеріал(и) у роботу №" + selectedOperationId + "?\n" +
                             "Зі складу нічого не списується."))
                return;
            try
            {
                foreach (var m in materials)
                    SaveOpSupply(selectedOperationId, m.Key, m.Value);
                UiStyle.Info("Матеріали записано в роботу.");
                tabOperations.SelectedTab = tabOpMaterials;
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
