namespace AgroManagerERP.Forms
{
    partial class EquipmentRegisterForm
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
            this.dgvEquipment = new System.Windows.Forms.DataGridView();
            this.grpEquipment = new System.Windows.Forms.GroupBox();
            this.lblEqName = new System.Windows.Forms.Label();
            this.txtEqName = new System.Windows.Forms.TextBox();
            this.lblEqType = new System.Windows.Forms.Label();
            this.cbEqType = new System.Windows.Forms.ComboBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblInventory = new System.Windows.Forms.Label();
            this.txtInventory = new System.Windows.Forms.TextBox();
            this.lblMadeYear = new System.Windows.Forms.Label();
            this.numMadeYear = new System.Windows.Forms.NumericUpDown();
            this.lblFuelRate = new System.Windows.Forms.Label();
            this.numFuelRate = new System.Windows.Forms.NumericUpDown();
            this.lblCostPerHa = new System.Windows.Forms.Label();
            this.numCostPerHa = new System.Windows.Forms.NumericUpDown();
            this.lblTechState = new System.Windows.Forms.Label();
            this.cbTechState = new System.Windows.Forms.ComboBox();
            this.lblEqNotes = new System.Windows.Forms.Label();
            this.txtEqNotes = new System.Windows.Forms.TextBox();
            this.lblEqJobs = new System.Windows.Forms.Label();
            this.rtbEqJobs = new System.Windows.Forms.RichTextBox();
            this.btnNewEq = new System.Windows.Forms.Button();
            this.btnSaveEq = new System.Windows.Forms.Button();
            this.btnDeleteEq = new System.Windows.Forms.Button();
            this.panelEqFilter = new System.Windows.Forms.Panel();
            this.lblEqSearch = new System.Windows.Forms.Label();
            this.txtEqSearch = new System.Windows.Forms.TextBox();
            this.lblTypeFilter = new System.Windows.Forms.Label();
            this.cbTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblStateFilter = new System.Windows.Forms.Label();
            this.cbStateFilter = new System.Windows.Forms.ComboBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.grpEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMadeYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFuelRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPerHa)).BeginInit();
            this.panelEqFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvEquipment
            // 
            this.dgvEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEquipment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.TabIndex = 0;
            this.dgvEquipment.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEquipment_CellClick);
            this.dgvEquipment.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvEquipment_DataBindingComplete);
            // 
            // grpEquipment
            // 
            this.grpEquipment.Controls.Add(this.lblEqName);
            this.grpEquipment.Controls.Add(this.txtEqName);
            this.grpEquipment.Controls.Add(this.lblEqType);
            this.grpEquipment.Controls.Add(this.cbEqType);
            this.grpEquipment.Controls.Add(this.lblBrand);
            this.grpEquipment.Controls.Add(this.txtBrand);
            this.grpEquipment.Controls.Add(this.lblModel);
            this.grpEquipment.Controls.Add(this.txtModel);
            this.grpEquipment.Controls.Add(this.lblInventory);
            this.grpEquipment.Controls.Add(this.txtInventory);
            this.grpEquipment.Controls.Add(this.lblMadeYear);
            this.grpEquipment.Controls.Add(this.numMadeYear);
            this.grpEquipment.Controls.Add(this.lblFuelRate);
            this.grpEquipment.Controls.Add(this.numFuelRate);
            this.grpEquipment.Controls.Add(this.lblCostPerHa);
            this.grpEquipment.Controls.Add(this.numCostPerHa);
            this.grpEquipment.Controls.Add(this.lblTechState);
            this.grpEquipment.Controls.Add(this.cbTechState);
            this.grpEquipment.Controls.Add(this.lblEqNotes);
            this.grpEquipment.Controls.Add(this.txtEqNotes);
            this.grpEquipment.Controls.Add(this.lblEqJobs);
            this.grpEquipment.Controls.Add(this.rtbEqJobs);
            this.grpEquipment.Controls.Add(this.btnNewEq);
            this.grpEquipment.Controls.Add(this.btnSaveEq);
            this.grpEquipment.Controls.Add(this.btnDeleteEq);
            this.grpEquipment.Text = "Одиниця техніки";
            this.grpEquipment.Padding = new System.Windows.Forms.Padding(8);
            this.grpEquipment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpEquipment.Size = new System.Drawing.Size(1120, 235);
            this.grpEquipment.Name = "grpEquipment";
            this.grpEquipment.TabIndex = 1;
            // 
            // lblEqName
            // 
            this.lblEqName.AutoSize = true;
            this.lblEqName.Location = new System.Drawing.Point(15, 22);
            this.lblEqName.Text = "Назва *";
            this.lblEqName.Name = "lblEqName";
            this.lblEqName.TabIndex = 0;
            // 
            // txtEqName
            // 
            this.txtEqName.Location = new System.Drawing.Point(15, 42);
            this.txtEqName.Size = new System.Drawing.Size(260, 25);
            this.txtEqName.Name = "txtEqName";
            this.txtEqName.TabIndex = 1;
            // 
            // lblEqType
            // 
            this.lblEqType.AutoSize = true;
            this.lblEqType.Location = new System.Drawing.Point(290, 22);
            this.lblEqType.Text = "Тип *";
            this.lblEqType.Name = "lblEqType";
            this.lblEqType.TabIndex = 2;
            // 
            // cbEqType
            // 
            this.cbEqType.Location = new System.Drawing.Point(290, 42);
            this.cbEqType.Size = new System.Drawing.Size(180, 25);
            this.cbEqType.FormattingEnabled = true;
            this.cbEqType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEqType.Name = "cbEqType";
            this.cbEqType.TabIndex = 3;
            this.cbEqType.Items.AddRange(new object[] {
            "трактор",
            "комбайн",
            "сівалка",
            "плуг",
            "культиватор",
            "обприскувач",
            "вантажний автомобіль"});
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(485, 22);
            this.lblBrand.Text = "Марка";
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.TabIndex = 4;
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(485, 42);
            this.txtBrand.Size = new System.Drawing.Size(150, 25);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.TabIndex = 5;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(650, 22);
            this.lblModel.Text = "Модель";
            this.lblModel.Name = "lblModel";
            this.lblModel.TabIndex = 6;
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(650, 42);
            this.txtModel.Size = new System.Drawing.Size(150, 25);
            this.txtModel.Name = "txtModel";
            this.txtModel.TabIndex = 7;
            // 
            // lblInventory
            // 
            this.lblInventory.AutoSize = true;
            this.lblInventory.Location = new System.Drawing.Point(15, 74);
            this.lblInventory.Text = "Інвентарний № *";
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.TabIndex = 8;
            // 
            // txtInventory
            // 
            this.txtInventory.Location = new System.Drawing.Point(15, 94);
            this.txtInventory.Size = new System.Drawing.Size(120, 25);
            this.txtInventory.Name = "txtInventory";
            this.txtInventory.TabIndex = 9;
            // 
            // lblMadeYear
            // 
            this.lblMadeYear.AutoSize = true;
            this.lblMadeYear.Location = new System.Drawing.Point(150, 74);
            this.lblMadeYear.Text = "Рік випуску";
            this.lblMadeYear.Name = "lblMadeYear";
            this.lblMadeYear.TabIndex = 10;
            // 
            // numMadeYear
            // 
            this.numMadeYear.Location = new System.Drawing.Point(150, 94);
            this.numMadeYear.Size = new System.Drawing.Size(100, 25);
            this.numMadeYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMadeYear.Minimum = new decimal(new int[] {1950, 0, 0, 0});
            this.numMadeYear.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numMadeYear.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMadeYear.Value = new decimal(new int[] {2020, 0, 0, 0});
            this.numMadeYear.Name = "numMadeYear";
            this.numMadeYear.TabIndex = 11;
            // 
            // lblFuelRate
            // 
            this.lblFuelRate.AutoSize = true;
            this.lblFuelRate.Location = new System.Drawing.Point(265, 74);
            this.lblFuelRate.Text = "Пальне, л/га";
            this.lblFuelRate.Name = "lblFuelRate";
            this.lblFuelRate.TabIndex = 12;
            // 
            // numFuelRate
            // 
            this.numFuelRate.Location = new System.Drawing.Point(265, 94);
            this.numFuelRate.Size = new System.Drawing.Size(120, 25);
            this.numFuelRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numFuelRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numFuelRate.Maximum = new decimal(new int[] {500, 0, 0, 0});
            this.numFuelRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numFuelRate.DecimalPlaces = 2;
            this.numFuelRate.ThousandsSeparator = true;
            this.numFuelRate.Name = "numFuelRate";
            this.numFuelRate.TabIndex = 13;
            // 
            // lblCostPerHa
            // 
            this.lblCostPerHa.AutoSize = true;
            this.lblCostPerHa.Location = new System.Drawing.Point(400, 74);
            this.lblCostPerHa.Text = "Вартість, грн/га";
            this.lblCostPerHa.Name = "lblCostPerHa";
            this.lblCostPerHa.TabIndex = 14;
            // 
            // numCostPerHa
            // 
            this.numCostPerHa.Location = new System.Drawing.Point(400, 94);
            this.numCostPerHa.Size = new System.Drawing.Size(130, 25);
            this.numCostPerHa.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCostPerHa.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCostPerHa.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numCostPerHa.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numCostPerHa.DecimalPlaces = 2;
            this.numCostPerHa.ThousandsSeparator = true;
            this.numCostPerHa.Name = "numCostPerHa";
            this.numCostPerHa.TabIndex = 15;
            // 
            // lblTechState
            // 
            this.lblTechState.AutoSize = true;
            this.lblTechState.Location = new System.Drawing.Point(545, 74);
            this.lblTechState.Text = "Технічний стан *";
            this.lblTechState.Name = "lblTechState";
            this.lblTechState.TabIndex = 16;
            // 
            // cbTechState
            // 
            this.cbTechState.Location = new System.Drawing.Point(545, 94);
            this.cbTechState.Size = new System.Drawing.Size(180, 25);
            this.cbTechState.FormattingEnabled = true;
            this.cbTechState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTechState.Name = "cbTechState";
            this.cbTechState.TabIndex = 17;
            this.cbTechState.Items.AddRange(new object[] {
            "Доступна",
            "На роботі",
            "На обслуговуванні"});
            // 
            // lblEqNotes
            // 
            this.lblEqNotes.AutoSize = true;
            this.lblEqNotes.Location = new System.Drawing.Point(15, 126);
            this.lblEqNotes.Text = "Примітки";
            this.lblEqNotes.Name = "lblEqNotes";
            this.lblEqNotes.TabIndex = 18;
            // 
            // txtEqNotes
            // 
            this.txtEqNotes.Location = new System.Drawing.Point(15, 146);
            this.txtEqNotes.Size = new System.Drawing.Size(515, 60);
            this.txtEqNotes.Multiline = true;
            this.txtEqNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEqNotes.Name = "txtEqNotes";
            this.txtEqNotes.TabIndex = 19;
            // 
            // lblEqJobs
            // 
            this.lblEqJobs.AutoSize = true;
            this.lblEqJobs.Location = new System.Drawing.Point(545, 126);
            this.lblEqJobs.Text = "Заплановані роботи техніки";
            this.lblEqJobs.Name = "lblEqJobs";
            this.lblEqJobs.TabIndex = 20;
            // 
            // rtbEqJobs
            // 
            this.rtbEqJobs.Location = new System.Drawing.Point(545, 146);
            this.rtbEqJobs.Size = new System.Drawing.Size(320, 70);
            this.rtbEqJobs.ReadOnly = true;
            this.rtbEqJobs.BackColor = System.Drawing.Color.White;
            this.rtbEqJobs.Text = "";
            this.rtbEqJobs.Name = "rtbEqJobs";
            this.rtbEqJobs.TabIndex = 21;
            // 
            // btnNewEq
            // 
            this.btnNewEq.Location = new System.Drawing.Point(900, 34);
            this.btnNewEq.Size = new System.Drawing.Size(190, 32);
            this.btnNewEq.Text = "Нова техніка";
            this.btnNewEq.UseVisualStyleBackColor = true;
            this.btnNewEq.Name = "btnNewEq";
            this.btnNewEq.TabIndex = 22;
            this.btnNewEq.Click += new System.EventHandler(this.btnNewEq_Click);
            // 
            // btnSaveEq
            // 
            this.btnSaveEq.Location = new System.Drawing.Point(900, 72);
            this.btnSaveEq.Size = new System.Drawing.Size(190, 32);
            this.btnSaveEq.Text = "Зберегти";
            this.btnSaveEq.UseVisualStyleBackColor = true;
            this.btnSaveEq.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveEq.Name = "btnSaveEq";
            this.btnSaveEq.TabIndex = 23;
            this.btnSaveEq.Click += new System.EventHandler(this.btnSaveEq_Click);
            // 
            // btnDeleteEq
            // 
            this.btnDeleteEq.Location = new System.Drawing.Point(900, 110);
            this.btnDeleteEq.Size = new System.Drawing.Size(190, 32);
            this.btnDeleteEq.Text = "Видалити";
            this.btnDeleteEq.UseVisualStyleBackColor = true;
            this.btnDeleteEq.Name = "btnDeleteEq";
            this.btnDeleteEq.TabIndex = 24;
            this.btnDeleteEq.Click += new System.EventHandler(this.btnDeleteEq_Click);
            // 
            // panelEqFilter
            // 
            this.panelEqFilter.Controls.Add(this.lblEqSearch);
            this.panelEqFilter.Controls.Add(this.txtEqSearch);
            this.panelEqFilter.Controls.Add(this.lblTypeFilter);
            this.panelEqFilter.Controls.Add(this.cbTypeFilter);
            this.panelEqFilter.Controls.Add(this.lblStateFilter);
            this.panelEqFilter.Controls.Add(this.cbStateFilter);
            this.panelEqFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEqFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelEqFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelEqFilter.Name = "panelEqFilter";
            this.panelEqFilter.TabIndex = 2;
            // 
            // lblEqSearch
            // 
            this.lblEqSearch.AutoSize = true;
            this.lblEqSearch.Location = new System.Drawing.Point(4, 12);
            this.lblEqSearch.Text = "Пошук:";
            this.lblEqSearch.Name = "lblEqSearch";
            this.lblEqSearch.TabIndex = 0;
            // 
            // txtEqSearch
            // 
            this.txtEqSearch.Location = new System.Drawing.Point(60, 8);
            this.txtEqSearch.Size = new System.Drawing.Size(220, 25);
            this.txtEqSearch.Name = "txtEqSearch";
            this.txtEqSearch.TabIndex = 1;
            this.txtEqSearch.TextChanged += new System.EventHandler(this.EqFilter_Changed);
            // 
            // lblTypeFilter
            // 
            this.lblTypeFilter.AutoSize = true;
            this.lblTypeFilter.Location = new System.Drawing.Point(300, 12);
            this.lblTypeFilter.Text = "Тип:";
            this.lblTypeFilter.Name = "lblTypeFilter";
            this.lblTypeFilter.TabIndex = 2;
            // 
            // cbTypeFilter
            // 
            this.cbTypeFilter.Location = new System.Drawing.Point(335, 8);
            this.cbTypeFilter.Size = new System.Drawing.Size(190, 25);
            this.cbTypeFilter.FormattingEnabled = true;
            this.cbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTypeFilter.Name = "cbTypeFilter";
            this.cbTypeFilter.TabIndex = 3;
            this.cbTypeFilter.Items.AddRange(new object[] {
            "Усі типи",
            "трактор",
            "комбайн",
            "сівалка",
            "плуг",
            "культиватор",
            "обприскувач",
            "вантажний автомобіль"});
            this.cbTypeFilter.SelectedIndexChanged += new System.EventHandler(this.EqFilter_Changed);
            // 
            // lblStateFilter
            // 
            this.lblStateFilter.AutoSize = true;
            this.lblStateFilter.Location = new System.Drawing.Point(545, 12);
            this.lblStateFilter.Text = "Стан:";
            this.lblStateFilter.Name = "lblStateFilter";
            this.lblStateFilter.TabIndex = 4;
            // 
            // cbStateFilter
            // 
            this.cbStateFilter.Location = new System.Drawing.Point(585, 8);
            this.cbStateFilter.Size = new System.Drawing.Size(180, 25);
            this.cbStateFilter.FormattingEnabled = true;
            this.cbStateFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStateFilter.Name = "cbStateFilter";
            this.cbStateFilter.TabIndex = 5;
            this.cbStateFilter.Items.AddRange(new object[] {
            "Усі стани",
            "Доступна",
            "На роботі",
            "На обслуговуванні"});
            this.cbStateFilter.SelectedIndexChanged += new System.EventHandler(this.EqFilter_Changed);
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
            this.lblHeader.Text = "Сільськогосподарська техніка";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 3;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // EquipmentRegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1140, 730);
            this.Controls.Add(this.dgvEquipment);
            this.Controls.Add(this.grpEquipment);
            this.Controls.Add(this.panelEqFilter);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1040, 630);
            this.ShowInTaskbar = false;
            this.Name = "EquipmentRegisterForm";
            this.Text = "Техніка";
            this.Load += new System.EventHandler(this.EquipmentRegisterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMadeYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFuelRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPerHa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelEqFilter.ResumeLayout(false);
            this.panelEqFilter.PerformLayout();
            this.grpEquipment.ResumeLayout(false);
            this.grpEquipment.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEquipment;
        private System.Windows.Forms.GroupBox grpEquipment;
        private System.Windows.Forms.Label lblEqName;
        private System.Windows.Forms.TextBox txtEqName;
        private System.Windows.Forms.Label lblEqType;
        private System.Windows.Forms.ComboBox cbEqType;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblInventory;
        private System.Windows.Forms.TextBox txtInventory;
        private System.Windows.Forms.Label lblMadeYear;
        private System.Windows.Forms.NumericUpDown numMadeYear;
        private System.Windows.Forms.Label lblFuelRate;
        private System.Windows.Forms.NumericUpDown numFuelRate;
        private System.Windows.Forms.Label lblCostPerHa;
        private System.Windows.Forms.NumericUpDown numCostPerHa;
        private System.Windows.Forms.Label lblTechState;
        private System.Windows.Forms.ComboBox cbTechState;
        private System.Windows.Forms.Label lblEqNotes;
        private System.Windows.Forms.TextBox txtEqNotes;
        private System.Windows.Forms.Label lblEqJobs;
        private System.Windows.Forms.RichTextBox rtbEqJobs;
        private System.Windows.Forms.Button btnNewEq;
        private System.Windows.Forms.Button btnSaveEq;
        private System.Windows.Forms.Button btnDeleteEq;
        private System.Windows.Forms.Panel panelEqFilter;
        private System.Windows.Forms.Label lblEqSearch;
        private System.Windows.Forms.TextBox txtEqSearch;
        private System.Windows.Forms.Label lblTypeFilter;
        private System.Windows.Forms.ComboBox cbTypeFilter;
        private System.Windows.Forms.Label lblStateFilter;
        private System.Windows.Forms.ComboBox cbStateFilter;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
