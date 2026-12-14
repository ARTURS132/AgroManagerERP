namespace AgroManagerERP.Forms
{
    partial class FieldOperationsForm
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
            this.tabOperations = new System.Windows.Forms.TabControl();
            this.tabWorks = new System.Windows.Forms.TabPage();
            this.dgvOperations = new System.Windows.Forms.DataGridView();
            this.grpOperation = new System.Windows.Forms.GroupBox();
            this.lblOpPlot = new System.Windows.Forms.Label();
            this.cbOpPlot = new System.Windows.Forms.ComboBox();
            this.lblOpSeason = new System.Windows.Forms.Label();
            this.cbOpSeason = new System.Windows.Forms.ComboBox();
            this.lblOpYear = new System.Windows.Forms.Label();
            this.numOpYear = new System.Windows.Forms.NumericUpDown();
            this.lblOpType = new System.Windows.Forms.Label();
            this.cbOpType = new System.Windows.Forms.ComboBox();
            this.lblOpEquipment = new System.Windows.Forms.Label();
            this.cbOpEquipment = new System.Windows.Forms.ComboBox();
            this.lblOpStart = new System.Windows.Forms.Label();
            this.dtpOpStart = new System.Windows.Forms.DateTimePicker();
            this.lblOpEnd = new System.Windows.Forms.Label();
            this.dtpOpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblWorkedArea = new System.Windows.Forms.Label();
            this.numWorkedArea = new System.Windows.Forms.NumericUpDown();
            this.lblOpStatus = new System.Windows.Forms.Label();
            this.cbOpStatus = new System.Windows.Forms.ComboBox();
            this.lblMachineCost = new System.Windows.Forms.Label();
            this.numMachineCost = new System.Windows.Forms.NumericUpDown();
            this.lblOtherCost = new System.Windows.Forms.Label();
            this.numOtherCost = new System.Windows.Forms.NumericUpDown();
            this.lblOpNotes = new System.Windows.Forms.Label();
            this.txtOpNotes = new System.Windows.Forms.TextBox();
            this.lblOpInfo = new System.Windows.Forms.Label();
            this.btnNewOp = new System.Windows.Forms.Button();
            this.btnSaveOp = new System.Windows.Forms.Button();
            this.btnDeleteOp = new System.Windows.Forms.Button();
            this.btnCompleteOp = new System.Windows.Forms.Button();
            this.btnOpMaterials = new System.Windows.Forms.Button();
            this.panelOpFilter = new System.Windows.Forms.Panel();
            this.lblOpFilterYear = new System.Windows.Forms.Label();
            this.numOpFilterYear = new System.Windows.Forms.NumericUpDown();
            this.chkOpAllYears = new System.Windows.Forms.CheckBox();
            this.lblOpFilterStatus = new System.Windows.Forms.Label();
            this.cbOpFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblOpFilterPlot = new System.Windows.Forms.Label();
            this.cbOpFilterPlot = new System.Windows.Forms.ComboBox();
            this.tabOpMaterials = new System.Windows.Forms.TabPage();
            this.dgvOpSupplies = new System.Windows.Forms.DataGridView();
            this.grpOpSupply = new System.Windows.Forms.GroupBox();
            this.lblOpSupply = new System.Windows.Forms.Label();
            this.cbOpSupply = new System.Windows.Forms.ComboBox();
            this.lblOpSupplyQty = new System.Windows.Forms.Label();
            this.numOpSupplyQty = new System.Windows.Forms.NumericUpDown();
            this.lblOpSupplyUnit = new System.Windows.Forms.Label();
            this.btnAddOpSupply = new System.Windows.Forms.Button();
            this.btnRemoveOpSupply = new System.Windows.Forms.Button();
            this.btnCheckStock = new System.Windows.Forms.Button();
            this.btnCompleteFromMaterials = new System.Windows.Forms.Button();
            this.lblStockCheck = new System.Windows.Forms.Label();
            this.lblOpSelected = new System.Windows.Forms.Label();
            this.tabCalculator = new System.Windows.Forms.TabPage();
            this.grpCalcResult = new System.Windows.Forms.GroupBox();
            this.tableCalcResult = new System.Windows.Forms.TableLayoutPanel();
            this.lblCalcHeadName = new System.Windows.Forms.Label();
            this.lblCalcHeadQty = new System.Windows.Forms.Label();
            this.lblCalcHeadCost = new System.Windows.Forms.Label();
            this.lblCalcSeedName = new System.Windows.Forms.Label();
            this.lblCalcSeedQty = new System.Windows.Forms.Label();
            this.lblCalcSeedCost = new System.Windows.Forms.Label();
            this.lblCalcFertName = new System.Windows.Forms.Label();
            this.lblCalcFertQty = new System.Windows.Forms.Label();
            this.lblCalcFertCost = new System.Windows.Forms.Label();
            this.lblCalcFuelName = new System.Windows.Forms.Label();
            this.lblCalcFuelQty = new System.Windows.Forms.Label();
            this.lblCalcFuelCost = new System.Windows.Forms.Label();
            this.lblCalcMachineName = new System.Windows.Forms.Label();
            this.lblCalcMachineQty = new System.Windows.Forms.Label();
            this.lblCalcMachineCost = new System.Windows.Forms.Label();
            this.lblCalcOtherName = new System.Windows.Forms.Label();
            this.lblCalcOtherQty = new System.Windows.Forms.Label();
            this.lblCalcOtherCost = new System.Windows.Forms.Label();
            this.lblCalcTotalName = new System.Windows.Forms.Label();
            this.lblCalcTotalQty = new System.Windows.Forms.Label();
            this.lblCalcTotalCost = new System.Windows.Forms.Label();
            this.lblCalcStock = new System.Windows.Forms.Label();
            this.lblCalcFormula = new System.Windows.Forms.Label();
            this.btnCalcCheckStock = new System.Windows.Forms.Button();
            this.btnCalcApply = new System.Windows.Forms.Button();
            this.grpCalcInput = new System.Windows.Forms.GroupBox();
            this.lblCalcPlot = new System.Windows.Forms.Label();
            this.cbCalcPlot = new System.Windows.Forms.ComboBox();
            this.lblCalcOpType = new System.Windows.Forms.Label();
            this.cbCalcOpType = new System.Windows.Forms.ComboBox();
            this.lblCalcCrop = new System.Windows.Forms.Label();
            this.cbCalcCrop = new System.Windows.Forms.ComboBox();
            this.lblCalcEquipment = new System.Windows.Forms.Label();
            this.cbCalcEquipment = new System.Windows.Forms.ComboBox();
            this.lblCalcSeed = new System.Windows.Forms.Label();
            this.cbCalcSeed = new System.Windows.Forms.ComboBox();
            this.lblCalcFert = new System.Windows.Forms.Label();
            this.cbCalcFert = new System.Windows.Forms.ComboBox();
            this.lblCalcFuel = new System.Windows.Forms.Label();
            this.cbCalcFuel = new System.Windows.Forms.ComboBox();
            this.lblCalcArea = new System.Windows.Forms.Label();
            this.numCalcArea = new System.Windows.Forms.NumericUpDown();
            this.lblCalcSeedRate = new System.Windows.Forms.Label();
            this.numCalcSeedRate = new System.Windows.Forms.NumericUpDown();
            this.lblCalcFertRate = new System.Windows.Forms.Label();
            this.numCalcFertRate = new System.Windows.Forms.NumericUpDown();
            this.lblCalcFuelRate = new System.Windows.Forms.Label();
            this.numCalcFuelRate = new System.Windows.Forms.NumericUpDown();
            this.lblCalcTariff = new System.Windows.Forms.Label();
            this.numCalcTariff = new System.Windows.Forms.NumericUpDown();
            this.lblCalcOther = new System.Windows.Forms.Label();
            this.numCalcOther = new System.Windows.Forms.NumericUpDown();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabOperations.SuspendLayout();
            this.tabWorks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).BeginInit();
            this.grpOperation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOpYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWorkedArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMachineCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOtherCost)).BeginInit();
            this.panelOpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOpFilterYear)).BeginInit();
            this.tabOpMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpSupplies)).BeginInit();
            this.grpOpSupply.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOpSupplyQty)).BeginInit();
            this.tabCalculator.SuspendLayout();
            this.grpCalcResult.SuspendLayout();
            this.tableCalcResult.SuspendLayout();
            this.grpCalcInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcSeedRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcFertRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcFuelRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcTariff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcOther)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabOperations
            // 
            this.tabOperations.Controls.Add(this.tabWorks);
            this.tabOperations.Controls.Add(this.tabOpMaterials);
            this.tabOperations.Controls.Add(this.tabCalculator);
            this.tabOperations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabOperations.Name = "tabOperations";
            this.tabOperations.TabIndex = 0;
            this.tabOperations.SelectedIndexChanged += new System.EventHandler(this.tabOperations_SelectedIndexChanged);
            // 
            // tabWorks
            // 
            this.tabWorks.Controls.Add(this.dgvOperations);
            this.tabWorks.Controls.Add(this.grpOperation);
            this.tabWorks.Controls.Add(this.panelOpFilter);
            this.tabWorks.Text = "Роботи";
            this.tabWorks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabWorks.Padding = new System.Windows.Forms.Padding(6);
            this.tabWorks.Name = "tabWorks";
            this.tabWorks.TabIndex = 0;
            // 
            // dgvOperations
            // 
            this.dgvOperations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOperations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOperations.Name = "dgvOperations";
            this.dgvOperations.TabIndex = 0;
            this.dgvOperations.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOperations_CellClick);
            this.dgvOperations.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvOperations_DataBindingComplete);
            // 
            // grpOperation
            // 
            this.grpOperation.Controls.Add(this.lblOpPlot);
            this.grpOperation.Controls.Add(this.cbOpPlot);
            this.grpOperation.Controls.Add(this.lblOpSeason);
            this.grpOperation.Controls.Add(this.cbOpSeason);
            this.grpOperation.Controls.Add(this.lblOpYear);
            this.grpOperation.Controls.Add(this.numOpYear);
            this.grpOperation.Controls.Add(this.lblOpType);
            this.grpOperation.Controls.Add(this.cbOpType);
            this.grpOperation.Controls.Add(this.lblOpEquipment);
            this.grpOperation.Controls.Add(this.cbOpEquipment);
            this.grpOperation.Controls.Add(this.lblOpStart);
            this.grpOperation.Controls.Add(this.dtpOpStart);
            this.grpOperation.Controls.Add(this.lblOpEnd);
            this.grpOperation.Controls.Add(this.dtpOpEnd);
            this.grpOperation.Controls.Add(this.lblWorkedArea);
            this.grpOperation.Controls.Add(this.numWorkedArea);
            this.grpOperation.Controls.Add(this.lblOpStatus);
            this.grpOperation.Controls.Add(this.cbOpStatus);
            this.grpOperation.Controls.Add(this.lblMachineCost);
            this.grpOperation.Controls.Add(this.numMachineCost);
            this.grpOperation.Controls.Add(this.lblOtherCost);
            this.grpOperation.Controls.Add(this.numOtherCost);
            this.grpOperation.Controls.Add(this.lblOpNotes);
            this.grpOperation.Controls.Add(this.txtOpNotes);
            this.grpOperation.Controls.Add(this.lblOpInfo);
            this.grpOperation.Controls.Add(this.btnNewOp);
            this.grpOperation.Controls.Add(this.btnSaveOp);
            this.grpOperation.Controls.Add(this.btnDeleteOp);
            this.grpOperation.Controls.Add(this.btnCompleteOp);
            this.grpOperation.Controls.Add(this.btnOpMaterials);
            this.grpOperation.Text = "Робота";
            this.grpOperation.Padding = new System.Windows.Forms.Padding(8);
            this.grpOperation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpOperation.Size = new System.Drawing.Size(1170, 245);
            this.grpOperation.Name = "grpOperation";
            this.grpOperation.TabIndex = 1;
            // 
            // lblOpPlot
            // 
            this.lblOpPlot.AutoSize = true;
            this.lblOpPlot.Location = new System.Drawing.Point(15, 22);
            this.lblOpPlot.Text = "Земельна ділянка *";
            this.lblOpPlot.Name = "lblOpPlot";
            this.lblOpPlot.TabIndex = 0;
            // 
            // cbOpPlot
            // 
            this.cbOpPlot.Location = new System.Drawing.Point(15, 42);
            this.cbOpPlot.Size = new System.Drawing.Size(260, 25);
            this.cbOpPlot.FormattingEnabled = true;
            this.cbOpPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpPlot.Name = "cbOpPlot";
            this.cbOpPlot.TabIndex = 1;
            this.cbOpPlot.SelectedIndexChanged += new System.EventHandler(this.cbOpPlot_SelectedIndexChanged);
            // 
            // lblOpSeason
            // 
            this.lblOpSeason.AutoSize = true;
            this.lblOpSeason.Location = new System.Drawing.Point(290, 22);
            this.lblOpSeason.Text = "Пов'язаний посів";
            this.lblOpSeason.Name = "lblOpSeason";
            this.lblOpSeason.TabIndex = 2;
            // 
            // cbOpSeason
            // 
            this.cbOpSeason.Location = new System.Drawing.Point(290, 42);
            this.cbOpSeason.Size = new System.Drawing.Size(260, 25);
            this.cbOpSeason.FormattingEnabled = true;
            this.cbOpSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpSeason.Name = "cbOpSeason";
            this.cbOpSeason.TabIndex = 3;
            // 
            // lblOpYear
            // 
            this.lblOpYear.AutoSize = true;
            this.lblOpYear.Location = new System.Drawing.Point(565, 22);
            this.lblOpYear.Text = "Рік *";
            this.lblOpYear.Name = "lblOpYear";
            this.lblOpYear.TabIndex = 4;
            // 
            // numOpYear
            // 
            this.numOpYear.Location = new System.Drawing.Point(565, 42);
            this.numOpYear.Size = new System.Drawing.Size(80, 25);
            this.numOpYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOpYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numOpYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numOpYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numOpYear.Value = new decimal(new int[] {2027, 0, 0, 0});
            this.numOpYear.Name = "numOpYear";
            this.numOpYear.TabIndex = 5;
            // 
            // lblOpType
            // 
            this.lblOpType.AutoSize = true;
            this.lblOpType.Location = new System.Drawing.Point(660, 22);
            this.lblOpType.Text = "Вид роботи *";
            this.lblOpType.Name = "lblOpType";
            this.lblOpType.TabIndex = 6;
            // 
            // cbOpType
            // 
            this.cbOpType.Location = new System.Drawing.Point(660, 42);
            this.cbOpType.Size = new System.Drawing.Size(200, 25);
            this.cbOpType.FormattingEnabled = true;
            this.cbOpType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpType.Name = "cbOpType";
            this.cbOpType.TabIndex = 7;
            this.cbOpType.Items.AddRange(new object[] {
            "Оранка",
            "Культивація",
            "Посів",
            "Внесення добрив",
            "Обприскування",
            "Збирання врожаю"});
            // 
            // lblOpEquipment
            // 
            this.lblOpEquipment.AutoSize = true;
            this.lblOpEquipment.Location = new System.Drawing.Point(15, 74);
            this.lblOpEquipment.Text = "Техніка";
            this.lblOpEquipment.Name = "lblOpEquipment";
            this.lblOpEquipment.TabIndex = 8;
            // 
            // cbOpEquipment
            // 
            this.cbOpEquipment.Location = new System.Drawing.Point(15, 94);
            this.cbOpEquipment.Size = new System.Drawing.Size(260, 25);
            this.cbOpEquipment.FormattingEnabled = true;
            this.cbOpEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpEquipment.Name = "cbOpEquipment";
            this.cbOpEquipment.TabIndex = 9;
            this.cbOpEquipment.SelectedIndexChanged += new System.EventHandler(this.MachineCost_Changed);
            // 
            // lblOpStart
            // 
            this.lblOpStart.AutoSize = true;
            this.lblOpStart.Location = new System.Drawing.Point(290, 74);
            this.lblOpStart.Text = "Дата початку *";
            this.lblOpStart.Name = "lblOpStart";
            this.lblOpStart.TabIndex = 10;
            // 
            // dtpOpStart
            // 
            this.dtpOpStart.Location = new System.Drawing.Point(290, 94);
            this.dtpOpStart.Size = new System.Drawing.Size(125, 25);
            this.dtpOpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOpStart.Name = "dtpOpStart";
            this.dtpOpStart.TabIndex = 11;
            // 
            // lblOpEnd
            // 
            this.lblOpEnd.AutoSize = true;
            this.lblOpEnd.Location = new System.Drawing.Point(425, 74);
            this.lblOpEnd.Text = "Дата завершення *";
            this.lblOpEnd.Name = "lblOpEnd";
            this.lblOpEnd.TabIndex = 12;
            // 
            // dtpOpEnd
            // 
            this.dtpOpEnd.Location = new System.Drawing.Point(425, 94);
            this.dtpOpEnd.Size = new System.Drawing.Size(125, 25);
            this.dtpOpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOpEnd.Name = "dtpOpEnd";
            this.dtpOpEnd.TabIndex = 13;
            // 
            // lblWorkedArea
            // 
            this.lblWorkedArea.AutoSize = true;
            this.lblWorkedArea.Location = new System.Drawing.Point(565, 74);
            this.lblWorkedArea.Text = "Площа, га *";
            this.lblWorkedArea.Name = "lblWorkedArea";
            this.lblWorkedArea.TabIndex = 14;
            // 
            // numWorkedArea
            // 
            this.numWorkedArea.Location = new System.Drawing.Point(565, 94);
            this.numWorkedArea.Size = new System.Drawing.Size(110, 25);
            this.numWorkedArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numWorkedArea.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numWorkedArea.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numWorkedArea.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numWorkedArea.DecimalPlaces = 2;
            this.numWorkedArea.ThousandsSeparator = true;
            this.numWorkedArea.Name = "numWorkedArea";
            this.numWorkedArea.TabIndex = 15;
            this.numWorkedArea.ValueChanged += new System.EventHandler(this.MachineCost_Changed);
            // 
            // lblOpStatus
            // 
            this.lblOpStatus.AutoSize = true;
            this.lblOpStatus.Location = new System.Drawing.Point(690, 74);
            this.lblOpStatus.Text = "Статус *";
            this.lblOpStatus.Name = "lblOpStatus";
            this.lblOpStatus.TabIndex = 16;
            // 
            // cbOpStatus
            // 
            this.cbOpStatus.Location = new System.Drawing.Point(690, 94);
            this.cbOpStatus.Size = new System.Drawing.Size(170, 25);
            this.cbOpStatus.FormattingEnabled = true;
            this.cbOpStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpStatus.Name = "cbOpStatus";
            this.cbOpStatus.TabIndex = 17;
            this.cbOpStatus.Items.AddRange(new object[] {
            "Заплановано",
            "Виконується",
            "Скасовано"});
            // 
            // lblMachineCost
            // 
            this.lblMachineCost.AutoSize = true;
            this.lblMachineCost.Location = new System.Drawing.Point(15, 126);
            this.lblMachineCost.Text = "Витрати на техніку, грн";
            this.lblMachineCost.Name = "lblMachineCost";
            this.lblMachineCost.TabIndex = 18;
            // 
            // numMachineCost
            // 
            this.numMachineCost.Location = new System.Drawing.Point(15, 146);
            this.numMachineCost.Size = new System.Drawing.Size(150, 25);
            this.numMachineCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMachineCost.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMachineCost.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numMachineCost.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMachineCost.DecimalPlaces = 2;
            this.numMachineCost.ThousandsSeparator = true;
            this.numMachineCost.ReadOnly = true;
            this.numMachineCost.Name = "numMachineCost";
            this.numMachineCost.TabIndex = 19;
            // 
            // lblOtherCost
            // 
            this.lblOtherCost.AutoSize = true;
            this.lblOtherCost.Location = new System.Drawing.Point(180, 126);
            this.lblOtherCost.Text = "Інші витрати, грн";
            this.lblOtherCost.Name = "lblOtherCost";
            this.lblOtherCost.TabIndex = 20;
            // 
            // numOtherCost
            // 
            this.numOtherCost.Location = new System.Drawing.Point(180, 146);
            this.numOtherCost.Size = new System.Drawing.Size(150, 25);
            this.numOtherCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOtherCost.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numOtherCost.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numOtherCost.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numOtherCost.DecimalPlaces = 2;
            this.numOtherCost.ThousandsSeparator = true;
            this.numOtherCost.Name = "numOtherCost";
            this.numOtherCost.TabIndex = 21;
            // 
            // lblOpNotes
            // 
            this.lblOpNotes.AutoSize = true;
            this.lblOpNotes.Location = new System.Drawing.Point(345, 126);
            this.lblOpNotes.Text = "Примітки";
            this.lblOpNotes.Name = "lblOpNotes";
            this.lblOpNotes.TabIndex = 22;
            // 
            // txtOpNotes
            // 
            this.txtOpNotes.Location = new System.Drawing.Point(345, 146);
            this.txtOpNotes.Size = new System.Drawing.Size(515, 25);
            this.txtOpNotes.Name = "txtOpNotes";
            this.txtOpNotes.TabIndex = 23;
            // 
            // lblOpInfo
            // 
            this.lblOpInfo.AutoSize = false;
            this.lblOpInfo.Location = new System.Drawing.Point(15, 180);
            this.lblOpInfo.Size = new System.Drawing.Size(845, 44);
            this.lblOpInfo.Text = "";
            this.lblOpInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblOpInfo.Name = "lblOpInfo";
            this.lblOpInfo.TabIndex = 24;
            // 
            // btnNewOp
            // 
            this.btnNewOp.Location = new System.Drawing.Point(885, 26);
            this.btnNewOp.Size = new System.Drawing.Size(250, 32);
            this.btnNewOp.Text = "Нова робота";
            this.btnNewOp.UseVisualStyleBackColor = true;
            this.btnNewOp.Name = "btnNewOp";
            this.btnNewOp.TabIndex = 25;
            this.btnNewOp.Click += new System.EventHandler(this.btnNewOp_Click);
            // 
            // btnSaveOp
            // 
            this.btnSaveOp.Location = new System.Drawing.Point(885, 62);
            this.btnSaveOp.Size = new System.Drawing.Size(250, 32);
            this.btnSaveOp.Text = "Зберегти";
            this.btnSaveOp.UseVisualStyleBackColor = true;
            this.btnSaveOp.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveOp.Name = "btnSaveOp";
            this.btnSaveOp.TabIndex = 26;
            this.btnSaveOp.Click += new System.EventHandler(this.btnSaveOp_Click);
            // 
            // btnDeleteOp
            // 
            this.btnDeleteOp.Location = new System.Drawing.Point(885, 98);
            this.btnDeleteOp.Size = new System.Drawing.Size(250, 32);
            this.btnDeleteOp.Text = "Видалити";
            this.btnDeleteOp.UseVisualStyleBackColor = true;
            this.btnDeleteOp.Name = "btnDeleteOp";
            this.btnDeleteOp.TabIndex = 27;
            this.btnDeleteOp.Click += new System.EventHandler(this.btnDeleteOp_Click);
            // 
            // btnCompleteOp
            // 
            this.btnCompleteOp.Location = new System.Drawing.Point(885, 134);
            this.btnCompleteOp.Size = new System.Drawing.Size(250, 32);
            this.btnCompleteOp.Text = "Підтвердити виконання";
            this.btnCompleteOp.UseVisualStyleBackColor = true;
            this.btnCompleteOp.Name = "btnCompleteOp";
            this.btnCompleteOp.TabIndex = 28;
            this.btnCompleteOp.Click += new System.EventHandler(this.btnCompleteOp_Click);
            // 
            // btnOpMaterials
            // 
            this.btnOpMaterials.Location = new System.Drawing.Point(885, 170);
            this.btnOpMaterials.Size = new System.Drawing.Size(250, 32);
            this.btnOpMaterials.Text = "Матеріали роботи →";
            this.btnOpMaterials.UseVisualStyleBackColor = true;
            this.btnOpMaterials.Name = "btnOpMaterials";
            this.btnOpMaterials.TabIndex = 29;
            this.btnOpMaterials.Click += new System.EventHandler(this.btnOpMaterials_Click);
            // 
            // panelOpFilter
            // 
            this.panelOpFilter.Controls.Add(this.lblOpFilterYear);
            this.panelOpFilter.Controls.Add(this.numOpFilterYear);
            this.panelOpFilter.Controls.Add(this.chkOpAllYears);
            this.panelOpFilter.Controls.Add(this.lblOpFilterStatus);
            this.panelOpFilter.Controls.Add(this.cbOpFilterStatus);
            this.panelOpFilter.Controls.Add(this.lblOpFilterPlot);
            this.panelOpFilter.Controls.Add(this.cbOpFilterPlot);
            this.panelOpFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOpFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelOpFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelOpFilter.Name = "panelOpFilter";
            this.panelOpFilter.TabIndex = 2;
            // 
            // lblOpFilterYear
            // 
            this.lblOpFilterYear.AutoSize = true;
            this.lblOpFilterYear.Location = new System.Drawing.Point(4, 12);
            this.lblOpFilterYear.Text = "Рік:";
            this.lblOpFilterYear.Name = "lblOpFilterYear";
            this.lblOpFilterYear.TabIndex = 0;
            // 
            // numOpFilterYear
            // 
            this.numOpFilterYear.Location = new System.Drawing.Point(40, 8);
            this.numOpFilterYear.Size = new System.Drawing.Size(80, 25);
            this.numOpFilterYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOpFilterYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numOpFilterYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numOpFilterYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numOpFilterYear.Value = new decimal(new int[] {2026, 0, 0, 0});
            this.numOpFilterYear.Name = "numOpFilterYear";
            this.numOpFilterYear.TabIndex = 1;
            this.numOpFilterYear.ValueChanged += new System.EventHandler(this.OpFilter_Changed);
            // 
            // chkOpAllYears
            // 
            this.chkOpAllYears.AutoSize = true;
            this.chkOpAllYears.Location = new System.Drawing.Point(130, 10);
            this.chkOpAllYears.Text = "усі";
            this.chkOpAllYears.UseVisualStyleBackColor = true;
            this.chkOpAllYears.Name = "chkOpAllYears";
            this.chkOpAllYears.TabIndex = 2;
            this.chkOpAllYears.CheckedChanged += new System.EventHandler(this.OpFilter_Changed);
            // 
            // lblOpFilterStatus
            // 
            this.lblOpFilterStatus.AutoSize = true;
            this.lblOpFilterStatus.Location = new System.Drawing.Point(190, 12);
            this.lblOpFilterStatus.Text = "Статус:";
            this.lblOpFilterStatus.Name = "lblOpFilterStatus";
            this.lblOpFilterStatus.TabIndex = 3;
            // 
            // cbOpFilterStatus
            // 
            this.cbOpFilterStatus.Location = new System.Drawing.Point(245, 8);
            this.cbOpFilterStatus.Size = new System.Drawing.Size(160, 25);
            this.cbOpFilterStatus.FormattingEnabled = true;
            this.cbOpFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpFilterStatus.Name = "cbOpFilterStatus";
            this.cbOpFilterStatus.TabIndex = 4;
            this.cbOpFilterStatus.Items.AddRange(new object[] {
            "Усі статуси",
            "Заплановано",
            "Виконується",
            "Завершено",
            "Скасовано"});
            this.cbOpFilterStatus.SelectedIndexChanged += new System.EventHandler(this.OpFilter_Changed);
            // 
            // lblOpFilterPlot
            // 
            this.lblOpFilterPlot.AutoSize = true;
            this.lblOpFilterPlot.Location = new System.Drawing.Point(425, 12);
            this.lblOpFilterPlot.Text = "Поле:";
            this.lblOpFilterPlot.Name = "lblOpFilterPlot";
            this.lblOpFilterPlot.TabIndex = 5;
            // 
            // cbOpFilterPlot
            // 
            this.cbOpFilterPlot.Location = new System.Drawing.Point(470, 8);
            this.cbOpFilterPlot.Size = new System.Drawing.Size(300, 25);
            this.cbOpFilterPlot.FormattingEnabled = true;
            this.cbOpFilterPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpFilterPlot.Name = "cbOpFilterPlot";
            this.cbOpFilterPlot.TabIndex = 6;
            this.cbOpFilterPlot.SelectedIndexChanged += new System.EventHandler(this.OpFilter_Changed);
            // 
            // tabOpMaterials
            // 
            this.tabOpMaterials.Controls.Add(this.dgvOpSupplies);
            this.tabOpMaterials.Controls.Add(this.grpOpSupply);
            this.tabOpMaterials.Controls.Add(this.lblOpSelected);
            this.tabOpMaterials.Text = "Матеріали роботи";
            this.tabOpMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabOpMaterials.Padding = new System.Windows.Forms.Padding(6);
            this.tabOpMaterials.Name = "tabOpMaterials";
            this.tabOpMaterials.TabIndex = 1;
            // 
            // dgvOpSupplies
            // 
            this.dgvOpSupplies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpSupplies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpSupplies.Name = "dgvOpSupplies";
            this.dgvOpSupplies.TabIndex = 0;
            this.dgvOpSupplies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpSupplies_CellClick);
            this.dgvOpSupplies.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvOpSupplies_DataBindingComplete);
            // 
            // grpOpSupply
            // 
            this.grpOpSupply.Controls.Add(this.lblOpSupply);
            this.grpOpSupply.Controls.Add(this.cbOpSupply);
            this.grpOpSupply.Controls.Add(this.lblOpSupplyQty);
            this.grpOpSupply.Controls.Add(this.numOpSupplyQty);
            this.grpOpSupply.Controls.Add(this.lblOpSupplyUnit);
            this.grpOpSupply.Controls.Add(this.btnAddOpSupply);
            this.grpOpSupply.Controls.Add(this.btnRemoveOpSupply);
            this.grpOpSupply.Controls.Add(this.btnCheckStock);
            this.grpOpSupply.Controls.Add(this.btnCompleteFromMaterials);
            this.grpOpSupply.Controls.Add(this.lblStockCheck);
            this.grpOpSupply.Text = "Матеріал для виконання роботи";
            this.grpOpSupply.Padding = new System.Windows.Forms.Padding(8);
            this.grpOpSupply.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpOpSupply.Size = new System.Drawing.Size(1170, 130);
            this.grpOpSupply.Name = "grpOpSupply";
            this.grpOpSupply.TabIndex = 1;
            // 
            // lblOpSupply
            // 
            this.lblOpSupply.AutoSize = true;
            this.lblOpSupply.Location = new System.Drawing.Point(15, 22);
            this.lblOpSupply.Text = "Матеріал *";
            this.lblOpSupply.Name = "lblOpSupply";
            this.lblOpSupply.TabIndex = 0;
            // 
            // cbOpSupply
            // 
            this.cbOpSupply.Location = new System.Drawing.Point(15, 42);
            this.cbOpSupply.Size = new System.Drawing.Size(330, 25);
            this.cbOpSupply.FormattingEnabled = true;
            this.cbOpSupply.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOpSupply.Name = "cbOpSupply";
            this.cbOpSupply.TabIndex = 1;
            this.cbOpSupply.SelectedIndexChanged += new System.EventHandler(this.cbOpSupply_SelectedIndexChanged);
            // 
            // lblOpSupplyQty
            // 
            this.lblOpSupplyQty.AutoSize = true;
            this.lblOpSupplyQty.Location = new System.Drawing.Point(360, 22);
            this.lblOpSupplyQty.Text = "Кількість *";
            this.lblOpSupplyQty.Name = "lblOpSupplyQty";
            this.lblOpSupplyQty.TabIndex = 2;
            // 
            // numOpSupplyQty
            // 
            this.numOpSupplyQty.Location = new System.Drawing.Point(360, 42);
            this.numOpSupplyQty.Size = new System.Drawing.Size(130, 25);
            this.numOpSupplyQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numOpSupplyQty.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numOpSupplyQty.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.numOpSupplyQty.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numOpSupplyQty.DecimalPlaces = 3;
            this.numOpSupplyQty.ThousandsSeparator = true;
            this.numOpSupplyQty.Name = "numOpSupplyQty";
            this.numOpSupplyQty.TabIndex = 3;
            // 
            // lblOpSupplyUnit
            // 
            this.lblOpSupplyUnit.AutoSize = false;
            this.lblOpSupplyUnit.Location = new System.Drawing.Point(500, 45);
            this.lblOpSupplyUnit.Size = new System.Drawing.Size(60, 22);
            this.lblOpSupplyUnit.Text = "";
            this.lblOpSupplyUnit.Name = "lblOpSupplyUnit";
            this.lblOpSupplyUnit.TabIndex = 4;
            // 
            // btnAddOpSupply
            // 
            this.btnAddOpSupply.Location = new System.Drawing.Point(570, 40);
            this.btnAddOpSupply.Size = new System.Drawing.Size(150, 30);
            this.btnAddOpSupply.Text = "Додати / змінити";
            this.btnAddOpSupply.UseVisualStyleBackColor = true;
            this.btnAddOpSupply.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddOpSupply.Name = "btnAddOpSupply";
            this.btnAddOpSupply.TabIndex = 5;
            this.btnAddOpSupply.Click += new System.EventHandler(this.btnAddOpSupply_Click);
            // 
            // btnRemoveOpSupply
            // 
            this.btnRemoveOpSupply.Location = new System.Drawing.Point(730, 40);
            this.btnRemoveOpSupply.Size = new System.Drawing.Size(120, 30);
            this.btnRemoveOpSupply.Text = "Видалити";
            this.btnRemoveOpSupply.UseVisualStyleBackColor = true;
            this.btnRemoveOpSupply.Name = "btnRemoveOpSupply";
            this.btnRemoveOpSupply.TabIndex = 6;
            this.btnRemoveOpSupply.Click += new System.EventHandler(this.btnRemoveOpSupply_Click);
            // 
            // btnCheckStock
            // 
            this.btnCheckStock.Location = new System.Drawing.Point(860, 40);
            this.btnCheckStock.Size = new System.Drawing.Size(180, 30);
            this.btnCheckStock.Text = "Перевірити наявність";
            this.btnCheckStock.UseVisualStyleBackColor = true;
            this.btnCheckStock.Name = "btnCheckStock";
            this.btnCheckStock.TabIndex = 7;
            this.btnCheckStock.Click += new System.EventHandler(this.btnCheckStock_Click);
            // 
            // btnCompleteFromMaterials
            // 
            this.btnCompleteFromMaterials.Location = new System.Drawing.Point(570, 80);
            this.btnCompleteFromMaterials.Size = new System.Drawing.Size(470, 30);
            this.btnCompleteFromMaterials.Text = "Підтвердити виконання і списати матеріали";
            this.btnCompleteFromMaterials.UseVisualStyleBackColor = true;
            this.btnCompleteFromMaterials.Name = "btnCompleteFromMaterials";
            this.btnCompleteFromMaterials.TabIndex = 8;
            this.btnCompleteFromMaterials.Click += new System.EventHandler(this.btnCompleteOp_Click);
            // 
            // lblStockCheck
            // 
            this.lblStockCheck.AutoSize = false;
            this.lblStockCheck.Location = new System.Drawing.Point(15, 76);
            this.lblStockCheck.Size = new System.Drawing.Size(545, 44);
            this.lblStockCheck.Text = "";
            this.lblStockCheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblStockCheck.Name = "lblStockCheck";
            this.lblStockCheck.TabIndex = 9;
            // 
            // lblOpSelected
            // 
            this.lblOpSelected.AutoSize = false;
            this.lblOpSelected.Location = new System.Drawing.Point(0, 0);
            this.lblOpSelected.Size = new System.Drawing.Size(1100, 34);
            this.lblOpSelected.Text = "Робота не вибрана";
            this.lblOpSelected.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOpSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOpSelected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblOpSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOpSelected.Name = "lblOpSelected";
            this.lblOpSelected.TabIndex = 2;
            // 
            // tabCalculator
            // 
            this.tabCalculator.Controls.Add(this.grpCalcResult);
            this.tabCalculator.Controls.Add(this.grpCalcInput);
            this.tabCalculator.Text = "Калькулятор витрат";
            this.tabCalculator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabCalculator.Padding = new System.Windows.Forms.Padding(6);
            this.tabCalculator.Name = "tabCalculator";
            this.tabCalculator.TabIndex = 2;
            // 
            // grpCalcResult
            // 
            this.grpCalcResult.Controls.Add(this.tableCalcResult);
            this.grpCalcResult.Controls.Add(this.lblCalcStock);
            this.grpCalcResult.Controls.Add(this.lblCalcFormula);
            this.grpCalcResult.Controls.Add(this.btnCalcCheckStock);
            this.grpCalcResult.Controls.Add(this.btnCalcApply);
            this.grpCalcResult.Text = "Результат розрахунку";
            this.grpCalcResult.Padding = new System.Windows.Forms.Padding(8);
            this.grpCalcResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCalcResult.Name = "grpCalcResult";
            this.grpCalcResult.TabIndex = 0;
            // 
            // tableCalcResult
            // 
            this.tableCalcResult.Controls.Add(this.lblCalcHeadName, 0, 0);
            this.tableCalcResult.Controls.Add(this.lblCalcHeadQty, 1, 0);
            this.tableCalcResult.Controls.Add(this.lblCalcHeadCost, 2, 0);
            this.tableCalcResult.Controls.Add(this.lblCalcSeedName, 0, 1);
            this.tableCalcResult.Controls.Add(this.lblCalcSeedQty, 1, 1);
            this.tableCalcResult.Controls.Add(this.lblCalcSeedCost, 2, 1);
            this.tableCalcResult.Controls.Add(this.lblCalcFertName, 0, 2);
            this.tableCalcResult.Controls.Add(this.lblCalcFertQty, 1, 2);
            this.tableCalcResult.Controls.Add(this.lblCalcFertCost, 2, 2);
            this.tableCalcResult.Controls.Add(this.lblCalcFuelName, 0, 3);
            this.tableCalcResult.Controls.Add(this.lblCalcFuelQty, 1, 3);
            this.tableCalcResult.Controls.Add(this.lblCalcFuelCost, 2, 3);
            this.tableCalcResult.Controls.Add(this.lblCalcMachineName, 0, 4);
            this.tableCalcResult.Controls.Add(this.lblCalcMachineQty, 1, 4);
            this.tableCalcResult.Controls.Add(this.lblCalcMachineCost, 2, 4);
            this.tableCalcResult.Controls.Add(this.lblCalcOtherName, 0, 5);
            this.tableCalcResult.Controls.Add(this.lblCalcOtherQty, 1, 5);
            this.tableCalcResult.Controls.Add(this.lblCalcOtherCost, 2, 5);
            this.tableCalcResult.Controls.Add(this.lblCalcTotalName, 0, 6);
            this.tableCalcResult.Controls.Add(this.lblCalcTotalQty, 1, 6);
            this.tableCalcResult.Controls.Add(this.lblCalcTotalCost, 2, 6);
            this.tableCalcResult.ColumnCount = 3;
            this.tableCalcResult.RowCount = 7;
            this.tableCalcResult.Location = new System.Drawing.Point(15, 28);
            this.tableCalcResult.Size = new System.Drawing.Size(540, 252);
            this.tableCalcResult.BackColor = System.Drawing.Color.White;
            this.tableCalcResult.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableCalcResult.Name = "tableCalcResult";
            this.tableCalcResult.TabIndex = 0;
            this.tableCalcResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableCalcResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableCalcResult.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            this.tableCalcResult.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28F));
            // 
            // lblCalcHeadName
            // 
            this.lblCalcHeadName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcHeadName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcHeadName.AutoSize = false;
            this.lblCalcHeadName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcHeadName.Text = "Показник";
            this.lblCalcHeadName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcHeadName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcHeadName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCalcHeadName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCalcHeadName.Name = "lblCalcHeadName";
            this.lblCalcHeadName.TabIndex = 0;
            // 
            // lblCalcHeadQty
            // 
            this.lblCalcHeadQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcHeadQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcHeadQty.AutoSize = false;
            this.lblCalcHeadQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcHeadQty.Text = "Кількість";
            this.lblCalcHeadQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcHeadQty.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcHeadQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCalcHeadQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCalcHeadQty.Name = "lblCalcHeadQty";
            this.lblCalcHeadQty.TabIndex = 1;
            // 
            // lblCalcHeadCost
            // 
            this.lblCalcHeadCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcHeadCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcHeadCost.AutoSize = false;
            this.lblCalcHeadCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcHeadCost.Text = "Вартість, грн";
            this.lblCalcHeadCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcHeadCost.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcHeadCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCalcHeadCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCalcHeadCost.Name = "lblCalcHeadCost";
            this.lblCalcHeadCost.TabIndex = 2;
            // 
            // lblCalcSeedName
            // 
            this.lblCalcSeedName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcSeedName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcSeedName.AutoSize = false;
            this.lblCalcSeedName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcSeedName.Text = "Насіння";
            this.lblCalcSeedName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcSeedName.Name = "lblCalcSeedName";
            this.lblCalcSeedName.TabIndex = 3;
            // 
            // lblCalcSeedQty
            // 
            this.lblCalcSeedQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcSeedQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcSeedQty.AutoSize = false;
            this.lblCalcSeedQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcSeedQty.Text = "0";
            this.lblCalcSeedQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcSeedQty.Name = "lblCalcSeedQty";
            this.lblCalcSeedQty.TabIndex = 4;
            // 
            // lblCalcSeedCost
            // 
            this.lblCalcSeedCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcSeedCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcSeedCost.AutoSize = false;
            this.lblCalcSeedCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcSeedCost.Text = "0,00";
            this.lblCalcSeedCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcSeedCost.Name = "lblCalcSeedCost";
            this.lblCalcSeedCost.TabIndex = 5;
            // 
            // lblCalcFertName
            // 
            this.lblCalcFertName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFertName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcFertName.AutoSize = false;
            this.lblCalcFertName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFertName.Text = "Добрива";
            this.lblCalcFertName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFertName.Name = "lblCalcFertName";
            this.lblCalcFertName.TabIndex = 6;
            // 
            // lblCalcFertQty
            // 
            this.lblCalcFertQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFertQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcFertQty.AutoSize = false;
            this.lblCalcFertQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFertQty.Text = "0";
            this.lblCalcFertQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFertQty.Name = "lblCalcFertQty";
            this.lblCalcFertQty.TabIndex = 7;
            // 
            // lblCalcFertCost
            // 
            this.lblCalcFertCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFertCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcFertCost.AutoSize = false;
            this.lblCalcFertCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFertCost.Text = "0,00";
            this.lblCalcFertCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFertCost.Name = "lblCalcFertCost";
            this.lblCalcFertCost.TabIndex = 8;
            // 
            // lblCalcFuelName
            // 
            this.lblCalcFuelName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFuelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcFuelName.AutoSize = false;
            this.lblCalcFuelName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFuelName.Text = "Пальне";
            this.lblCalcFuelName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFuelName.Name = "lblCalcFuelName";
            this.lblCalcFuelName.TabIndex = 9;
            // 
            // lblCalcFuelQty
            // 
            this.lblCalcFuelQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFuelQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcFuelQty.AutoSize = false;
            this.lblCalcFuelQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFuelQty.Text = "0";
            this.lblCalcFuelQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFuelQty.Name = "lblCalcFuelQty";
            this.lblCalcFuelQty.TabIndex = 10;
            // 
            // lblCalcFuelCost
            // 
            this.lblCalcFuelCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcFuelCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcFuelCost.AutoSize = false;
            this.lblCalcFuelCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcFuelCost.Text = "0,00";
            this.lblCalcFuelCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcFuelCost.Name = "lblCalcFuelCost";
            this.lblCalcFuelCost.TabIndex = 11;
            // 
            // lblCalcMachineName
            // 
            this.lblCalcMachineName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcMachineName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcMachineName.AutoSize = false;
            this.lblCalcMachineName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcMachineName.Text = "Використання техніки";
            this.lblCalcMachineName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcMachineName.Name = "lblCalcMachineName";
            this.lblCalcMachineName.TabIndex = 12;
            // 
            // lblCalcMachineQty
            // 
            this.lblCalcMachineQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcMachineQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcMachineQty.AutoSize = false;
            this.lblCalcMachineQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcMachineQty.Text = "—";
            this.lblCalcMachineQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcMachineQty.Name = "lblCalcMachineQty";
            this.lblCalcMachineQty.TabIndex = 13;
            // 
            // lblCalcMachineCost
            // 
            this.lblCalcMachineCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcMachineCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcMachineCost.AutoSize = false;
            this.lblCalcMachineCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcMachineCost.Text = "0,00";
            this.lblCalcMachineCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcMachineCost.Name = "lblCalcMachineCost";
            this.lblCalcMachineCost.TabIndex = 14;
            // 
            // lblCalcOtherName
            // 
            this.lblCalcOtherName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcOtherName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcOtherName.AutoSize = false;
            this.lblCalcOtherName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcOtherName.Text = "Інші витрати";
            this.lblCalcOtherName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcOtherName.Name = "lblCalcOtherName";
            this.lblCalcOtherName.TabIndex = 15;
            // 
            // lblCalcOtherQty
            // 
            this.lblCalcOtherQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcOtherQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcOtherQty.AutoSize = false;
            this.lblCalcOtherQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcOtherQty.Text = "—";
            this.lblCalcOtherQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcOtherQty.Name = "lblCalcOtherQty";
            this.lblCalcOtherQty.TabIndex = 16;
            // 
            // lblCalcOtherCost
            // 
            this.lblCalcOtherCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcOtherCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcOtherCost.AutoSize = false;
            this.lblCalcOtherCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcOtherCost.Text = "0,00";
            this.lblCalcOtherCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcOtherCost.Name = "lblCalcOtherCost";
            this.lblCalcOtherCost.TabIndex = 17;
            // 
            // lblCalcTotalName
            // 
            this.lblCalcTotalName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcTotalName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalcTotalName.AutoSize = false;
            this.lblCalcTotalName.Size = new System.Drawing.Size(100, 30);
            this.lblCalcTotalName.Text = "Загальні витрати";
            this.lblCalcTotalName.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcTotalName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcTotalName.Name = "lblCalcTotalName";
            this.lblCalcTotalName.TabIndex = 18;
            // 
            // lblCalcTotalQty
            // 
            this.lblCalcTotalQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcTotalQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcTotalQty.AutoSize = false;
            this.lblCalcTotalQty.Size = new System.Drawing.Size(100, 30);
            this.lblCalcTotalQty.Text = "";
            this.lblCalcTotalQty.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcTotalQty.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcTotalQty.Name = "lblCalcTotalQty";
            this.lblCalcTotalQty.TabIndex = 19;
            // 
            // lblCalcTotalCost
            // 
            this.lblCalcTotalCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCalcTotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCalcTotalCost.AutoSize = false;
            this.lblCalcTotalCost.Size = new System.Drawing.Size(100, 30);
            this.lblCalcTotalCost.Text = "0,00";
            this.lblCalcTotalCost.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalcTotalCost.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCalcTotalCost.Name = "lblCalcTotalCost";
            this.lblCalcTotalCost.TabIndex = 20;
            // 
            // lblCalcStock
            // 
            this.lblCalcStock.AutoSize = false;
            this.lblCalcStock.Location = new System.Drawing.Point(15, 290);
            this.lblCalcStock.Size = new System.Drawing.Size(540, 64);
            this.lblCalcStock.Text = "Склад ще не перевірено.";
            this.lblCalcStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblCalcStock.Name = "lblCalcStock";
            this.lblCalcStock.TabIndex = 1;
            // 
            // lblCalcFormula
            // 
            this.lblCalcFormula.AutoSize = false;
            this.lblCalcFormula.Location = new System.Drawing.Point(15, 360);
            this.lblCalcFormula.Size = new System.Drawing.Size(540, 70);
            this.lblCalcFormula.Text = "Кількість = площа × норма на гектар;  вартість матеріалу = кількість × ціна за одиницю;\r\nтехніка = площа обробки × тариф;  разом = насіння + добрива + пальне + техніка + інші витрати.\r\nПід час планування матеріали не списуються — лише після підтвердження виконання роботи.";
            this.lblCalcFormula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCalcFormula.Name = "lblCalcFormula";
            this.lblCalcFormula.TabIndex = 2;
            // 
            // btnCalcCheckStock
            // 
            this.btnCalcCheckStock.Location = new System.Drawing.Point(15, 440);
            this.btnCalcCheckStock.Size = new System.Drawing.Size(170, 30);
            this.btnCalcCheckStock.Text = "Перевірити склад";
            this.btnCalcCheckStock.UseVisualStyleBackColor = true;
            this.btnCalcCheckStock.Name = "btnCalcCheckStock";
            this.btnCalcCheckStock.TabIndex = 3;
            this.btnCalcCheckStock.Click += new System.EventHandler(this.btnCalcCheckStock_Click);
            // 
            // btnCalcApply
            // 
            this.btnCalcApply.Location = new System.Drawing.Point(195, 440);
            this.btnCalcApply.Size = new System.Drawing.Size(300, 30);
            this.btnCalcApply.Text = "Записати матеріали у вибрану роботу";
            this.btnCalcApply.UseVisualStyleBackColor = true;
            this.btnCalcApply.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalcApply.Name = "btnCalcApply";
            this.btnCalcApply.TabIndex = 4;
            this.btnCalcApply.Click += new System.EventHandler(this.btnCalcApply_Click);
            // 
            // grpCalcInput
            // 
            this.grpCalcInput.Controls.Add(this.lblCalcPlot);
            this.grpCalcInput.Controls.Add(this.cbCalcPlot);
            this.grpCalcInput.Controls.Add(this.lblCalcOpType);
            this.grpCalcInput.Controls.Add(this.cbCalcOpType);
            this.grpCalcInput.Controls.Add(this.lblCalcCrop);
            this.grpCalcInput.Controls.Add(this.cbCalcCrop);
            this.grpCalcInput.Controls.Add(this.lblCalcEquipment);
            this.grpCalcInput.Controls.Add(this.cbCalcEquipment);
            this.grpCalcInput.Controls.Add(this.lblCalcSeed);
            this.grpCalcInput.Controls.Add(this.cbCalcSeed);
            this.grpCalcInput.Controls.Add(this.lblCalcFert);
            this.grpCalcInput.Controls.Add(this.cbCalcFert);
            this.grpCalcInput.Controls.Add(this.lblCalcFuel);
            this.grpCalcInput.Controls.Add(this.cbCalcFuel);
            this.grpCalcInput.Controls.Add(this.lblCalcArea);
            this.grpCalcInput.Controls.Add(this.numCalcArea);
            this.grpCalcInput.Controls.Add(this.lblCalcSeedRate);
            this.grpCalcInput.Controls.Add(this.numCalcSeedRate);
            this.grpCalcInput.Controls.Add(this.lblCalcFertRate);
            this.grpCalcInput.Controls.Add(this.numCalcFertRate);
            this.grpCalcInput.Controls.Add(this.lblCalcFuelRate);
            this.grpCalcInput.Controls.Add(this.numCalcFuelRate);
            this.grpCalcInput.Controls.Add(this.lblCalcTariff);
            this.grpCalcInput.Controls.Add(this.numCalcTariff);
            this.grpCalcInput.Controls.Add(this.lblCalcOther);
            this.grpCalcInput.Controls.Add(this.numCalcOther);
            this.grpCalcInput.Text = "Вихідні дані";
            this.grpCalcInput.Padding = new System.Windows.Forms.Padding(8);
            this.grpCalcInput.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpCalcInput.Size = new System.Drawing.Size(560, 600);
            this.grpCalcInput.Name = "grpCalcInput";
            this.grpCalcInput.TabIndex = 1;
            // 
            // lblCalcPlot
            // 
            this.lblCalcPlot.AutoSize = true;
            this.lblCalcPlot.Location = new System.Drawing.Point(15, 33);
            this.lblCalcPlot.Text = "Поле";
            this.lblCalcPlot.Name = "lblCalcPlot";
            this.lblCalcPlot.TabIndex = 0;
            // 
            // cbCalcPlot
            // 
            this.cbCalcPlot.Location = new System.Drawing.Point(220, 30);
            this.cbCalcPlot.Size = new System.Drawing.Size(320, 25);
            this.cbCalcPlot.FormattingEnabled = true;
            this.cbCalcPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcPlot.Name = "cbCalcPlot";
            this.cbCalcPlot.TabIndex = 1;
            this.cbCalcPlot.SelectedIndexChanged += new System.EventHandler(this.cbCalcPlot_SelectedIndexChanged);
            // 
            // lblCalcOpType
            // 
            this.lblCalcOpType.AutoSize = true;
            this.lblCalcOpType.Location = new System.Drawing.Point(15, 67);
            this.lblCalcOpType.Text = "Вид роботи";
            this.lblCalcOpType.Name = "lblCalcOpType";
            this.lblCalcOpType.TabIndex = 2;
            // 
            // cbCalcOpType
            // 
            this.cbCalcOpType.Location = new System.Drawing.Point(220, 64);
            this.cbCalcOpType.Size = new System.Drawing.Size(320, 25);
            this.cbCalcOpType.FormattingEnabled = true;
            this.cbCalcOpType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcOpType.Name = "cbCalcOpType";
            this.cbCalcOpType.TabIndex = 3;
            this.cbCalcOpType.Items.AddRange(new object[] {
            "Оранка",
            "Культивація",
            "Посів",
            "Внесення добрив",
            "Обприскування",
            "Збирання врожаю"});
            // 
            // lblCalcCrop
            // 
            this.lblCalcCrop.AutoSize = true;
            this.lblCalcCrop.Location = new System.Drawing.Point(15, 101);
            this.lblCalcCrop.Text = "Культура";
            this.lblCalcCrop.Name = "lblCalcCrop";
            this.lblCalcCrop.TabIndex = 4;
            // 
            // cbCalcCrop
            // 
            this.cbCalcCrop.Location = new System.Drawing.Point(220, 98);
            this.cbCalcCrop.Size = new System.Drawing.Size(320, 25);
            this.cbCalcCrop.FormattingEnabled = true;
            this.cbCalcCrop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcCrop.Name = "cbCalcCrop";
            this.cbCalcCrop.TabIndex = 5;
            this.cbCalcCrop.SelectedIndexChanged += new System.EventHandler(this.cbCalcCrop_SelectedIndexChanged);
            // 
            // lblCalcEquipment
            // 
            this.lblCalcEquipment.AutoSize = true;
            this.lblCalcEquipment.Location = new System.Drawing.Point(15, 135);
            this.lblCalcEquipment.Text = "Техніка";
            this.lblCalcEquipment.Name = "lblCalcEquipment";
            this.lblCalcEquipment.TabIndex = 6;
            // 
            // cbCalcEquipment
            // 
            this.cbCalcEquipment.Location = new System.Drawing.Point(220, 132);
            this.cbCalcEquipment.Size = new System.Drawing.Size(320, 25);
            this.cbCalcEquipment.FormattingEnabled = true;
            this.cbCalcEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcEquipment.Name = "cbCalcEquipment";
            this.cbCalcEquipment.TabIndex = 7;
            this.cbCalcEquipment.SelectedIndexChanged += new System.EventHandler(this.cbCalcEquipment_SelectedIndexChanged);
            // 
            // lblCalcSeed
            // 
            this.lblCalcSeed.AutoSize = true;
            this.lblCalcSeed.Location = new System.Drawing.Point(15, 169);
            this.lblCalcSeed.Text = "Насіння (матеріал)";
            this.lblCalcSeed.Name = "lblCalcSeed";
            this.lblCalcSeed.TabIndex = 8;
            // 
            // cbCalcSeed
            // 
            this.cbCalcSeed.Location = new System.Drawing.Point(220, 166);
            this.cbCalcSeed.Size = new System.Drawing.Size(320, 25);
            this.cbCalcSeed.FormattingEnabled = true;
            this.cbCalcSeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcSeed.Name = "cbCalcSeed";
            this.cbCalcSeed.TabIndex = 9;
            this.cbCalcSeed.SelectedIndexChanged += new System.EventHandler(this.cbCalcSeed_SelectedIndexChanged);
            // 
            // lblCalcFert
            // 
            this.lblCalcFert.AutoSize = true;
            this.lblCalcFert.Location = new System.Drawing.Point(15, 203);
            this.lblCalcFert.Text = "Добрива (матеріал)";
            this.lblCalcFert.Name = "lblCalcFert";
            this.lblCalcFert.TabIndex = 10;
            // 
            // cbCalcFert
            // 
            this.cbCalcFert.Location = new System.Drawing.Point(220, 200);
            this.cbCalcFert.Size = new System.Drawing.Size(320, 25);
            this.cbCalcFert.FormattingEnabled = true;
            this.cbCalcFert.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcFert.Name = "cbCalcFert";
            this.cbCalcFert.TabIndex = 11;
            this.cbCalcFert.SelectedIndexChanged += new System.EventHandler(this.cbCalcFert_SelectedIndexChanged);
            // 
            // lblCalcFuel
            // 
            this.lblCalcFuel.AutoSize = true;
            this.lblCalcFuel.Location = new System.Drawing.Point(15, 237);
            this.lblCalcFuel.Text = "Пальне (матеріал)";
            this.lblCalcFuel.Name = "lblCalcFuel";
            this.lblCalcFuel.TabIndex = 12;
            // 
            // cbCalcFuel
            // 
            this.cbCalcFuel.Location = new System.Drawing.Point(220, 234);
            this.cbCalcFuel.Size = new System.Drawing.Size(320, 25);
            this.cbCalcFuel.FormattingEnabled = true;
            this.cbCalcFuel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalcFuel.Name = "cbCalcFuel";
            this.cbCalcFuel.TabIndex = 13;
            this.cbCalcFuel.SelectedIndexChanged += new System.EventHandler(this.cbCalcFuel_SelectedIndexChanged);
            // 
            // lblCalcArea
            // 
            this.lblCalcArea.AutoSize = true;
            this.lblCalcArea.Location = new System.Drawing.Point(15, 271);
            this.lblCalcArea.Text = "Площа обробки, га";
            this.lblCalcArea.Name = "lblCalcArea";
            this.lblCalcArea.TabIndex = 14;
            // 
            // numCalcArea
            // 
            this.numCalcArea.Location = new System.Drawing.Point(220, 268);
            this.numCalcArea.Size = new System.Drawing.Size(150, 25);
            this.numCalcArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcArea.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcArea.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numCalcArea.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcArea.DecimalPlaces = 2;
            this.numCalcArea.ThousandsSeparator = true;
            this.numCalcArea.Name = "numCalcArea";
            this.numCalcArea.TabIndex = 15;
            this.numCalcArea.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
            // 
            // lblCalcSeedRate
            // 
            this.lblCalcSeedRate.AutoSize = true;
            this.lblCalcSeedRate.Location = new System.Drawing.Point(15, 305);
            this.lblCalcSeedRate.Text = "Норма висіву, кг/га";
            this.lblCalcSeedRate.Name = "lblCalcSeedRate";
            this.lblCalcSeedRate.TabIndex = 16;
            // 
            // numCalcSeedRate
            // 
            this.numCalcSeedRate.Location = new System.Drawing.Point(220, 302);
            this.numCalcSeedRate.Size = new System.Drawing.Size(150, 25);
            this.numCalcSeedRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcSeedRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcSeedRate.Maximum = new decimal(new int[] {2000, 0, 0, 0});
            this.numCalcSeedRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcSeedRate.DecimalPlaces = 2;
            this.numCalcSeedRate.ThousandsSeparator = true;
            this.numCalcSeedRate.Name = "numCalcSeedRate";
            this.numCalcSeedRate.TabIndex = 17;
            this.numCalcSeedRate.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
            // 
            // lblCalcFertRate
            // 
            this.lblCalcFertRate.AutoSize = true;
            this.lblCalcFertRate.Location = new System.Drawing.Point(15, 339);
            this.lblCalcFertRate.Text = "Норма добрив, кг/га";
            this.lblCalcFertRate.Name = "lblCalcFertRate";
            this.lblCalcFertRate.TabIndex = 18;
            // 
            // numCalcFertRate
            // 
            this.numCalcFertRate.Location = new System.Drawing.Point(220, 336);
            this.numCalcFertRate.Size = new System.Drawing.Size(150, 25);
            this.numCalcFertRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcFertRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcFertRate.Maximum = new decimal(new int[] {2000, 0, 0, 0});
            this.numCalcFertRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcFertRate.DecimalPlaces = 2;
            this.numCalcFertRate.ThousandsSeparator = true;
            this.numCalcFertRate.Name = "numCalcFertRate";
            this.numCalcFertRate.TabIndex = 19;
            this.numCalcFertRate.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
            // 
            // lblCalcFuelRate
            // 
            this.lblCalcFuelRate.AutoSize = true;
            this.lblCalcFuelRate.Location = new System.Drawing.Point(15, 373);
            this.lblCalcFuelRate.Text = "Норма пального, л/га";
            this.lblCalcFuelRate.Name = "lblCalcFuelRate";
            this.lblCalcFuelRate.TabIndex = 20;
            // 
            // numCalcFuelRate
            // 
            this.numCalcFuelRate.Location = new System.Drawing.Point(220, 370);
            this.numCalcFuelRate.Size = new System.Drawing.Size(150, 25);
            this.numCalcFuelRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcFuelRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcFuelRate.Maximum = new decimal(new int[] {500, 0, 0, 0});
            this.numCalcFuelRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcFuelRate.DecimalPlaces = 2;
            this.numCalcFuelRate.ThousandsSeparator = true;
            this.numCalcFuelRate.Name = "numCalcFuelRate";
            this.numCalcFuelRate.TabIndex = 21;
            this.numCalcFuelRate.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
            // 
            // lblCalcTariff
            // 
            this.lblCalcTariff.AutoSize = true;
            this.lblCalcTariff.Location = new System.Drawing.Point(15, 407);
            this.lblCalcTariff.Text = "Тариф техніки, грн/га";
            this.lblCalcTariff.Name = "lblCalcTariff";
            this.lblCalcTariff.TabIndex = 22;
            // 
            // numCalcTariff
            // 
            this.numCalcTariff.Location = new System.Drawing.Point(220, 404);
            this.numCalcTariff.Size = new System.Drawing.Size(150, 25);
            this.numCalcTariff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcTariff.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcTariff.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numCalcTariff.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcTariff.DecimalPlaces = 2;
            this.numCalcTariff.ThousandsSeparator = true;
            this.numCalcTariff.Name = "numCalcTariff";
            this.numCalcTariff.TabIndex = 23;
            this.numCalcTariff.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
            // 
            // lblCalcOther
            // 
            this.lblCalcOther.AutoSize = true;
            this.lblCalcOther.Location = new System.Drawing.Point(15, 441);
            this.lblCalcOther.Text = "Інші витрати, грн";
            this.lblCalcOther.Name = "lblCalcOther";
            this.lblCalcOther.TabIndex = 24;
            // 
            // numCalcOther
            // 
            this.numCalcOther.Location = new System.Drawing.Point(220, 438);
            this.numCalcOther.Size = new System.Drawing.Size(150, 25);
            this.numCalcOther.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCalcOther.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCalcOther.Maximum = new decimal(new int[] {100000000, 0, 0, 0});
            this.numCalcOther.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCalcOther.DecimalPlaces = 2;
            this.numCalcOther.ThousandsSeparator = true;
            this.numCalcOther.Name = "numCalcOther";
            this.numCalcOther.TabIndex = 25;
            this.numCalcOther.ValueChanged += new System.EventHandler(this.CalcValues_Changed);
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
            this.lblHeader.Text = "Сільськогосподарські роботи та калькулятор витрат";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // FieldOperationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1200, 780);
            this.Controls.Add(this.tabOperations);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.ShowInTaskbar = false;
            this.Name = "FieldOperationsForm";
            this.Text = "Сільськогосподарські роботи";
            this.Load += new System.EventHandler(this.FieldOperationsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWorkedArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMachineCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOtherCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpFilterYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpSupplies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpSupplyQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcSeedRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcFertRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcFuelRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcTariff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalcOther)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpCalcInput.ResumeLayout(false);
            this.grpCalcInput.PerformLayout();
            this.tableCalcResult.ResumeLayout(false);
            this.tableCalcResult.PerformLayout();
            this.grpCalcResult.ResumeLayout(false);
            this.grpCalcResult.PerformLayout();
            this.tabCalculator.ResumeLayout(false);
            this.tabCalculator.PerformLayout();
            this.grpOpSupply.ResumeLayout(false);
            this.grpOpSupply.PerformLayout();
            this.tabOpMaterials.ResumeLayout(false);
            this.tabOpMaterials.PerformLayout();
            this.panelOpFilter.ResumeLayout(false);
            this.panelOpFilter.PerformLayout();
            this.grpOperation.ResumeLayout(false);
            this.grpOperation.PerformLayout();
            this.tabWorks.ResumeLayout(false);
            this.tabWorks.PerformLayout();
            this.tabOperations.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabOperations;
        private System.Windows.Forms.TabPage tabWorks;
        private System.Windows.Forms.DataGridView dgvOperations;
        private System.Windows.Forms.GroupBox grpOperation;
        private System.Windows.Forms.Label lblOpPlot;
        private System.Windows.Forms.ComboBox cbOpPlot;
        private System.Windows.Forms.Label lblOpSeason;
        private System.Windows.Forms.ComboBox cbOpSeason;
        private System.Windows.Forms.Label lblOpYear;
        private System.Windows.Forms.NumericUpDown numOpYear;
        private System.Windows.Forms.Label lblOpType;
        private System.Windows.Forms.ComboBox cbOpType;
        private System.Windows.Forms.Label lblOpEquipment;
        private System.Windows.Forms.ComboBox cbOpEquipment;
        private System.Windows.Forms.Label lblOpStart;
        private System.Windows.Forms.DateTimePicker dtpOpStart;
        private System.Windows.Forms.Label lblOpEnd;
        private System.Windows.Forms.DateTimePicker dtpOpEnd;
        private System.Windows.Forms.Label lblWorkedArea;
        private System.Windows.Forms.NumericUpDown numWorkedArea;
        private System.Windows.Forms.Label lblOpStatus;
        private System.Windows.Forms.ComboBox cbOpStatus;
        private System.Windows.Forms.Label lblMachineCost;
        private System.Windows.Forms.NumericUpDown numMachineCost;
        private System.Windows.Forms.Label lblOtherCost;
        private System.Windows.Forms.NumericUpDown numOtherCost;
        private System.Windows.Forms.Label lblOpNotes;
        private System.Windows.Forms.TextBox txtOpNotes;
        private System.Windows.Forms.Label lblOpInfo;
        private System.Windows.Forms.Button btnNewOp;
        private System.Windows.Forms.Button btnSaveOp;
        private System.Windows.Forms.Button btnDeleteOp;
        private System.Windows.Forms.Button btnCompleteOp;
        private System.Windows.Forms.Button btnOpMaterials;
        private System.Windows.Forms.Panel panelOpFilter;
        private System.Windows.Forms.Label lblOpFilterYear;
        private System.Windows.Forms.NumericUpDown numOpFilterYear;
        private System.Windows.Forms.CheckBox chkOpAllYears;
        private System.Windows.Forms.Label lblOpFilterStatus;
        private System.Windows.Forms.ComboBox cbOpFilterStatus;
        private System.Windows.Forms.Label lblOpFilterPlot;
        private System.Windows.Forms.ComboBox cbOpFilterPlot;
        private System.Windows.Forms.TabPage tabOpMaterials;
        private System.Windows.Forms.DataGridView dgvOpSupplies;
        private System.Windows.Forms.GroupBox grpOpSupply;
        private System.Windows.Forms.Label lblOpSupply;
        private System.Windows.Forms.ComboBox cbOpSupply;
        private System.Windows.Forms.Label lblOpSupplyQty;
        private System.Windows.Forms.NumericUpDown numOpSupplyQty;
        private System.Windows.Forms.Label lblOpSupplyUnit;
        private System.Windows.Forms.Button btnAddOpSupply;
        private System.Windows.Forms.Button btnRemoveOpSupply;
        private System.Windows.Forms.Button btnCheckStock;
        private System.Windows.Forms.Button btnCompleteFromMaterials;
        private System.Windows.Forms.Label lblStockCheck;
        private System.Windows.Forms.Label lblOpSelected;
        private System.Windows.Forms.TabPage tabCalculator;
        private System.Windows.Forms.GroupBox grpCalcResult;
        private System.Windows.Forms.TableLayoutPanel tableCalcResult;
        private System.Windows.Forms.Label lblCalcHeadName;
        private System.Windows.Forms.Label lblCalcHeadQty;
        private System.Windows.Forms.Label lblCalcHeadCost;
        private System.Windows.Forms.Label lblCalcSeedName;
        private System.Windows.Forms.Label lblCalcSeedQty;
        private System.Windows.Forms.Label lblCalcSeedCost;
        private System.Windows.Forms.Label lblCalcFertName;
        private System.Windows.Forms.Label lblCalcFertQty;
        private System.Windows.Forms.Label lblCalcFertCost;
        private System.Windows.Forms.Label lblCalcFuelName;
        private System.Windows.Forms.Label lblCalcFuelQty;
        private System.Windows.Forms.Label lblCalcFuelCost;
        private System.Windows.Forms.Label lblCalcMachineName;
        private System.Windows.Forms.Label lblCalcMachineQty;
        private System.Windows.Forms.Label lblCalcMachineCost;
        private System.Windows.Forms.Label lblCalcOtherName;
        private System.Windows.Forms.Label lblCalcOtherQty;
        private System.Windows.Forms.Label lblCalcOtherCost;
        private System.Windows.Forms.Label lblCalcTotalName;
        private System.Windows.Forms.Label lblCalcTotalQty;
        private System.Windows.Forms.Label lblCalcTotalCost;
        private System.Windows.Forms.Label lblCalcStock;
        private System.Windows.Forms.Label lblCalcFormula;
        private System.Windows.Forms.Button btnCalcCheckStock;
        private System.Windows.Forms.Button btnCalcApply;
        private System.Windows.Forms.GroupBox grpCalcInput;
        private System.Windows.Forms.Label lblCalcPlot;
        private System.Windows.Forms.ComboBox cbCalcPlot;
        private System.Windows.Forms.Label lblCalcOpType;
        private System.Windows.Forms.ComboBox cbCalcOpType;
        private System.Windows.Forms.Label lblCalcCrop;
        private System.Windows.Forms.ComboBox cbCalcCrop;
        private System.Windows.Forms.Label lblCalcEquipment;
        private System.Windows.Forms.ComboBox cbCalcEquipment;
        private System.Windows.Forms.Label lblCalcSeed;
        private System.Windows.Forms.ComboBox cbCalcSeed;
        private System.Windows.Forms.Label lblCalcFert;
        private System.Windows.Forms.ComboBox cbCalcFert;
        private System.Windows.Forms.Label lblCalcFuel;
        private System.Windows.Forms.ComboBox cbCalcFuel;
        private System.Windows.Forms.Label lblCalcArea;
        private System.Windows.Forms.NumericUpDown numCalcArea;
        private System.Windows.Forms.Label lblCalcSeedRate;
        private System.Windows.Forms.NumericUpDown numCalcSeedRate;
        private System.Windows.Forms.Label lblCalcFertRate;
        private System.Windows.Forms.NumericUpDown numCalcFertRate;
        private System.Windows.Forms.Label lblCalcFuelRate;
        private System.Windows.Forms.NumericUpDown numCalcFuelRate;
        private System.Windows.Forms.Label lblCalcTariff;
        private System.Windows.Forms.NumericUpDown numCalcTariff;
        private System.Windows.Forms.Label lblCalcOther;
        private System.Windows.Forms.NumericUpDown numCalcOther;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
