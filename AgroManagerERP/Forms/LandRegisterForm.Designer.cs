namespace AgroManagerERP.Forms
{
    partial class LandRegisterForm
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
            this.tabLand = new System.Windows.Forms.TabControl();
            this.tabRegister = new System.Windows.Forms.TabPage();
            this.dgvPlots = new System.Windows.Forms.DataGridView();
            this.rtbPlotInfo = new System.Windows.Forms.RichTextBox();
            this.grpPlot = new System.Windows.Forms.GroupBox();
            this.lblFieldNo = new System.Windows.Forms.Label();
            this.txtFieldNo = new System.Windows.Forms.TextBox();
            this.lblFieldName = new System.Windows.Forms.Label();
            this.txtFieldName = new System.Windows.Forms.TextBox();
            this.lblCadastral = new System.Windows.Forms.Label();
            this.mtbCadastral = new System.Windows.Forms.MaskedTextBox();
            this.lblArea = new System.Windows.Forms.Label();
            this.numArea = new System.Windows.Forms.NumericUpDown();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblSoil = new System.Windows.Forms.Label();
            this.cbSoil = new System.Windows.Forms.ComboBox();
            this.lblOwner = new System.Windows.Forms.Label();
            this.txtOwner = new System.Windows.Forms.TextBox();
            this.lblTenure = new System.Windows.Forms.Label();
            this.cbTenure = new System.Windows.Forms.ComboBox();
            this.lblLeaseStart = new System.Windows.Forms.Label();
            this.dtpLeaseStart = new System.Windows.Forms.DateTimePicker();
            this.lblLeaseEnd = new System.Windows.Forms.Label();
            this.dtpLeaseEnd = new System.Windows.Forms.DateTimePicker();
            this.lblPlotNotes = new System.Windows.Forms.Label();
            this.txtPlotNotes = new System.Windows.Forms.TextBox();
            this.btnNewPlot = new System.Windows.Forms.Button();
            this.btnSavePlot = new System.Windows.Forms.Button();
            this.btnDeletePlot = new System.Windows.Forms.Button();
            this.panelPlotFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblTenureFilter = new System.Windows.Forms.Label();
            this.cbTenureFilter = new System.Windows.Forms.ComboBox();
            this.btnPassport = new System.Windows.Forms.Button();
            this.tabDocuments = new System.Windows.Forms.TabPage();
            this.panelDocViewer = new System.Windows.Forms.Panel();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.pictureDocument = new System.Windows.Forms.PictureBox();
            this.lblPreviewInfo = new System.Windows.Forms.Label();
            this.panelZoomBar = new System.Windows.Forms.Panel();
            this.chkFitToWindow = new System.Windows.Forms.CheckBox();
            this.lblZoom = new System.Windows.Forms.Label();
            this.numZoom = new System.Windows.Forms.NumericUpDown();
            this.panelDocLeft = new System.Windows.Forms.Panel();
            this.dgvDocuments = new System.Windows.Forms.DataGridView();
            this.grpDocument = new System.Windows.Forms.GroupBox();
            this.lblDocTitle = new System.Windows.Forms.Label();
            this.txtDocTitle = new System.Windows.Forms.TextBox();
            this.lblDocType = new System.Windows.Forms.Label();
            this.cbDocType = new System.Windows.Forms.ComboBox();
            this.lblSelectedFile = new System.Windows.Forms.Label();
            this.btnChooseFile = new System.Windows.Forms.Button();
            this.btnSaveDocument = new System.Windows.Forms.Button();
            this.btnDeleteDocument = new System.Windows.Forms.Button();
            this.btnExportDocument = new System.Windows.Forms.Button();
            this.btnOpenDocument = new System.Windows.Forms.Button();
            this.panelDocTop = new System.Windows.Forms.Panel();
            this.lblDocPlot = new System.Windows.Forms.Label();
            this.cbDocPlot = new System.Windows.Forms.ComboBox();
            this.lblDocHint = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabLand.SuspendLayout();
            this.tabRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlots)).BeginInit();
            this.grpPlot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).BeginInit();
            this.panelPlotFilter.SuspendLayout();
            this.tabDocuments.SuspendLayout();
            this.panelDocViewer.SuspendLayout();
            this.panelPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureDocument)).BeginInit();
            this.panelZoomBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numZoom)).BeginInit();
            this.panelDocLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            this.grpDocument.SuspendLayout();
            this.panelDocTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabLand
            // 
            this.tabLand.Controls.Add(this.tabRegister);
            this.tabLand.Controls.Add(this.tabDocuments);
            this.tabLand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLand.Name = "tabLand";
            this.tabLand.TabIndex = 0;
            // 
            // tabRegister
            // 
            this.tabRegister.Controls.Add(this.dgvPlots);
            this.tabRegister.Controls.Add(this.rtbPlotInfo);
            this.tabRegister.Controls.Add(this.grpPlot);
            this.tabRegister.Controls.Add(this.panelPlotFilter);
            this.tabRegister.Text = "Реєстр полів";
            this.tabRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabRegister.Padding = new System.Windows.Forms.Padding(6);
            this.tabRegister.Name = "tabRegister";
            this.tabRegister.TabIndex = 0;
            // 
            // dgvPlots
            // 
            this.dgvPlots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPlots.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlots.Name = "dgvPlots";
            this.dgvPlots.TabIndex = 0;
            this.dgvPlots.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlots_CellClick);
            // 
            // rtbPlotInfo
            // 
            this.rtbPlotInfo.Dock = System.Windows.Forms.DockStyle.Right;
            this.rtbPlotInfo.Size = new System.Drawing.Size(300, 300);
            this.rtbPlotInfo.ReadOnly = true;
            this.rtbPlotInfo.BackColor = System.Drawing.Color.White;
            this.rtbPlotInfo.Text = "";
            this.rtbPlotInfo.Name = "rtbPlotInfo";
            this.rtbPlotInfo.TabIndex = 1;
            // 
            // grpPlot
            // 
            this.grpPlot.Controls.Add(this.lblFieldNo);
            this.grpPlot.Controls.Add(this.txtFieldNo);
            this.grpPlot.Controls.Add(this.lblFieldName);
            this.grpPlot.Controls.Add(this.txtFieldName);
            this.grpPlot.Controls.Add(this.lblCadastral);
            this.grpPlot.Controls.Add(this.mtbCadastral);
            this.grpPlot.Controls.Add(this.lblArea);
            this.grpPlot.Controls.Add(this.numArea);
            this.grpPlot.Controls.Add(this.lblLocation);
            this.grpPlot.Controls.Add(this.txtLocation);
            this.grpPlot.Controls.Add(this.lblSoil);
            this.grpPlot.Controls.Add(this.cbSoil);
            this.grpPlot.Controls.Add(this.lblOwner);
            this.grpPlot.Controls.Add(this.txtOwner);
            this.grpPlot.Controls.Add(this.lblTenure);
            this.grpPlot.Controls.Add(this.cbTenure);
            this.grpPlot.Controls.Add(this.lblLeaseStart);
            this.grpPlot.Controls.Add(this.dtpLeaseStart);
            this.grpPlot.Controls.Add(this.lblLeaseEnd);
            this.grpPlot.Controls.Add(this.dtpLeaseEnd);
            this.grpPlot.Controls.Add(this.lblPlotNotes);
            this.grpPlot.Controls.Add(this.txtPlotNotes);
            this.grpPlot.Controls.Add(this.btnNewPlot);
            this.grpPlot.Controls.Add(this.btnSavePlot);
            this.grpPlot.Controls.Add(this.btnDeletePlot);
            this.grpPlot.Text = "Картка земельної ділянки";
            this.grpPlot.Padding = new System.Windows.Forms.Padding(8);
            this.grpPlot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpPlot.Size = new System.Drawing.Size(1130, 235);
            this.grpPlot.Name = "grpPlot";
            this.grpPlot.TabIndex = 2;
            // 
            // lblFieldNo
            // 
            this.lblFieldNo.AutoSize = true;
            this.lblFieldNo.Location = new System.Drawing.Point(15, 22);
            this.lblFieldNo.Text = "Номер поля *";
            this.lblFieldNo.Name = "lblFieldNo";
            this.lblFieldNo.TabIndex = 0;
            // 
            // txtFieldNo
            // 
            this.txtFieldNo.Location = new System.Drawing.Point(15, 42);
            this.txtFieldNo.Size = new System.Drawing.Size(95, 25);
            this.txtFieldNo.Name = "txtFieldNo";
            this.txtFieldNo.TabIndex = 1;
            // 
            // lblFieldName
            // 
            this.lblFieldName.AutoSize = true;
            this.lblFieldName.Location = new System.Drawing.Point(125, 22);
            this.lblFieldName.Text = "Назва поля *";
            this.lblFieldName.Name = "lblFieldName";
            this.lblFieldName.TabIndex = 2;
            // 
            // txtFieldName
            // 
            this.txtFieldName.Location = new System.Drawing.Point(125, 42);
            this.txtFieldName.Size = new System.Drawing.Size(230, 25);
            this.txtFieldName.Name = "txtFieldName";
            this.txtFieldName.TabIndex = 3;
            // 
            // lblCadastral
            // 
            this.lblCadastral.AutoSize = true;
            this.lblCadastral.Location = new System.Drawing.Point(370, 22);
            this.lblCadastral.Text = "Кадастровий номер *";
            this.lblCadastral.Name = "lblCadastral";
            this.lblCadastral.TabIndex = 4;
            // 
            // mtbCadastral
            // 
            this.mtbCadastral.Location = new System.Drawing.Point(370, 42);
            this.mtbCadastral.Size = new System.Drawing.Size(210, 25);
            this.mtbCadastral.Mask = "0000000000:00:000:0000";
            this.mtbCadastral.Name = "mtbCadastral";
            this.mtbCadastral.TabIndex = 5;
            // 
            // lblArea
            // 
            this.lblArea.AutoSize = true;
            this.lblArea.Location = new System.Drawing.Point(595, 22);
            this.lblArea.Text = "Площа, га *";
            this.lblArea.Name = "lblArea";
            this.lblArea.TabIndex = 6;
            // 
            // numArea
            // 
            this.numArea.Location = new System.Drawing.Point(595, 42);
            this.numArea.Size = new System.Drawing.Size(120, 25);
            this.numArea.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numArea.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numArea.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numArea.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numArea.DecimalPlaces = 2;
            this.numArea.ThousandsSeparator = true;
            this.numArea.Name = "numArea";
            this.numArea.TabIndex = 7;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(15, 74);
            this.lblLocation.Text = "Місце розташування";
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.TabIndex = 8;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(15, 94);
            this.txtLocation.Size = new System.Drawing.Size(340, 25);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.TabIndex = 9;
            // 
            // lblSoil
            // 
            this.lblSoil.AutoSize = true;
            this.lblSoil.Location = new System.Drawing.Point(370, 74);
            this.lblSoil.Text = "Тип ґрунту";
            this.lblSoil.Name = "lblSoil";
            this.lblSoil.TabIndex = 10;
            // 
            // cbSoil
            // 
            this.cbSoil.Location = new System.Drawing.Point(370, 94);
            this.cbSoil.Size = new System.Drawing.Size(210, 25);
            this.cbSoil.FormattingEnabled = true;
            this.cbSoil.Name = "cbSoil";
            this.cbSoil.TabIndex = 11;
            this.cbSoil.Items.AddRange(new object[] {
            "Чорнозем типовий",
            "Чорнозем звичайний",
            "Чорнозем опідзолений",
            "Сірий лісовий",
            "Темно-сірий опідзолений",
            "Лучно-чорноземний",
            "Дерново-підзолистий"});
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.Location = new System.Drawing.Point(595, 74);
            this.lblOwner.Text = "Власник *";
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.TabIndex = 12;
            // 
            // txtOwner
            // 
            this.txtOwner.Location = new System.Drawing.Point(595, 94);
            this.txtOwner.Size = new System.Drawing.Size(270, 25);
            this.txtOwner.Name = "txtOwner";
            this.txtOwner.TabIndex = 13;
            // 
            // lblTenure
            // 
            this.lblTenure.AutoSize = true;
            this.lblTenure.Location = new System.Drawing.Point(15, 126);
            this.lblTenure.Text = "Тип користування *";
            this.lblTenure.Name = "lblTenure";
            this.lblTenure.TabIndex = 14;
            // 
            // cbTenure
            // 
            this.cbTenure.Location = new System.Drawing.Point(15, 146);
            this.cbTenure.Size = new System.Drawing.Size(150, 25);
            this.cbTenure.FormattingEnabled = true;
            this.cbTenure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTenure.Name = "cbTenure";
            this.cbTenure.TabIndex = 15;
            this.cbTenure.Items.AddRange(new object[] {
            "Власність",
            "Оренда"});
            this.cbTenure.SelectedIndexChanged += new System.EventHandler(this.cbTenure_SelectedIndexChanged);
            // 
            // lblLeaseStart
            // 
            this.lblLeaseStart.AutoSize = true;
            this.lblLeaseStart.Location = new System.Drawing.Point(180, 126);
            this.lblLeaseStart.Text = "Початок оренди";
            this.lblLeaseStart.Name = "lblLeaseStart";
            this.lblLeaseStart.TabIndex = 16;
            // 
            // dtpLeaseStart
            // 
            this.dtpLeaseStart.Location = new System.Drawing.Point(180, 146);
            this.dtpLeaseStart.Size = new System.Drawing.Size(140, 25);
            this.dtpLeaseStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLeaseStart.Name = "dtpLeaseStart";
            this.dtpLeaseStart.TabIndex = 17;
            // 
            // lblLeaseEnd
            // 
            this.lblLeaseEnd.AutoSize = true;
            this.lblLeaseEnd.Location = new System.Drawing.Point(335, 126);
            this.lblLeaseEnd.Text = "Завершення оренди";
            this.lblLeaseEnd.Name = "lblLeaseEnd";
            this.lblLeaseEnd.TabIndex = 18;
            // 
            // dtpLeaseEnd
            // 
            this.dtpLeaseEnd.Location = new System.Drawing.Point(335, 146);
            this.dtpLeaseEnd.Size = new System.Drawing.Size(140, 25);
            this.dtpLeaseEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLeaseEnd.Name = "dtpLeaseEnd";
            this.dtpLeaseEnd.TabIndex = 19;
            // 
            // lblPlotNotes
            // 
            this.lblPlotNotes.AutoSize = true;
            this.lblPlotNotes.Location = new System.Drawing.Point(490, 126);
            this.lblPlotNotes.Text = "Примітки";
            this.lblPlotNotes.Name = "lblPlotNotes";
            this.lblPlotNotes.TabIndex = 20;
            // 
            // txtPlotNotes
            // 
            this.txtPlotNotes.Location = new System.Drawing.Point(490, 146);
            this.txtPlotNotes.Size = new System.Drawing.Size(375, 60);
            this.txtPlotNotes.Multiline = true;
            this.txtPlotNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPlotNotes.Name = "txtPlotNotes";
            this.txtPlotNotes.TabIndex = 21;
            // 
            // btnNewPlot
            // 
            this.btnNewPlot.Location = new System.Drawing.Point(900, 34);
            this.btnNewPlot.Size = new System.Drawing.Size(200, 32);
            this.btnNewPlot.Text = "Нове поле";
            this.btnNewPlot.UseVisualStyleBackColor = true;
            this.btnNewPlot.Name = "btnNewPlot";
            this.btnNewPlot.TabIndex = 22;
            this.btnNewPlot.Click += new System.EventHandler(this.btnNewPlot_Click);
            // 
            // btnSavePlot
            // 
            this.btnSavePlot.Location = new System.Drawing.Point(900, 72);
            this.btnSavePlot.Size = new System.Drawing.Size(200, 32);
            this.btnSavePlot.Text = "Зберегти";
            this.btnSavePlot.UseVisualStyleBackColor = true;
            this.btnSavePlot.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSavePlot.Name = "btnSavePlot";
            this.btnSavePlot.TabIndex = 23;
            this.btnSavePlot.Click += new System.EventHandler(this.btnSavePlot_Click);
            // 
            // btnDeletePlot
            // 
            this.btnDeletePlot.Location = new System.Drawing.Point(900, 110);
            this.btnDeletePlot.Size = new System.Drawing.Size(200, 32);
            this.btnDeletePlot.Text = "Видалити";
            this.btnDeletePlot.UseVisualStyleBackColor = true;
            this.btnDeletePlot.Name = "btnDeletePlot";
            this.btnDeletePlot.TabIndex = 24;
            this.btnDeletePlot.Click += new System.EventHandler(this.btnDeletePlot_Click);
            // 
            // panelPlotFilter
            // 
            this.panelPlotFilter.Controls.Add(this.lblSearch);
            this.panelPlotFilter.Controls.Add(this.txtSearch);
            this.panelPlotFilter.Controls.Add(this.lblTenureFilter);
            this.panelPlotFilter.Controls.Add(this.cbTenureFilter);
            this.panelPlotFilter.Controls.Add(this.btnPassport);
            this.panelPlotFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPlotFilter.Size = new System.Drawing.Size(1100, 46);
            this.panelPlotFilter.Padding = new System.Windows.Forms.Padding(6);
            this.panelPlotFilter.Name = "panelPlotFilter";
            this.panelPlotFilter.TabIndex = 3;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(4, 12);
            this.lblSearch.Text = "Пошук (назва або кадастровий №):";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(225, 8);
            this.txtSearch.Size = new System.Drawing.Size(240, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblTenureFilter
            // 
            this.lblTenureFilter.AutoSize = true;
            this.lblTenureFilter.Location = new System.Drawing.Point(485, 12);
            this.lblTenureFilter.Text = "Користування:";
            this.lblTenureFilter.Name = "lblTenureFilter";
            this.lblTenureFilter.TabIndex = 2;
            // 
            // cbTenureFilter
            // 
            this.cbTenureFilter.Location = new System.Drawing.Point(585, 8);
            this.cbTenureFilter.Size = new System.Drawing.Size(150, 25);
            this.cbTenureFilter.FormattingEnabled = true;
            this.cbTenureFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTenureFilter.Name = "cbTenureFilter";
            this.cbTenureFilter.TabIndex = 3;
            this.cbTenureFilter.Items.AddRange(new object[] {
            "Усі",
            "Власність",
            "Оренда"});
            this.cbTenureFilter.SelectedIndexChanged += new System.EventHandler(this.cbTenureFilter_SelectedIndexChanged);
            // 
            // btnPassport
            // 
            this.btnPassport.Location = new System.Drawing.Point(760, 6);
            this.btnPassport.Size = new System.Drawing.Size(200, 30);
            this.btnPassport.Text = "Паспорт поля в Excel…";
            this.btnPassport.UseVisualStyleBackColor = true;
            this.btnPassport.Name = "btnPassport";
            this.btnPassport.TabIndex = 4;
            this.btnPassport.Click += new System.EventHandler(this.btnPassport_Click);
            // 
            // tabDocuments
            // 
            this.tabDocuments.Controls.Add(this.panelDocViewer);
            this.tabDocuments.Controls.Add(this.panelDocLeft);
            this.tabDocuments.Controls.Add(this.panelDocTop);
            this.tabDocuments.Text = "Документи поля";
            this.tabDocuments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.tabDocuments.Padding = new System.Windows.Forms.Padding(6);
            this.tabDocuments.Name = "tabDocuments";
            this.tabDocuments.TabIndex = 1;
            // 
            // panelDocViewer
            // 
            this.panelDocViewer.Controls.Add(this.panelPreview);
            this.panelDocViewer.Controls.Add(this.lblPreviewInfo);
            this.panelDocViewer.Controls.Add(this.panelZoomBar);
            this.panelDocViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDocViewer.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.panelDocViewer.Name = "panelDocViewer";
            this.panelDocViewer.TabIndex = 0;
            // 
            // panelPreview
            // 
            this.panelPreview.Controls.Add(this.pictureDocument);
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPreview.AutoScroll = true;
            this.panelPreview.BackColor = System.Drawing.Color.White;
            this.panelPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPreview.Name = "panelPreview";
            this.panelPreview.TabIndex = 0;
            // 
            // pictureDocument
            // 
            this.pictureDocument.Location = new System.Drawing.Point(0, 0);
            this.pictureDocument.Size = new System.Drawing.Size(200, 200);
            this.pictureDocument.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureDocument.TabStop = false;
            this.pictureDocument.Name = "pictureDocument";
            this.pictureDocument.TabIndex = 0;
            // 
            // lblPreviewInfo
            // 
            this.lblPreviewInfo.AutoSize = false;
            this.lblPreviewInfo.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewInfo.Size = new System.Drawing.Size(600, 30);
            this.lblPreviewInfo.Text = "Документ не вибрано";
            this.lblPreviewInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblPreviewInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPreviewInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPreviewInfo.Name = "lblPreviewInfo";
            this.lblPreviewInfo.TabIndex = 1;
            // 
            // panelZoomBar
            // 
            this.panelZoomBar.Controls.Add(this.chkFitToWindow);
            this.panelZoomBar.Controls.Add(this.lblZoom);
            this.panelZoomBar.Controls.Add(this.numZoom);
            this.panelZoomBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelZoomBar.Size = new System.Drawing.Size(600, 42);
            this.panelZoomBar.Name = "panelZoomBar";
            this.panelZoomBar.TabIndex = 2;
            // 
            // chkFitToWindow
            // 
            this.chkFitToWindow.AutoSize = true;
            this.chkFitToWindow.Location = new System.Drawing.Point(6, 12);
            this.chkFitToWindow.Text = "Підлаштувати під вікно";
            this.chkFitToWindow.UseVisualStyleBackColor = true;
            this.chkFitToWindow.Checked = true;
            this.chkFitToWindow.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFitToWindow.Name = "chkFitToWindow";
            this.chkFitToWindow.TabIndex = 0;
            this.chkFitToWindow.CheckedChanged += new System.EventHandler(this.chkFitToWindow_CheckedChanged);
            // 
            // lblZoom
            // 
            this.lblZoom.AutoSize = true;
            this.lblZoom.Location = new System.Drawing.Point(210, 13);
            this.lblZoom.Text = "Масштаб, %:";
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.TabIndex = 1;
            // 
            // numZoom
            // 
            this.numZoom.Location = new System.Drawing.Point(300, 10);
            this.numZoom.Size = new System.Drawing.Size(80, 25);
            this.numZoom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numZoom.Minimum = new decimal(new int[] {10, 0, 0, 0});
            this.numZoom.Maximum = new decimal(new int[] {400, 0, 0, 0});
            this.numZoom.Increment = new decimal(new int[] {10, 0, 0, 0});
            this.numZoom.Value = new decimal(new int[] {100, 0, 0, 0});
            this.numZoom.Name = "numZoom";
            this.numZoom.TabIndex = 2;
            this.numZoom.ValueChanged += new System.EventHandler(this.numZoom_ValueChanged);
            // 
            // panelDocLeft
            // 
            this.panelDocLeft.Controls.Add(this.dgvDocuments);
            this.panelDocLeft.Controls.Add(this.grpDocument);
            this.panelDocLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDocLeft.Size = new System.Drawing.Size(480, 600);
            this.panelDocLeft.Name = "panelDocLeft";
            this.panelDocLeft.TabIndex = 1;
            // 
            // dgvDocuments
            // 
            this.dgvDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.TabIndex = 0;
            this.dgvDocuments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocuments_CellClick);
            // 
            // grpDocument
            // 
            this.grpDocument.Controls.Add(this.lblDocTitle);
            this.grpDocument.Controls.Add(this.txtDocTitle);
            this.grpDocument.Controls.Add(this.lblDocType);
            this.grpDocument.Controls.Add(this.cbDocType);
            this.grpDocument.Controls.Add(this.lblSelectedFile);
            this.grpDocument.Controls.Add(this.btnChooseFile);
            this.grpDocument.Controls.Add(this.btnSaveDocument);
            this.grpDocument.Controls.Add(this.btnDeleteDocument);
            this.grpDocument.Controls.Add(this.btnExportDocument);
            this.grpDocument.Controls.Add(this.btnOpenDocument);
            this.grpDocument.Text = "Документ";
            this.grpDocument.Padding = new System.Windows.Forms.Padding(8);
            this.grpDocument.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpDocument.Size = new System.Drawing.Size(480, 220);
            this.grpDocument.Name = "grpDocument";
            this.grpDocument.TabIndex = 1;
            // 
            // lblDocTitle
            // 
            this.lblDocTitle.AutoSize = true;
            this.lblDocTitle.Location = new System.Drawing.Point(15, 22);
            this.lblDocTitle.Text = "Назва документа *";
            this.lblDocTitle.Name = "lblDocTitle";
            this.lblDocTitle.TabIndex = 0;
            // 
            // txtDocTitle
            // 
            this.txtDocTitle.Location = new System.Drawing.Point(15, 42);
            this.txtDocTitle.Size = new System.Drawing.Size(440, 25);
            this.txtDocTitle.Name = "txtDocTitle";
            this.txtDocTitle.TabIndex = 1;
            // 
            // lblDocType
            // 
            this.lblDocType.AutoSize = true;
            this.lblDocType.Location = new System.Drawing.Point(15, 74);
            this.lblDocType.Text = "Тип документа *";
            this.lblDocType.Name = "lblDocType";
            this.lblDocType.TabIndex = 2;
            // 
            // cbDocType
            // 
            this.cbDocType.Location = new System.Drawing.Point(15, 94);
            this.cbDocType.Size = new System.Drawing.Size(210, 25);
            this.cbDocType.FormattingEnabled = true;
            this.cbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDocType.Name = "cbDocType";
            this.cbDocType.TabIndex = 3;
            this.cbDocType.Items.AddRange(new object[] {
            "Карта поля",
            "Схема ділянки",
            "Договір оренди",
            "Інший документ"});
            // 
            // lblSelectedFile
            // 
            this.lblSelectedFile.AutoSize = false;
            this.lblSelectedFile.Location = new System.Drawing.Point(235, 90);
            this.lblSelectedFile.Size = new System.Drawing.Size(220, 40);
            this.lblSelectedFile.Text = "Файл не вибрано";
            this.lblSelectedFile.ForeColor = System.Drawing.Color.DimGray;
            this.lblSelectedFile.Name = "lblSelectedFile";
            this.lblSelectedFile.TabIndex = 4;
            // 
            // btnChooseFile
            // 
            this.btnChooseFile.Location = new System.Drawing.Point(15, 134);
            this.btnChooseFile.Size = new System.Drawing.Size(140, 30);
            this.btnChooseFile.Text = "Вибрати файл…";
            this.btnChooseFile.UseVisualStyleBackColor = true;
            this.btnChooseFile.Name = "btnChooseFile";
            this.btnChooseFile.TabIndex = 5;
            this.btnChooseFile.Click += new System.EventHandler(this.btnChooseFile_Click);
            // 
            // btnSaveDocument
            // 
            this.btnSaveDocument.Location = new System.Drawing.Point(165, 134);
            this.btnSaveDocument.Size = new System.Drawing.Size(140, 30);
            this.btnSaveDocument.Text = "Зберегти в базу";
            this.btnSaveDocument.UseVisualStyleBackColor = true;
            this.btnSaveDocument.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveDocument.Name = "btnSaveDocument";
            this.btnSaveDocument.TabIndex = 6;
            this.btnSaveDocument.Click += new System.EventHandler(this.btnSaveDocument_Click);
            // 
            // btnDeleteDocument
            // 
            this.btnDeleteDocument.Location = new System.Drawing.Point(315, 134);
            this.btnDeleteDocument.Size = new System.Drawing.Size(140, 30);
            this.btnDeleteDocument.Text = "Видалити";
            this.btnDeleteDocument.UseVisualStyleBackColor = true;
            this.btnDeleteDocument.Name = "btnDeleteDocument";
            this.btnDeleteDocument.TabIndex = 7;
            this.btnDeleteDocument.Click += new System.EventHandler(this.btnDeleteDocument_Click);
            // 
            // btnExportDocument
            // 
            this.btnExportDocument.Location = new System.Drawing.Point(15, 172);
            this.btnExportDocument.Size = new System.Drawing.Size(140, 30);
            this.btnExportDocument.Text = "Зберегти копію…";
            this.btnExportDocument.UseVisualStyleBackColor = true;
            this.btnExportDocument.Name = "btnExportDocument";
            this.btnExportDocument.TabIndex = 8;
            this.btnExportDocument.Click += new System.EventHandler(this.btnExportDocument_Click);
            // 
            // btnOpenDocument
            // 
            this.btnOpenDocument.Location = new System.Drawing.Point(165, 172);
            this.btnOpenDocument.Size = new System.Drawing.Size(140, 30);
            this.btnOpenDocument.Text = "Відкрити у Windows";
            this.btnOpenDocument.UseVisualStyleBackColor = true;
            this.btnOpenDocument.Name = "btnOpenDocument";
            this.btnOpenDocument.TabIndex = 9;
            this.btnOpenDocument.Click += new System.EventHandler(this.btnOpenDocument_Click);
            // 
            // panelDocTop
            // 
            this.panelDocTop.Controls.Add(this.lblDocPlot);
            this.panelDocTop.Controls.Add(this.cbDocPlot);
            this.panelDocTop.Controls.Add(this.lblDocHint);
            this.panelDocTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDocTop.Size = new System.Drawing.Size(1100, 46);
            this.panelDocTop.Padding = new System.Windows.Forms.Padding(6);
            this.panelDocTop.Name = "panelDocTop";
            this.panelDocTop.TabIndex = 2;
            // 
            // lblDocPlot
            // 
            this.lblDocPlot.AutoSize = true;
            this.lblDocPlot.Location = new System.Drawing.Point(4, 12);
            this.lblDocPlot.Text = "Поле:";
            this.lblDocPlot.Name = "lblDocPlot";
            this.lblDocPlot.TabIndex = 0;
            // 
            // cbDocPlot
            // 
            this.cbDocPlot.Location = new System.Drawing.Point(55, 8);
            this.cbDocPlot.Size = new System.Drawing.Size(330, 25);
            this.cbDocPlot.FormattingEnabled = true;
            this.cbDocPlot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDocPlot.Name = "cbDocPlot";
            this.cbDocPlot.TabIndex = 1;
            this.cbDocPlot.SelectedIndexChanged += new System.EventHandler(this.cbDocPlot_SelectedIndexChanged);
            // 
            // lblDocHint
            // 
            this.lblDocHint.AutoSize = true;
            this.lblDocHint.Location = new System.Drawing.Point(400, 12);
            this.lblDocHint.Text = "Формати: JPG, JPEG, PNG, PDF; розмір до 20 МБ";
            this.lblDocHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblDocHint.Name = "lblDocHint";
            this.lblDocHint.TabIndex = 2;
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
            this.lblHeader.Text = "Земельні ділянки: реєстр полів, карти та договори";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Документи (*.jpg;*.jpeg;*.png;*.pdf)|*.jpg;*.jpeg;*.png;*.pdf";
            this.openFileDialog.Title = "Виберіть карту, схему або договір";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Title = "Збереження копії документа";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // LandRegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1160, 760);
            this.Controls.Add(this.tabLand);
            this.Controls.Add(this.lblHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.ShowInTaskbar = false;
            this.Name = "LandRegisterForm";
            this.Text = "Земельні ділянки";
            this.Load += new System.EventHandler(this.LandRegisterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureDocument)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelDocTop.ResumeLayout(false);
            this.panelDocTop.PerformLayout();
            this.grpDocument.ResumeLayout(false);
            this.grpDocument.PerformLayout();
            this.panelDocLeft.ResumeLayout(false);
            this.panelDocLeft.PerformLayout();
            this.panelZoomBar.ResumeLayout(false);
            this.panelZoomBar.PerformLayout();
            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();
            this.panelDocViewer.ResumeLayout(false);
            this.panelDocViewer.PerformLayout();
            this.tabDocuments.ResumeLayout(false);
            this.tabDocuments.PerformLayout();
            this.panelPlotFilter.ResumeLayout(false);
            this.panelPlotFilter.PerformLayout();
            this.grpPlot.ResumeLayout(false);
            this.grpPlot.PerformLayout();
            this.tabRegister.ResumeLayout(false);
            this.tabRegister.PerformLayout();
            this.tabLand.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabLand;
        private System.Windows.Forms.TabPage tabRegister;
        private System.Windows.Forms.DataGridView dgvPlots;
        private System.Windows.Forms.RichTextBox rtbPlotInfo;
        private System.Windows.Forms.GroupBox grpPlot;
        private System.Windows.Forms.Label lblFieldNo;
        private System.Windows.Forms.TextBox txtFieldNo;
        private System.Windows.Forms.Label lblFieldName;
        private System.Windows.Forms.TextBox txtFieldName;
        private System.Windows.Forms.Label lblCadastral;
        private System.Windows.Forms.MaskedTextBox mtbCadastral;
        private System.Windows.Forms.Label lblArea;
        private System.Windows.Forms.NumericUpDown numArea;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblSoil;
        private System.Windows.Forms.ComboBox cbSoil;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox txtOwner;
        private System.Windows.Forms.Label lblTenure;
        private System.Windows.Forms.ComboBox cbTenure;
        private System.Windows.Forms.Label lblLeaseStart;
        private System.Windows.Forms.DateTimePicker dtpLeaseStart;
        private System.Windows.Forms.Label lblLeaseEnd;
        private System.Windows.Forms.DateTimePicker dtpLeaseEnd;
        private System.Windows.Forms.Label lblPlotNotes;
        private System.Windows.Forms.TextBox txtPlotNotes;
        private System.Windows.Forms.Button btnNewPlot;
        private System.Windows.Forms.Button btnSavePlot;
        private System.Windows.Forms.Button btnDeletePlot;
        private System.Windows.Forms.Panel panelPlotFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblTenureFilter;
        private System.Windows.Forms.ComboBox cbTenureFilter;
        private System.Windows.Forms.Button btnPassport;
        private System.Windows.Forms.TabPage tabDocuments;
        private System.Windows.Forms.Panel panelDocViewer;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.PictureBox pictureDocument;
        private System.Windows.Forms.Label lblPreviewInfo;
        private System.Windows.Forms.Panel panelZoomBar;
        private System.Windows.Forms.CheckBox chkFitToWindow;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.NumericUpDown numZoom;
        private System.Windows.Forms.Panel panelDocLeft;
        private System.Windows.Forms.DataGridView dgvDocuments;
        private System.Windows.Forms.GroupBox grpDocument;
        private System.Windows.Forms.Label lblDocTitle;
        private System.Windows.Forms.TextBox txtDocTitle;
        private System.Windows.Forms.Label lblDocType;
        private System.Windows.Forms.ComboBox cbDocType;
        private System.Windows.Forms.Label lblSelectedFile;
        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.Button btnSaveDocument;
        private System.Windows.Forms.Button btnDeleteDocument;
        private System.Windows.Forms.Button btnExportDocument;
        private System.Windows.Forms.Button btnOpenDocument;
        private System.Windows.Forms.Panel panelDocTop;
        private System.Windows.Forms.Label lblDocPlot;
        private System.Windows.Forms.ComboBox cbDocPlot;
        private System.Windows.Forms.Label lblDocHint;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
