using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _auth;

        public LoginForm(IAuthService auth)
        {
            InitializeComponent();
            _auth = auth;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_auth.Validate(txtUser.Text.Trim(), txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(this, "اسم المستخدم أو كلمة المرور غير صحيحة.", "فشل تسجيل الدخول",
                MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
