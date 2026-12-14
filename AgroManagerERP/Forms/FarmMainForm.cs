using System;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Головне вікно: верхнє меню, панель інструментів, зведення господарства, рядок стану.
    /// Модулі відкриваються окремими вікнами поверх головного.
    /// </summary>
    public partial class FarmMainForm : Form
    {
        public bool SwitchUserRequested { get; private set; }

        public FarmMainForm()
        {
            InitializeComponent();
        }

        private void FarmMainForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvUpcoming);
            UiStyle.PrepareGrid(dgvLowStock);
            slUser.Text = "Користувач: " + CurrentUser.DisplayName;
            slRole.Text = "Роль: " + CurrentUser.Role;
            slYear.Text = "Сезон: " + DateTime.Today.Year;
            slDate.Text = DateTime.Today.ToString("dd.MM.yyyy");

            // Агроном не бачить комерційних модулів: відвантаження, собівартість, паспорт з економікою
            bool admin = CurrentUser.IsAdministrator;
            mnuShipments.Visible = admin;
            mnuReports.Visible = admin;
            mnuPassport.Visible = admin;

            LoadSummary();
        }

        // ---------------- Зведення господарства ----------------
        private void LoadSummary()
        {
            try
            {
                lblCardAreaValue.Text = DbConnectionHelper.ScalarDecimal("SELECT COALESCE(SUM(area_ha), 0) FROM land_plots").ToString("N2");
                lblCardPlotsValue.Text = DbConnectionHelper.ScalarDecimal("SELECT COUNT(*) FROM land_plots").ToString("N0");
                lblCardEquipmentValue.Text = DbConnectionHelper.ScalarDecimal("SELECT COUNT(*) FROM equipment").ToString("N0");
                lblCardPlannedValue.Text = DbConnectionHelper.ScalarDecimal(
                    "SELECT COUNT(*) FROM field_operations WHERE op_status = 'Заплановано'").ToString("N0");
                lblCardHarvestValue.Text = DbConnectionHelper.ScalarDecimal(
                    "SELECT COALESCE(SUM(gross_t), 0) FROM harvest_batches WHERE harvest_year = YEAR(CURDATE())").ToString("N3");
                lblCardHarvestTitle.Text = "Зібрано врожаю у " + DateTime.Today.Year + " р., т";

                dgvUpcoming.DataSource = DbConnectionHelper.Select(
                    "SELECT DATE_FORMAT(fo.start_date, '%d.%m.%Y') AS `Початок`, CONCAT('№', p.field_no, ' ', p.field_name) AS `Поле`, " +
                    "fo.op_type AS `Робота`, COALESCE(e.eq_name, '—') AS `Техніка`, fo.worked_area_ha AS `Площа, га`, fo.op_status AS `Статус` " +
                    "FROM field_operations fo JOIN land_plots p ON p.plot_id = fo.plot_id " +
                    "LEFT JOIN equipment e ON e.equipment_id = fo.equipment_id " +
                    "WHERE fo.op_status IN ('Заплановано', 'Виконується') " +
                    "ORDER BY fo.start_date LIMIT 10");

                System.Data.DataTable low = DbConnectionHelper.Select(
                    "SELECT supply_name AS `Матеріал`, stock_qty AS `Залишок`, min_qty AS `Мінімум`, unit AS `Од.` " +
                    "FROM supplies WHERE stock_qty < min_qty ORDER BY supply_name");
                dgvLowStock.DataSource = low;
                UiStyle.FormatColumns(dgvLowStock, "N3", "Залишок", "Мінімум");
                lblCardLowStockValue.Text = low.Rows.Count.ToString();
                lblCardLowStockValue.ForeColor = low.Rows.Count > 0 ? System.Drawing.Color.Firebrick : UiStyle.DarkGreen;

                slDatabase.Text = "База даних: підключено (agro_manager_erp)";
            }
            catch (Exception ex)
            {
                slDatabase.Text = "База даних: немає підключення";
                UiStyle.DbError(ex);
            }
        }

        // Відкриває модуль у модальному вікні й оновлює зведення після закриття
        private void OpenModule(Form module)
        {
            using (module)
            {
                module.ShowDialog(this);
            }
            LoadSummary();
        }

        private void mnuRefresh_Click(object sender, EventArgs e) { LoadSummary(); }
        private void mnuCultures_Click(object sender, EventArgs e) { OpenModule(new CultureCatalogForm()); }
        private void mnuLandRegister_Click(object sender, EventArgs e) { OpenModule(new LandRegisterForm()); }
        private void mnuPassport_Click(object sender, EventArgs e) { OpenModule(new FieldPassportForm()); }
        private void mnuCrops_Click(object sender, EventArgs e) { OpenModule(new CropPlanningForm()); }
        private void mnuOperations_Click(object sender, EventArgs e) { OpenModule(new FieldOperationsForm()); }
        private void mnuEquipment_Click(object sender, EventArgs e) { OpenModule(new EquipmentRegisterForm()); }
        private void mnuWarehouse_Click(object sender, EventArgs e) { OpenModule(new SuppliesWarehouseForm()); }
        private void mnuHarvestRegister_Click(object sender, EventArgs e) { OpenModule(new HarvestRegisterForm()); }
        private void mnuShipments_Click(object sender, EventArgs e) { OpenModule(new HarvestShipmentForm()); }
        private void mnuCost_Click(object sender, EventArgs e) { OpenModule(new CostAnalysisForm()); }

        private void mnuSwitchUser_Click(object sender, EventArgs e)
        {
            if (UiStyle.Ask("Завершити сеанс користувача " + CurrentUser.DisplayName + "?"))
            {
                SwitchUserRequested = true;
                Close();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FarmMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!SwitchUserRequested && e.CloseReason == CloseReason.UserClosing && !UiStyle.Ask("Завершити роботу з програмою?"))
                e.Cancel = true;
        }
    }
}
