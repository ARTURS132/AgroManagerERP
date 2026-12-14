using System;
using System.Data;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Вхід до системи за логіном і паролем (PBKDF2).
    /// </summary>
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            InitializeComponent();
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                UiStyle.Warning("Введіть логін і пароль.");
                return;
            }

            try
            {
                DataTable account = DbConnectionHelper.Select(
                    "SELECT account_id, pwd_hash, display_name, user_role FROM accounts " +
                    "WHERE username = @name AND is_enabled = 1",
                    DbConnectionHelper.Param("@name", username));

                if (account.Rows.Count == 0 ||
                    !PasswordHasher.Check(txtPassword.Text, account.Rows[0]["pwd_hash"].ToString()))
                {
                    UiStyle.Warning("Неправильний логін або пароль.");
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                DataRow row = account.Rows[0];
                CurrentUser.SignIn(Convert.ToInt32(row["account_id"]), row["display_name"].ToString(), row["user_role"].ToString());
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
