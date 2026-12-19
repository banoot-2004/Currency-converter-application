using System;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (UserTxt.Text != "Admin" || PasswordTxt.Text != "123")
            {
                ErrorLabel.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
                PasswordTxt.Clear();
                PasswordTxt.Focus();
                return;
            }

            ErrorLabel.Text = "";
            PasswordTxt.Clear();
            UserTxt.Clear();
            Hide();
            using (Form1 mainForm = new Form1())
            {
                mainForm.ShowDialog();
            }
            Show();
            UserTxt.Focus();
        }
    }
}
