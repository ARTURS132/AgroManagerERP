namespace AgroManagerERP.Forms
{
    partial class HarvestRegisterForm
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
            this.dgvHarvest = new System.Windows.Forms.DataGridView();
            this.lblHarvestTotals = new System.Windows.Forms.Label();
            this.grpHarvest = new System.Windows.Forms.GroupBox();
            this.lblHvPlot = new System.Windows.Forms.Label();
            this.cbHvPlot = new System.Windows.Forms.ComboBox();
            this.lblHvSeason = new System.Windows.Forms.Label();
            this.cbHvSeason = new System.Windows.Forms.ComboBox();
            this.lblHvCrop = new System.Windows.Forms.Label();
            this.cbHvCrop = new System.Windows.Forms.ComboBox();
            this.lblHvYear = new System.Windows.Forms.Label();
            this.numHvYear = new System.Windows.Forms.NumericUpDown();
            this.lblHarvestDate = new System.Windows.Forms.Label();
            this.dtpHarvestDate = new System.Windows.Forms.DateTimePicker();
            this.lblGross = new System.Windows.Forms.Label();
            this.numGross = new System.Windows.Forms.NumericUpDown();
            this.lblMoisture = new System.Windows.Forms.Label();
            this.numMoisture = new System.Windows.Forms.NumericUpDown();
            this.lblQuality = new System.Windows.Forms.Label();
            this.cbQuality = new System.Windows.Forms.ComboBox();
            this.lblStorage = new System.Windows.Forms.Label();
            this.cbStorage = new System.Windows.Forms.ComboBox();
            this.lblHvNotes = new System.Windows.Forms.Label();
            this.txtHvNotes = new System.Windows.Forms.TextBox();
            this.lblYield = new System.Windows.Forms.Label();
            this.btnNewHarvest = new System.Windows.Forms.Button();
            this.btnSaveHarvest = new System.Windows.Forms.Button();
            this.btnDeleteHarvest = new System.Windows.Forms.Button();
            this.panelHarvestFilter = new System.Windows.Forms.Panel();
            this.lblHarvestYear = new System.Windows.Forms.Label();
            this.cbHarvestYear = new System.Windows.Forms.ComboBox();
            this.lblHarvestCrop = new System.Windows.Forms.Label();
            this.cbHarvestCrop = new System.Windows.Forms.ComboBox();
            this.lblHarvestPlot = new System.Windows.Forms.Label();
            this.cbHarvestPlot = new System.Windows.Forms.ComboBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHarvest)).BeginInit();
            this.grpHarvest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHvYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGross)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoisture)).BeginInit();
            this.panelHarvestFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHarvest
            // 
            this.dgvHarvest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHarvest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHarvest.Name = "dgvHarvest";
            this.dgvHarvest.TabIndex = 0;
            this.dgvHarvest.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHarvest_CellClick);
            // 
            // lblHarvestTotals
            // 
            this.lblHarvestTotals.AutoSize = false;
            this.lblHarvestTotals.Location = new System.Drawing.Point(0, 0);
            this.lblHarvestTotals.Size = new System.Drawing.Size(1100, 30);
            this.lblHarvestTotals.Text = "";
            this.lblHarvestTotals.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHarvestTotals.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHarvestTotals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblHarvestTotals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHarvestTotals.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblHarvestTotals.Name = "lblHarvestTotals";
            this.lblHarvestTotals.TabIndex = 1;
            // 
            // grpHarvest
            // 
            this.grpHarvest.Controls.Add(this.lblHvPlot);
            this.grpHarvest.Controls.Add(this.cbHvPlot);
            this.grpHarvest.Controls.Add(this.lblHvSeason);
            this.grpHarvest.Controls.Add(this.cbHvSeason);
            this.grpHarvest.Controls.Add(this.lblHvCrop);
            this.grpHarvest.Controls.Add(this.cbHvCrop);
            this.grpHarvest.Controls.Add(this.lblHvYear);
            this.grpHarvest.Controls.Add(this.numHvYear);
            this.grpHarvest.Controls.Add(this.lblHarvestDate);
            this.grpHarvest.Controls.Add(this.dtpHarvestDate);
            this.grpHarvest.Controls.Add(this.lblGross);
            this.grpHarvest.Controls.Add(this.numGross);
            this.grpHarvest.Controls.Add(this.lblMoisture);
            this.grpHarvest.Controls.Add(this.numMoisture);
            this.grpHarvest.Controls.Add(this.lblQuality);
            this.grpHarvest.Controls.Add(this.cbQuality);
            this.grpHarvest.Controls.Add(this.lblStorage);
            this.grpHarvest.Controls.Add(this.cbStorage);
            this.grpHarvest.Controls.Add(this.lblHvNotes);
            this.grpHarvest.Controls.Add(this.txtHvNotes);
            this.grpHarvest.Controls.Add(this.lblYield);
            this.grpHarvest.Controls.Add(this.btnNewHarvest);
            this.grpHarvest.Controls.Add(this.btnSaveHarvest);
            this.grpHarvest.Controls.Add(this.btnDeleteHarvest);
            this.grpHarvest.Text = "Партія врожаю";
            this.grpHarvest.Padding = new System.Windows.Forms.Padding(8);
            this.grpHarvest.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpHarvest.Size = new System.Drawing.Size(1140, 235);
            this.grpHarvest.Name = "grpHarvest";
            this.grpHarvest.TabIndex = 2;
            // 
            // lblHvPlot
            // 
            this.lblHvPlot.AutoSize = true;
            this.lblHvPlot.Location = new System.Drawing.Point(15, 22);
            this.lblHvPlot.Text = "Земельна ділянка *";
            this.lblHvPlot.Name = "lblHvPlot";
            this.lblHvPlot.TabIndex = 0;
            // 
            // cbHvPlot
            // 
            this.cbHvPlot.Location = new System.Drawing.Point(15, 42);
            this.cbHvPlot.Size = new System.Drawing.Size(260, 25);
            this.cbHvPlot.FormattingEnabled = true;
            this.cbHvPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHvPlot.Name = "cbHvPlot";
            this.cbHvPlot.TabIndex = 1;
            this.cbHvPlot.SelectedIndexChanged += new System.EventHandler(this.cbHvPlot_SelectedIndexChanged);
            // 
            // lblHvSeason
            // 
            this.lblHvSeason.AutoSize = true;
            this.lblHvSeason.Location = new System.Drawing.Point(290, 22);
            this.lblHvSeason.Text = "Пов'язаний посів";
            this.lblHvSeason.Name = "lblHvSeason";
            this.lblHvSeason.TabIndex = 2;
            // 
            // cbHvSeason
            // 
            this.cbHvSeason.Location = new System.Drawing.Point(290, 42);
            this.cbHvSeason.Size = new System.Drawing.Size(280, 25);
            this.cbHvSeason.FormattingEnabled = true;
            this.cbHvSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHvSeason.Name = "cbHvSeason";
            this.cbHvSeason.TabIndex = 3;
            this.cbHvSeason.SelectedIndexChanged += new System.EventHandler(this.cbHvSeason_SelectedIndexChanged);
            // 
            // lblHvCrop
            // 
            this.lblHvCrop.AutoSize = true;
            this.lblHvCrop.Location = new System.Drawing.Point(585, 22);
            this.lblHvCrop.Text = "Культура *";
            this.lblHvCrop.Name = "lblHvCrop";
            this.lblHvCrop.TabIndex = 4;
            // 
            // cbHvCrop
            // 
            this.cbHvCrop.Location = new System.Drawing.Point(585, 42);
            this.cbHvCrop.Size = new System.Drawing.Size(170, 25);
            this.cbHvCrop.FormattingEnabled = true;
            this.cbHvCrop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHvCrop.Name = "cbHvCrop";
            this.cbHvCrop.TabIndex = 5;
            // 
            // lblHvYear
            // 
            this.lblHvYear.AutoSize = true;
            this.lblHvYear.Location = new System.Drawing.Point(770, 22);
            this.lblHvYear.Text = "Рік *";
            this.lblHvYear.Name = "lblHvYear";
            this.lblHvYear.TabIndex = 6;
            // 
            // numHvYear
            // 
            this.numHvYear.Location = new System.Drawing.Point(770, 42);
            this.numHvYear.Size = new System.Drawing.Size(90, 25);
            this.numHvYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numHvYear.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numHvYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numHvYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numHvYear.Value = new decimal(new int[] {2026, 0, 0, 0});
            this.numHvYear.Name = "numHvYear";
            this.numHvYear.TabIndex = 7;
            // 
            // lblHarvestDate
            // 
            this.lblHarvestDate.AutoSize = true;
            this.lblHarvestDate.Location = new System.Drawing.Point(15, 74);
            this.lblHarvestDate.Text = "Дата збирання *";
            this.lblHarvestDate.Name = "lblHarvestDate";
            this.lblHarvestDate.TabIndex = 8;
            // 
            // dtpHarvestDate
            // 
            this.dtpHarvestDate.Location = new System.Drawing.Point(15, 94);
            this.dtpHarvestDate.Size = new System.Drawing.Size(130, 25);
            this.dtpHarvestDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHarvestDate.Name = "dtpHarvestDate";
            this.dtpHarvestDate.TabIndex = 9;
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Location = new System.Drawing.Point(160, 74);
            this.lblGross.Text = "Маса, т *";
            this.lblGross.Name = "lblGross";
            this.lblGross.TabIndex = 10;
            // 
            // numGross
            // 
            this.numGross.Location = new System.Drawing.Point(160, 94);
            this.numGross.Size = new System.Drawing.Size(120, 25);
            this.numGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numGross.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numGross.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numGross.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numGross.DecimalPlaces = 3;
            this.numGross.ThousandsSeparator = true;
            this.numGross.Name = "numGross";
            this.numGross.TabIndex = 11;
            this.numGross.ValueChanged += new System.EventHandler(this.numGross_ValueChanged);
            // 
            // lblMoisture
            // 
            this.lblMoisture.AutoSize = true;
            this.lblMoisture.Location = new System.Drawing.Point(295, 74);
            this.lblMoisture.Text = "Вологість, % *";
            this.lblMoisture.Name = "lblMoisture";
            this.lblMoisture.TabIndex = 12;
            // 
            // numMoisture
            // 
            this.numMoisture.Location = new System.Drawing.Point(295, 94);
            this.numMoisture.Size = new System.Drawing.Size(100, 25);
            this.numMoisture.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMoisture.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMoisture.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.numMoisture.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMoisture.DecimalPlaces = 2;
            this.numMoisture.ThousandsSeparator = true;
            this.numMoisture.Name = "numMoisture";
            this.numMoisture.TabIndex = 13;
            // 
            // lblQuality
            // 
            this.lblQuality.AutoSize = true;
            this.lblQuality.Location = new System.Drawing.Point(410, 74);
            this.lblQuality.Text = "Клас якості *";
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.TabIndex = 14;
            // 
            // cbQuality
            // 
            this.cbQuality.Location = new System.Drawing.Point(410, 94);
            this.cbQuality.Size = new System.Drawing.Size(150, 25);
            this.cbQuality.FormattingEnabled = true;
            this.cbQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbQuality.Name = "cbQuality";
            this.cbQuality.TabIndex = 15;
            this.cbQuality.Items.AddRange(new object[] {
            "1-й клас",
            "2-й клас",
            "3-й клас",
            "4-й клас",
            "5-й клас",
            "6-й клас",
            "Некласна"});
            // 
            // lblStorage
            // 
            this.lblStorage.AutoSize = true;
            this.lblStorage.Location = new System.Drawing.Point(575, 74);
            this.lblStorage.Text = "Місце зберігання";
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.TabIndex = 16;
            // 
            // cbStorage
            // 
            this.cbStorage.Location = new System.Drawing.Point(575, 94);
            this.cbStorage.Size = new System.Drawing.Size(190, 25);
            this.cbStorage.FormattingEnabled = true;
            this.cbStorage.Name = "cbStorage";
            this.cbStorage.TabIndex = 17;
            this.cbStorage.Items.AddRange(new object[] {
            "Склад №1",
            "Склад №2",
            "Склад №3",
            "Силос №1"});
            // 
            // lblHvNotes
            // 
            this.lblHvNotes.AutoSize = true;
            this.lblHvNotes.Location = new System.Drawing.Point(15, 126);
            this.lblHvNotes.Text = "Примітки";
            this.lblHvNotes.Name = "lblHvNotes";
            this.lblHvNotes.TabIndex = 18;
            // 
            // txtHvNotes
            // 
            this.txtHvNotes.Location = new System.Drawing.Point(15, 146);
            this.txtHvNotes.Size = new System.Drawing.Size(545, 60);
            this.txtHvNotes.Multiline = true;
            this.txtHvNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHvNotes.Name = "txtHvNotes";
            this.txtHvNotes.TabIndex = 19;
            // 
            // lblYield
            // 
            this.lblYield.AutoSize = false;
            this.lblYield.Location = new System.Drawing.Point(575, 140);
            this.lblYield.Size = new System.Drawing.Size(290, 70);
            this.lblYield.Text = "Урожайність: —";
            this.lblYield.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblYield.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblYield.Name = "lblYield";
            this.lblYield.TabIndex = 20;
            // 
            // btnNewHarvest
            // 
            this.btnNewHarvest.Location = new System.Drawing.Point(900, 34);
            this.btnNewHarvest.Size = new System.Drawing.Size(200, 32);
            this.btnNewHarvest.Text = "Нова партія";
            this.btnNewHarvest.UseVisualStyleBackColor = true;
            this.btnNewHarvest.Name = "btnNewHarvest";
            this.btnNewHarvest.TabIndex = 21;
            this.btnNewHarvest.Click += new System.EventHandler(this.btnNewHarvest_Click);
            // 
            // btnSaveHarvest
            // 
            this.btnSaveHarvest.Location = new System.Drawing.Point(900, 72);
            this.btnSaveHarvest.Size = new System.Drawing.Size(200, 32);
            this.btnSaveHarvest.Text = "Зберегти";
            this.btnSaveHarvest.UseVisualStyleBackColor = true;
            this.btnSaveHarvest.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveHarvest.Name = "btnSaveHarvest";
            this.btnSaveHarvest.TabIndex = 22;
            this.btnSaveHarvest.Click += new System.EventHandler(this.btnSaveHarvest_Click);
            // 
            // btnDeleteHarvest
            // 
            this.btnDeleteHarvest.Location = new System.Drawing.Point(900, 110);
            this.btnDeleteHarvest.Size = new System.Drawing.Size(200, 32);
            this.btnDeleteHarvest.Text = "Видалити";
            this.btnDeleteHarvest.UseVisualStyleBackColor = true;
            this.btnDeleteHarvest.Name = "btnDeleteHarvest";
            this.btnDeleteHarvest.TabIndex = 23;
            this.btnDeleteHarvest.Click += new System.EventHandler(this.btnDeleteHarvest_Click);
            // 
            // panelHarvestFilter
            // 
            this.panelHarvestFilter.Controls.Add(this.lblHarvestYear);
            this.panelHarvestFilter.Controls.Add(this.cbHarvestYear);
            this.panelHarvestFilter.Controls.Add(this.lblHarvestCrop);
            this.panelHarvestFilter.Controls.Add(this.cbHarvestCrop);
            this.panelHarvestFilter.Controls.Add(this.lblHarvestPlot);
            this.panelHarvestFilter.Controls.Add(this.cbHarvestPlot);
            this.panelHarvestFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHarvestFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelHarvestFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelHarvestFilter.Name = "panelHarvestFilter";
            this.panelHarvestFilter.TabIndex = 3;
            // 
            // lblHarvestYear
            // 
            this.lblHarvestYear.AutoSize = true;
            this.lblHarvestYear.Location = new System.Drawing.Point(4, 12);
            this.lblHarvestYear.Text = "Рік:";
            this.lblHarvestYear.Name = "lblHarvestYear";
            this.lblHarvestYear.TabIndex = 0;
            // 
            // cbHarvestYear
            // 
            this.cbHarvestYear.Location = new System.Drawing.Point(40, 8);
            this.cbHarvestYear.Size = new System.Drawing.Size(110, 25);
            this.cbHarvestYear.FormattingEnabled = true;
            this.cbHarvestYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHarvestYear.Name = "cbHarvestYear";
            this.cbHarvestYear.TabIndex = 1;
            this.cbHarvestYear.SelectedIndexChanged += new System.EventHandler(this.HarvestFilter_Changed);
            // 
            // lblHarvestCrop
            // 
            this.lblHarvestCrop.AutoSize = true;
            this.lblHarvestCrop.Location = new System.Drawing.Point(165, 12);
            this.lblHarvestCrop.Text = "Культура:";
            this.lblHarvestCrop.Name = "lblHarvestCrop";
            this.lblHarvestCrop.TabIndex = 2;
            // 
            // cbHarvestCrop
            // 
            this.cbHarvestCrop.Location = new System.Drawing.Point(230, 8);
            this.cbHarvestCrop.Size = new System.Drawing.Size(180, 25);
            this.cbHarvestCrop.FormattingEnabled = true;
            this.cbHarvestCrop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHarvestCrop.Name = "cbHarvestCrop";
            this.cbHarvestCrop.TabIndex = 3;
            this.cbHarvestCrop.SelectedIndexChanged += new System.EventHandler(this.HarvestFilter_Changed);
            // 
            // lblHarvestPlot
            // 
            this.lblHarvestPlot.AutoSize = true;
            this.lblHarvestPlot.Location = new System.Drawing.Point(425, 12);
            this.lblHarvestPlot.Text = "Поле:";
            this.lblHarvestPlot.Name = "lblHarvestPlot";
            this.lblHarvestPlot.TabIndex = 4;
            // 
            // cbHarvestPlot
            // 
            this.cbHarvestPlot.Location = new System.Drawing.Point(470, 8);
            this.cbHarvestPlot.Size = new System.Drawing.Size(300, 25);
            this.cbHarvestPlot.FormattingEnabled = true;
            this.cbHarvestPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHarvestPlot.Name = "cbHarvestPlot";
            this.cbHarvestPlot.TabIndex = 5;
            this.cbHarvestPlot.SelectedIndexChanged += new System.EventHandler(this.HarvestFilter_Changed);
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
            this.lblHeader.Text = "Облік зібраного врожаю";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 4;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // HarvestRegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1160, 760);
            this.Controls.Add(this.dgvHarvest);
            this.Controls.Add(this.lblHarvestTotals);
            this.Controls.Add(this.grpHarvest);
            this.Controls.Add(this.panelHarvestFilter);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.ShowInTaskbar = false;
            this.Name = "HarvestRegisterForm";
            this.Text = "Облік урожаю";
            this.Load += new System.EventHandler(this.HarvestRegisterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHarvest)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHvYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGross)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoisture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelHarvestFilter.ResumeLayout(false);
            this.panelHarvestFilter.PerformLayout();
            this.grpHarvest.ResumeLayout(false);
            this.grpHarvest.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHarvest;
        private System.Windows.Forms.Label lblHarvestTotals;
        private System.Windows.Forms.GroupBox grpHarvest;
        private System.Windows.Forms.Label lblHvPlot;
        private System.Windows.Forms.ComboBox cbHvPlot;
        private System.Windows.Forms.Label lblHvSeason;
        private System.Windows.Forms.ComboBox cbHvSeason;
        private System.Windows.Forms.Label lblHvCrop;
        private System.Windows.Forms.ComboBox cbHvCrop;
        private System.Windows.Forms.Label lblHvYear;
        private System.Windows.Forms.NumericUpDown numHvYear;
        private System.Windows.Forms.Label lblHarvestDate;
        private System.Windows.Forms.DateTimePicker dtpHarvestDate;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.NumericUpDown numGross;
        private System.Windows.Forms.Label lblMoisture;
        private System.Windows.Forms.NumericUpDown numMoisture;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.ComboBox cbQuality;
        private System.Windows.Forms.Label lblStorage;
        private System.Windows.Forms.ComboBox cbStorage;
        private System.Windows.Forms.Label lblHvNotes;
        private System.Windows.Forms.TextBox txtHvNotes;
        private System.Windows.Forms.Label lblYield;
        private System.Windows.Forms.Button btnNewHarvest;
        private System.Windows.Forms.Button btnSaveHarvest;
        private System.Windows.Forms.Button btnDeleteHarvest;
        private System.Windows.Forms.Panel panelHarvestFilter;
        private System.Windows.Forms.Label lblHarvestYear;
        private System.Windows.Forms.ComboBox cbHarvestYear;
        private System.Windows.Forms.Label lblHarvestCrop;
        private System.Windows.Forms.ComboBox cbHarvestCrop;
        private System.Windows.Forms.Label lblHarvestPlot;
        private System.Windows.Forms.ComboBox cbHarvestPlot;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
