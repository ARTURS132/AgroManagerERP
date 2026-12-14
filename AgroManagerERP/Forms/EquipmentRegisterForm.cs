using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Реєстр сільськогосподарської техніки.
    /// </summary>
    public partial class EquipmentRegisterForm : Form
    {
        private int selectedEquipmentId = 0;
        private bool loading = true;

        public EquipmentRegisterForm()
        {
            InitializeComponent();
        }

        private void EquipmentRegisterForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvEquipment);
            cbTypeFilter.SelectedIndex = 0;
            cbStateFilter.SelectedIndex = 0;
            bool admin = CurrentUser.IsAdministrator;
            btnDeleteEq.Enabled = admin;
            loading = false;
            ClearFields();
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            if (loading)
                return;
            string search = txtEqSearch.Text.Trim();
            try
            {
                dgvEquipment.DataSource = DbConnectionHelper.Select(
                    "SELECT e.equipment_id, e.inventory_no AS `Інв. №`, e.eq_name AS `Назва`, e.eq_type AS `Тип`, " +
                    "CONCAT_WS(' ', e.brand, e.model) AS `Марка, модель`, e.made_year AS `Рік`, " +
                    "e.fuel_rate_l_ha AS `Пальне, л/га`, e.cost_per_ha AS `Тариф, грн/га`, e.tech_state AS `Стан`, " +
                    "(SELECT COUNT(*) FROM field_operations fo WHERE fo.equipment_id = e.equipment_id " +
                    " AND fo.op_status IN ('Заплановано', 'Виконується')) AS `Заплановано робіт` " +
                    "FROM equipment e " +
                    "WHERE (@search = '' OR e.eq_name LIKE @like OR e.inventory_no LIKE @like OR e.brand LIKE @like OR e.model LIKE @like) " +
                    "AND (@type = '' OR e.eq_type = @type) AND (@state = '' OR e.tech_state = @state) " +
                    "ORDER BY e.inventory_no",
                    DbConnectionHelper.Param("@search", search),
                    DbConnectionHelper.Param("@like", "%" + search + "%"),
                    DbConnectionHelper.Param("@type", cbTypeFilter.SelectedIndex > 0 ? cbTypeFilter.Text : ""),
                    DbConnectionHelper.Param("@state", cbStateFilter.SelectedIndex > 0 ? cbStateFilter.Text : ""));
                UiStyle.HideColumns(dgvEquipment, "equipment_id");
                UiStyle.FormatColumns(dgvEquipment, "N2", "Пальне, л/га", "Тариф, грн/га");
                UiStyle.SelectRow(dgvEquipment, "equipment_id", selectedEquipmentId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Техніка на обслуговуванні виділяється кольором
        private void dgvEquipment_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                string state = row.Cells["Стан"].Value.ToString();
                if (state == "На обслуговуванні")
                    row.DefaultCellStyle.BackColor = UiStyle.LowStock;
                else if (state == "На роботі")
                    row.DefaultCellStyle.BackColor = UiStyle.Attention;
            }
        }

        private void EqFilter_Changed(object sender, EventArgs e)
        {
            LoadEquipment();
        }

        private void dgvEquipment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvEquipment, "equipment_id");
                DataTable t = DbConnectionHelper.Select("SELECT * FROM equipment WHERE equipment_id = @id",
                    DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                selectedEquipmentId = id;
                txtEqName.Text = r["eq_name"].ToString();
                cbEqType.SelectedItem = r["eq_type"].ToString();
                txtBrand.Text = UiStyle.AsText(r["brand"]);
                txtModel.Text = UiStyle.AsText(r["model"]);
                txtInventory.Text = r["inventory_no"].ToString();
                numMadeYear.Value = r["made_year"] == DBNull.Value ? numMadeYear.Minimum : Convert.ToInt32(r["made_year"]);
                numFuelRate.Value = Convert.ToDecimal(r["fuel_rate_l_ha"]);
                numCostPerHa.Value = Convert.ToDecimal(r["cost_per_ha"]);
                cbTechState.SelectedItem = r["tech_state"].ToString();
                txtEqNotes.Text = UiStyle.AsText(r["notes"]);
                grpEquipment.Text = "Одиниця техніки: " + txtEqName.Text + " (" + txtInventory.Text + ")";
                errorProvider.Clear();
                ShowJobs(id);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Графік робіт вибраної техніки
        private void ShowJobs(int equipmentId)
        {
            DataTable jobs = DbConnectionHelper.Select(
                "SELECT fo.start_date, fo.end_date, fo.op_type, p.field_no, fo.op_status FROM field_operations fo " +
                "JOIN land_plots p ON p.plot_id = fo.plot_id " +
                "WHERE fo.equipment_id = @id AND fo.op_status IN ('Заплановано', 'Виконується') ORDER BY fo.start_date",
                DbConnectionHelper.Param("@id", equipmentId));
            StringBuilder text = new StringBuilder();
            if (jobs.Rows.Count == 0)
                text.Append("Запланованих робіт немає.");
            foreach (DataRow j in jobs.Rows)
                text.AppendLine(Convert.ToDateTime(j["start_date"]).ToString("dd.MM") + "–" +
                                Convert.ToDateTime(j["end_date"]).ToString("dd.MM.yyyy") + "  " + j["op_type"] +
                                ", поле №" + j["field_no"] + " (" + j["op_status"] + ")");
            rtbEqJobs.Text = text.ToString();
        }

        private void ClearFields()
        {
            selectedEquipmentId = 0;
            txtEqName.Clear();
            cbEqType.SelectedIndex = -1;
            txtBrand.Clear();
            txtModel.Clear();
            txtInventory.Clear();
            numMadeYear.Value = Math.Min(numMadeYear.Maximum, DateTime.Today.Year);
            numFuelRate.Value = 0;
            numCostPerHa.Value = 0;
            cbTechState.SelectedIndex = 0;
            txtEqNotes.Clear();
            rtbEqJobs.Clear();
            grpEquipment.Text = "Нова одиниця техніки";
            errorProvider.Clear();
        }

        private void btnNewEq_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvEquipment.ClearSelection();
            txtEqName.Focus();
        }

        private void btnSaveEq_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtEqName.Text.Trim() == "") { errorProvider.SetError(txtEqName, "Вкажіть назву"); ok = false; }
            if (cbEqType.SelectedIndex < 0) { errorProvider.SetError(cbEqType, "Виберіть тип техніки"); ok = false; }
            if (txtInventory.Text.Trim() == "") { errorProvider.SetError(txtInventory, "Вкажіть інвентарний номер"); ok = false; }
            if (numMadeYear.Value > DateTime.Today.Year) { errorProvider.SetError(numMadeYear, "Рік випуску не може бути у майбутньому"); ok = false; }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return;
            }

            try
            {
                // Техніку з запланованими роботами не можна відправити на обслуговування без попередження
                if (selectedEquipmentId > 0 && cbTechState.Text == "На обслуговуванні")
                {
                    decimal planned = DbConnectionHelper.ScalarDecimal(
                        "SELECT COUNT(*) FROM field_operations WHERE equipment_id = @id AND op_status IN ('Заплановано', 'Виконується')",
                        DbConnectionHelper.Param("@id", selectedEquipmentId));
                    if (planned > 0 && !UiStyle.Ask("Для цієї техніки заплановано робіт: " + planned +
                                                     ".\nЇх потрібно буде перепризначити на іншу техніку. Продовжити?"))
                        return;
                }

                var p = new[]
                {
                    DbConnectionHelper.Param("@name", txtEqName.Text.Trim()),
                    DbConnectionHelper.Param("@type", cbEqType.Text),
                    DbConnectionHelper.Param("@brand", UiStyle.NullIfBlank(txtBrand.Text)),
                    DbConnectionHelper.Param("@model", UiStyle.NullIfBlank(txtModel.Text)),
                    DbConnectionHelper.Param("@inv", txtInventory.Text.Trim()),
                    DbConnectionHelper.Param("@year", (int)numMadeYear.Value),
                    DbConnectionHelper.Param("@fuel", numFuelRate.Value),
                    DbConnectionHelper.Param("@cost", numCostPerHa.Value),
                    DbConnectionHelper.Param("@state", cbTechState.Text),
                    DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtEqNotes.Text)),
                    DbConnectionHelper.Param("@id", selectedEquipmentId)
                };
                if (selectedEquipmentId == 0)
                    selectedEquipmentId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO equipment (eq_name, eq_type, brand, model, inventory_no, made_year, fuel_rate_l_ha, cost_per_ha, tech_state, notes) " +
                        "VALUES (@name, @type, @brand, @model, @inv, @year, @fuel, @cost, @state, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE equipment SET eq_name = @name, eq_type = @type, brand = @brand, model = @model, inventory_no = @inv, " +
                        "made_year = @year, fuel_rate_l_ha = @fuel, cost_per_ha = @cost, tech_state = @state, notes = @notes " +
                        "WHERE equipment_id = @id", p);
                LoadEquipment();
                UiStyle.Info("Дані техніки збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteEq_Click(object sender, EventArgs e)
        {
            if (selectedEquipmentId == 0)
            {
                UiStyle.Warning("Виберіть техніку в таблиці.");
                return;
            }
            try
            {
                decimal used = DbConnectionHelper.ScalarDecimal(
                    "SELECT COUNT(*) FROM field_operations WHERE equipment_id = @id", DbConnectionHelper.Param("@id", selectedEquipmentId));
                if (used > 0)
                {
                    UiStyle.Warning("Техніка використовується в " + used + " роботах (в тому числі в історії), тому її неможливо видалити.");
                    return;
                }
                if (!UiStyle.Ask("Видалити техніку «" + txtEqName.Text + "»?"))
                    return;
                DbConnectionHelper.Run("DELETE FROM equipment WHERE equipment_id = @id", DbConnectionHelper.Param("@id", selectedEquipmentId));
                ClearFields();
                LoadEquipment();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
