namespace AgroManagerERP.Forms
{
    partial class SuppliesWarehouseForm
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
            this.tabWarehouse = new System.Windows.Forms.TabControl();
            this.tabBalances = new System.Windows.Forms.TabPage();
            this.dgvSupplies = new System.Windows.Forms.DataGridView();
            this.grpSupply = new System.Windows.Forms.GroupBox();
            this.lblSupplyName = new System.Windows.Forms.Label();
            this.txtSupplyName = new System.Windows.Forms.TextBox();
            this.lblSupplyCategory = new System.Windows.Forms.Label();
            this.cbSupplyCategory = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cbUnit = new System.Windows.Forms.ComboBox();
            this.lblMinQty = new System.Windows.Forms.Label();
            this.numMinQty = new System.Windows.Forms.NumericUpDown();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblSupplyNotes = new System.Windows.Forms.Label();
            this.txtSupplyNotes = new System.Windows.Forms.TextBox();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.btnNewSupply = new System.Windows.Forms.Button();
            this.btnSaveSupply = new System.Windows.Forms.Button();
            this.btnDeleteSupply = new System.Windows.Forms.Button();
            this.grpMovement = new System.Windows.Forms.GroupBox();
            this.lblMoveQty = new System.Windows.Forms.Label();
            this.numMoveQty = new System.Windows.Forms.NumericUpDown();
            this.lblIncomePrice = new System.Windows.Forms.Label();
            this.numIncomePrice = new System.Windows.Forms.NumericUpDown();
            this.lblMovePlot = new System.Windows.Forms.Label();
            this.cbMovePlot = new System.Windows.Forms.ComboBox();
            this.lblMoveComment = new System.Windows.Forms.Label();
            this.txtMoveComment = new System.Windows.Forms.TextBox();
            this.btnIncome = new System.Windows.Forms.Button();
            this.btnWriteOff = new System.Windows.Forms.Button();
            this.panelSupplyFilter = new System.Windows.Forms.Panel();
            this.lblSupplySearch = new System.Windows.Forms.Label();
            this.txtSupplySearch = new System.Windows.Forms.TextBox();
            this.lblCategoryFilter = new System.Windows.Forms.Label();
            this.cbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.chkOnlyLow = new System.Windows.Forms.CheckBox();
            this.lblStockValue = new System.Windows.Forms.Label();
            this.tabMovements = new System.Windows.Forms.TabPage();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.lblMovementsTotal = new System.Windows.Forms.Label();
            this.panelMoveFilter = new System.Windows.Forms.Panel();
            this.lblMoveFrom = new System.Windows.Forms.Label();
            this.dtpMoveFrom = new System.Windows.Forms.DateTimePicker();
            this.lblMoveTo = new System.Windows.Forms.Label();
            this.dtpMoveTo = new System.Windows.Forms.DateTimePicker();
            this.lblMoveSupply = new System.Windows.Forms.Label();
            this.cbMoveSupply = new System.Windows.Forms.ComboBox();
            this.lblMoveType = new System.Windows.Forms.Label();
            this.cbMoveType = new System.Windows.Forms.ComboBox();
            this.btnShowMovements = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabWarehouse.SuspendLayout();
            this.tabBalances.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplies)).BeginInit();
            this.grpSupply.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            this.grpMovement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMoveQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncomePrice)).BeginInit();
            this.panelSupplyFilter.SuspendLayout();
            this.tabMovements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.panelMoveFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabWarehouse
            // 
            this.tabWarehouse.Controls.Add(this.tabBalances);
            this.tabWarehouse.Controls.Add(this.tabMovements);
            this.tabWarehouse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabWarehouse.Name = "tabWarehouse";
            this.tabWarehouse.TabIndex = 0;
            // 
            // tabBalances
            // 
            this.tabBalances.Controls.Add(this.dgvSupplies);
            this.tabBalances.Controls.Add(this.grpSupply);
            this.tabBalances.Controls.Add(this.panelSupplyFilter);
            this.tabBalances.Text = "Залишки";
            this.tabBalances.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabBalances.Padding = new System.Windows.Forms.Padding(6);
            this.tabBalances.Name = "tabBalances";
            this.tabBalances.TabIndex = 0;
            // 
            // dgvSupplies
            // 
            this.dgvSupplies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSupplies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplies.Name = "dgvSupplies";
            this.dgvSupplies.TabIndex = 0;
            this.dgvSupplies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSupplies_CellClick);
            this.dgvSupplies.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvSupplies_DataBindingComplete);
            // 
            // grpSupply
            // 
            this.grpSupply.Controls.Add(this.lblSupplyName);
            this.grpSupply.Controls.Add(this.txtSupplyName);
            this.grpSupply.Controls.Add(this.lblSupplyCategory);
            this.grpSupply.Controls.Add(this.cbSupplyCategory);
            this.grpSupply.Controls.Add(this.lblUnit);
            this.grpSupply.Controls.Add(this.cbUnit);
            this.grpSupply.Controls.Add(this.lblMinQty);
            this.grpSupply.Controls.Add(this.numMinQty);
            this.grpSupply.Controls.Add(this.lblUnitPrice);
            this.grpSupply.Controls.Add(this.numUnitPrice);
            this.grpSupply.Controls.Add(this.lblSupplier);
            this.grpSupply.Controls.Add(this.txtSupplier);
            this.grpSupply.Controls.Add(this.lblSupplyNotes);
            this.grpSupply.Controls.Add(this.txtSupplyNotes);
            this.grpSupply.Controls.Add(this.lblCurrentStock);
            this.grpSupply.Controls.Add(this.btnNewSupply);
            this.grpSupply.Controls.Add(this.btnSaveSupply);
            this.grpSupply.Controls.Add(this.btnDeleteSupply);
            this.grpSupply.Controls.Add(this.grpMovement);
            this.grpSupply.Text = "Матеріал";
            this.grpSupply.Padding = new System.Windows.Forms.Padding(8);
            this.grpSupply.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSupply.Size = new System.Drawing.Size(1130, 225);
            this.grpSupply.Name = "grpSupply";
            this.grpSupply.TabIndex = 1;
            // 
            // lblSupplyName
            // 
            this.lblSupplyName.AutoSize = true;
            this.lblSupplyName.Location = new System.Drawing.Point(15, 22);
            this.lblSupplyName.Text = "Назва *";
            this.lblSupplyName.Name = "lblSupplyName";
            this.lblSupplyName.TabIndex = 0;
            // 
            // txtSupplyName
            // 
            this.txtSupplyName.Location = new System.Drawing.Point(15, 42);
            this.txtSupplyName.Size = new System.Drawing.Size(280, 25);
            this.txtSupplyName.Name = "txtSupplyName";
            this.txtSupplyName.TabIndex = 1;
            // 
            // lblSupplyCategory
            // 
            this.lblSupplyCategory.AutoSize = true;
            this.lblSupplyCategory.Location = new System.Drawing.Point(310, 22);
            this.lblSupplyCategory.Text = "Категорія *";
            this.lblSupplyCategory.Name = "lblSupplyCategory";
            this.lblSupplyCategory.TabIndex = 2;
            // 
            // cbSupplyCategory
            // 
            this.cbSupplyCategory.Location = new System.Drawing.Point(310, 42);
            this.cbSupplyCategory.Size = new System.Drawing.Size(190, 25);
            this.cbSupplyCategory.FormattingEnabled = true;
            this.cbSupplyCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSupplyCategory.Name = "cbSupplyCategory";
            this.cbSupplyCategory.TabIndex = 3;
            this.cbSupplyCategory.Items.AddRange(new object[] {
            "Насіння",
            "Добрива",
            "Пальне",
            "Засоби захисту рослин",
            "Запасні частини",
            "Інші матеріали"});
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(515, 22);
            this.lblUnit.Text = "Од. *";
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.TabIndex = 4;
            // 
            // cbUnit
            // 
            this.cbUnit.Location = new System.Drawing.Point(515, 42);
            this.cbUnit.Size = new System.Drawing.Size(70, 25);
            this.cbUnit.FormattingEnabled = true;
            this.cbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbUnit.Name = "cbUnit";
            this.cbUnit.TabIndex = 5;
            this.cbUnit.Items.AddRange(new object[] {
            "кг",
            "т",
            "л",
            "шт"});
            // 
            // lblMinQty
            // 
            this.lblMinQty.AutoSize = true;
            this.lblMinQty.Location = new System.Drawing.Point(15, 74);
            this.lblMinQty.Text = "Мінімальний залишок";
            this.lblMinQty.Name = "lblMinQty";
            this.lblMinQty.TabIndex = 6;
            // 
            // numMinQty
            // 
            this.numMinQty.Location = new System.Drawing.Point(15, 94);
            this.numMinQty.Size = new System.Drawing.Size(130, 25);
            this.numMinQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMinQty.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMinQty.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numMinQty.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMinQty.DecimalPlaces = 3;
            this.numMinQty.ThousandsSeparator = true;
            this.numMinQty.Name = "numMinQty";
            this.numMinQty.TabIndex = 7;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(160, 74);
            this.lblUnitPrice.Text = "Ціна за од., грн";
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.TabIndex = 8;
            // 
            // numUnitPrice
            // 
            this.numUnitPrice.Location = new System.Drawing.Point(160, 94);
            this.numUnitPrice.Size = new System.Drawing.Size(120, 25);
            this.numUnitPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numUnitPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numUnitPrice.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numUnitPrice.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numUnitPrice.DecimalPlaces = 2;
            this.numUnitPrice.ThousandsSeparator = true;
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.TabIndex = 9;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(295, 74);
            this.lblSupplier.Text = "Постачальник";
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.TabIndex = 10;
            // 
            // txtSupplier
            // 
            this.txtSupplier.Location = new System.Drawing.Point(295, 94);
            this.txtSupplier.Size = new System.Drawing.Size(290, 25);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.TabIndex = 11;
            // 
            // lblSupplyNotes
            // 
            this.lblSupplyNotes.AutoSize = true;
            this.lblSupplyNotes.Location = new System.Drawing.Point(15, 126);
            this.lblSupplyNotes.Text = "Примітки";
            this.lblSupplyNotes.Name = "lblSupplyNotes";
            this.lblSupplyNotes.TabIndex = 12;
            // 
            // txtSupplyNotes
            // 
            this.txtSupplyNotes.Location = new System.Drawing.Point(15, 146);
            this.txtSupplyNotes.Size = new System.Drawing.Size(410, 25);
            this.txtSupplyNotes.Name = "txtSupplyNotes";
            this.txtSupplyNotes.TabIndex = 13;
            // 
            // lblCurrentStock
            // 
            this.lblCurrentStock.AutoSize = false;
            this.lblCurrentStock.Location = new System.Drawing.Point(440, 146);
            this.lblCurrentStock.Size = new System.Drawing.Size(150, 40);
            this.lblCurrentStock.Text = "Залишок: —";
            this.lblCurrentStock.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCurrentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.TabIndex = 14;
            // 
            // btnNewSupply
            // 
            this.btnNewSupply.Location = new System.Drawing.Point(600, 40);
            this.btnNewSupply.Size = new System.Drawing.Size(130, 30);
            this.btnNewSupply.Text = "Новий";
            this.btnNewSupply.UseVisualStyleBackColor = true;
            this.btnNewSupply.Name = "btnNewSupply";
            this.btnNewSupply.TabIndex = 15;
            this.btnNewSupply.Click += new System.EventHandler(this.btnNewSupply_Click);
            // 
            // btnSaveSupply
            // 
            this.btnSaveSupply.Location = new System.Drawing.Point(600, 78);
            this.btnSaveSupply.Size = new System.Drawing.Size(130, 30);
            this.btnSaveSupply.Text = "Зберегти";
            this.btnSaveSupply.UseVisualStyleBackColor = true;
            this.btnSaveSupply.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveSupply.Name = "btnSaveSupply";
            this.btnSaveSupply.TabIndex = 16;
            this.btnSaveSupply.Click += new System.EventHandler(this.btnSaveSupply_Click);
            // 
            // btnDeleteSupply
            // 
            this.btnDeleteSupply.Location = new System.Drawing.Point(600, 116);
            this.btnDeleteSupply.Size = new System.Drawing.Size(130, 30);
            this.btnDeleteSupply.Text = "Видалити";
            this.btnDeleteSupply.UseVisualStyleBackColor = true;
            this.btnDeleteSupply.Name = "btnDeleteSupply";
            this.btnDeleteSupply.TabIndex = 17;
            this.btnDeleteSupply.Click += new System.EventHandler(this.btnDeleteSupply_Click);
            // 
            // grpMovement
            // 
            this.grpMovement.Controls.Add(this.lblMoveQty);
            this.grpMovement.Controls.Add(this.numMoveQty);
            this.grpMovement.Controls.Add(this.lblIncomePrice);
            this.grpMovement.Controls.Add(this.numIncomePrice);
            this.grpMovement.Controls.Add(this.lblMovePlot);
            this.grpMovement.Controls.Add(this.cbMovePlot);
            this.grpMovement.Controls.Add(this.lblMoveComment);
            this.grpMovement.Controls.Add(this.txtMoveComment);
            this.grpMovement.Controls.Add(this.btnIncome);
            this.grpMovement.Controls.Add(this.btnWriteOff);
            this.grpMovement.Text = "Надходження / списання";
            this.grpMovement.Padding = new System.Windows.Forms.Padding(8);
            this.grpMovement.Location = new System.Drawing.Point(750, 14);
            this.grpMovement.Size = new System.Drawing.Size(360, 200);
            this.grpMovement.Name = "grpMovement";
            this.grpMovement.TabIndex = 18;
            // 
            // lblMoveQty
            // 
            this.lblMoveQty.AutoSize = true;
            this.lblMoveQty.Location = new System.Drawing.Point(10, 20);
            this.lblMoveQty.Text = "Кількість *";
            this.lblMoveQty.Name = "lblMoveQty";
            this.lblMoveQty.TabIndex = 0;
            // 
            // numMoveQty
            // 
            this.numMoveQty.Location = new System.Drawing.Point(10, 40);
            this.numMoveQty.Size = new System.Drawing.Size(120, 25);
            this.numMoveQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMoveQty.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMoveQty.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numMoveQty.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMoveQty.DecimalPlaces = 3;
            this.numMoveQty.ThousandsSeparator = true;
            this.numMoveQty.Name = "numMoveQty";
            this.numMoveQty.TabIndex = 1;
            // 
            // lblIncomePrice
            // 
            this.lblIncomePrice.AutoSize = true;
            this.lblIncomePrice.Location = new System.Drawing.Point(145, 20);
            this.lblIncomePrice.Text = "Ціна надходження";
            this.lblIncomePrice.Name = "lblIncomePrice";
            this.lblIncomePrice.TabIndex = 2;
            // 
            // numIncomePrice
            // 
            this.numIncomePrice.Location = new System.Drawing.Point(145, 40);
            this.numIncomePrice.Size = new System.Drawing.Size(120, 25);
            this.numIncomePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numIncomePrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numIncomePrice.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numIncomePrice.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numIncomePrice.DecimalPlaces = 2;
            this.numIncomePrice.ThousandsSeparator = true;
            this.numIncomePrice.Name = "numIncomePrice";
            this.numIncomePrice.TabIndex = 3;
            // 
            // lblMovePlot
            // 
            this.lblMovePlot.AutoSize = true;
            this.lblMovePlot.Location = new System.Drawing.Point(10, 70);
            this.lblMovePlot.Text = "Поле (для списання)";
            this.lblMovePlot.Name = "lblMovePlot";
            this.lblMovePlot.TabIndex = 4;
            // 
            // cbMovePlot
            // 
            this.cbMovePlot.Location = new System.Drawing.Point(10, 90);
            this.cbMovePlot.Size = new System.Drawing.Size(330, 25);
            this.cbMovePlot.FormattingEnabled = true;
            this.cbMovePlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMovePlot.Name = "cbMovePlot";
            this.cbMovePlot.TabIndex = 5;
            // 
            // lblMoveComment
            // 
            this.lblMoveComment.AutoSize = true;
            this.lblMoveComment.Location = new System.Drawing.Point(10, 126);
            this.lblMoveComment.Text = "Коментар:";
            this.lblMoveComment.Name = "lblMoveComment";
            this.lblMoveComment.TabIndex = 6;
            // 
            // txtMoveComment
            // 
            this.txtMoveComment.Location = new System.Drawing.Point(85, 122);
            this.txtMoveComment.Size = new System.Drawing.Size(255, 25);
            this.txtMoveComment.Name = "txtMoveComment";
            this.txtMoveComment.TabIndex = 7;
            // 
            // btnIncome
            // 
            this.btnIncome.Location = new System.Drawing.Point(10, 156);
            this.btnIncome.Size = new System.Drawing.Size(160, 30);
            this.btnIncome.Text = "Надходження";
            this.btnIncome.UseVisualStyleBackColor = true;
            this.btnIncome.Name = "btnIncome";
            this.btnIncome.TabIndex = 8;
            this.btnIncome.Click += new System.EventHandler(this.btnIncome_Click);
            // 
            // btnWriteOff
            // 
            this.btnWriteOff.Location = new System.Drawing.Point(180, 156);
            this.btnWriteOff.Size = new System.Drawing.Size(160, 30);
            this.btnWriteOff.Text = "Списання";
            this.btnWriteOff.UseVisualStyleBackColor = true;
            this.btnWriteOff.Name = "btnWriteOff";
            this.btnWriteOff.TabIndex = 9;
            this.btnWriteOff.Click += new System.EventHandler(this.btnWriteOff_Click);
            // 
            // panelSupplyFilter
            // 
            this.panelSupplyFilter.Controls.Add(this.lblSupplySearch);
            this.panelSupplyFilter.Controls.Add(this.txtSupplySearch);
            this.panelSupplyFilter.Controls.Add(this.lblCategoryFilter);
            this.panelSupplyFilter.Controls.Add(this.cbCategoryFilter);
            this.panelSupplyFilter.Controls.Add(this.chkOnlyLow);
            this.panelSupplyFilter.Controls.Add(this.lblStockValue);
            this.panelSupplyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSupplyFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelSupplyFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelSupplyFilter.Name = "panelSupplyFilter";
            this.panelSupplyFilter.TabIndex = 2;
            // 
            // lblSupplySearch
            // 
            this.lblSupplySearch.AutoSize = true;
            this.lblSupplySearch.Location = new System.Drawing.Point(4, 12);
            this.lblSupplySearch.Text = "Пошук:";
            this.lblSupplySearch.Name = "lblSupplySearch";
            this.lblSupplySearch.TabIndex = 0;
            // 
            // txtSupplySearch
            // 
            this.txtSupplySearch.Location = new System.Drawing.Point(60, 8);
            this.txtSupplySearch.Size = new System.Drawing.Size(220, 25);
            this.txtSupplySearch.Name = "txtSupplySearch";
            this.txtSupplySearch.TabIndex = 1;
            this.txtSupplySearch.TextChanged += new System.EventHandler(this.SupplyFilter_Changed);
            // 
            // lblCategoryFilter
            // 
            this.lblCategoryFilter.AutoSize = true;
            this.lblCategoryFilter.Location = new System.Drawing.Point(300, 12);
            this.lblCategoryFilter.Text = "Категорія:";
            this.lblCategoryFilter.Name = "lblCategoryFilter";
            this.lblCategoryFilter.TabIndex = 2;
            // 
            // cbCategoryFilter
            // 
            this.cbCategoryFilter.Location = new System.Drawing.Point(375, 8);
            this.cbCategoryFilter.Size = new System.Drawing.Size(200, 25);
            this.cbCategoryFilter.FormattingEnabled = true;
            this.cbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategoryFilter.Name = "cbCategoryFilter";
            this.cbCategoryFilter.TabIndex = 3;
            this.cbCategoryFilter.Items.AddRange(new object[] {
            "Усі категорії",
            "Насіння",
            "Добрива",
            "Пальне",
            "Засоби захисту рослин",
            "Запасні частини",
            "Інші матеріали"});
            this.cbCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.SupplyFilter_Changed);
            // 
            // chkOnlyLow
            // 
            this.chkOnlyLow.AutoSize = true;
            this.chkOnlyLow.Location = new System.Drawing.Point(595, 10);
            this.chkOnlyLow.Text = "лише нижче мінімуму";
            this.chkOnlyLow.UseVisualStyleBackColor = true;
            this.chkOnlyLow.Name = "chkOnlyLow";
            this.chkOnlyLow.TabIndex = 4;
            this.chkOnlyLow.CheckedChanged += new System.EventHandler(this.SupplyFilter_Changed);
            // 
            // lblStockValue
            // 
            this.lblStockValue.AutoSize = true;
            this.lblStockValue.Location = new System.Drawing.Point(790, 12);
            this.lblStockValue.Text = "Вартість залишків: 0,00 грн";
            this.lblStockValue.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblStockValue.Name = "lblStockValue";
            this.lblStockValue.TabIndex = 5;
            // 
            // tabMovements
            // 
            this.tabMovements.Controls.Add(this.dgvMovements);
            this.tabMovements.Controls.Add(this.lblMovementsTotal);
            this.tabMovements.Controls.Add(this.panelMoveFilter);
            this.tabMovements.Text = "Рух матеріалів";
            this.tabMovements.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabMovements.Padding = new System.Windows.Forms.Padding(6);
            this.tabMovements.Name = "tabMovements";
            this.tabMovements.TabIndex = 1;
            // 
            // dgvMovements
            // 
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.TabIndex = 0;
            // 
            // lblMovementsTotal
            // 
            this.lblMovementsTotal.AutoSize = false;
            this.lblMovementsTotal.Location = new System.Drawing.Point(0, 0);
            this.lblMovementsTotal.Size = new System.Drawing.Size(1100, 30);
            this.lblMovementsTotal.Text = "";
            this.lblMovementsTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMovementsTotal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMovementsTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblMovementsTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMovementsTotal.Name = "lblMovementsTotal";
            this.lblMovementsTotal.TabIndex = 1;
            // 
            // panelMoveFilter
            // 
            this.panelMoveFilter.Controls.Add(this.lblMoveFrom);
            this.panelMoveFilter.Controls.Add(this.dtpMoveFrom);
            this.panelMoveFilter.Controls.Add(this.lblMoveTo);
            this.panelMoveFilter.Controls.Add(this.dtpMoveTo);
            this.panelMoveFilter.Controls.Add(this.lblMoveSupply);
            this.panelMoveFilter.Controls.Add(this.cbMoveSupply);
            this.panelMoveFilter.Controls.Add(this.lblMoveType);
            this.panelMoveFilter.Controls.Add(this.cbMoveType);
            this.panelMoveFilter.Controls.Add(this.btnShowMovements);
            this.panelMoveFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMoveFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelMoveFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelMoveFilter.Name = "panelMoveFilter";
            this.panelMoveFilter.TabIndex = 2;
            // 
            // lblMoveFrom
            // 
            this.lblMoveFrom.AutoSize = true;
            this.lblMoveFrom.Location = new System.Drawing.Point(4, 12);
            this.lblMoveFrom.Text = "З:";
            this.lblMoveFrom.Name = "lblMoveFrom";
            this.lblMoveFrom.TabIndex = 0;
            // 
            // dtpMoveFrom
            // 
            this.dtpMoveFrom.Location = new System.Drawing.Point(28, 8);
            this.dtpMoveFrom.Size = new System.Drawing.Size(120, 25);
            this.dtpMoveFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMoveFrom.Name = "dtpMoveFrom";
            this.dtpMoveFrom.TabIndex = 1;
            // 
            // lblMoveTo
            // 
            this.lblMoveTo.AutoSize = true;
            this.lblMoveTo.Location = new System.Drawing.Point(160, 12);
            this.lblMoveTo.Text = "по:";
            this.lblMoveTo.Name = "lblMoveTo";
            this.lblMoveTo.TabIndex = 2;
            // 
            // dtpMoveTo
            // 
            this.dtpMoveTo.Location = new System.Drawing.Point(190, 8);
            this.dtpMoveTo.Size = new System.Drawing.Size(120, 25);
            this.dtpMoveTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMoveTo.Name = "dtpMoveTo";
            this.dtpMoveTo.TabIndex = 3;
            // 
            // lblMoveSupply
            // 
            this.lblMoveSupply.AutoSize = true;
            this.lblMoveSupply.Location = new System.Drawing.Point(325, 12);
            this.lblMoveSupply.Text = "Матеріал:";
            this.lblMoveSupply.Name = "lblMoveSupply";
            this.lblMoveSupply.TabIndex = 4;
            // 
            // cbMoveSupply
            // 
            this.cbMoveSupply.Location = new System.Drawing.Point(395, 8);
            this.cbMoveSupply.Size = new System.Drawing.Size(260, 25);
            this.cbMoveSupply.FormattingEnabled = true;
            this.cbMoveSupply.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMoveSupply.Name = "cbMoveSupply";
            this.cbMoveSupply.TabIndex = 5;
            // 
            // lblMoveType
            // 
            this.lblMoveType.AutoSize = true;
            this.lblMoveType.Location = new System.Drawing.Point(670, 12);
            this.lblMoveType.Text = "Тип:";
            this.lblMoveType.Name = "lblMoveType";
            this.lblMoveType.TabIndex = 6;
            // 
            // cbMoveType
            // 
            this.cbMoveType.Location = new System.Drawing.Point(705, 8);
            this.cbMoveType.Size = new System.Drawing.Size(140, 25);
            this.cbMoveType.FormattingEnabled = true;
            this.cbMoveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMoveType.Name = "cbMoveType";
            this.cbMoveType.TabIndex = 7;
            this.cbMoveType.Items.AddRange(new object[] {
            "Усі операції",
            "Надходження",
            "Списання"});
            // 
            // btnShowMovements
            // 
            this.btnShowMovements.Location = new System.Drawing.Point(860, 6);
            this.btnShowMovements.Size = new System.Drawing.Size(110, 30);
            this.btnShowMovements.Text = "Показати";
            this.btnShowMovements.UseVisualStyleBackColor = true;
            this.btnShowMovements.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnShowMovements.Name = "btnShowMovements";
            this.btnShowMovements.TabIndex = 8;
            this.btnShowMovements.Click += new System.EventHandler(this.btnShowMovements_Click);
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
            this.lblHeader.Text = "Склад матеріалів";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // SuppliesWarehouseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1160, 760);
            this.Controls.Add(this.tabWarehouse);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.ShowInTaskbar = false;
            this.Name = "SuppliesWarehouseForm";
            this.Text = "Склад";
            this.Load += new System.EventHandler(this.SuppliesWarehouseForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoveQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncomePrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelMoveFilter.ResumeLayout(false);
            this.panelMoveFilter.PerformLayout();
            this.tabMovements.ResumeLayout(false);
            this.tabMovements.PerformLayout();
            this.panelSupplyFilter.ResumeLayout(false);
            this.panelSupplyFilter.PerformLayout();
            this.grpMovement.ResumeLayout(false);
            this.grpMovement.PerformLayout();
            this.grpSupply.ResumeLayout(false);
            this.grpSupply.PerformLayout();
            this.tabBalances.ResumeLayout(false);
            this.tabBalances.PerformLayout();
            this.tabWarehouse.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabWarehouse;
        private System.Windows.Forms.TabPage tabBalances;
        private System.Windows.Forms.DataGridView dgvSupplies;
        private System.Windows.Forms.GroupBox grpSupply;
        private System.Windows.Forms.Label lblSupplyName;
        private System.Windows.Forms.TextBox txtSupplyName;
        private System.Windows.Forms.Label lblSupplyCategory;
        private System.Windows.Forms.ComboBox cbSupplyCategory;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cbUnit;
        private System.Windows.Forms.Label lblMinQty;
        private System.Windows.Forms.NumericUpDown numMinQty;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.NumericUpDown numUnitPrice;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblSupplyNotes;
        private System.Windows.Forms.TextBox txtSupplyNotes;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.Button btnNewSupply;
        private System.Windows.Forms.Button btnSaveSupply;
        private System.Windows.Forms.Button btnDeleteSupply;
        private System.Windows.Forms.GroupBox grpMovement;
        private System.Windows.Forms.Label lblMoveQty;
        private System.Windows.Forms.NumericUpDown numMoveQty;
        private System.Windows.Forms.Label lblIncomePrice;
        private System.Windows.Forms.NumericUpDown numIncomePrice;
        private System.Windows.Forms.Label lblMovePlot;
        private System.Windows.Forms.ComboBox cbMovePlot;
        private System.Windows.Forms.Label lblMoveComment;
        private System.Windows.Forms.TextBox txtMoveComment;
        private System.Windows.Forms.Button btnIncome;
        private System.Windows.Forms.Button btnWriteOff;
        private System.Windows.Forms.Panel panelSupplyFilter;
        private System.Windows.Forms.Label lblSupplySearch;
        private System.Windows.Forms.TextBox txtSupplySearch;
        private System.Windows.Forms.Label lblCategoryFilter;
        private System.Windows.Forms.ComboBox cbCategoryFilter;
        private System.Windows.Forms.CheckBox chkOnlyLow;
        private System.Windows.Forms.Label lblStockValue;
        private System.Windows.Forms.TabPage tabMovements;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.Label lblMovementsTotal;
        private System.Windows.Forms.Panel panelMoveFilter;
        private System.Windows.Forms.Label lblMoveFrom;
        private System.Windows.Forms.DateTimePicker dtpMoveFrom;
        private System.Windows.Forms.Label lblMoveTo;
        private System.Windows.Forms.DateTimePicker dtpMoveTo;
        private System.Windows.Forms.Label lblMoveSupply;
        private System.Windows.Forms.ComboBox cbMoveSupply;
        private System.Windows.Forms.Label lblMoveType;
        private System.Windows.Forms.ComboBox cbMoveType;
        private System.Windows.Forms.Button btnShowMovements;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
