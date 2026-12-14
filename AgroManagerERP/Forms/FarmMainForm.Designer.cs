namespace AgroManagerERP.Forms
{
    partial class FarmMainForm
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
            this.panelBody = new System.Windows.Forms.Panel();
            this.tableLists = new System.Windows.Forms.TableLayoutPanel();
            this.grpUpcoming = new System.Windows.Forms.GroupBox();
            this.dgvUpcoming = new System.Windows.Forms.DataGridView();
            this.grpLowStock = new System.Windows.Forms.GroupBox();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.panelGap = new System.Windows.Forms.Panel();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.panelCardArea = new System.Windows.Forms.Panel();
            this.lblCardAreaValue = new System.Windows.Forms.Label();
            this.lblCardAreaTitle = new System.Windows.Forms.Label();
            this.panelCardPlots = new System.Windows.Forms.Panel();
            this.lblCardPlotsValue = new System.Windows.Forms.Label();
            this.lblCardPlotsTitle = new System.Windows.Forms.Label();
            this.panelCardEquipment = new System.Windows.Forms.Panel();
            this.lblCardEquipmentValue = new System.Windows.Forms.Label();
            this.lblCardEquipmentTitle = new System.Windows.Forms.Label();
            this.panelCardPlanned = new System.Windows.Forms.Panel();
            this.lblCardPlannedValue = new System.Windows.Forms.Label();
            this.lblCardPlannedTitle = new System.Windows.Forms.Label();
            this.panelCardHarvest = new System.Windows.Forms.Panel();
            this.lblCardHarvestValue = new System.Windows.Forms.Label();
            this.lblCardHarvestTitle = new System.Windows.Forms.Label();
            this.panelCardLowStock = new System.Windows.Forms.Panel();
            this.lblCardLowStockValue = new System.Windows.Forms.Label();
            this.lblCardLowStockTitle = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.statusMain = new System.Windows.Forms.StatusStrip();
            this.slUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.slRole = new System.Windows.Forms.ToolStripStatusLabel();
            this.slDatabase = new System.Windows.Forms.ToolStripStatusLabel();
            this.slYear = new System.Windows.Forms.ToolStripStatusLabel();
            this.slDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolMain = new System.Windows.Forms.ToolStrip();
            this.tsbPlots = new System.Windows.Forms.ToolStripButton();
            this.tsbCrops = new System.Windows.Forms.ToolStripButton();
            this.tsbOperations = new System.Windows.Forms.ToolStripButton();
            this.tsbWarehouse = new System.Windows.Forms.ToolStripButton();
            this.tsbHarvest = new System.Windows.Forms.ToolStripButton();
            this.tsbRefresh = new System.Windows.Forms.ToolStripButton();
            this.tsSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.mnuFarm = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLand = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCrops = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOperations = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEquipment = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWarehouse = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHarvest = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCultures = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFarmSep = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSwitchUser = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLandRegister = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPassport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHarvestRegister = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuShipments = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCost = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPassportReport = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBody.SuspendLayout();
            this.tableLists.SuspendLayout();
            this.grpUpcoming.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).BeginInit();
            this.grpLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.panelGap.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.panelCardArea.SuspendLayout();
            this.panelCardPlots.SuspendLayout();
            this.panelCardEquipment.SuspendLayout();
            this.panelCardPlanned.SuspendLayout();
            this.panelCardHarvest.SuspendLayout();
            this.panelCardLowStock.SuspendLayout();
            this.statusMain.SuspendLayout();
            this.toolMain.SuspendLayout();
            this.menuMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.tableLists);
            this.panelBody.Controls.Add(this.panelGap);
            this.panelBody.Controls.Add(this.tableSummary);
            this.panelBody.Controls.Add(this.lblDashboardTitle);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Padding = new System.Windows.Forms.Padding(12);
            this.panelBody.Name = "panelBody";
            this.panelBody.TabIndex = 0;
            // 
            // tableLists
            // 
            this.tableLists.Controls.Add(this.grpUpcoming, 0, 0);
            this.tableLists.Controls.Add(this.grpLowStock, 1, 0);
            this.tableLists.ColumnCount = 2;
            this.tableLists.RowCount = 1;
            this.tableLists.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLists.Name = "tableLists";
            this.tableLists.TabIndex = 0;
            this.tableLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLists.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLists.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // grpUpcoming
            // 
            this.grpUpcoming.Controls.Add(this.dgvUpcoming);
            this.grpUpcoming.Text = "Найближчі заплановані роботи";
            this.grpUpcoming.Padding = new System.Windows.Forms.Padding(8);
            this.grpUpcoming.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpUpcoming.Name = "grpUpcoming";
            this.grpUpcoming.TabIndex = 0;
            // 
            // dgvUpcoming
            // 
            this.dgvUpcoming.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUpcoming.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUpcoming.Name = "dgvUpcoming";
            this.dgvUpcoming.TabIndex = 0;
            // 
            // grpLowStock
            // 
            this.grpLowStock.Controls.Add(this.dgvLowStock);
            this.grpLowStock.Text = "Матеріали з недостатнім залишком";
            this.grpLowStock.Padding = new System.Windows.Forms.Padding(8);
            this.grpLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLowStock.Name = "grpLowStock";
            this.grpLowStock.TabIndex = 1;
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.TabIndex = 0;
            // 
            // panelGap
            // 
            this.panelGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGap.Size = new System.Drawing.Size(1200, 8);
            this.panelGap.Name = "panelGap";
            this.panelGap.TabIndex = 1;
            // 
            // tableSummary
            // 
            this.tableSummary.Controls.Add(this.panelCardArea, 0, 0);
            this.tableSummary.Controls.Add(this.panelCardPlots, 1, 0);
            this.tableSummary.Controls.Add(this.panelCardEquipment, 2, 0);
            this.tableSummary.Controls.Add(this.panelCardPlanned, 0, 1);
            this.tableSummary.Controls.Add(this.panelCardHarvest, 1, 1);
            this.tableSummary.Controls.Add(this.panelCardLowStock, 2, 1);
            this.tableSummary.ColumnCount = 3;
            this.tableSummary.RowCount = 2;
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableSummary.Size = new System.Drawing.Size(1200, 170);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.TabIndex = 2;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // 
            // panelCardArea
            // 
            this.panelCardArea.Controls.Add(this.lblCardAreaValue);
            this.panelCardArea.Controls.Add(this.lblCardAreaTitle);
            this.panelCardArea.BackColor = System.Drawing.Color.White;
            this.panelCardArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardArea.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardArea.Name = "panelCardArea";
            this.panelCardArea.TabIndex = 0;
            // 
            // lblCardAreaValue
            // 
            this.lblCardAreaValue.AutoSize = false;
            this.lblCardAreaValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardAreaValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardAreaValue.Text = "0";
            this.lblCardAreaValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardAreaValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardAreaValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardAreaValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardAreaValue.Name = "lblCardAreaValue";
            this.lblCardAreaValue.TabIndex = 0;
            // 
            // lblCardAreaTitle
            // 
            this.lblCardAreaTitle.AutoSize = false;
            this.lblCardAreaTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardAreaTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardAreaTitle.Text = "Загальна площа земель, га";
            this.lblCardAreaTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardAreaTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardAreaTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardAreaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardAreaTitle.Name = "lblCardAreaTitle";
            this.lblCardAreaTitle.TabIndex = 1;
            // 
            // panelCardPlots
            // 
            this.panelCardPlots.Controls.Add(this.lblCardPlotsValue);
            this.panelCardPlots.Controls.Add(this.lblCardPlotsTitle);
            this.panelCardPlots.BackColor = System.Drawing.Color.White;
            this.panelCardPlots.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardPlots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardPlots.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardPlots.Name = "panelCardPlots";
            this.panelCardPlots.TabIndex = 1;
            // 
            // lblCardPlotsValue
            // 
            this.lblCardPlotsValue.AutoSize = false;
            this.lblCardPlotsValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardPlotsValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardPlotsValue.Text = "0";
            this.lblCardPlotsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardPlotsValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardPlotsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardPlotsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardPlotsValue.Name = "lblCardPlotsValue";
            this.lblCardPlotsValue.TabIndex = 0;
            // 
            // lblCardPlotsTitle
            // 
            this.lblCardPlotsTitle.AutoSize = false;
            this.lblCardPlotsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardPlotsTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardPlotsTitle.Text = "Земельних ділянок";
            this.lblCardPlotsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardPlotsTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardPlotsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardPlotsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardPlotsTitle.Name = "lblCardPlotsTitle";
            this.lblCardPlotsTitle.TabIndex = 1;
            // 
            // panelCardEquipment
            // 
            this.panelCardEquipment.Controls.Add(this.lblCardEquipmentValue);
            this.panelCardEquipment.Controls.Add(this.lblCardEquipmentTitle);
            this.panelCardEquipment.BackColor = System.Drawing.Color.White;
            this.panelCardEquipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardEquipment.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardEquipment.Name = "panelCardEquipment";
            this.panelCardEquipment.TabIndex = 2;
            // 
            // lblCardEquipmentValue
            // 
            this.lblCardEquipmentValue.AutoSize = false;
            this.lblCardEquipmentValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardEquipmentValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardEquipmentValue.Text = "0";
            this.lblCardEquipmentValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardEquipmentValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardEquipmentValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardEquipmentValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardEquipmentValue.Name = "lblCardEquipmentValue";
            this.lblCardEquipmentValue.TabIndex = 0;
            // 
            // lblCardEquipmentTitle
            // 
            this.lblCardEquipmentTitle.AutoSize = false;
            this.lblCardEquipmentTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardEquipmentTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardEquipmentTitle.Text = "Одиниць техніки";
            this.lblCardEquipmentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardEquipmentTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardEquipmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardEquipmentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardEquipmentTitle.Name = "lblCardEquipmentTitle";
            this.lblCardEquipmentTitle.TabIndex = 1;
            // 
            // panelCardPlanned
            // 
            this.panelCardPlanned.Controls.Add(this.lblCardPlannedValue);
            this.panelCardPlanned.Controls.Add(this.lblCardPlannedTitle);
            this.panelCardPlanned.BackColor = System.Drawing.Color.White;
            this.panelCardPlanned.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardPlanned.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardPlanned.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardPlanned.Name = "panelCardPlanned";
            this.panelCardPlanned.TabIndex = 3;
            // 
            // lblCardPlannedValue
            // 
            this.lblCardPlannedValue.AutoSize = false;
            this.lblCardPlannedValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardPlannedValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardPlannedValue.Text = "0";
            this.lblCardPlannedValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardPlannedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardPlannedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardPlannedValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardPlannedValue.Name = "lblCardPlannedValue";
            this.lblCardPlannedValue.TabIndex = 0;
            // 
            // lblCardPlannedTitle
            // 
            this.lblCardPlannedTitle.AutoSize = false;
            this.lblCardPlannedTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardPlannedTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardPlannedTitle.Text = "Запланованих робіт";
            this.lblCardPlannedTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardPlannedTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardPlannedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardPlannedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardPlannedTitle.Name = "lblCardPlannedTitle";
            this.lblCardPlannedTitle.TabIndex = 1;
            // 
            // panelCardHarvest
            // 
            this.panelCardHarvest.Controls.Add(this.lblCardHarvestValue);
            this.panelCardHarvest.Controls.Add(this.lblCardHarvestTitle);
            this.panelCardHarvest.BackColor = System.Drawing.Color.White;
            this.panelCardHarvest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardHarvest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardHarvest.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardHarvest.Name = "panelCardHarvest";
            this.panelCardHarvest.TabIndex = 4;
            // 
            // lblCardHarvestValue
            // 
            this.lblCardHarvestValue.AutoSize = false;
            this.lblCardHarvestValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardHarvestValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardHarvestValue.Text = "0";
            this.lblCardHarvestValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardHarvestValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardHarvestValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardHarvestValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardHarvestValue.Name = "lblCardHarvestValue";
            this.lblCardHarvestValue.TabIndex = 0;
            // 
            // lblCardHarvestTitle
            // 
            this.lblCardHarvestTitle.AutoSize = false;
            this.lblCardHarvestTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardHarvestTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardHarvestTitle.Text = "Зібрано врожаю за рік, т";
            this.lblCardHarvestTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardHarvestTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardHarvestTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardHarvestTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardHarvestTitle.Name = "lblCardHarvestTitle";
            this.lblCardHarvestTitle.TabIndex = 1;
            // 
            // panelCardLowStock
            // 
            this.panelCardLowStock.Controls.Add(this.lblCardLowStockValue);
            this.panelCardLowStock.Controls.Add(this.lblCardLowStockTitle);
            this.panelCardLowStock.BackColor = System.Drawing.Color.White;
            this.panelCardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardLowStock.Margin = new System.Windows.Forms.Padding(4);
            this.panelCardLowStock.Name = "panelCardLowStock";
            this.panelCardLowStock.TabIndex = 5;
            // 
            // lblCardLowStockValue
            // 
            this.lblCardLowStockValue.AutoSize = false;
            this.lblCardLowStockValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardLowStockValue.Size = new System.Drawing.Size(300, 40);
            this.lblCardLowStockValue.Text = "0";
            this.lblCardLowStockValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardLowStockValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardLowStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardLowStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardLowStockValue.Name = "lblCardLowStockValue";
            this.lblCardLowStockValue.TabIndex = 0;
            // 
            // lblCardLowStockTitle
            // 
            this.lblCardLowStockTitle.AutoSize = false;
            this.lblCardLowStockTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardLowStockTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCardLowStockTitle.Text = "Матеріалів нижче мінімуму";
            this.lblCardLowStockTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardLowStockTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCardLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCardLowStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCardLowStockTitle.Name = "lblCardLowStockTitle";
            this.lblCardLowStockTitle.TabIndex = 1;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = false;
            this.lblDashboardTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDashboardTitle.Size = new System.Drawing.Size(1200, 40);
            this.lblDashboardTitle.Text = "Зведення господарства";
            this.lblDashboardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDashboardTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.White;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDashboardTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.TabIndex = 3;
            // 
            // statusMain
            // 
            this.statusMain.Location = new System.Drawing.Point(0, 756);
            this.statusMain.Size = new System.Drawing.Size(1240, 24);
            this.statusMain.Name = "statusMain";
            this.statusMain.TabIndex = 1;
            this.statusMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slUser,
            this.slRole,
            this.slDatabase,
            this.slYear,
            this.slDate});
            // 
            // slUser
            // 
            this.slUser.Name = "slUser";
            this.slUser.Text = "Користувач:";
            // 
            // slRole
            // 
            this.slRole.Name = "slRole";
            this.slRole.Text = "Роль:";
            // 
            // slDatabase
            // 
            this.slDatabase.Name = "slDatabase";
            this.slDatabase.Text = "База даних:";
            this.slDatabase.Spring = true;
            // 
            // slYear
            // 
            this.slYear.Name = "slYear";
            this.slYear.Text = "Сезон:";
            // 
            // slDate
            // 
            this.slDate.Name = "slDate";
            this.slDate.Text = "Дата";
            // 
            // toolMain
            // 
            this.toolMain.Location = new System.Drawing.Point(0, 28);
            this.toolMain.Size = new System.Drawing.Size(1240, 27);
            this.toolMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.toolMain.Name = "toolMain";
            this.toolMain.TabIndex = 2;
            this.toolMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbPlots,
            this.tsbCrops,
            this.tsbOperations,
            this.tsbWarehouse,
            this.tsbHarvest,
            this.tsSeparator,
            this.tsbRefresh});
            // 
            // tsbPlots
            // 
            this.tsbPlots.Name = "tsbPlots";
            this.tsbPlots.Text = "Поля";
            this.tsbPlots.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPlots.Click += new System.EventHandler(this.mnuLandRegister_Click);
            // 
            // tsbCrops
            // 
            this.tsbCrops.Name = "tsbCrops";
            this.tsbCrops.Text = "Посіви";
            this.tsbCrops.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCrops.Click += new System.EventHandler(this.mnuCrops_Click);
            // 
            // tsbOperations
            // 
            this.tsbOperations.Name = "tsbOperations";
            this.tsbOperations.Text = "Роботи";
            this.tsbOperations.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOperations.Click += new System.EventHandler(this.mnuOperations_Click);
            // 
            // tsbWarehouse
            // 
            this.tsbWarehouse.Name = "tsbWarehouse";
            this.tsbWarehouse.Text = "Склад";
            this.tsbWarehouse.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbWarehouse.Click += new System.EventHandler(this.mnuWarehouse_Click);
            // 
            // tsbHarvest
            // 
            this.tsbHarvest.Name = "tsbHarvest";
            this.tsbHarvest.Text = "Урожай";
            this.tsbHarvest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbHarvest.Click += new System.EventHandler(this.mnuHarvestRegister_Click);
            // 
            // tsbRefresh
            // 
            this.tsbRefresh.Name = "tsbRefresh";
            this.tsbRefresh.Text = "Оновити зведення";
            this.tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRefresh.Click += new System.EventHandler(this.mnuRefresh_Click);
            // 
            // tsSeparator
            // 
            this.tsSeparator.Name = "tsSeparator";
            // 
            // menuMain
            // 
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Size = new System.Drawing.Size(1240, 28);
            this.menuMain.BackColor = System.Drawing.Color.White;
            this.menuMain.Name = "menuMain";
            this.menuMain.TabIndex = 3;
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFarm,
            this.mnuLand,
            this.mnuCrops,
            this.mnuOperations,
            this.mnuEquipment,
            this.mnuWarehouse,
            this.mnuHarvest,
            this.mnuReports,
            this.mnuExit});
            // 
            // mnuFarm
            // 
            this.mnuFarm.Name = "mnuFarm";
            this.mnuFarm.Text = "Господарство";
            this.mnuFarm.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRefresh,
            this.mnuCultures,
            this.mnuFarmSep,
            this.mnuSwitchUser});
            // 
            // mnuLand
            // 
            this.mnuLand.Name = "mnuLand";
            this.mnuLand.Text = "Земельні ділянки";
            this.mnuLand.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLandRegister,
            this.mnuPassport});
            // 
            // mnuCrops
            // 
            this.mnuCrops.Name = "mnuCrops";
            this.mnuCrops.Text = "Посіви та сівозміна";
            this.mnuCrops.Click += new System.EventHandler(this.mnuCrops_Click);
            // 
            // mnuOperations
            // 
            this.mnuOperations.Name = "mnuOperations";
            this.mnuOperations.Text = "Сільськогосподарські роботи";
            this.mnuOperations.Click += new System.EventHandler(this.mnuOperations_Click);
            // 
            // mnuEquipment
            // 
            this.mnuEquipment.Name = "mnuEquipment";
            this.mnuEquipment.Text = "Техніка";
            this.mnuEquipment.Click += new System.EventHandler(this.mnuEquipment_Click);
            // 
            // mnuWarehouse
            // 
            this.mnuWarehouse.Name = "mnuWarehouse";
            this.mnuWarehouse.Text = "Склад";
            this.mnuWarehouse.Click += new System.EventHandler(this.mnuWarehouse_Click);
            // 
            // mnuHarvest
            // 
            this.mnuHarvest.Name = "mnuHarvest";
            this.mnuHarvest.Text = "Урожай";
            this.mnuHarvest.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHarvestRegister,
            this.mnuShipments});
            // 
            // mnuReports
            // 
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Text = "Звіти";
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCost,
            this.mnuPassportReport});
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "Вихід";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
            // 
            // mnuRefresh
            // 
            this.mnuRefresh.Name = "mnuRefresh";
            this.mnuRefresh.Text = "Оновити зведення";
            this.mnuRefresh.Click += new System.EventHandler(this.mnuRefresh_Click);
            // 
            // mnuCultures
            // 
            this.mnuCultures.Name = "mnuCultures";
            this.mnuCultures.Text = "Довідник культур";
            this.mnuCultures.Click += new System.EventHandler(this.mnuCultures_Click);
            // 
            // mnuFarmSep
            // 
            this.mnuFarmSep.Name = "mnuFarmSep";
            // 
            // mnuSwitchUser
            // 
            this.mnuSwitchUser.Name = "mnuSwitchUser";
            this.mnuSwitchUser.Text = "Змінити користувача";
            this.mnuSwitchUser.Click += new System.EventHandler(this.mnuSwitchUser_Click);
            // 
            // mnuLandRegister
            // 
            this.mnuLandRegister.Name = "mnuLandRegister";
            this.mnuLandRegister.Text = "Реєстр полів і документи";
            this.mnuLandRegister.Click += new System.EventHandler(this.mnuLandRegister_Click);
            // 
            // mnuPassport
            // 
            this.mnuPassport.Name = "mnuPassport";
            this.mnuPassport.Text = "Паспорт поля (Excel)";
            this.mnuPassport.Click += new System.EventHandler(this.mnuPassport_Click);
            // 
            // mnuHarvestRegister
            // 
            this.mnuHarvestRegister.Name = "mnuHarvestRegister";
            this.mnuHarvestRegister.Text = "Облік урожаю";
            this.mnuHarvestRegister.Click += new System.EventHandler(this.mnuHarvestRegister_Click);
            // 
            // mnuShipments
            // 
            this.mnuShipments.Name = "mnuShipments";
            this.mnuShipments.Text = "Покупці та відвантаження";
            this.mnuShipments.Click += new System.EventHandler(this.mnuShipments_Click);
            // 
            // mnuCost
            // 
            this.mnuCost.Name = "mnuCost";
            this.mnuCost.Text = "Собівартість урожаю";
            this.mnuCost.Click += new System.EventHandler(this.mnuCost_Click);
            // 
            // mnuPassportReport
            // 
            this.mnuPassportReport.Name = "mnuPassportReport";
            this.mnuPassportReport.Text = "Паспорт поля (Excel)";
            this.mnuPassportReport.Click += new System.EventHandler(this.mnuPassport_Click);
            // 
            // FarmMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.statusMain);
            this.Controls.Add(this.toolMain);
            this.Controls.Add(this.menuMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.MainMenuStrip = this.menuMain;
            this.Name = "FarmMainForm";
            this.Text = "AgroManager ERP — управління агропідприємством";
            this.Load += new System.EventHandler(this.FarmMainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FarmMainForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.toolMain.ResumeLayout(false);
            this.toolMain.PerformLayout();
            this.statusMain.ResumeLayout(false);
            this.statusMain.PerformLayout();
            this.panelCardLowStock.ResumeLayout(false);
            this.panelCardLowStock.PerformLayout();
            this.panelCardHarvest.ResumeLayout(false);
            this.panelCardHarvest.PerformLayout();
            this.panelCardPlanned.ResumeLayout(false);
            this.panelCardPlanned.PerformLayout();
            this.panelCardEquipment.ResumeLayout(false);
            this.panelCardEquipment.PerformLayout();
            this.panelCardPlots.ResumeLayout(false);
            this.panelCardPlots.PerformLayout();
            this.panelCardArea.ResumeLayout(false);
            this.panelCardArea.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            this.tableSummary.PerformLayout();
            this.panelGap.ResumeLayout(false);
            this.panelGap.PerformLayout();
            this.grpLowStock.ResumeLayout(false);
            this.grpLowStock.PerformLayout();
            this.grpUpcoming.ResumeLayout(false);
            this.grpUpcoming.PerformLayout();
            this.tableLists.ResumeLayout(false);
            this.tableLists.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.TableLayoutPanel tableLists;
        private System.Windows.Forms.GroupBox grpUpcoming;
        private System.Windows.Forms.DataGridView dgvUpcoming;
        private System.Windows.Forms.GroupBox grpLowStock;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.Panel panelGap;
        private System.Windows.Forms.TableLayoutPanel tableSummary;
        private System.Windows.Forms.Panel panelCardArea;
        private System.Windows.Forms.Label lblCardAreaValue;
        private System.Windows.Forms.Label lblCardAreaTitle;
        private System.Windows.Forms.Panel panelCardPlots;
        private System.Windows.Forms.Label lblCardPlotsValue;
        private System.Windows.Forms.Label lblCardPlotsTitle;
        private System.Windows.Forms.Panel panelCardEquipment;
        private System.Windows.Forms.Label lblCardEquipmentValue;
        private System.Windows.Forms.Label lblCardEquipmentTitle;
        private System.Windows.Forms.Panel panelCardPlanned;
        private System.Windows.Forms.Label lblCardPlannedValue;
        private System.Windows.Forms.Label lblCardPlannedTitle;
        private System.Windows.Forms.Panel panelCardHarvest;
        private System.Windows.Forms.Label lblCardHarvestValue;
        private System.Windows.Forms.Label lblCardHarvestTitle;
        private System.Windows.Forms.Panel panelCardLowStock;
        private System.Windows.Forms.Label lblCardLowStockValue;
        private System.Windows.Forms.Label lblCardLowStockTitle;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.StatusStrip statusMain;
        private System.Windows.Forms.ToolStripStatusLabel slUser;
        private System.Windows.Forms.ToolStripStatusLabel slRole;
        private System.Windows.Forms.ToolStripStatusLabel slDatabase;
        private System.Windows.Forms.ToolStripStatusLabel slYear;
        private System.Windows.Forms.ToolStripStatusLabel slDate;
        private System.Windows.Forms.ToolStrip toolMain;
        private System.Windows.Forms.ToolStripButton tsbPlots;
        private System.Windows.Forms.ToolStripButton tsbCrops;
        private System.Windows.Forms.ToolStripButton tsbOperations;
        private System.Windows.Forms.ToolStripButton tsbWarehouse;
        private System.Windows.Forms.ToolStripButton tsbHarvest;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.ToolStripSeparator tsSeparator;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem mnuFarm;
        private System.Windows.Forms.ToolStripMenuItem mnuLand;
        private System.Windows.Forms.ToolStripMenuItem mnuCrops;
        private System.Windows.Forms.ToolStripMenuItem mnuOperations;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipment;
        private System.Windows.Forms.ToolStripMenuItem mnuWarehouse;
        private System.Windows.Forms.ToolStripMenuItem mnuHarvest;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuCultures;
        private System.Windows.Forms.ToolStripSeparator mnuFarmSep;
        private System.Windows.Forms.ToolStripMenuItem mnuSwitchUser;
        private System.Windows.Forms.ToolStripMenuItem mnuLandRegister;
        private System.Windows.Forms.ToolStripMenuItem mnuPassport;
        private System.Windows.Forms.ToolStripMenuItem mnuHarvestRegister;
        private System.Windows.Forms.ToolStripMenuItem mnuShipments;
        private System.Windows.Forms.ToolStripMenuItem mnuCost;
        private System.Windows.Forms.ToolStripMenuItem mnuPassportReport;
    }
}
