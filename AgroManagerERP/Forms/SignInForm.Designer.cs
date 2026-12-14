namespace AgroManagerERP.Forms
{
    partial class SignInForm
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
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.grpSignIn = new System.Windows.Forms.GroupBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnSignIn = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.grpSignIn.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureLogo
            // 
            this.pictureLogo.Image = global::AgroManagerERP.Properties.Resources.agro_logo;
            this.pictureLogo.Location = new System.Drawing.Point(150, 14);
            this.pictureLogo.Size = new System.Drawing.Size(120, 120);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLogo.TabStop = false;
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.TabIndex = 0;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = false;
            this.lblAppName.Location = new System.Drawing.Point(0, 140);
            this.lblAppName.Size = new System.Drawing.Size(420, 32);
            this.lblAppName.Text = "AgroManager ERP";
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(85)))), ((int)(((byte)(51)))));
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.TabIndex = 1;
            // 
            // lblAppSubtitle
            // 
            this.lblAppSubtitle.AutoSize = false;
            this.lblAppSubtitle.Location = new System.Drawing.Point(0, 172);
            this.lblAppSubtitle.Size = new System.Drawing.Size(420, 22);
            this.lblAppSubtitle.Text = "Інформаційна система управління агропідприємством";
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblAppSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.TabIndex = 2;
            // 
            // grpSignIn
            // 
            this.grpSignIn.Controls.Add(this.lblUsername);
            this.grpSignIn.Controls.Add(this.txtUsername);
            this.grpSignIn.Controls.Add(this.lblPassword);
            this.grpSignIn.Controls.Add(this.txtPassword);
            this.grpSignIn.Controls.Add(this.chkShowPassword);
            this.grpSignIn.Text = "Вхід до системи";
            this.grpSignIn.Padding = new System.Windows.Forms.Padding(8);
            this.grpSignIn.Location = new System.Drawing.Point(20, 205);
            this.grpSignIn.Size = new System.Drawing.Size(380, 170);
            this.grpSignIn.Name = "grpSignIn";
            this.grpSignIn.TabIndex = 3;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(15, 28);
            this.lblUsername.Text = "Логін:";
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 0;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(15, 48);
            this.txtUsername.Size = new System.Drawing.Size(350, 25);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(15, 82);
            this.lblPassword.Text = "Пароль:";
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 2;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(15, 102);
            this.txtPassword.Size = new System.Drawing.Size(350, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 3;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(15, 136);
            this.chkShowPassword.Text = "Показати пароль";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.TabIndex = 4;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnSignIn
            // 
            this.btnSignIn.Location = new System.Drawing.Point(140, 390);
            this.btnSignIn.Size = new System.Drawing.Size(125, 34);
            this.btnSignIn.Text = "Увійти";
            this.btnSignIn.UseVisualStyleBackColor = true;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(275, 390);
            this.btnClose.Size = new System.Drawing.Size(125, 34);
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 5;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SignInForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(420, 460);
            this.Controls.Add(this.pictureLogo);
            this.Controls.Add(this.lblAppName);
            this.Controls.Add(this.lblAppSubtitle);
            this.Controls.Add(this.grpSignIn);
            this.Controls.Add(this.btnSignIn);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AcceptButton = this.btnSignIn;
            this.CancelButton = this.btnClose;
            this.Name = "SignInForm";
            this.Text = "AgroManager ERP — вхід";
            this.Load += new System.EventHandler(this.SignInForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.grpSignIn.ResumeLayout(false);
            this.grpSignIn.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.GroupBox grpSignIn;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Button btnClose;
    }
}
