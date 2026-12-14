namespace AgroManagerERP.Forms
{
    partial class FieldPassportForm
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
            this.rtbPassportPreview = new System.Windows.Forms.RichTextBox();
            this.panelPassportButtons = new System.Windows.Forms.Panel();
            this.btnPreviewPassport = new System.Windows.Forms.Button();
            this.btnExportPassport = new System.Windows.Forms.Button();
            this.btnClosePassport = new System.Windows.Forms.Button();
            this.grpPassportParams = new System.Windows.Forms.GroupBox();
            this.lblPassportPlot = new System.Windows.Forms.Label();
            this.cbPassportPlot = new System.Windows.Forms.ComboBox();
            this.lblPassportFrom = new System.Windows.Forms.Label();
            this.numPassportFrom = new System.Windows.Forms.NumericUpDown();
            this.lblPassportTo = new System.Windows.Forms.Label();
            this.numPassportTo = new System.Windows.Forms.NumericUpDown();
            this.chkOpenAfterExport = new System.Windows.Forms.CheckBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.panelPassportButtons.SuspendLayout();
            this.grpPassportParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPassportFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPassportTo)).BeginInit();
            this.SuspendLayout();
            // 
            // rtbPassportPreview
            // 
            this.rtbPassportPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbPassportPreview.ReadOnly = true;
            this.rtbPassportPreview.BackColor = System.Drawing.Color.White;
            this.rtbPassportPreview.Text = "";
            this.rtbPassportPreview.Name = "rtbPassportPreview";
            this.rtbPassportPreview.TabIndex = 0;
            // 
            // panelPassportButtons
            // 
            this.panelPassportButtons.Controls.Add(this.btnPreviewPassport);
            this.panelPassportButtons.Controls.Add(this.btnExportPassport);
            this.panelPassportButtons.Controls.Add(this.btnClosePassport);
            this.panelPassportButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPassportButtons.Size = new System.Drawing.Size(740, 52);
            this.panelPassportButtons.Name = "panelPassportButtons";
            this.panelPassportButtons.TabIndex = 1;
            // 
            // btnPreviewPassport
            // 
            this.btnPreviewPassport.Location = new System.Drawing.Point(10, 10);
            this.btnPreviewPassport.Size = new System.Drawing.Size(180, 30);
            this.btnPreviewPassport.Text = "Попередній перегляд";
            this.btnPreviewPassport.UseVisualStyleBackColor = true;
            this.btnPreviewPassport.Name = "btnPreviewPassport";
            this.btnPreviewPassport.TabIndex = 0;
            this.btnPreviewPassport.Click += new System.EventHandler(this.btnPreviewPassport_Click);
            // 
            // btnExportPassport
            // 
            this.btnExportPassport.Location = new System.Drawing.Point(200, 10);
            this.btnExportPassport.Size = new System.Drawing.Size(220, 30);
            this.btnExportPassport.Text = "Експорт паспорта поля…";
            this.btnExportPassport.UseVisualStyleBackColor = true;
            this.btnExportPassport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExportPassport.Name = "btnExportPassport";
            this.btnExportPassport.TabIndex = 1;
            this.btnExportPassport.Click += new System.EventHandler(this.btnExportPassport_Click);
            // 
            // btnClosePassport
            // 
            this.btnClosePassport.Location = new System.Drawing.Point(600, 10);
            this.btnClosePassport.Size = new System.Drawing.Size(120, 30);
            this.btnClosePassport.Text = "Закрити";
            this.btnClosePassport.UseVisualStyleBackColor = true;
            this.btnClosePassport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClosePassport.Name = "btnClosePassport";
            this.btnClosePassport.TabIndex = 2;
            this.btnClosePassport.Click += new System.EventHandler(this.btnClosePassport_Click);
            // 
            // grpPassportParams
            // 
            this.grpPassportParams.Controls.Add(this.lblPassportPlot);
            this.grpPassportParams.Controls.Add(this.cbPassportPlot);
            this.grpPassportParams.Controls.Add(this.lblPassportFrom);
            this.grpPassportParams.Controls.Add(this.numPassportFrom);
            this.grpPassportParams.Controls.Add(this.lblPassportTo);
            this.grpPassportParams.Controls.Add(this.numPassportTo);
            this.grpPassportParams.Controls.Add(this.chkOpenAfterExport);
            this.grpPassportParams.Text = "Параметри паспорта";
            this.grpPassportParams.Padding = new System.Windows.Forms.Padding(8);
            this.grpPassportParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPassportParams.Size = new System.Drawing.Size(740, 120);
            this.grpPassportParams.Name = "grpPassportParams";
            this.grpPassportParams.TabIndex = 2;
            // 
            // lblPassportPlot
            // 
            this.lblPassportPlot.AutoSize = true;
            this.lblPassportPlot.Location = new System.Drawing.Point(15, 22);
            this.lblPassportPlot.Text = "Земельна ділянка *";
            this.lblPassportPlot.Name = "lblPassportPlot";
            this.lblPassportPlot.TabIndex = 0;
            // 
            // cbPassportPlot
            // 
            this.cbPassportPlot.Location = new System.Drawing.Point(15, 42);
            this.cbPassportPlot.Size = new System.Drawing.Size(400, 25);
            this.cbPassportPlot.FormattingEnabled = true;
            this.cbPassportPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPassportPlot.Name = "cbPassportPlot";
            this.cbPassportPlot.TabIndex = 1;
            this.cbPassportPlot.SelectedIndexChanged += new System.EventHandler(this.PassportParams_Changed);
            // 
            // lblPassportFrom
            // 
            this.lblPassportFrom.AutoSize = true;
            this.lblPassportFrom.Location = new System.Drawing.Point(430, 22);
            this.lblPassportFrom.Text = "Рік з";
            this.lblPassportFrom.Name = "lblPassportFrom";
            this.lblPassportFrom.TabIndex = 2;
            // 
            // numPassportFrom
            // 
            this.numPassportFrom.Location = new System.Drawing.Point(430, 42);
            this.numPassportFrom.Size = new System.Drawing.Size(90, 25);
            this.numPassportFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPassportFrom.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numPassportFrom.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numPassportFrom.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numPassportFrom.Value = new decimal(new int[] {2024, 0, 0, 0});
            this.numPassportFrom.Name = "numPassportFrom";
            this.numPassportFrom.TabIndex = 3;
            this.numPassportFrom.ValueChanged += new System.EventHandler(this.PassportParams_Changed);
            // 
            // lblPassportTo
            // 
            this.lblPassportTo.AutoSize = true;
            this.lblPassportTo.Location = new System.Drawing.Point(535, 22);
            this.lblPassportTo.Text = "по";
            this.lblPassportTo.Name = "lblPassportTo";
            this.lblPassportTo.TabIndex = 4;
            // 
            // numPassportTo
            // 
            this.numPassportTo.Location = new System.Drawing.Point(535, 42);
            this.numPassportTo.Size = new System.Drawing.Size(90, 25);
            this.numPassportTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPassportTo.Minimum = new decimal(new int[] {2000, 0, 0, 0});
            this.numPassportTo.Maximum = new decimal(new int[] {2100, 0, 0, 0});
            this.numPassportTo.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numPassportTo.Value = new decimal(new int[] {2026, 0, 0, 0});
            this.numPassportTo.Name = "numPassportTo";
            this.numPassportTo.TabIndex = 5;
            this.numPassportTo.ValueChanged += new System.EventHandler(this.PassportParams_Changed);
            // 
            // chkOpenAfterExport
            // 
            this.chkOpenAfterExport.AutoSize = true;
            this.chkOpenAfterExport.Location = new System.Drawing.Point(15, 80);
            this.chkOpenAfterExport.Text = "Відкрити файл після збереження";
            this.chkOpenAfterExport.UseVisualStyleBackColor = true;
            this.chkOpenAfterExport.Checked = true;
            this.chkOpenAfterExport.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOpenAfterExport.Name = "chkOpenAfterExport";
            this.chkOpenAfterExport.TabIndex = 6;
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
            this.lblHeader.Text = "Паспорт земельної ділянки (експорт у Excel)";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 3;
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Книга Excel (*.xlsx)|*.xlsx";
            this.saveFileDialog.Title = "Збереження паспорта поля";
            // 
            // FieldPassportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(760, 580);
            this.Controls.Add(this.rtbPassportPreview);
            this.Controls.Add(this.panelPassportButtons);
            this.Controls.Add(this.grpPassportParams);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(660, 480);
            this.ShowInTaskbar = false;
            this.Name = "FieldPassportForm";
            this.Text = "Паспорт поля";
            this.Load += new System.EventHandler(this.FieldPassportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPassportFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPassportTo)).EndInit();
            this.grpPassportParams.ResumeLayout(false);
            this.grpPassportParams.PerformLayout();
            this.panelPassportButtons.ResumeLayout(false);
            this.panelPassportButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbPassportPreview;
        private System.Windows.Forms.Panel panelPassportButtons;
        private System.Windows.Forms.Button btnPreviewPassport;
        private System.Windows.Forms.Button btnExportPassport;
        private System.Windows.Forms.Button btnClosePassport;
        private System.Windows.Forms.GroupBox grpPassportParams;
        private System.Windows.Forms.Label lblPassportPlot;
        private System.Windows.Forms.ComboBox cbPassportPlot;
        private System.Windows.Forms.Label lblPassportFrom;
        private System.Windows.Forms.NumericUpDown numPassportFrom;
        private System.Windows.Forms.Label lblPassportTo;
        private System.Windows.Forms.NumericUpDown numPassportTo;
        private System.Windows.Forms.CheckBox chkOpenAfterExport;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
