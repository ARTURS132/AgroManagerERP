namespace AgroManagerERP.Forms
{
    partial class CostAnalysisForm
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
            this.tabCost = new System.Windows.Forms.TabControl();
            this.tabSeasonCost = new System.Windows.Forms.TabPage();
            this.grpCostResult = new System.Windows.Forms.GroupBox();
            this.rtbCostExplanation = new System.Windows.Forms.RichTextBox();
            this.tableCost = new System.Windows.Forms.TableLayoutPanel();
            this.lblCostSeedTitle = new System.Windows.Forms.Label();
            this.lblCostSeed = new System.Windows.Forms.Label();
            this.lblCostFertTitle = new System.Windows.Forms.Label();
            this.lblCostFert = new System.Windows.Forms.Label();
            this.lblCostFuelTitle = new System.Windows.Forms.Label();
            this.lblCostFuel = new System.Windows.Forms.Label();
            this.lblCostMachineTitle = new System.Windows.Forms.Label();
            this.lblCostMachine = new System.Windows.Forms.Label();
            this.lblCostOtherTitle = new System.Windows.Forms.Label();
            this.lblCostOther = new System.Windows.Forms.Label();
            this.lblCostTotalTitle = new System.Windows.Forms.Label();
            this.lblCostTotal = new System.Windows.Forms.Label();
            this.lblCostHarvestTitle = new System.Windows.Forms.Label();
            this.lblCostHarvest = new System.Windows.Forms.Label();
            this.lblCostAreaTitle = new System.Windows.Forms.Label();
            this.lblCostArea = new System.Windows.Forms.Label();
            this.lblCostYieldTitle = new System.Windows.Forms.Label();
            this.lblCostYield = new System.Windows.Forms.Label();
            this.lblCostPerTonTitle = new System.Windows.Forms.Label();
            this.lblCostPerTon = new System.Windows.Forms.Label();
            this.grpCostSelect = new System.Windows.Forms.GroupBox();
            this.lblCostPlot = new System.Windows.Forms.Label();
            this.cbCostPlot = new System.Windows.Forms.ComboBox();
            this.lblCostYear = new System.Windows.Forms.Label();
            this.numCostYear = new System.Windows.Forms.NumericUpDown();
            this.lblCostSeason = new System.Windows.Forms.Label();
            this.cbCostSeason = new System.Windows.Forms.ComboBox();
            this.btnCalculateCost = new System.Windows.Forms.Button();
            this.tabYearSummary = new System.Windows.Forms.TabPage();
            this.dgvYearSummary = new System.Windows.Forms.DataGridView();
            this.lblSummaryNote = new System.Windows.Forms.Label();
            this.panelSummaryTop = new System.Windows.Forms.Panel();
            this.lblSummaryYear = new System.Windows.Forms.Label();
            this.numSummaryYear = new System.Windows.Forms.NumericUpDown();
            this.btnBuildSummary = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.tabCost.SuspendLayout();
            this.tabSeasonCost.SuspendLayout();
            this.grpCostResult.SuspendLayout();
            this.tableCost.SuspendLayout();
            this.grpCostSelect.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCostYear)).BeginInit();
            this.tabYearSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYearSummary)).BeginInit();
            this.panelSummaryTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSummaryYear)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCost
            // 
            this.tabCost.Controls.Add(this.tabSeasonCost);
            this.tabCost.Controls.Add(this.tabYearSummary);
            this.tabCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCost.Name = "tabCost";
            this.tabCost.TabIndex = 0;
            // 
            // tabSeasonCost
            // 
            this.tabSeasonCost.Controls.Add(this.grpCostResult);
            this.tabSeasonCost.Controls.Add(this.grpCostSelect);
            this.tabSeasonCost.Text = "Собівартість посіву";
            this.tabSeasonCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabSeasonCost.Padding = new System.Windows.Forms.Padding(6);
            this.tabSeasonCost.Name = "tabSeasonCost";
            this.tabSeasonCost.TabIndex = 0;
            // 
            // grpCostResult
            // 
            this.grpCostResult.Controls.Add(this.rtbCostExplanation);
            this.grpCostResult.Controls.Add(this.tableCost);
            this.grpCostResult.Text = "Результат";
            this.grpCostResult.Padding = new System.Windows.Forms.Padding(8);
            this.grpCostResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCostResult.Name = "grpCostResult";
            this.grpCostResult.TabIndex = 0;
            // 
            // rtbCostExplanation
            // 
            this.rtbCostExplanation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbCostExplanation.ReadOnly = true;
            this.rtbCostExplanation.BackColor = System.Drawing.Color.White;
            this.rtbCostExplanation.Text = "";
            this.rtbCostExplanation.Name = "rtbCostExplanation";
            this.rtbCostExplanation.TabIndex = 0;
            // 
            // tableCost
            // 
            this.tableCost.Controls.Add(this.lblCostSeedTitle, 0, 0);
            this.tableCost.Controls.Add(this.lblCostSeed, 1, 0);
            this.tableCost.Controls.Add(this.lblCostFertTitle, 0, 1);
            this.tableCost.Controls.Add(this.lblCostFert, 1, 1);
            this.tableCost.Controls.Add(this.lblCostFuelTitle, 0, 2);
            this.tableCost.Controls.Add(this.lblCostFuel, 1, 2);
            this.tableCost.Controls.Add(this.lblCostMachineTitle, 0, 3);
            this.tableCost.Controls.Add(this.lblCostMachine, 1, 3);
            this.tableCost.Controls.Add(this.lblCostOtherTitle, 0, 4);
            this.tableCost.Controls.Add(this.lblCostOther, 1, 4);
            this.tableCost.Controls.Add(this.lblCostTotalTitle, 0, 5);
            this.tableCost.Controls.Add(this.lblCostTotal, 1, 5);
            this.tableCost.Controls.Add(this.lblCostHarvestTitle, 0, 6);
            this.tableCost.Controls.Add(this.lblCostHarvest, 1, 6);
            this.tableCost.Controls.Add(this.lblCostAreaTitle, 0, 7);
            this.tableCost.Controls.Add(this.lblCostArea, 1, 7);
            this.tableCost.Controls.Add(this.lblCostYieldTitle, 0, 8);
            this.tableCost.Controls.Add(this.lblCostYield, 1, 8);
            this.tableCost.Controls.Add(this.lblCostPerTonTitle, 0, 9);
            this.tableCost.Controls.Add(this.lblCostPerTon, 1, 9);
            this.tableCost.ColumnCount = 2;
            this.tableCost.RowCount = 10;
            this.tableCost.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableCost.Size = new System.Drawing.Size(980, 320);
            this.tableCost.BackColor = System.Drawing.Color.White;
            this.tableCost.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableCost.Name = "tableCost";
            this.tableCost.TabIndex = 1;
            this.tableCost.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableCost.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableCost.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            // 
            // lblCostSeedTitle
            // 
            this.lblCostSeedTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostSeedTitle.AutoSize = false;
            this.lblCostSeedTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostSeedTitle.Text = "Витрати на насіння";
            this.lblCostSeedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostSeedTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostSeedTitle.Name = "lblCostSeedTitle";
            this.lblCostSeedTitle.TabIndex = 0;
            // 
            // lblCostSeed
            // 
            this.lblCostSeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostSeed.AutoSize = false;
            this.lblCostSeed.Size = new System.Drawing.Size(100, 28);
            this.lblCostSeed.Text = "—";
            this.lblCostSeed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostSeed.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostSeed.Name = "lblCostSeed";
            this.lblCostSeed.TabIndex = 1;
            // 
            // lblCostFertTitle
            // 
            this.lblCostFertTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostFertTitle.AutoSize = false;
            this.lblCostFertTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostFertTitle.Text = "Витрати на добрива";
            this.lblCostFertTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostFertTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostFertTitle.Name = "lblCostFertTitle";
            this.lblCostFertTitle.TabIndex = 2;
            // 
            // lblCostFert
            // 
            this.lblCostFert.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostFert.AutoSize = false;
            this.lblCostFert.Size = new System.Drawing.Size(100, 28);
            this.lblCostFert.Text = "—";
            this.lblCostFert.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostFert.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostFert.Name = "lblCostFert";
            this.lblCostFert.TabIndex = 3;
            // 
            // lblCostFuelTitle
            // 
            this.lblCostFuelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostFuelTitle.AutoSize = false;
            this.lblCostFuelTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostFuelTitle.Text = "Витрати на пальне";
            this.lblCostFuelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostFuelTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostFuelTitle.Name = "lblCostFuelTitle";
            this.lblCostFuelTitle.TabIndex = 4;
            // 
            // lblCostFuel
            // 
            this.lblCostFuel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostFuel.AutoSize = false;
            this.lblCostFuel.Size = new System.Drawing.Size(100, 28);
            this.lblCostFuel.Text = "—";
            this.lblCostFuel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostFuel.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostFuel.Name = "lblCostFuel";
            this.lblCostFuel.TabIndex = 5;
            // 
            // lblCostMachineTitle
            // 
            this.lblCostMachineTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostMachineTitle.AutoSize = false;
            this.lblCostMachineTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostMachineTitle.Text = "Витрати на використання техніки";
            this.lblCostMachineTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostMachineTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostMachineTitle.Name = "lblCostMachineTitle";
            this.lblCostMachineTitle.TabIndex = 6;
            // 
            // lblCostMachine
            // 
            this.lblCostMachine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostMachine.AutoSize = false;
            this.lblCostMachine.Size = new System.Drawing.Size(100, 28);
            this.lblCostMachine.Text = "—";
            this.lblCostMachine.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostMachine.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostMachine.Name = "lblCostMachine";
            this.lblCostMachine.TabIndex = 7;
            // 
            // lblCostOtherTitle
            // 
            this.lblCostOtherTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostOtherTitle.AutoSize = false;
            this.lblCostOtherTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostOtherTitle.Text = "Інші витрати (ЗЗР, запчастини, послуги)";
            this.lblCostOtherTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostOtherTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostOtherTitle.Name = "lblCostOtherTitle";
            this.lblCostOtherTitle.TabIndex = 8;
            // 
            // lblCostOther
            // 
            this.lblCostOther.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostOther.AutoSize = false;
            this.lblCostOther.Size = new System.Drawing.Size(100, 28);
            this.lblCostOther.Text = "—";
            this.lblCostOther.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostOther.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostOther.Name = "lblCostOther";
            this.lblCostOther.TabIndex = 9;
            // 
            // lblCostTotalTitle
            // 
            this.lblCostTotalTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostTotalTitle.AutoSize = false;
            this.lblCostTotalTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostTotalTitle.Text = "Загальна сума фактичних витрат";
            this.lblCostTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostTotalTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCostTotalTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCostTotalTitle.Name = "lblCostTotalTitle";
            this.lblCostTotalTitle.TabIndex = 10;
            // 
            // lblCostTotal
            // 
            this.lblCostTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostTotal.AutoSize = false;
            this.lblCostTotal.Size = new System.Drawing.Size(100, 28);
            this.lblCostTotal.Text = "—";
            this.lblCostTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostTotal.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCostTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCostTotal.Name = "lblCostTotal";
            this.lblCostTotal.TabIndex = 11;
            // 
            // lblCostHarvestTitle
            // 
            this.lblCostHarvestTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostHarvestTitle.AutoSize = false;
            this.lblCostHarvestTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostHarvestTitle.Text = "Зібрано врожаю";
            this.lblCostHarvestTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostHarvestTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostHarvestTitle.Name = "lblCostHarvestTitle";
            this.lblCostHarvestTitle.TabIndex = 12;
            // 
            // lblCostHarvest
            // 
            this.lblCostHarvest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostHarvest.AutoSize = false;
            this.lblCostHarvest.Size = new System.Drawing.Size(100, 28);
            this.lblCostHarvest.Text = "—";
            this.lblCostHarvest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostHarvest.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostHarvest.Name = "lblCostHarvest";
            this.lblCostHarvest.TabIndex = 13;
            // 
            // lblCostAreaTitle
            // 
            this.lblCostAreaTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostAreaTitle.AutoSize = false;
            this.lblCostAreaTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostAreaTitle.Text = "Засіяна площа";
            this.lblCostAreaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostAreaTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostAreaTitle.Name = "lblCostAreaTitle";
            this.lblCostAreaTitle.TabIndex = 14;
            // 
            // lblCostArea
            // 
            this.lblCostArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostArea.AutoSize = false;
            this.lblCostArea.Size = new System.Drawing.Size(100, 28);
            this.lblCostArea.Text = "—";
            this.lblCostArea.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostArea.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostArea.Name = "lblCostArea";
            this.lblCostArea.TabIndex = 15;
            // 
            // lblCostYieldTitle
            // 
            this.lblCostYieldTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostYieldTitle.AutoSize = false;
            this.lblCostYieldTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostYieldTitle.Text = "Урожайність";
            this.lblCostYieldTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostYieldTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostYieldTitle.Name = "lblCostYieldTitle";
            this.lblCostYieldTitle.TabIndex = 16;
            // 
            // lblCostYield
            // 
            this.lblCostYield.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostYield.AutoSize = false;
            this.lblCostYield.Size = new System.Drawing.Size(100, 28);
            this.lblCostYield.Text = "—";
            this.lblCostYield.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostYield.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostYield.Name = "lblCostYield";
            this.lblCostYield.TabIndex = 17;
            // 
            // lblCostPerTonTitle
            // 
            this.lblCostPerTonTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostPerTonTitle.AutoSize = false;
            this.lblCostPerTonTitle.Size = new System.Drawing.Size(100, 28);
            this.lblCostPerTonTitle.Text = "Собівартість 1 тонни";
            this.lblCostPerTonTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCostPerTonTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCostPerTonTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCostPerTonTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCostPerTonTitle.Name = "lblCostPerTonTitle";
            this.lblCostPerTonTitle.TabIndex = 18;
            // 
            // lblCostPerTon
            // 
            this.lblCostPerTon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCostPerTon.AutoSize = false;
            this.lblCostPerTon.Size = new System.Drawing.Size(100, 28);
            this.lblCostPerTon.Text = "—";
            this.lblCostPerTon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCostPerTon.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCostPerTon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCostPerTon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.lblCostPerTon.Name = "lblCostPerTon";
            this.lblCostPerTon.TabIndex = 19;
            // 
            // grpCostSelect
            // 
            this.grpCostSelect.Controls.Add(this.lblCostPlot);
            this.grpCostSelect.Controls.Add(this.cbCostPlot);
            this.grpCostSelect.Controls.Add(this.lblCostYear);
            this.grpCostSelect.Controls.Add(this.numCostYear);
            this.grpCostSelect.Controls.Add(this.lblCostSeason);
            this.grpCostSelect.Controls.Add(this.cbCostSeason);
            this.grpCostSelect.Controls.Add(this.btnCalculateCost);
            this.grpCostSelect.Text = "Вибір поля, року та посіву";
            this.grpCostSelect.Padding = new System.Windows.Forms.Padding(8);
            this.grpCostSelect.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCostSelect.Size = new System.Drawing.Size(1000, 84);
            this.grpCostSelect.Name = "grpCostSelect";
            this.grpCostSelect.TabIndex = 1;
            // 
            // lblCostPlot
            // 
            this.lblCostPlot.AutoSize = true;
            this.lblCostPlot.Location = new System.Drawing.Point(15, 22);
            this.lblCostPlot.Text = "Земельна ділянка";
            this.lblCostPlot.Name = "lblCostPlot";
            this.lblCostPlot.TabIndex = 0;
            // 
            // cbCostPlot
            // 
            this.cbCostPlot.Location = new System.Drawing.Point(15, 42);
            this.cbCostPlot.Size = new System.Drawing.Size(300, 25);
            this.cbCostPlot.FormattingEnabled = true;
            this.cbCostPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCostPlot.Name = "cbCostPlot";
            this.cbCostPlot.TabIndex = 1;
            this.cbCostPlot.SelectedIndexChanged += new System.EventHandler(this.CostSelection_Changed);
            // 
            // lblCostYear
            // 
            this.lblCostYear.AutoSize = true;
            this.lblCostYear.Location = new System.Drawing.Point(330, 22);
            this.lblCostYear.Text = "Рік";
            this.lblCostYear.Name = "lblCostYear";
            this.lblCostYear.TabIndex = 2;
            // 
            // numCostYear
            // 
            this.numCostYear.Location = new System.Drawing.Point(330, 42);
            this.numCostYear.Size = new System.Drawing.Size(90, 25);
            this.numCostYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCostYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numCostYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numCostYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCostYear.Value = new decimal(new int[] {2026, 0, 0, 0});
            this.numCostYear.Name = "numCostYear";
            this.numCostYear.TabIndex = 3;
            this.numCostYear.ValueChanged += new System.EventHandler(this.CostSelection_Changed);
            // 
            // lblCostSeason
            // 
            this.lblCostSeason.AutoSize = true;
            this.lblCostSeason.Location = new System.Drawing.Point(435, 22);
            this.lblCostSeason.Text = "Культура / посів";
            this.lblCostSeason.Name = "lblCostSeason";
            this.lblCostSeason.TabIndex = 4;
            // 
            // cbCostSeason
            // 
            this.cbCostSeason.Location = new System.Drawing.Point(435, 42);
            this.cbCostSeason.Size = new System.Drawing.Size(300, 25);
            this.cbCostSeason.FormattingEnabled = true;
            this.cbCostSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCostSeason.Name = "cbCostSeason";
            this.cbCostSeason.TabIndex = 5;
            // 
            // btnCalculateCost
            // 
            this.btnCalculateCost.Location = new System.Drawing.Point(750, 38);
            this.btnCalculateCost.Size = new System.Drawing.Size(160, 32);
            this.btnCalculateCost.Text = "Розрахувати";
            this.btnCalculateCost.UseVisualStyleBackColor = true;
            this.btnCalculateCost.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalculateCost.Name = "btnCalculateCost";
            this.btnCalculateCost.TabIndex = 6;
            this.btnCalculateCost.Click += new System.EventHandler(this.btnCalculateCost_Click);
            // 
            // tabYearSummary
            // 
            this.tabYearSummary.Controls.Add(this.dgvYearSummary);
            this.tabYearSummary.Controls.Add(this.lblSummaryNote);
            this.tabYearSummary.Controls.Add(this.panelSummaryTop);
            this.tabYearSummary.Text = "Зведення по полях";
            this.tabYearSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabYearSummary.Padding = new System.Windows.Forms.Padding(6);
            this.tabYearSummary.Name = "tabYearSummary";
            this.tabYearSummary.TabIndex = 1;
            // 
            // dgvYearSummary
            // 
            this.dgvYearSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvYearSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYearSummary.Name = "dgvYearSummary";
            this.dgvYearSummary.TabIndex = 0;
            // 
            // lblSummaryNote
            // 
            this.lblSummaryNote.AutoSize = false;
            this.lblSummaryNote.Location = new System.Drawing.Point(0, 0);
            this.lblSummaryNote.Size = new System.Drawing.Size(1000, 40);
            this.lblSummaryNote.Text = "Враховано лише фактичні витрати завершених робіт; матеріали — за ціною на момент списання. Собівартість показано лише для полів із зібраним урожаєм.";
            this.lblSummaryNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummaryNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblSummaryNote.Name = "lblSummaryNote";
            this.lblSummaryNote.TabIndex = 1;
            // 
            // panelSummaryTop
            // 
            this.panelSummaryTop.Controls.Add(this.lblSummaryYear);
            this.panelSummaryTop.Controls.Add(this.numSummaryYear);
            this.panelSummaryTop.Controls.Add(this.btnBuildSummary);
            this.panelSummaryTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummaryTop.Size = new System.Drawing.Size(1100, 46);
            this.panelSummaryTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelSummaryTop.Name = "panelSummaryTop";
            this.panelSummaryTop.TabIndex = 2;
            // 
            // lblSummaryYear
            // 
            this.lblSummaryYear.AutoSize = true;
            this.lblSummaryYear.Location = new System.Drawing.Point(4, 12);
            this.lblSummaryYear.Text = "Рік:";
            this.lblSummaryYear.Name = "lblSummaryYear";
            this.lblSummaryYear.TabIndex = 0;
            // 
            // numSummaryYear
            // 
            this.numSummaryYear.Location = new System.Drawing.Point(40, 8);
            this.numSummaryYear.Size = new System.Drawing.Size(90, 25);
            this.numSummaryYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSummaryYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numSummaryYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numSummaryYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numSummaryYear.Value = new decimal(new int[] {2026, 0, 0, 0});
            this.numSummaryYear.Name = "numSummaryYear";
            this.numSummaryYear.TabIndex = 1;
            // 
            // btnBuildSummary
            // 
            this.btnBuildSummary.Location = new System.Drawing.Point(145, 6);
            this.btnBuildSummary.Size = new System.Drawing.Size(200, 30);
            this.btnBuildSummary.Text = "Сформувати зведення";
            this.btnBuildSummary.UseVisualStyleBackColor = true;
            this.btnBuildSummary.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBuildSummary.Name = "btnBuildSummary";
            this.btnBuildSummary.TabIndex = 2;
            this.btnBuildSummary.Click += new System.EventHandler(this.btnBuildSummary_Click);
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
            this.lblHeader.Text = "Розрахунок собівартості врожаю";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // CostAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.tabCost);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(940, 620);
            this.ShowInTaskbar = false;
            this.Name = "CostAnalysisForm";
            this.Text = "Собівартість урожаю";
            this.Load += new System.EventHandler(this.CostAnalysisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCostYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYearSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSummaryYear)).EndInit();
            this.panelSummaryTop.ResumeLayout(false);
            this.panelSummaryTop.PerformLayout();
            this.tabYearSummary.ResumeLayout(false);
            this.tabYearSummary.PerformLayout();
            this.grpCostSelect.ResumeLayout(false);
            this.grpCostSelect.PerformLayout();
            this.tableCost.ResumeLayout(false);
            this.tableCost.PerformLayout();
            this.grpCostResult.ResumeLayout(false);
            this.grpCostResult.PerformLayout();
            this.tabSeasonCost.ResumeLayout(false);
            this.tabSeasonCost.PerformLayout();
            this.tabCost.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabCost;
        private System.Windows.Forms.TabPage tabSeasonCost;
        private System.Windows.Forms.GroupBox grpCostResult;
        private System.Windows.Forms.RichTextBox rtbCostExplanation;
        private System.Windows.Forms.TableLayoutPanel tableCost;
        private System.Windows.Forms.Label lblCostSeedTitle;
        private System.Windows.Forms.Label lblCostSeed;
        private System.Windows.Forms.Label lblCostFertTitle;
        private System.Windows.Forms.Label lblCostFert;
        private System.Windows.Forms.Label lblCostFuelTitle;
        private System.Windows.Forms.Label lblCostFuel;
        private System.Windows.Forms.Label lblCostMachineTitle;
        private System.Windows.Forms.Label lblCostMachine;
        private System.Windows.Forms.Label lblCostOtherTitle;
        private System.Windows.Forms.Label lblCostOther;
        private System.Windows.Forms.Label lblCostTotalTitle;
        private System.Windows.Forms.Label lblCostTotal;
        private System.Windows.Forms.Label lblCostHarvestTitle;
        private System.Windows.Forms.Label lblCostHarvest;
        private System.Windows.Forms.Label lblCostAreaTitle;
        private System.Windows.Forms.Label lblCostArea;
        private System.Windows.Forms.Label lblCostYieldTitle;
        private System.Windows.Forms.Label lblCostYield;
        private System.Windows.Forms.Label lblCostPerTonTitle;
        private System.Windows.Forms.Label lblCostPerTon;
        private System.Windows.Forms.GroupBox grpCostSelect;
        private System.Windows.Forms.Label lblCostPlot;
        private System.Windows.Forms.ComboBox cbCostPlot;
        private System.Windows.Forms.Label lblCostYear;
        private System.Windows.Forms.NumericUpDown numCostYear;
        private System.Windows.Forms.Label lblCostSeason;
        private System.Windows.Forms.ComboBox cbCostSeason;
        private System.Windows.Forms.Button btnCalculateCost;
        private System.Windows.Forms.TabPage tabYearSummary;
        private System.Windows.Forms.DataGridView dgvYearSummary;
        private System.Windows.Forms.Label lblSummaryNote;
        private System.Windows.Forms.Panel panelSummaryTop;
        private System.Windows.Forms.Label lblSummaryYear;
        private System.Windows.Forms.NumericUpDown numSummaryYear;
        private System.Windows.Forms.Button btnBuildSummary;
        private System.Windows.Forms.Label lblHeader;
    }
}
