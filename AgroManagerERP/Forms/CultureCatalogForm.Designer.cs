namespace AgroManagerERP.Forms
{
    partial class CultureCatalogForm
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
            this.dgvCrops = new System.Windows.Forms.DataGridView();
            this.grpCrop = new System.Windows.Forms.GroupBox();
            this.lblCropName = new System.Windows.Forms.Label();
            this.txtCropName = new System.Windows.Forms.TextBox();
            this.lblCropGroup = new System.Windows.Forms.Label();
            this.cbCropGroup = new System.Windows.Forms.ComboBox();
            this.lblSeedRate = new System.Windows.Forms.Label();
            this.numSeedRate = new System.Windows.Forms.NumericUpDown();
            this.lblFertRate = new System.Windows.Forms.Label();
            this.numFertRate = new System.Windows.Forms.NumericUpDown();
            this.chkNoRepeat = new System.Windows.Forms.CheckBox();
            this.lblCropNotes = new System.Windows.Forms.Label();
            this.txtCropNotes = new System.Windows.Forms.TextBox();
            this.lblRatesNote = new System.Windows.Forms.Label();
            this.btnNewCrop = new System.Windows.Forms.Button();
            this.btnSaveCrop = new System.Windows.Forms.Button();
            this.btnDeleteCrop = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCrops)).BeginInit();
            this.grpCrop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSeedRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFertRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCrops
            // 
            this.dgvCrops.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCrops.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCrops.Name = "dgvCrops";
            this.dgvCrops.TabIndex = 0;
            this.dgvCrops.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCrops_CellClick);
            // 
            // grpCrop
            // 
            this.grpCrop.Controls.Add(this.lblCropName);
            this.grpCrop.Controls.Add(this.txtCropName);
            this.grpCrop.Controls.Add(this.lblCropGroup);
            this.grpCrop.Controls.Add(this.cbCropGroup);
            this.grpCrop.Controls.Add(this.lblSeedRate);
            this.grpCrop.Controls.Add(this.numSeedRate);
            this.grpCrop.Controls.Add(this.lblFertRate);
            this.grpCrop.Controls.Add(this.numFertRate);
            this.grpCrop.Controls.Add(this.chkNoRepeat);
            this.grpCrop.Controls.Add(this.lblCropNotes);
            this.grpCrop.Controls.Add(this.txtCropNotes);
            this.grpCrop.Controls.Add(this.lblRatesNote);
            this.grpCrop.Controls.Add(this.btnNewCrop);
            this.grpCrop.Controls.Add(this.btnSaveCrop);
            this.grpCrop.Controls.Add(this.btnDeleteCrop);
            this.grpCrop.Text = "Культура";
            this.grpCrop.Padding = new System.Windows.Forms.Padding(8);
            this.grpCrop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpCrop.Size = new System.Drawing.Size(960, 205);
            this.grpCrop.Name = "grpCrop";
            this.grpCrop.TabIndex = 1;
            // 
            // lblCropName
            // 
            this.lblCropName.AutoSize = true;
            this.lblCropName.Location = new System.Drawing.Point(15, 22);
            this.lblCropName.Text = "Назва культури *";
            this.lblCropName.Name = "lblCropName";
            this.lblCropName.TabIndex = 0;
            // 
            // txtCropName
            // 
            this.txtCropName.Location = new System.Drawing.Point(15, 42);
            this.txtCropName.Size = new System.Drawing.Size(220, 25);
            this.txtCropName.Name = "txtCropName";
            this.txtCropName.TabIndex = 1;
            // 
            // lblCropGroup
            // 
            this.lblCropGroup.AutoSize = true;
            this.lblCropGroup.Location = new System.Drawing.Point(250, 22);
            this.lblCropGroup.Text = "Група *";
            this.lblCropGroup.Name = "lblCropGroup";
            this.lblCropGroup.TabIndex = 2;
            // 
            // cbCropGroup
            // 
            this.cbCropGroup.Location = new System.Drawing.Point(250, 42);
            this.cbCropGroup.Size = new System.Drawing.Size(170, 25);
            this.cbCropGroup.FormattingEnabled = true;
            this.cbCropGroup.Name = "cbCropGroup";
            this.cbCropGroup.TabIndex = 3;
            this.cbCropGroup.Items.AddRange(new object[] {
            "Зернові",
            "Олійні",
            "Бобові",
            "Круп'яні",
            "Технічні",
            "Кормові"});
            // 
            // lblSeedRate
            // 
            this.lblSeedRate.AutoSize = true;
            this.lblSeedRate.Location = new System.Drawing.Point(435, 22);
            this.lblSeedRate.Text = "Норма висіву, кг/га";
            this.lblSeedRate.Name = "lblSeedRate";
            this.lblSeedRate.TabIndex = 4;
            // 
            // numSeedRate
            // 
            this.numSeedRate.Location = new System.Drawing.Point(435, 42);
            this.numSeedRate.Size = new System.Drawing.Size(140, 25);
            this.numSeedRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSeedRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numSeedRate.Maximum = new decimal(new int[] {2000, 0, 0, 0});
            this.numSeedRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numSeedRate.DecimalPlaces = 2;
            this.numSeedRate.ThousandsSeparator = true;
            this.numSeedRate.Name = "numSeedRate";
            this.numSeedRate.TabIndex = 5;
            // 
            // lblFertRate
            // 
            this.lblFertRate.AutoSize = true;
            this.lblFertRate.Location = new System.Drawing.Point(590, 22);
            this.lblFertRate.Text = "Норма добрив, кг/га";
            this.lblFertRate.Name = "lblFertRate";
            this.lblFertRate.TabIndex = 6;
            // 
            // numFertRate
            // 
            this.numFertRate.Location = new System.Drawing.Point(590, 42);
            this.numFertRate.Size = new System.Drawing.Size(140, 25);
            this.numFertRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numFertRate.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numFertRate.Maximum = new decimal(new int[] {2000, 0, 0, 0});
            this.numFertRate.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numFertRate.DecimalPlaces = 2;
            this.numFertRate.ThousandsSeparator = true;
            this.numFertRate.Name = "numFertRate";
            this.numFertRate.TabIndex = 7;
            // 
            // chkNoRepeat
            // 
            this.chkNoRepeat.AutoSize = true;
            this.chkNoRepeat.Location = new System.Drawing.Point(15, 80);
            this.chkNoRepeat.Text = "Заборонити повторне вирощування на тому ж полі наступного року";
            this.chkNoRepeat.UseVisualStyleBackColor = true;
            this.chkNoRepeat.Name = "chkNoRepeat";
            this.chkNoRepeat.TabIndex = 8;
            // 
            // lblCropNotes
            // 
            this.lblCropNotes.AutoSize = true;
            this.lblCropNotes.Location = new System.Drawing.Point(15, 110);
            this.lblCropNotes.Text = "Примітки";
            this.lblCropNotes.Name = "lblCropNotes";
            this.lblCropNotes.TabIndex = 9;
            // 
            // txtCropNotes
            // 
            this.txtCropNotes.Location = new System.Drawing.Point(15, 130);
            this.txtCropNotes.Size = new System.Drawing.Size(715, 25);
            this.txtCropNotes.Name = "txtCropNotes";
            this.txtCropNotes.TabIndex = 10;
            // 
            // lblRatesNote
            // 
            this.lblRatesNote.AutoSize = false;
            this.lblRatesNote.Location = new System.Drawing.Point(15, 164);
            this.lblRatesNote.Size = new System.Drawing.Size(715, 22);
            this.lblRatesNote.Text = "Норми — умовні демонстраційні значення, які можна змінювати. Вони не є агрономічними рекомендаціями.";
            this.lblRatesNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblRatesNote.Name = "lblRatesNote";
            this.lblRatesNote.TabIndex = 11;
            // 
            // btnNewCrop
            // 
            this.btnNewCrop.Location = new System.Drawing.Point(760, 34);
            this.btnNewCrop.Size = new System.Drawing.Size(170, 32);
            this.btnNewCrop.Text = "Нова культура";
            this.btnNewCrop.UseVisualStyleBackColor = true;
            this.btnNewCrop.Name = "btnNewCrop";
            this.btnNewCrop.TabIndex = 12;
            this.btnNewCrop.Click += new System.EventHandler(this.btnNewCrop_Click);
            // 
            // btnSaveCrop
            // 
            this.btnSaveCrop.Location = new System.Drawing.Point(760, 72);
            this.btnSaveCrop.Size = new System.Drawing.Size(170, 32);
            this.btnSaveCrop.Text = "Зберегти";
            this.btnSaveCrop.UseVisualStyleBackColor = true;
            this.btnSaveCrop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveCrop.Name = "btnSaveCrop";
            this.btnSaveCrop.TabIndex = 13;
            this.btnSaveCrop.Click += new System.EventHandler(this.btnSaveCrop_Click);
            // 
            // btnDeleteCrop
            // 
            this.btnDeleteCrop.Location = new System.Drawing.Point(760, 110);
            this.btnDeleteCrop.Size = new System.Drawing.Size(170, 32);
            this.btnDeleteCrop.Text = "Видалити";
            this.btnDeleteCrop.UseVisualStyleBackColor = true;
            this.btnDeleteCrop.Name = "btnDeleteCrop";
            this.btnDeleteCrop.TabIndex = 14;
            this.btnDeleteCrop.Click += new System.EventHandler(this.btnDeleteCrop_Click);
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
            this.lblHeader.Text = "Довідник сільськогосподарських культур";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 2;
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // CultureCatalogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(980, 620);
            this.Controls.Add(this.dgvCrops);
            this.Controls.Add(this.grpCrop);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(880, 520);
            this.ShowInTaskbar = false;
            this.Name = "CultureCatalogForm";
            this.Text = "Довідник культур";
            this.Load += new System.EventHandler(this.CultureCatalogForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCrops)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeedRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFertRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.grpCrop.ResumeLayout(false);
            this.grpCrop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCrops;
        private System.Windows.Forms.GroupBox grpCrop;
        private System.Windows.Forms.Label lblCropName;
        private System.Windows.Forms.TextBox txtCropName;
        private System.Windows.Forms.Label lblCropGroup;
        private System.Windows.Forms.ComboBox cbCropGroup;
        private System.Windows.Forms.Label lblSeedRate;
        private System.Windows.Forms.NumericUpDown numSeedRate;
        private System.Windows.Forms.Label lblFertRate;
        private System.Windows.Forms.NumericUpDown numFertRate;
        private System.Windows.Forms.CheckBox chkNoRepeat;
        private System.Windows.Forms.Label lblCropNotes;
        private System.Windows.Forms.TextBox txtCropNotes;
        private System.Windows.Forms.Label lblRatesNote;
        private System.Windows.Forms.Button btnNewCrop;
        private System.Windows.Forms.Button btnSaveCrop;
        private System.Windows.Forms.Button btnDeleteCrop;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
