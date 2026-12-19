using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApplication
{
    partial class LoginForm
    {
        private Panel LoginPanel;
        private Label LoginTitle;
        private Label UserLabel;
        private TextBox UserTxt;
        private Label PasswordLabel;
        private TextBox PasswordTxt;
        private Button LoginBtn;
        private Label ErrorLabel;

        private void InitializeComponent()
        {
            this.LoginPanel = new Panel();
            this.LoginTitle = new Label();
            this.UserLabel = new Label();
            this.UserTxt = new TextBox();
            this.PasswordLabel = new Label();
            this.PasswordTxt = new TextBox();
            this.LoginBtn = new Button();
            this.ErrorLabel = new Label();
            this.SuspendLayout();
            this.Font = new Font("Segoe UI", 13F);
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ClientSize = new Size(1003, 476);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 248, 251);
            this.Text = "currency converter application";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.LoginPanel.Name = "LoginPanel";
            this.LoginPanel.Location = new Point(181, 34);
            this.LoginPanel.Size = new Size(640, 402);
            this.LoginPanel.BackColor = Color.White;
            this.LoginPanel.BorderStyle = BorderStyle.FixedSingle;
            this.LoginTitle.Name = "LoginTitle";
            this.LoginTitle.Location = new Point(30, 10);
            this.LoginTitle.Size = new Size(580, 60);
            this.LoginTitle.Text = "currency converter application";
            this.LoginTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.LoginTitle.ForeColor = Color.FromArgb(27, 54, 79);
            this.LoginTitle.Font = new Font("Segoe UI", 18F);
            this.UserLabel.Name = "UserLabel";
            this.UserLabel.Location = new Point(400, 103);
            this.UserLabel.Size = new Size(200, 38);
            this.UserLabel.Text = "اسم المستخدم";
            this.UserLabel.TextAlign = ContentAlignment.MiddleRight;
            this.UserLabel.ForeColor = Color.FromArgb(27, 54, 79);
            this.UserTxt.Name = "UserTxt";
            this.UserTxt.Location = new Point(50, 103);
            this.UserTxt.Size = new Size(333, 40);
            this.UserTxt.RightToLeft = RightToLeft.No;
            this.UserTxt.TextAlign = HorizontalAlignment.Right;
            this.UserTxt.Font = new Font("Segoe UI", 14F);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Location = new Point(400, 172);
            this.PasswordLabel.Size = new Size(200, 38);
            this.PasswordLabel.Text = "كلمة المرور";
            this.PasswordLabel.TextAlign = ContentAlignment.MiddleRight;
            this.PasswordLabel.ForeColor = Color.FromArgb(27, 54, 79);
            this.PasswordTxt.Name = "PasswordTxt";
            this.PasswordTxt.Location = new Point(50, 172);
            this.PasswordTxt.Size = new Size(333, 40);
            this.PasswordTxt.RightToLeft = RightToLeft.No;
            this.PasswordTxt.UseSystemPasswordChar = true;
            this.PasswordTxt.TextAlign = HorizontalAlignment.Right;
            this.PasswordTxt.Font = new Font("Segoe UI", 14F);
            this.LoginBtn.Name = "LoginBtn";
            this.LoginBtn.Location = new Point(50, 250);
            this.LoginBtn.Size = new Size(538, 41);
            this.LoginBtn.Text = "تسجيل الدخول";
            this.LoginBtn.FlatStyle = FlatStyle.Flat;
            this.LoginBtn.FlatAppearance.BorderSize = 0;
            this.LoginBtn.BackColor = Color.FromArgb(37, 106, 156);
            this.LoginBtn.ForeColor = Color.White;
            this.LoginBtn.UseVisualStyleBackColor = false;
            this.LoginBtn.Cursor = Cursors.Hand;
            this.LoginBtn.Click += new System.EventHandler(this.LoginBtn_Click);
            this.ErrorLabel.Name = "ErrorLabel";
            this.ErrorLabel.Location = new Point(50, 310);
            this.ErrorLabel.Size = new Size(538, 52);
            this.ErrorLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.ErrorLabel.ForeColor = Color.Maroon;
            this.Controls.Add(this.LoginPanel);
            this.LoginPanel.Controls.Add(this.LoginTitle);
            this.LoginPanel.Controls.Add(this.UserLabel);
            this.LoginPanel.Controls.Add(this.UserTxt);
            this.LoginPanel.Controls.Add(this.PasswordLabel);
            this.LoginPanel.Controls.Add(this.PasswordTxt);
            this.LoginPanel.Controls.Add(this.LoginBtn);
            this.LoginPanel.Controls.Add(this.ErrorLabel);
            this.AcceptButton = this.LoginBtn;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}