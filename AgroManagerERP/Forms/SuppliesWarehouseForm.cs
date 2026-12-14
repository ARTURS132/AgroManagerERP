using System;
using System.Data;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Склад матеріалів: картки матеріалів, надходження, ручне списання, історія руху.
    /// Залишок змінюється лише через операції руху (у транзакції).
    /// </summary>
    public partial class SuppliesWarehouseForm : Form
    {
        private int selectedSupplyId = 0;
        private bool loading = true;

        public SuppliesWarehouseForm()
        {
            InitializeComponent();
        }

        private void SuppliesWarehouseForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvSupplies);
            UiStyle.PrepareGrid(dgvMovements);
            cbCategoryFilter.SelectedIndex = 0;
            cbMoveType.SelectedIndex = 0;
            dtpMoveFrom.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpMoveTo.Value = DateTime.Today;

            // Надходження оформлює адміністратор; агроном може списувати матеріали на поля
            bool admin = CurrentUser.IsAdministrator;
            btnIncome.Enabled = admin;
            numIncomePrice.Enabled = admin;
            btnDeleteSupply.Enabled = admin;
            try
            {
                UiStyle.BindPlots(cbMovePlot, "— без прив'язки до поля —");
                UiStyle.BindCombo(cbMoveSupply, "SELECT supply_id AS id, supply_name AS title FROM supplies ORDER BY supply_name", "— Усі матеріали —");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            ClearFields();
            LoadSupplies();
            LoadMovements();
        }

        // ============================== ЗАЛИШКИ ==============================

        private void LoadSupplies()
        {
            if (loading)
                return;
            string search = txtSupplySearch.Text.Trim();
            try
            {
                dgvSupplies.DataSource = DbConnectionHelper.Select(
                    "SELECT supply_id, supply_name AS `Матеріал`, category AS `Категорія`, unit AS `Од.`, " +
                    "stock_qty AS `Залишок`, min_qty AS `Мінімум`, unit_price AS `Ціна, грн`, " +
                    "ROUND(stock_qty * unit_price, 2) AS `Вартість, грн`, supplier AS `Постачальник` " +
                    "FROM supplies " +
                    "WHERE (@search = '' OR supply_name LIKE @like OR supplier LIKE @like) " +
                    "AND (@cat = '' OR category = @cat) AND (@low = 0 OR stock_qty < min_qty) " +
                    "ORDER BY category, supply_name",
                    DbConnectionHelper.Param("@search", search),
                    DbConnectionHelper.Param("@like", "%" + search + "%"),
                    DbConnectionHelper.Param("@cat", cbCategoryFilter.SelectedIndex > 0 ? cbCategoryFilter.Text : ""),
                    DbConnectionHelper.Param("@low", chkOnlyLow.Checked ? 1 : 0));
                UiStyle.HideColumns(dgvSupplies, "supply_id");
                UiStyle.FormatColumns(dgvSupplies, "N3", "Залишок", "Мінімум");
                UiStyle.FormatColumns(dgvSupplies, "N2", "Ціна, грн", "Вартість, грн");
                UiStyle.SelectRow(dgvSupplies, "supply_id", selectedSupplyId);

                decimal value = DbConnectionHelper.ScalarDecimal("SELECT COALESCE(SUM(stock_qty * unit_price), 0) FROM supplies");
                lblStockValue.Text = "Вартість усіх залишків: " + value.ToString("N2") + " грн";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Матеріали із залишком, меншим за мінімальний, — світло-червоні
        private void dgvSupplies_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvSupplies.Rows)
            {
                if (Convert.ToDecimal(row.Cells["Залишок"].Value) < Convert.ToDecimal(row.Cells["Мінімум"].Value))
                    row.DefaultCellStyle.BackColor = UiStyle.LowStock;
            }
        }

        private void SupplyFilter_Changed(object sender, EventArgs e)
        {
            LoadSupplies();
        }

        private void dgvSupplies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowSupply(UiStyle.CurrentRowId(dgvSupplies, "supply_id"));
        }

        private void ShowSupply(int id)
        {
            try
            {
                DataTable t = DbConnectionHelper.Select("SELECT * FROM supplies WHERE supply_id = @id", DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                selectedSupplyId = id;
                txtSupplyName.Text = r["supply_name"].ToString();
                cbSupplyCategory.SelectedItem = r["category"].ToString();
                cbUnit.SelectedItem = r["unit"].ToString();
                numMinQty.Value = Convert.ToDecimal(r["min_qty"]);
                numUnitPrice.Value = Convert.ToDecimal(r["unit_price"]);
                numIncomePrice.Value = numUnitPrice.Value;
                txtSupplier.Text = UiStyle.AsText(r["supplier"]);
                txtSupplyNotes.Text = UiStyle.AsText(r["notes"]);
                decimal stock = Convert.ToDecimal(r["stock_qty"]);
                lblCurrentStock.Text = "Залишок:\n" + stock.ToString("N3") + " " + r["unit"];
                lblCurrentStock.ForeColor = stock < numMinQty.Value ? System.Drawing.Color.Firebrick : UiStyle.DarkGreen;
                cbUnit.Enabled = false;   // одиницю не змінюють після створення, щоб не спотворити історію руху
                grpSupply.Text = "Матеріал: " + txtSupplyName.Text;
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedSupplyId = 0;
            txtSupplyName.Clear();
            cbSupplyCategory.SelectedIndex = -1;
            cbUnit.SelectedIndex = 0;
            cbUnit.Enabled = true;
            numMinQty.Value = 0;
            numUnitPrice.Value = 0;
            txtSupplier.Clear();
            txtSupplyNotes.Clear();
            lblCurrentStock.Text = "Залишок: —";
            numMoveQty.Value = 0;
            numIncomePrice.Value = 0;
            txtMoveComment.Clear();
            grpSupply.Text = "Новий матеріал (залишок 0, далі — через надходження)";
            errorProvider.Clear();
        }

        private void btnNewSupply_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvSupplies.ClearSelection();
            txtSupplyName.Focus();
        }

        // Картка матеріалу. Залишок тут не редагується — лише надходженням або списанням
        private void btnSaveSupply_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtSupplyName.Text.Trim() == "") { errorProvider.SetError(txtSupplyName, "Вкажіть назву"); ok = false; }
            if (cbSupplyCategory.SelectedIndex < 0) { errorProvider.SetError(cbSupplyCategory, "Виберіть категорію"); ok = false; }
            if (cbUnit.SelectedIndex < 0) { errorProvider.SetError(cbUnit, "Виберіть одиницю"); ok = false; }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return;
            }
            var p = new[]
            {
                DbConnectionHelper.Param("@name", txtSupplyName.Text.Trim()),
                DbConnectionHelper.Param("@cat", cbSupplyCategory.Text),
                DbConnectionHelper.Param("@unit", cbUnit.Text),
                DbConnectionHelper.Param("@min", numMinQty.Value),
                DbConnectionHelper.Param("@price", numUnitPrice.Value),
                DbConnectionHelper.Param("@supplier", UiStyle.NullIfBlank(txtSupplier.Text)),
                DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtSupplyNotes.Text)),
                DbConnectionHelper.Param("@id", selectedSupplyId)
            };
            try
            {
                if (selectedSupplyId == 0)
                    selectedSupplyId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO supplies (supply_name, category, unit, stock_qty, min_qty, unit_price, supplier, notes) " +
                        "VALUES (@name, @cat, @unit, 0, @min, @price, @supplier, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE supplies SET supply_name = @name, category = @cat, min_qty = @min, unit_price = @price, " +
                        "supplier = @supplier, notes = @notes WHERE supply_id = @id", p);
                LoadSupplies();
                ShowSupply(selectedSupplyId);
                UiStyle.Info("Картку матеріалу збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteSupply_Click(object sender, EventArgs e)
        {
            if (selectedSupplyId == 0)
            {
                UiStyle.Warning("Виберіть матеріал у таблиці.");
                return;
            }
            try
            {
                decimal used = DbConnectionHelper.ScalarDecimal(
                    "SELECT (SELECT COUNT(*) FROM stock_transactions WHERE supply_id = @id) + " +
                    "(SELECT COUNT(*) FROM operation_supplies WHERE supply_id = @id)", DbConnectionHelper.Param("@id", selectedSupplyId));
                if (used > 0)
                {
                    UiStyle.Warning("Матеріал має історію руху або використовується в роботах, тому його неможливо видалити.");
                    return;
                }
                if (!UiStyle.Ask("Видалити матеріал «" + txtSupplyName.Text + "»?"))
                    return;
                DbConnectionHelper.Run("DELETE FROM supplies WHERE supply_id = @id", DbConnectionHelper.Param("@id", selectedSupplyId));
                ClearFields();
                LoadSupplies();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnIncome_Click(object sender, EventArgs e)
        {
            if (selectedSupplyId == 0 || numMoveQty.Value <= 0 || numIncomePrice.Value <= 0)
            {
                UiStyle.Warning("Виберіть матеріал і вкажіть кількість та ціну надходження (більше нуля).");
                return;
            }
            if (!UiStyle.Ask("Оформити надходження " + numMoveQty.Value.ToString("N3") + " (" + txtSupplyName.Text + ") за ціною " +
                             numIncomePrice.Value.ToString("N2") + " грн?"))
                return;
            try
            {
                WarehouseOperations.AddIncome(selectedSupplyId, numMoveQty.Value, numIncomePrice.Value,
                    UiStyle.AsText(UiStyle.NullIfBlank(txtMoveComment.Text)), CurrentUser.AccountId);
                AfterMovement("Надходження оформлено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Ручне списання (запчастини, мастило тощо). Списання за роботами — у модулі «Роботи»
        private void btnWriteOff_Click(object sender, EventArgs e)
        {
            if (selectedSupplyId == 0 || numMoveQty.Value <= 0)
            {
                UiStyle.Warning("Виберіть матеріал і вкажіть кількість більше нуля.");
                return;
            }
            if (txtMoveComment.Text.Trim() == "")
            {
                UiStyle.Warning("Для ручного списання вкажіть причину в полі «Коментар».");
                return;
            }
            if (!UiStyle.Ask("Списати " + numMoveQty.Value.ToString("N3") + " (" + txtSupplyName.Text + ")?"))
                return;
            try
            {
                int plot = UiStyle.SelectedId(cbMovePlot);
                string message;
                if (!WarehouseOperations.WriteOffManual(selectedSupplyId, numMoveQty.Value, plot == 0 ? null : (object)plot,
                        txtMoveComment.Text.Trim(), CurrentUser.AccountId, out message))
                {
                    UiStyle.Warning(message);
                    return;
                }
                AfterMovement("Списання оформлено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void AfterMovement(string text)
        {
            numMoveQty.Value = 0;
            txtMoveComment.Clear();
            LoadSupplies();
            ShowSupply(selectedSupplyId);
            LoadMovements();
            UiStyle.Info(text);
        }

        // ============================== РУХ МАТЕРІАЛІВ ==============================

        private void btnShowMovements_Click(object sender, EventArgs e)
        {
            LoadMovements();
        }

        private void LoadMovements()
        {
            if (loading)
                return;
            if (dtpMoveTo.Value.Date < dtpMoveFrom.Value.Date)
            {
                UiStyle.Warning("Кінцева дата періоду раніша за початкову.");
                return;
            }
            var p = new[]
            {
                DbConnectionHelper.Param("@from", dtpMoveFrom.Value.Date),
                DbConnectionHelper.Param("@to", dtpMoveTo.Value.Date.AddDays(1)),
                DbConnectionHelper.Param("@supply", UiStyle.SelectedId(cbMoveSupply)),
                DbConnectionHelper.Param("@type", cbMoveType.SelectedIndex > 0 ? cbMoveType.Text : "")
            };
            const string where =
                "WHERE t.tx_date >= @from AND t.tx_date < @to AND (@supply = 0 OR t.supply_id = @supply) AND (@type = '' OR t.tx_type = @type) ";
            try
            {
                dgvMovements.DataSource = DbConnectionHelper.Select(
                    "SELECT DATE_FORMAT(t.tx_date, '%d.%m.%Y %H:%i') AS `Дата`, t.tx_type AS `Операція`, s.supply_name AS `Матеріал`, " +
                    "t.qty AS `Кількість`, s.unit AS `Од.`, t.unit_price_at_tx AS `Ціна на момент`, " +
                    "ROUND(t.qty * t.unit_price_at_tx, 2) AS `Сума, грн`, " +
                    "COALESCE(CONCAT('№', p.field_no, ' ', p.field_name), '—') AS `Поле`, " +
                    "COALESCE(CONCAT('№', fo.operation_id, ' ', fo.op_type), '—') AS `Робота`, " +
                    "a.display_name AS `Користувач`, t.comment_text AS `Коментар` " +
                    "FROM stock_transactions t JOIN supplies s ON s.supply_id = t.supply_id " +
                    "LEFT JOIN land_plots p ON p.plot_id = t.plot_id " +
                    "LEFT JOIN field_operations fo ON fo.operation_id = t.operation_id " +
                    "LEFT JOIN accounts a ON a.account_id = t.account_id " + where +
                    "ORDER BY t.tx_date DESC, t.tx_id DESC", p);
                UiStyle.FormatColumns(dgvMovements, "N3", "Кількість");
                UiStyle.FormatColumns(dgvMovements, "N2", "Ціна на момент", "Сума, грн");

                DataTable totals = DbConnectionHelper.Select(
                    "SELECT COALESCE(SUM(CASE WHEN t.tx_type = 'Надходження' THEN t.qty * t.unit_price_at_tx END), 0) AS income, " +
                    "COALESCE(SUM(CASE WHEN t.tx_type = 'Списання' THEN t.qty * t.unit_price_at_tx END), 0) AS writeoff " +
                    "FROM stock_transactions t " + where,
                    DbConnectionHelper.Param("@from", dtpMoveFrom.Value.Date),
                    DbConnectionHelper.Param("@to", dtpMoveTo.Value.Date.AddDays(1)),
                    DbConnectionHelper.Param("@supply", UiStyle.SelectedId(cbMoveSupply)),
                    DbConnectionHelper.Param("@type", cbMoveType.SelectedIndex > 0 ? cbMoveType.Text : ""));
                lblMovementsTotal.Text = "Операцій: " + dgvMovements.Rows.Count +
                                         "   ·   надійшло на " + Convert.ToDecimal(totals.Rows[0]["income"]).ToString("N2") + " грн" +
                                         "   ·   списано на " + Convert.ToDecimal(totals.Rows[0]["writeoff"]).ToString("N2") + " грн";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
