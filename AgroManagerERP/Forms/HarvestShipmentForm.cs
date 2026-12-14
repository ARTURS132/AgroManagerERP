using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Покупці та відвантаження врожаю. Відвантаження зменшує доступну кількість партії (транзакція).
    /// Бухгалтерський та податковий облік не ведеться.
    /// </summary>
    public partial class HarvestShipmentForm : Form
    {
        private int selectedShipmentId = 0;
        private int selectedBuyerId = 0;
        private bool loading = true;

        public HarvestShipmentForm()
        {
            InitializeComponent();
        }

        private void HarvestShipmentForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvShipments);
            UiStyle.PrepareGrid(dgvBuyers);
            try
            {
                BindBuyers();
                BindBatches();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            ClearShipment();
            ClearBuyer();
            LoadShipments();
            LoadBuyers();
        }

        private void BindBuyers()
        {
            const string sql = "SELECT buyer_id AS id, buyer_name AS title FROM buyers ORDER BY buyer_name";
            UiStyle.BindCombo(cbShipBuyer, sql, null);
            UiStyle.BindCombo(cbShipFilterBuyer, sql, "— Усі покупці —");
        }

        // У списку лише партії, з яких ще можна відвантажувати
        private void BindBatches()
        {
            UiStyle.BindCombo(cbShipBatch,
                "SELECT h.batch_id AS id, CONCAT('Партія №', h.batch_id, ' · ', c.crop_name, ' ', h.harvest_year, ' · поле №', p.field_no, " +
                "' · доступно ', h.available_t, ' т') AS title " +
                "FROM harvest_batches h JOIN crop_catalog c ON c.crop_id = h.crop_id JOIN land_plots p ON p.plot_id = h.plot_id " +
                "WHERE h.available_t > 0 ORDER BY h.harvest_date DESC", null);
        }

        // ============================== ВІДВАНТАЖЕННЯ ==============================

        private void LoadShipments()
        {
            if (loading)
                return;
            int buyer = UiStyle.SelectedId(cbShipFilterBuyer);
            try
            {
                dgvShipments.DataSource = DbConnectionHelper.Select(
                    "SELECT sh.shipment_id, DATE_FORMAT(sh.ship_date, '%d.%m.%Y') AS `Дата`, b.buyer_name AS `Покупець`, " +
                    "CONCAT('№', h.batch_id) AS `Партія`, c.crop_name AS `Культура`, sh.qty_t AS `Кількість, т`, " +
                    "sh.price_per_t AS `Ціна, грн/т`, sh.total_amount AS `Сума, грн`, sh.notes AS `Примітки` " +
                    "FROM harvest_shipments sh JOIN buyers b ON b.buyer_id = sh.buyer_id " +
                    "JOIN harvest_batches h ON h.batch_id = sh.batch_id JOIN crop_catalog c ON c.crop_id = h.crop_id " +
                    "WHERE (@buyer = 0 OR sh.buyer_id = @buyer) ORDER BY sh.ship_date DESC, sh.shipment_id DESC",
                    DbConnectionHelper.Param("@buyer", buyer));
                UiStyle.HideColumns(dgvShipments, "shipment_id");
                UiStyle.FormatColumns(dgvShipments, "N3", "Кількість, т");
                UiStyle.FormatColumns(dgvShipments, "N2", "Ціна, грн/т", "Сума, грн");

                DataTable t = DbConnectionHelper.Select(
                    "SELECT COALESCE(SUM(qty_t), 0) AS qty, COALESCE(SUM(total_amount), 0) AS total FROM harvest_shipments " +
                    "WHERE (@buyer = 0 OR buyer_id = @buyer)", DbConnectionHelper.Param("@buyer", buyer));
                lblSalesTotal.Text = "Відвантажено: " + Convert.ToDecimal(t.Rows[0]["qty"]).ToString("N3") + " т на суму " +
                                     Convert.ToDecimal(t.Rows[0]["total"]).ToString("N2") + " грн";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void cbShipFilterBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadShipments();
        }

        private void dgvShipments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            selectedShipmentId = UiStyle.CurrentRowId(dgvShipments, "shipment_id");
            btnCancelShipment.Enabled = selectedShipmentId > 0;
            grpShipment.Text = "Відвантаження №" + selectedShipmentId + " (вибрано для скасування)";
        }

        private void cbShipBatch_SelectedIndexChanged(object sender, EventArgs e)
        {
            int batch = UiStyle.SelectedId(cbShipBatch);
            if (loading || batch == 0)
            {
                lblBatchAvailable.Text = "";
                return;
            }
            try
            {
                decimal available = DbConnectionHelper.ScalarDecimal("SELECT available_t FROM harvest_batches WHERE batch_id = @b",
                    DbConnectionHelper.Param("@b", batch));
                lblBatchAvailable.Text = "Доступно в партії:\n" + available.ToString("N3") + " т";
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        // Загальна сума = кількість × ціна за тонну
        private void ShipAmount_Changed(object sender, EventArgs e)
        {
            lblShipTotal.Text = "Сума: " + Math.Round(numShipQty.Value * numShipPrice.Value, 2).ToString("N2") + " грн";
        }

        private void ClearShipment()
        {
            selectedShipmentId = 0;
            cbShipBuyer.SelectedIndex = -1;
            cbShipBatch.SelectedIndex = -1;
            dtpShipDate.Value = DateTime.Today;
            numShipQty.Value = 0;
            numShipPrice.Value = 0;
            txtShipNotes.Clear();
            lblBatchAvailable.Text = "";
            btnCancelShipment.Enabled = false;
            grpShipment.Text = "Нове відвантаження";
        }

        private void btnNewShipment_Click(object sender, EventArgs e)
        {
            ClearShipment();
            dgvShipments.ClearSelection();
        }

        private void btnConfirmShipment_Click(object sender, EventArgs e)
        {
            int buyer = UiStyle.SelectedId(cbShipBuyer), batch = UiStyle.SelectedId(cbShipBatch);
            if (buyer == 0 || batch == 0)
            {
                UiStyle.Warning("Виберіть покупця та партію врожаю.");
                return;
            }
            if (numShipQty.Value <= 0 || numShipPrice.Value <= 0)
            {
                UiStyle.Warning("Кількість і ціна за тонну повинні бути більшими за нуль.");
                return;
            }
            if (!UiStyle.Ask("Підтвердити відвантаження " + numShipQty.Value.ToString("N3") + " т покупцю «" + cbShipBuyer.Text + "»?\n" +
                             lblShipTotal.Text))
                return;
            try
            {
                string message;
                if (!HarvestSales.Ship(buyer, batch, dtpShipDate.Value.Date, numShipQty.Value, numShipPrice.Value,
                        txtShipNotes.Text.Trim(), out message))
                {
                    UiStyle.Warning(message);
                    return;
                }
                loading = true;
                BindBatches();
                loading = false;
                ClearShipment();
                LoadShipments();
                UiStyle.Info(message);
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        private void btnCancelShipment_Click(object sender, EventArgs e)
        {
            if (selectedShipmentId == 0)
            {
                UiStyle.Warning("Виберіть відвантаження в таблиці.");
                return;
            }
            if (!UiStyle.Ask("Скасувати відвантаження №" + selectedShipmentId + "? Кількість повернеться в партію врожаю."))
                return;
            try
            {
                HarvestSales.Cancel(selectedShipmentId);
                loading = true;
                BindBatches();
                loading = false;
                ClearShipment();
                LoadShipments();
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        // ============================== ПОКУПЦІ ==============================

        private void LoadBuyers()
        {
            try
            {
                dgvBuyers.DataSource = DbConnectionHelper.Select(
                    "SELECT b.buyer_id, b.buyer_name AS `Покупець`, b.contact_person AS `Контактна особа`, b.phone AS `Телефон`, " +
                    "b.email AS `Ел. пошта`, b.address AS `Адреса`, " +
                    "(SELECT COUNT(*) FROM harvest_shipments s WHERE s.buyer_id = b.buyer_id) AS `Відвантажень` " +
                    "FROM buyers b ORDER BY b.buyer_name");
                UiStyle.HideColumns(dgvBuyers, "buyer_id");
                UiStyle.SelectRow(dgvBuyers, "buyer_id", selectedBuyerId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void dgvBuyers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvBuyers, "buyer_id");
                DataTable t = DbConnectionHelper.Select("SELECT * FROM buyers WHERE buyer_id = @id", DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                selectedBuyerId = id;
                txtBuyerName.Text = r["buyer_name"].ToString();
                txtContact.Text = UiStyle.AsText(r["contact_person"]);
                mtbPhone.Text = UiStyle.AsText(r["phone"]);
                txtBuyerEmail.Text = UiStyle.AsText(r["email"]);
                txtBuyerAddress.Text = UiStyle.AsText(r["address"]);
                txtBuyerNotes.Text = UiStyle.AsText(r["notes"]);
                grpBuyer.Text = "Покупець: " + txtBuyerName.Text;
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ClearBuyer()
        {
            selectedBuyerId = 0;
            txtBuyerName.Clear();
            txtContact.Clear();
            mtbPhone.Clear();
            txtBuyerEmail.Clear();
            txtBuyerAddress.Clear();
            txtBuyerNotes.Clear();
            grpBuyer.Text = "Новий покупець";
        }

        private void btnNewBuyer_Click(object sender, EventArgs e)
        {
            ClearBuyer();
            dgvBuyers.ClearSelection();
            txtBuyerName.Focus();
        }

        private void btnSaveBuyer_Click(object sender, EventArgs e)
        {
            if (txtBuyerName.Text.Trim() == "")
            {
                UiStyle.Warning("Вкажіть назву підприємства або ПІБ покупця.");
                return;
            }
            // Телефон: або порожній, або повністю заповнений за маскою
            bool phoneEmpty = mtbPhone.Text.Replace("+38", "").Trim(' ', '(', ')', '-', '_') == "";
            if (!phoneEmpty && !mtbPhone.MaskCompleted)
            {
                UiStyle.Warning("Номер телефону заповнено не повністю.");
                return;
            }
            string email = txtBuyerEmail.Text.Trim();
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                UiStyle.Warning("Електронну пошту вказано в неправильному форматі.");
                return;
            }
            var p = new[]
            {
                DbConnectionHelper.Param("@name", txtBuyerName.Text.Trim()),
                DbConnectionHelper.Param("@contact", UiStyle.NullIfBlank(txtContact.Text)),
                DbConnectionHelper.Param("@phone", phoneEmpty ? null : mtbPhone.Text),
                DbConnectionHelper.Param("@email", UiStyle.NullIfBlank(email)),
                DbConnectionHelper.Param("@address", UiStyle.NullIfBlank(txtBuyerAddress.Text)),
                DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtBuyerNotes.Text)),
                DbConnectionHelper.Param("@id", selectedBuyerId)
            };
            try
            {
                if (selectedBuyerId == 0)
                    selectedBuyerId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO buyers (buyer_name, contact_person, phone, email, address, notes) " +
                        "VALUES (@name, @contact, @phone, @email, @address, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE buyers SET buyer_name = @name, contact_person = @contact, phone = @phone, email = @email, " +
                        "address = @address, notes = @notes WHERE buyer_id = @id", p);
                LoadBuyers();
                loading = true;
                BindBuyers();
                loading = false;
                LoadShipments();
                UiStyle.Info("Дані покупця збережено.");
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteBuyer_Click(object sender, EventArgs e)
        {
            if (selectedBuyerId == 0)
            {
                UiStyle.Warning("Виберіть покупця в таблиці.");
                return;
            }
            try
            {
                decimal used = DbConnectionHelper.ScalarDecimal("SELECT COUNT(*) FROM harvest_shipments WHERE buyer_id = @id",
                    DbConnectionHelper.Param("@id", selectedBuyerId));
                if (used > 0)
                {
                    UiStyle.Warning("Покупець має відвантаження, тому його неможливо видалити.");
                    return;
                }
                if (!UiStyle.Ask("Видалити покупця «" + txtBuyerName.Text + "»?"))
                    return;
                DbConnectionHelper.Run("DELETE FROM buyers WHERE buyer_id = @id", DbConnectionHelper.Param("@id", selectedBuyerId));
                ClearBuyer();
                LoadBuyers();
                loading = true;
                BindBuyers();
                loading = false;
            }
            catch (Exception ex)
            {
                loading = false;
                UiStyle.DbError(ex);
            }
        }
    }
}
