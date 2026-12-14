namespace AgroManagerERP.Forms
{
    partial class CropPlanningForm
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
            this.tabCrops = new System.Windows.Forms.TabControl();
            this.tabPlanning = new System.Windows.Forms.TabPage();
            this.dgvSeasons = new System.Windows.Forms.DataGridView();
            this.grpSeason = new System.Windows.Forms.GroupBox();
            this.lblPlot = new System.Windows.Forms.Label();
            this.cbPlot = new System.Windows.Forms.ComboBox();
            this.lblCrop = new System.Windows.Forms.Label();
            this.cbCrop = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblSowing = new System.Windows.Forms.Label();
            this.dtpSowing = new System.Windows.Forms.DateTimePicker();
            this.lblSownArea = new System.Windows.Forms.Label();
            this.numSownArea = new System.Windows.Forms.NumericUpDown();
            this.lblPlannedYield = new System.Windows.Forms.Label();
            this.numPlannedYield = new System.Windows.Forms.NumericUpDown();
            this.lblSeasonStatus = new System.Windows.Forms.Label();
            this.cbSeasonStatus = new System.Windows.Forms.ComboBox();
            this.lblAreaInfo = new System.Windows.Forms.Label();
            this.lblSeasonNotes = new System.Windows.Forms.Label();
            this.txtSeasonNotes = new System.Windows.Forms.TextBox();
            this.lblRotationResult = new System.Windows.Forms.Label();
            this.btnNewSeason = new System.Windows.Forms.Button();
            this.btnSaveSeason = new System.Windows.Forms.Button();
            this.btnCheckRotation = new System.Windows.Forms.Button();
            this.btnDeleteSeason = new System.Windows.Forms.Button();
            this.panelSeasonFilter = new System.Windows.Forms.Panel();
            this.lblFilterYear = new System.Windows.Forms.Label();
            this.numFilterYear = new System.Windows.Forms.NumericUpDown();
            this.chkAllYears = new System.Windows.Forms.CheckBox();
            this.lblFilterPlot = new System.Windows.Forms.Label();
            this.cbFilterPlot = new System.Windows.Forms.ComboBox();
            this.tabRotation = new System.Windows.Forms.TabPage();
            this.dgvRotation = new System.Windows.Forms.DataGridView();
            this.lblRotationLegend = new System.Windows.Forms.Label();
            this.panelRotationTop = new System.Windows.Forms.Panel();
            this.lblHistoryTo = new System.Windows.Forms.Label();
            this.numHistoryTo = new System.Windows.Forms.NumericUpDown();
            this.lblHistoryYears = new System.Windows.Forms.Label();
            this.numHistoryYears = new System.Windows.Forms.NumericUpDown();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabCrops.SuspendLayout();
            this.tabPlanning.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeasons)).BeginInit();
            this.grpSeason.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSownArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlannedYield)).BeginInit();
            this.panelSeasonFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterYear)).BeginInit();
            this.tabRotation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRotation)).BeginInit();
            this.panelRotationTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHistoryTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHistoryYears)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCrops
            // 
            this.tabCrops.Controls.Add(this.tabPlanning);
            this.tabCrops.Controls.Add(this.tabRotation);
            this.tabCrops.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCrops.Name = "tabCrops";
            this.tabCrops.TabIndex = 0;
            // 
            // tabPlanning
            // 
            this.tabPlanning.Controls.Add(this.dgvSeasons);
            this.tabPlanning.Controls.Add(this.grpSeason);
            this.tabPlanning.Controls.Add(this.panelSeasonFilter);
            this.tabPlanning.Text = "Планування посівів";
            this.tabPlanning.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabPlanning.Padding = new System.Windows.Forms.Padding(6);
            this.tabPlanning.Name = "tabPlanning";
            this.tabPlanning.TabIndex = 0;
            // 
            // dgvSeasons
            // 
            this.dgvSeasons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSeasons.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeasons.Name = "dgvSeasons";
            this.dgvSeasons.TabIndex = 0;
            this.dgvSeasons.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSeasons_CellClick);
            this.dgvSeasons.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvSeasons_DataBindingComplete);
            // 
            // grpSeason
            // 
            this.grpSeason.Controls.Add(this.lblPlot);
            this.grpSeason.Controls.Add(this.cbPlot);
            this.grpSeason.Controls.Add(this.lblCrop);
            this.grpSeason.Controls.Add(this.cbCrop);
            this.grpSeason.Controls.Add(this.lblYear);
            this.grpSeason.Controls.Add(this.numYear);
            this.grpSeason.Controls.Add(this.lblSowing);
            this.grpSeason.Controls.Add(this.dtpSowing);
            this.grpSeason.Controls.Add(this.lblSownArea);
            this.grpSeason.Controls.Add(this.numSownArea);
            this.grpSeason.Controls.Add(this.lblPlannedYield);
            this.grpSeason.Controls.Add(this.numPlannedYield);
            this.grpSeason.Controls.Add(this.lblSeasonStatus);
            this.grpSeason.Controls.Add(this.cbSeasonStatus);
            this.grpSeason.Controls.Add(this.lblAreaInfo);
            this.grpSeason.Controls.Add(this.lblSeasonNotes);
            this.grpSeason.Controls.Add(this.txtSeasonNotes);
            this.grpSeason.Controls.Add(this.lblRotationResult);
            this.grpSeason.Controls.Add(this.btnNewSeason);
            this.grpSeason.Controls.Add(this.btnSaveSeason);
            this.grpSeason.Controls.Add(this.btnCheckRotation);
            this.grpSeason.Controls.Add(this.btnDeleteSeason);
            this.grpSeason.Text = "Посів";
            this.grpSeason.Padding = new System.Windows.Forms.Padding(8);
            this.grpSeason.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSeason.Size = new System.Drawing.Size(1130, 235);
            this.grpSeason.Name = "grpSeason";
            this.grpSeason.TabIndex = 1;
            // 
            // lblPlot
            // 
            this.lblPlot.AutoSize = true;
            this.lblPlot.Location = new System.Drawing.Point(15, 22);
            this.lblPlot.Text = "Земельна ділянка *";
            this.lblPlot.Name = "lblPlot";
            this.lblPlot.TabIndex = 0;
            // 
            // cbPlot
            // 
            this.cbPlot.Location = new System.Drawing.Point(15, 42);
            this.cbPlot.Size = new System.Drawing.Size(300, 25);
            this.cbPlot.FormattingEnabled = true;
            this.cbPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPlot.Name = "cbPlot";
            this.cbPlot.TabIndex = 1;
            this.cbPlot.SelectedIndexChanged += new System.EventHandler(this.SeasonInputs_Changed);
            // 
            // lblCrop
            // 
            this.lblCrop.AutoSize = true;
            this.lblCrop.Location = new System.Drawing.Point(330, 22);
            this.lblCrop.Text = "Культура *";
            this.lblCrop.Name = "lblCrop";
            this.lblCrop.TabIndex = 2;
            // 
            // cbCrop
            // 
            this.cbCrop.Location = new System.Drawing.Point(330, 42);
            this.cbCrop.Size = new System.Drawing.Size(200, 25);
            this.cbCrop.FormattingEnabled = true;
            this.cbCrop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCrop.Name = "cbCrop";
            this.cbCrop.TabIndex = 3;
            this.cbCrop.SelectedIndexChanged += new System.EventHandler(this.SeasonInputs_Changed);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(545, 22);
            this.lblYear.Text = "Рік вирощування *";
            this.lblYear.Name = "lblYear";
            this.lblYear.TabIndex = 4;
            // 
            // numYear
            // 
            this.numYear.Location = new System.Drawing.Point(545, 42);
            this.numYear.Size = new System.Drawing.Size(100, 25);
            this.numYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numYear.Value = new decimal(new int[] {2027, 0, 0, 0});
            this.numYear.Name = "numYear";
            this.numYear.TabIndex = 5;
            this.numYear.ValueChanged += new System.EventHandler(this.SeasonInputs_Changed);
            // 
            // lblSowing
            // 
            this.lblSowing.AutoSize = true;
            this.lblSowing.Location = new System.Drawing.Point(660, 22);
            this.lblSowing.Text = "Дата посіву";
            this.lblSowing.Name = "lblSowing";
            this.lblSowing.TabIndex = 6;
            // 
            // dtpSowing
            // 
            this.dtpSowing.Location = new System.Drawing.Point(660, 42);
            this.dtpSowing.Size = new System.Drawing.Size(150, 25);
            this.dtpSowing.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSowing.ShowCheckBox = true;
            this.dtpSowing.Name = "dtpSowing";
            this.dtpSowing.TabIndex = 7;
            // 
            // lblSownArea
            // 
            this.lblSownArea.AutoSize = true;
            this.lblSownArea.Location = new System.Drawing.Point(15, 74);
            this.lblSownArea.Text = "Площа посіву, га *";
            this.lblSownArea.Name = "lblSownArea";
            this.lblSownArea.TabIndex = 8;
            // 
            // numSownArea
            // 
            this.numSownArea.Location = new System.Drawing.Point(15, 94);
            this.numSownArea.Size = new System.Drawing.Size(130, 25);
            this.numSownArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSownArea.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numSownArea.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numSownArea.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numSownArea.DecimalPlaces = 2;
            this.numSownArea.ThousandsSeparator = true;
            this.numSownArea.Name = "numSownArea";
            this.numSownArea.TabIndex = 9;
            // 
            // lblPlannedYield
            // 
            this.lblPlannedYield.AutoSize = true;
            this.lblPlannedYield.Location = new System.Drawing.Point(160, 74);
            this.lblPlannedYield.Text = "Планова врожайність, т/га";
            this.lblPlannedYield.Name = "lblPlannedYield";
            this.lblPlannedYield.TabIndex = 10;
            // 
            // numPlannedYield
            // 
            this.numPlannedYield.Location = new System.Drawing.Point(160, 94);
            this.numPlannedYield.Size = new System.Drawing.Size(160, 25);
            this.numPlannedYield.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPlannedYield.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numPlannedYield.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.numPlannedYield.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numPlannedYield.DecimalPlaces = 2;
            this.numPlannedYield.ThousandsSeparator = true;
            this.numPlannedYield.Name = "numPlannedYield";
            this.numPlannedYield.TabIndex = 11;
            // 
            // lblSeasonStatus
            // 
            this.lblSeasonStatus.AutoSize = true;
            this.lblSeasonStatus.Location = new System.Drawing.Point(335, 74);
            this.lblSeasonStatus.Text = "Статус *";
            this.lblSeasonStatus.Name = "lblSeasonStatus";
            this.lblSeasonStatus.TabIndex = 12;
            // 
            // cbSeasonStatus
            // 
            this.cbSeasonStatus.Location = new System.Drawing.Point(335, 94);
            this.cbSeasonStatus.Size = new System.Drawing.Size(195, 25);
            this.cbSeasonStatus.FormattingEnabled = true;
            this.cbSeasonStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSeasonStatus.Name = "cbSeasonStatus";
            this.cbSeasonStatus.TabIndex = 13;
            this.cbSeasonStatus.Items.AddRange(new object[] {
            "Заплановано",
            "Посіяно",
            "Зібрано",
            "Скасовано"});
            // 
            // lblAreaInfo
            // 
            this.lblAreaInfo.AutoSize = false;
            this.lblAreaInfo.Location = new System.Drawing.Point(545, 78);
            this.lblAreaInfo.Size = new System.Drawing.Size(320, 44);
            this.lblAreaInfo.Text = "";
            this.lblAreaInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblAreaInfo.Name = "lblAreaInfo";
            this.lblAreaInfo.TabIndex = 14;
            // 
            // lblSeasonNotes
            // 
            this.lblSeasonNotes.AutoSize = true;
            this.lblSeasonNotes.Location = new System.Drawing.Point(15, 126);
            this.lblSeasonNotes.Text = "Примітки";
            this.lblSeasonNotes.Name = "lblSeasonNotes";
            this.lblSeasonNotes.TabIndex = 15;
            // 
            // txtSeasonNotes
            // 
            this.txtSeasonNotes.Location = new System.Drawing.Point(15, 146);
            this.txtSeasonNotes.Size = new System.Drawing.Size(515, 60);
            this.txtSeasonNotes.Multiline = true;
            this.txtSeasonNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSeasonNotes.Name = "txtSeasonNotes";
            this.txtSeasonNotes.TabIndex = 16;
            // 
            // lblRotationResult
            // 
            this.lblRotationResult.AutoSize = false;
            this.lblRotationResult.Location = new System.Drawing.Point(545, 130);
            this.lblRotationResult.Size = new System.Drawing.Size(330, 80);
            this.lblRotationResult.Text = "";
            this.lblRotationResult.ForeColor = System.Drawing.Color.DimGray;
            this.lblRotationResult.Name = "lblRotationResult";
            this.lblRotationResult.TabIndex = 17;
            // 
            // btnNewSeason
            // 
            this.btnNewSeason.Location = new System.Drawing.Point(900, 34);
            this.btnNewSeason.Size = new System.Drawing.Size(200, 32);
            this.btnNewSeason.Text = "Новий посів";
            this.btnNewSeason.UseVisualStyleBackColor = true;
            this.btnNewSeason.Name = "btnNewSeason";
            this.btnNewSeason.TabIndex = 18;
            this.btnNewSeason.Click += new System.EventHandler(this.btnNewSeason_Click);
            // 
            // btnSaveSeason
            // 
            this.btnSaveSeason.Location = new System.Drawing.Point(900, 72);
            this.btnSaveSeason.Size = new System.Drawing.Size(200, 32);
            this.btnSaveSeason.Text = "Зберегти";
            this.btnSaveSeason.UseVisualStyleBackColor = true;
            this.btnSaveSeason.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveSeason.Name = "btnSaveSeason";
            this.btnSaveSeason.TabIndex = 19;
            this.btnSaveSeason.Click += new System.EventHandler(this.btnSaveSeason_Click);
            // 
            // btnCheckRotation
            // 
            this.btnCheckRotation.Location = new System.Drawing.Point(900, 110);
            this.btnCheckRotation.Size = new System.Drawing.Size(200, 32);
            this.btnCheckRotation.Text = "Перевірити сівозміну";
            this.btnCheckRotation.UseVisualStyleBackColor = true;
            this.btnCheckRotation.Name = "btnCheckRotation";
            this.btnCheckRotation.TabIndex = 20;
            this.btnCheckRotation.Click += new System.EventHandler(this.btnCheckRotation_Click);
            // 
            // btnDeleteSeason
            // 
            this.btnDeleteSeason.Location = new System.Drawing.Point(900, 148);
            this.btnDeleteSeason.Size = new System.Drawing.Size(200, 32);
            this.btnDeleteSeason.Text = "Видалити";
            this.btnDeleteSeason.UseVisualStyleBackColor = true;
            this.btnDeleteSeason.Name = "btnDeleteSeason";
            this.btnDeleteSeason.TabIndex = 21;
            this.btnDeleteSeason.Click += new System.EventHandler(this.btnDeleteSeason_Click);
            // 
            // panelSeasonFilter
            // 
            this.panelSeasonFilter.Controls.Add(this.lblFilterYear);
            this.panelSeasonFilter.Controls.Add(this.numFilterYear);
            this.panelSeasonFilter.Controls.Add(this.chkAllYears);
            this.panelSeasonFilter.Controls.Add(this.lblFilterPlot);
            this.panelSeasonFilter.Controls.Add(this.cbFilterPlot);
            this.panelSeasonFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSeasonFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelSeasonFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelSeasonFilter.Name = "panelSeasonFilter";
            this.panelSeasonFilter.TabIndex = 2;
            // 
            // lblFilterYear
            // 
            this.lblFilterYear.AutoSize = true;
            this.lblFilterYear.Location = new System.Drawing.Point(4, 12);
            this.lblFilterYear.Text = "Рік:";
            this.lblFilterYear.Name = "lblFilterYear";
            this.lblFilterYear.TabIndex = 0;
            // 
            // numFilterYear
            // 
            this.numFilterYear.Location = new System.Drawing.Point(40, 8);
            this.numFilterYear.Size = new System.Drawing.Size(80, 25);
            this.numFilterYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numFilterYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numFilterYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numFilterYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numFilterYear.Value = new decimal(new int[] {2027, 0, 0, 0});
            this.numFilterYear.Name = "numFilterYear";
            this.numFilterYear.TabIndex = 1;
            this.numFilterYear.ValueChanged += new System.EventHandler(this.SeasonFilter_Changed);
            // 
            // chkAllYears
            // 
            this.chkAllYears.AutoSize = true;
            this.chkAllYears.Location = new System.Drawing.Point(130, 10);
            this.chkAllYears.Text = "усі роки";
            this.chkAllYears.UseVisualStyleBackColor = true;
            this.chkAllYears.Name = "chkAllYears";
            this.chkAllYears.TabIndex = 2;
            this.chkAllYears.CheckedChanged += new System.EventHandler(this.SeasonFilter_Changed);
            // 
            // lblFilterPlot
            // 
            this.lblFilterPlot.AutoSize = true;
            this.lblFilterPlot.Location = new System.Drawing.Point(230, 12);
            this.lblFilterPlot.Text = "Поле:";
            this.lblFilterPlot.Name = "lblFilterPlot";
            this.lblFilterPlot.TabIndex = 3;
            // 
            // cbFilterPlot
            // 
            this.cbFilterPlot.Location = new System.Drawing.Point(275, 8);
            this.cbFilterPlot.Size = new System.Drawing.Size(300, 25);
            this.cbFilterPlot.FormattingEnabled = true;
            this.cbFilterPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterPlot.Name = "cbFilterPlot";
            this.cbFilterPlot.TabIndex = 4;
            this.cbFilterPlot.SelectedIndexChanged += new System.EventHandler(this.SeasonFilter_Changed);
            // 
            // tabRotation
            // 
            this.tabRotation.Controls.Add(this.dgvRotation);
            this.tabRotation.Controls.Add(this.lblRotationLegend);
            this.tabRotation.Controls.Add(this.panelRotationTop);
            this.tabRotation.Text = "Історія сівозміни";
            this.tabRotation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabRotation.Padding = new System.Windows.Forms.Padding(6);
            this.tabRotation.Name = "tabRotation";
            this.tabRotation.TabIndex = 1;
            // 
            // dgvRotation
            // 
            this.dgvRotation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRotation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRotation.Name = "dgvRotation";
            this.dgvRotation.TabIndex = 0;
            this.dgvRotation.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRotation_CellFormatting);
            // 
            // lblRotationLegend
            // 
            this.lblRotationLegend.AutoSize = false;
            this.lblRotationLegend.Location = new System.Drawing.Point(0, 0);
            this.lblRotationLegend.Size = new System.Drawing.Size(1100, 40);
            this.lblRotationLegend.Text = "У клітинках — культури, вирощені на полі у відповідному році (скасовані посіви не показано). Червоним виділено повтор культури на тому самому полі два роки поспіль.";
            this.lblRotationLegend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRotationLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblRotationLegend.Name = "lblRotationLegend";
            this.lblRotationLegend.TabIndex = 1;
            // 
            // panelRotationTop
            // 
            this.panelRotationTop.Controls.Add(this.lblHistoryTo);
            this.panelRotationTop.Controls.Add(this.numHistoryTo);
            this.panelRotationTop.Controls.Add(this.lblHistoryYears);
            this.panelRotationTop.Controls.Add(this.numHistoryYears);
            this.panelRotationTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRotationTop.Size = new System.Drawing.Size(1100, 46);
            this.panelRotationTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelRotationTop.Name = "panelRotationTop";
            this.panelRotationTop.TabIndex = 2;
            // 
            // lblHistoryTo
            // 
            this.lblHistoryTo.AutoSize = true;
            this.lblHistoryTo.Location = new System.Drawing.Point(4, 12);
            this.lblHistoryTo.Text = "До року:";
            this.lblHistoryTo.Name = "lblHistoryTo";
            this.lblHistoryTo.TabIndex = 0;
            // 
            // numHistoryTo
            // 
            this.numHistoryTo.Location = new System.Drawing.Point(65, 8);
            this.numHistoryTo.Size = new System.Drawing.Size(80, 25);
            this.numHistoryTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numHistoryTo.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numHistoryTo.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numHistoryTo.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numHistoryTo.Value = new decimal(new int[] {2027, 0, 0, 0});
            this.numHistoryTo.Name = "numHistoryTo";
            this.numHistoryTo.TabIndex = 1;
            this.numHistoryTo.ValueChanged += new System.EventHandler(this.RotationFilter_Changed);
            // 
            // lblHistoryYears
            // 
            this.lblHistoryYears.AutoSize = true;
            this.lblHistoryYears.Location = new System.Drawing.Point(160, 12);
            this.lblHistoryYears.Text = "Кількість років:";
            this.lblHistoryYears.Name = "lblHistoryYears";
            this.lblHistoryYears.TabIndex = 2;
            // 
            // numHistoryYears
            // 
            this.numHistoryYears.Location = new System.Drawing.Point(270, 8);
            this.numHistoryYears.Size = new System.Drawing.Size(60, 25);
            this.numHistoryYears.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numHistoryYears.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numHistoryYears.Maximum = new decimal(new int[] {10, 0, 0, 0});
            this.numHistoryYears.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numHistoryYears.Value = new decimal(new int[] {4, 0, 0, 0});
            this.numHistoryYears.Name = "numHistoryYears";
            this.numHistoryYears.TabIndex = 3;
            this.numHistoryYears.ValueChanged += new System.EventHandler(this.RotationFilter_Changed);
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
            this.lblHeader.Text = "Посіви та сівозміна";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // CropPlanningForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1160, 760);
            this.Controls.Add(this.tabCrops);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.ShowInTaskbar = false;
            this.Name = "CropPlanningForm";
            this.Text = "Посіви та сівозміна";
            this.Load += new System.EventHandler(this.CropPlanningForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSeasons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSownArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlannedYield)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRotation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHistoryTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHistoryYears)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelRotationTop.ResumeLayout(false);
            this.panelRotationTop.PerformLayout();
            this.tabRotation.ResumeLayout(false);
            this.tabRotation.PerformLayout();
            this.panelSeasonFilter.ResumeLayout(false);
            this.panelSeasonFilter.PerformLayout();
            this.grpSeason.ResumeLayout(false);
            this.grpSeason.PerformLayout();
            this.tabPlanning.ResumeLayout(false);
            this.tabPlanning.PerformLayout();
            this.tabCrops.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabCrops;
        private System.Windows.Forms.TabPage tabPlanning;
        private System.Windows.Forms.DataGridView dgvSeasons;
        private System.Windows.Forms.GroupBox grpSeason;
        private System.Windows.Forms.Label lblPlot;
        private System.Windows.Forms.ComboBox cbPlot;
        private System.Windows.Forms.Label lblCrop;
        private System.Windows.Forms.ComboBox cbCrop;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblSowing;
        private System.Windows.Forms.DateTimePicker dtpSowing;
        private System.Windows.Forms.Label lblSownArea;
        private System.Windows.Forms.NumericUpDown numSownArea;
        private System.Windows.Forms.Label lblPlannedYield;
        private System.Windows.Forms.NumericUpDown numPlannedYield;
        private System.Windows.Forms.Label lblSeasonStatus;
        private System.Windows.Forms.ComboBox cbSeasonStatus;
        private System.Windows.Forms.Label lblAreaInfo;
        private System.Windows.Forms.Label lblSeasonNotes;
        private System.Windows.Forms.TextBox txtSeasonNotes;
        private System.Windows.Forms.Label lblRotationResult;
        private System.Windows.Forms.Button btnNewSeason;
        private System.Windows.Forms.Button btnSaveSeason;
        private System.Windows.Forms.Button btnCheckRotation;
        private System.Windows.Forms.Button btnDeleteSeason;
        private System.Windows.Forms.Panel panelSeasonFilter;
        private System.Windows.Forms.Label lblFilterYear;
        private System.Windows.Forms.NumericUpDown numFilterYear;
        private System.Windows.Forms.CheckBox chkAllYears;
        private System.Windows.Forms.Label lblFilterPlot;
        private System.Windows.Forms.ComboBox cbFilterPlot;
        private System.Windows.Forms.TabPage tabRotation;
        private System.Windows.Forms.DataGridView dgvRotation;
        private System.Windows.Forms.Label lblRotationLegend;
        private System.Windows.Forms.Panel panelRotationTop;
        private System.Windows.Forms.Label lblHistoryTo;
        private System.Windows.Forms.NumericUpDown numHistoryTo;
        private System.Windows.Forms.Label lblHistoryYears;
        private System.Windows.Forms.NumericUpDown numHistoryYears;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
