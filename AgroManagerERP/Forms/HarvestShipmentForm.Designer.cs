namespace AgroManagerERP.Forms
{
    partial class HarvestShipmentForm
    {
        /// <summary>
        /// Обов'язкова змінна конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Звільнення всіх ресурсів, що використовуються.
        /// </summary>
        /// <param name="disposing">true, якщо керовані ресурси слід видалити; інакше false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматично створений конструктором форм Windows

        /// <summary>
        /// Метод, необхідний для підтримки конструктора — не змінюйте
        /// вміст цього методу за допомогою редактора коду.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabSales = new System.Windows.Forms.TabControl();
            this.tabShipments = new System.Windows.Forms.TabPage();
            this.dgvShipments = new System.Windows.Forms.DataGridView();
            this.grpShipment = new System.Windows.Forms.GroupBox();
            this.lblShipBuyer = new System.Windows.Forms.Label();
            this.cbShipBuyer = new System.Windows.Forms.ComboBox();
            this.lblShipBatch = new System.Windows.Forms.Label();
            this.cbShipBatch = new System.Windows.Forms.ComboBox();
            this.lblShipDate = new System.Windows.Forms.Label();
            this.dtpShipDate = new System.Windows.Forms.DateTimePicker();
            this.lblShipQty = new System.Windows.Forms.Label();
            this.numShipQty = new System.Windows.Forms.NumericUpDown();
            this.lblShipPrice = new System.Windows.Forms.Label();
            this.numShipPrice = new System.Windows.Forms.NumericUpDown();
            this.lblShipTotal = new System.Windows.Forms.Label();
            this.lblShipNotes = new System.Windows.Forms.Label();
            this.txtShipNotes = new System.Windows.Forms.TextBox();
            this.lblBatchAvailable = new System.Windows.Forms.Label();
            this.btnNewShipment = new System.Windows.Forms.Button();
            this.btnConfirmShipment = new System.Windows.Forms.Button();
            this.btnCancelShipment = new System.Windows.Forms.Button();
            this.panelShipFilter = new System.Windows.Forms.Panel();
            this.lblShipFilterBuyer = new System.Windows.Forms.Label();
            this.cbShipFilterBuyer = new System.Windows.Forms.ComboBox();
            this.lblSalesTotal = new System.Windows.Forms.Label();
            this.tabBuyers = new System.Windows.Forms.TabPage();
            this.dgvBuyers = new System.Windows.Forms.DataGridView();
            this.grpBuyer = new System.Windows.Forms.GroupBox();
            this.lblBuyerName = new System.Windows.Forms.Label();
            this.txtBuyerName = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mtbPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblBuyerEmail = new System.Windows.Forms.Label();
            this.txtBuyerEmail = new System.Windows.Forms.TextBox();
            this.lblBuyerAddress = new System.Windows.Forms.Label();
            this.txtBuyerAddress = new System.Windows.Forms.TextBox();
            this.lblBuyerNotes = new System.Windows.Forms.Label();
            this.txtBuyerNotes = new System.Windows.Forms.TextBox();
            this.btnNewBuyer = new System.Windows.Forms.Button();
            this.btnSaveBuyer = new System.Windows.Forms.Button();
            this.btnDeleteBuyer = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabSales.SuspendLayout();
            this.tabShipments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShipments)).BeginInit();
            this.grpShipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numShipQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipPrice)).BeginInit();
            this.panelShipFilter.SuspendLayout();
            this.tabBuyers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuyers)).BeginInit();
            this.grpBuyer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabSales
            // 
            this.tabSales.Controls.Add(this.tabShipments);
            this.tabSales.Controls.Add(this.tabBuyers);
            this.tabSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSales.Name = "tabSales";
            this.tabSales.TabIndex = 0;
            // 
            // tabShipments
            // 
            this.tabShipments.Controls.Add(this.dgvShipments);
            this.tabShipments.Controls.Add(this.grpShipment);
            this.tabShipments.Controls.Add(this.panelShipFilter);
            this.tabShipments.Text = "Відвантаження";
            this.tabShipments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabShipments.Padding = new System.Windows.Forms.Padding(6);
            this.tabShipments.Name = "tabShipments";
            this.tabShipments.TabIndex = 0;
            // 
            // dgvShipments
            // 
            this.dgvShipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShipments.Name = "dgvShipments";
            this.dgvShipments.TabIndex = 0;
            this.dgvShipments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShipments_CellClick);
            // 
            // grpShipment
            // 
            this.grpShipment.Controls.Add(this.lblShipBuyer);
            this.grpShipment.Controls.Add(this.cbShipBuyer);
            this.grpShipment.Controls.Add(this.lblShipBatch);
            this.grpShipment.Controls.Add(this.cbShipBatch);
            this.grpShipment.Controls.Add(this.lblShipDate);
            this.grpShipment.Controls.Add(this.dtpShipDate);
            this.grpShipment.Controls.Add(this.lblShipQty);
            this.grpShipment.Controls.Add(this.numShipQty);
            this.grpShipment.Controls.Add(this.lblShipPrice);
            this.grpShipment.Controls.Add(this.numShipPrice);
            this.grpShipment.Controls.Add(this.lblShipTotal);
            this.grpShipment.Controls.Add(this.lblShipNotes);
            this.grpShipment.Controls.Add(this.txtShipNotes);
            this.grpShipment.Controls.Add(this.lblBatchAvailable);
            this.grpShipment.Controls.Add(this.btnNewShipment);
            this.grpShipment.Controls.Add(this.btnConfirmShipment);
            this.grpShipment.Controls.Add(this.btnCancelShipment);
            this.grpShipment.Text = "Відвантаження врожаю";
            this.grpShipment.Padding = new System.Windows.Forms.Padding(8);
            this.grpShipment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpShipment.Size = new System.Drawing.Size(1130, 205);
            this.grpShipment.Name = "grpShipment";
            this.grpShipment.TabIndex = 1;
            // 
            // lblShipBuyer
            // 
            this.lblShipBuyer.AutoSize = true;
            this.lblShipBuyer.Location = new System.Drawing.Point(15, 22);
            this.lblShipBuyer.Text = "Покупець *";
            this.lblShipBuyer.Name = "lblShipBuyer";
            this.lblShipBuyer.TabIndex = 0;
            // 
            // cbShipBuyer
            // 
            this.cbShipBuyer.Location = new System.Drawing.Point(15, 42);
            this.cbShipBuyer.Size = new System.Drawing.Size(300, 25);
            this.cbShipBuyer.FormattingEnabled = true;
            this.cbShipBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbShipBuyer.Name = "cbShipBuyer";
            this.cbShipBuyer.TabIndex = 1;
            // 
            // lblShipBatch
            // 
            this.lblShipBatch.AutoSize = true;
            this.lblShipBatch.Location = new System.Drawing.Point(330, 22);
            this.lblShipBatch.Text = "Партія врожаю *";
            this.lblShipBatch.Name = "lblShipBatch";
            this.lblShipBatch.TabIndex = 2;
            // 
            // cbShipBatch
            // 
            this.cbShipBatch.Location = new System.Drawing.Point(330, 42);
            this.cbShipBatch.Size = new System.Drawing.Size(450, 25);
            this.cbShipBatch.FormattingEnabled = true;
            this.cbShipBatch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbShipBatch.Name = "cbShipBatch";
            this.cbShipBatch.TabIndex = 3;
            this.cbShipBatch.SelectedIndexChanged += new System.EventHandler(this.cbShipBatch_SelectedIndexChanged);
            // 
            // lblShipDate
            // 
            this.lblShipDate.AutoSize = true;
            this.lblShipDate.Location = new System.Drawing.Point(15, 74);
            this.lblShipDate.Text = "Дата відвантаження *";
            this.lblShipDate.Name = "lblShipDate";
            this.lblShipDate.TabIndex = 4;
            // 
            // dtpShipDate
            // 
            this.dtpShipDate.Location = new System.Drawing.Point(15, 94);
            this.dtpShipDate.Size = new System.Drawing.Size(140, 25);
            this.dtpShipDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpShipDate.Name = "dtpShipDate";
            this.dtpShipDate.TabIndex = 5;
            // 
            // lblShipQty
            // 
            this.lblShipQty.AutoSize = true;
            this.lblShipQty.Location = new System.Drawing.Point(170, 74);
            this.lblShipQty.Text = "Кількість, т *";
            this.lblShipQty.Name = "lblShipQty";
            this.lblShipQty.TabIndex = 6;
            // 
            // numShipQty
            // 
            this.numShipQty.Location = new System.Drawing.Point(170, 94);
            this.numShipQty.Size = new System.Drawing.Size(120, 25);
            this.numShipQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipQty.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numShipQty.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numShipQty.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numShipQty.DecimalPlaces = 3;
            this.numShipQty.ThousandsSeparator = true;
            this.numShipQty.Name = "numShipQty";
            this.numShipQty.TabIndex = 7;
            this.numShipQty.ValueChanged += new System.EventHandler(this.ShipAmount_Changed);
            // 
            // lblShipPrice
            // 
            this.lblShipPrice.AutoSize = true;
            this.lblShipPrice.Location = new System.Drawing.Point(305, 74);
            this.lblShipPrice.Text = "Ціна за тонну, грн *";
            this.lblShipPrice.Name = "lblShipPrice";
            this.lblShipPrice.TabIndex = 8;
            // 
            // numShipPrice
            // 
            this.numShipPrice.Location = new System.Drawing.Point(305, 94);
            this.numShipPrice.Size = new System.Drawing.Size(140, 25);
            this.numShipPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numShipPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numShipPrice.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numShipPrice.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numShipPrice.DecimalPlaces = 2;
            this.numShipPrice.ThousandsSeparator = true;
            this.numShipPrice.Name = "numShipPrice";
            this.numShipPrice.TabIndex = 9;
            this.numShipPrice.ValueChanged += new System.EventHandler(this.ShipAmount_Changed);
            // 
            // lblShipTotal
            // 
            this.lblShipTotal.AutoSize = true;
            this.lblShipTotal.Location = new System.Drawing.Point(460, 96);
            this.lblShipTotal.Text = "Сума: 0,00 грн";
            this.lblShipTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblShipTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblShipTotal.Name = "lblShipTotal";
            this.lblShipTotal.TabIndex = 10;
            // 
            // lblShipNotes
            // 
            this.lblShipNotes.AutoSize = true;
            this.lblShipNotes.Location = new System.Drawing.Point(15, 126);
            this.lblShipNotes.Text = "Примітки";
            this.lblShipNotes.Name = "lblShipNotes";
            this.lblShipNotes.TabIndex = 11;
            // 
            // txtShipNotes
            // 
            this.txtShipNotes.Location = new System.Drawing.Point(15, 146);
            this.txtShipNotes.Size = new System.Drawing.Size(600, 25);
            this.txtShipNotes.Name = "txtShipNotes";
            this.txtShipNotes.TabIndex = 12;
            // 
            // lblBatchAvailable
            // 
            this.lblBatchAvailable.AutoSize = false;
            this.lblBatchAvailable.Location = new System.Drawing.Point(630, 140);
            this.lblBatchAvailable.Size = new System.Drawing.Size(240, 50);
            this.lblBatchAvailable.Text = "";
            this.lblBatchAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblBatchAvailable.Name = "lblBatchAvailable";
            this.lblBatchAvailable.TabIndex = 13;
            // 
            // btnNewShipment
            // 
            this.btnNewShipment.Location = new System.Drawing.Point(890, 34);
            this.btnNewShipment.Size = new System.Drawing.Size(220, 32);
            this.btnNewShipment.Text = "Нове відвантаження";
            this.btnNewShipment.UseVisualStyleBackColor = true;
            this.btnNewShipment.Name = "btnNewShipment";
            this.btnNewShipment.TabIndex = 14;
            this.btnNewShipment.Click += new System.EventHandler(this.btnNewShipment_Click);
            // 
            // btnConfirmShipment
            // 
            this.btnConfirmShipment.Location = new System.Drawing.Point(890, 72);
            this.btnConfirmShipment.Size = new System.Drawing.Size(220, 32);
            this.btnConfirmShipment.Text = "Підтвердити відвантаження";
            this.btnConfirmShipment.UseVisualStyleBackColor = true;
            this.btnConfirmShipment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnConfirmShipment.Name = "btnConfirmShipment";
            this.btnConfirmShipment.TabIndex = 15;
            this.btnConfirmShipment.Click += new System.EventHandler(this.btnConfirmShipment_Click);
            // 
            // btnCancelShipment
            // 
            this.btnCancelShipment.Location = new System.Drawing.Point(890, 110);
            this.btnCancelShipment.Size = new System.Drawing.Size(220, 32);
            this.btnCancelShipment.Text = "Скасувати відвантаження";
            this.btnCancelShipment.UseVisualStyleBackColor = true;
            this.btnCancelShipment.Name = "btnCancelShipment";
            this.btnCancelShipment.TabIndex = 16;
            this.btnCancelShipment.Click += new System.EventHandler(this.btnCancelShipment_Click);
            // 
            // panelShipFilter
            // 
            this.panelShipFilter.Controls.Add(this.lblShipFilterBuyer);
            this.panelShipFilter.Controls.Add(this.cbShipFilterBuyer);
            this.panelShipFilter.Controls.Add(this.lblSalesTotal);
            this.panelShipFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelShipFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelShipFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelShipFilter.Name = "panelShipFilter";
            this.panelShipFilter.TabIndex = 2;
            // 
            // lblShipFilterBuyer
            // 
            this.lblShipFilterBuyer.AutoSize = true;
            this.lblShipFilterBuyer.Location = new System.Drawing.Point(4, 12);
            this.lblShipFilterBuyer.Text = "Покупець:";
            this.lblShipFilterBuyer.Name = "lblShipFilterBuyer";
            this.lblShipFilterBuyer.TabIndex = 0;
            // 
            // cbShipFilterBuyer
            // 
            this.cbShipFilterBuyer.Location = new System.Drawing.Point(75, 8);
            this.cbShipFilterBuyer.Size = new System.Drawing.Size(300, 25);
            this.cbShipFilterBuyer.FormattingEnabled = true;
            this.cbShipFilterBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbShipFilterBuyer.Name = "cbShipFilterBuyer";
            this.cbShipFilterBuyer.TabIndex = 1;
            this.cbShipFilterBuyer.SelectedIndexChanged += new System.EventHandler(this.cbShipFilterBuyer_SelectedIndexChanged);
            // 
            // lblSalesTotal
            // 
            this.lblSalesTotal.AutoSize = true;
            this.lblSalesTotal.Location = new System.Drawing.Point(400, 12);
            this.lblSalesTotal.Text = "";
            this.lblSalesTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSalesTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblSalesTotal.Name = "lblSalesTotal";
            this.lblSalesTotal.TabIndex = 2;
            // 
            // tabBuyers
            // 
            this.tabBuyers.Controls.Add(this.dgvBuyers);
            this.tabBuyers.Controls.Add(this.grpBuyer);
            this.tabBuyers.Text = "Покупці";
            this.tabBuyers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabBuyers.Padding = new System.Windows.Forms.Padding(6);
            this.tabBuyers.Name = "tabBuyers";
            this.tabBuyers.TabIndex = 1;
            // 
            // dgvBuyers
            // 
            this.dgvBuyers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBuyers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuyers.Name = "dgvBuyers";
            this.dgvBuyers.TabIndex = 0;
            this.dgvBuyers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBuyers_CellClick);
            // 
            // grpBuyer
            // 
            this.grpBuyer.Controls.Add(this.lblBuyerName);
            this.grpBuyer.Controls.Add(this.txtBuyerName);
            this.grpBuyer.Controls.Add(this.lblContact);
            this.grpBuyer.Controls.Add(this.txtContact);
            this.grpBuyer.Controls.Add(this.lblPhone);
            this.grpBuyer.Controls.Add(this.mtbPhone);
            this.grpBuyer.Controls.Add(this.lblBuyerEmail);
            this.grpBuyer.Controls.Add(this.txtBuyerEmail);
            this.grpBuyer.Controls.Add(this.lblBuyerAddress);
            this.grpBuyer.Controls.Add(this.txtBuyerAddress);
            this.grpBuyer.Controls.Add(this.lblBuyerNotes);
            this.grpBuyer.Controls.Add(this.txtBuyerNotes);
            this.grpBuyer.Controls.Add(this.btnNewBuyer);
            this.grpBuyer.Controls.Add(this.btnSaveBuyer);
            this.grpBuyer.Controls.Add(this.btnDeleteBuyer);
            this.grpBuyer.Text = "Покупець";
            this.grpBuyer.Padding = new System.Windows.Forms.Padding(8);
            this.grpBuyer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpBuyer.Size = new System.Drawing.Size(1130, 205);
            this.grpBuyer.Name = "grpBuyer";
            this.grpBuyer.TabIndex = 1;
            // 
            // lblBuyerName
            // 
            this.lblBuyerName.AutoSize = true;
            this.lblBuyerName.Location = new System.Drawing.Point(15, 22);
            this.lblBuyerName.Text = "Назва підприємства або ПІБ *";
            this.lblBuyerName.Name = "lblBuyerName";
            this.lblBuyerName.TabIndex = 0;
            // 
            // txtBuyerName
            // 
            this.txtBuyerName.Location = new System.Drawing.Point(15, 42);
            this.txtBuyerName.Size = new System.Drawing.Size(330, 25);
            this.txtBuyerName.Name = "txtBuyerName";
            this.txtBuyerName.TabIndex = 1;
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Location = new System.Drawing.Point(360, 22);
            this.lblContact.Text = "Контактна особа";
            this.lblContact.Name = "lblContact";
            this.lblContact.TabIndex = 2;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(360, 42);
            this.txtContact.Size = new System.Drawing.Size(250, 25);
            this.txtContact.Name = "txtContact";
            this.txtContact.TabIndex = 3;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(625, 22);
            this.lblPhone.Text = "Телефон";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 4;
            // 
            // mtbPhone
            // 
            this.mtbPhone.Location = new System.Drawing.Point(625, 42);
            this.mtbPhone.Size = new System.Drawing.Size(170, 25);
            this.mtbPhone.Mask = "+38 (000) 000-00-00";
            this.mtbPhone.Name = "mtbPhone";
            this.mtbPhone.TabIndex = 5;
            // 
            // lblBuyerEmail
            // 
            this.lblBuyerEmail.AutoSize = true;
            this.lblBuyerEmail.Location = new System.Drawing.Point(15, 74);
            this.lblBuyerEmail.Text = "Електронна пошта";
            this.lblBuyerEmail.Name = "lblBuyerEmail";
            this.lblBuyerEmail.TabIndex = 6;
            // 
            // txtBuyerEmail
            // 
            this.txtBuyerEmail.Location = new System.Drawing.Point(15, 94);
            this.txtBuyerEmail.Size = new System.Drawing.Size(250, 25);
            this.txtBuyerEmail.Name = "txtBuyerEmail";
            this.txtBuyerEmail.TabIndex = 7;
            // 
            // lblBuyerAddress
            // 
            this.lblBuyerAddress.AutoSize = true;
            this.lblBuyerAddress.Location = new System.Drawing.Point(280, 74);
            this.lblBuyerAddress.Text = "Адреса";
            this.lblBuyerAddress.Name = "lblBuyerAddress";
            this.lblBuyerAddress.TabIndex = 8;
            // 
            // txtBuyerAddress
            // 
            this.txtBuyerAddress.Location = new System.Drawing.Point(280, 94);
            this.txtBuyerAddress.Size = new System.Drawing.Size(515, 25);
            this.txtBuyerAddress.Name = "txtBuyerAddress";
            this.txtBuyerAddress.TabIndex = 9;
            // 
            // lblBuyerNotes
            // 
            this.lblBuyerNotes.AutoSize = true;
            this.lblBuyerNotes.Location = new System.Drawing.Point(15, 126);
            this.lblBuyerNotes.Text = "Примітки";
            this.lblBuyerNotes.Name = "lblBuyerNotes";
            this.lblBuyerNotes.TabIndex = 10;
            // 
            // txtBuyerNotes
            // 
            this.txtBuyerNotes.Location = new System.Drawing.Point(15, 146);
            this.txtBuyerNotes.Size = new System.Drawing.Size(780, 25);
            this.txtBuyerNotes.Name = "txtBuyerNotes";
            this.txtBuyerNotes.TabIndex = 11;
            // 
            // btnNewBuyer
            // 
            this.btnNewBuyer.Location = new System.Drawing.Point(890, 34);
            this.btnNewBuyer.Size = new System.Drawing.Size(220, 32);
            this.btnNewBuyer.Text = "Новий покупець";
            this.btnNewBuyer.UseVisualStyleBackColor = true;
            this.btnNewBuyer.Name = "btnNewBuyer";
            this.btnNewBuyer.TabIndex = 12;
            this.btnNewBuyer.Click += new System.EventHandler(this.btnNewBuyer_Click);
            // 
            // btnSaveBuyer
            // 
            this.btnSaveBuyer.Location = new System.Drawing.Point(890, 72);
            this.btnSaveBuyer.Size = new System.Drawing.Size(220, 32);
            this.btnSaveBuyer.Text = "Зберегти";
            this.btnSaveBuyer.UseVisualStyleBackColor = true;
            this.btnSaveBuyer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveBuyer.Name = "btnSaveBuyer";
            this.btnSaveBuyer.TabIndex = 13;
            this.btnSaveBuyer.Click += new System.EventHandler(this.btnSaveBuyer_Click);
            // 
            // btnDeleteBuyer
            // 
            this.btnDeleteBuyer.Location = new System.Drawing.Point(890, 110);
            this.btnDeleteBuyer.Size = new System.Drawing.Size(220, 32);
            this.btnDeleteBuyer.Text = "Видалити";
            this.btnDeleteBuyer.UseVisualStyleBackColor = true;
            this.btnDeleteBuyer.Name = "btnDeleteBuyer";
            this.btnDeleteBuyer.TabIndex = 14;
            this.btnDeleteBuyer.Click += new System.EventHandler(this.btnDeleteBuyer_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = false;
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHeader.Size = new System.Drawing.Size(900, 38);
            this.lblHeader.Text = "Покупці та відвантаження врожаю";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // HarvestShipmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1160, 740);
            this.Controls.Add(this.tabSales);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1060, 640);
            this.ShowInTaskbar = false;
            this.Name = "HarvestShipmentForm";
            this.Text = "Покупці та відвантаження";
            this.Load += new System.EventHandler(this.HarvestShipmentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShipments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShipPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuyers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpBuyer.ResumeLayout(false);
            this.grpBuyer.PerformLayout();
            this.tabBuyers.ResumeLayout(false);
            this.tabBuyers.PerformLayout();
            this.panelShipFilter.ResumeLayout(false);
            this.panelShipFilter.PerformLayout();
            this.grpShipment.ResumeLayout(false);
            this.grpShipment.PerformLayout();
            this.tabShipments.ResumeLayout(false);
            this.tabShipments.PerformLayout();
            this.tabSales.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabSales;
        private System.Windows.Forms.TabPage tabShipments;
        private System.Windows.Forms.DataGridView dgvShipments;
        private System.Windows.Forms.GroupBox grpShipment;
        private System.Windows.Forms.Label lblShipBuyer;
        private System.Windows.Forms.ComboBox cbShipBuyer;
        private System.Windows.Forms.Label lblShipBatch;
        private System.Windows.Forms.ComboBox cbShipBatch;
        private System.Windows.Forms.Label lblShipDate;
        private System.Windows.Forms.DateTimePicker dtpShipDate;
        private System.Windows.Forms.Label lblShipQty;
        private System.Windows.Forms.NumericUpDown numShipQty;
        private System.Windows.Forms.Label lblShipPrice;
        private System.Windows.Forms.NumericUpDown numShipPrice;
        private System.Windows.Forms.Label lblShipTotal;
        private System.Windows.Forms.Label lblShipNotes;
        private System.Windows.Forms.TextBox txtShipNotes;
        private System.Windows.Forms.Label lblBatchAvailable;
        private System.Windows.Forms.Button btnNewShipment;
        private System.Windows.Forms.Button btnConfirmShipment;
        private System.Windows.Forms.Button btnCancelShipment;
        private System.Windows.Forms.Panel panelShipFilter;
        private System.Windows.Forms.Label lblShipFilterBuyer;
        private System.Windows.Forms.ComboBox cbShipFilterBuyer;
        private System.Windows.Forms.Label lblSalesTotal;
        private System.Windows.Forms.TabPage tabBuyers;
        private System.Windows.Forms.DataGridView dgvBuyers;
        private System.Windows.Forms.GroupBox grpBuyer;
        private System.Windows.Forms.Label lblBuyerName;
        private System.Windows.Forms.TextBox txtBuyerName;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox mtbPhone;
        private System.Windows.Forms.Label lblBuyerEmail;
        private System.Windows.Forms.TextBox txtBuyerEmail;
        private System.Windows.Forms.Label lblBuyerAddress;
        private System.Windows.Forms.TextBox txtBuyerAddress;
        private System.Windows.Forms.Label lblBuyerNotes;
        private System.Windows.Forms.TextBox txtBuyerNotes;
        private System.Windows.Forms.Button btnNewBuyer;
        private System.Windows.Forms.Button btnSaveBuyer;
        private System.Windows.Forms.Button btnDeleteBuyer;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
