namespace CurrencyConverter.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlCard = new System.Windows.Forms.Panel();

            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top));
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(120, 35);
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // txtUser
            this.txtUser.Location = new System.Drawing.Point(130, 100);
            this.txtUser.Size = new System.Drawing.Size(260, 24);
            this.txtUser.Name = "txtUser";
            this.txtUser.TabIndex = 1;
            // lblUser
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblUser.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblUser.Location = new System.Drawing.Point(400, 100);
            this.lblUser.Size = new System.Drawing.Size(110, 24);
            this.lblUser.Text = "اسم المستخدم";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUser.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 2;
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(130, 145);
            this.txtPassword.Size = new System.Drawing.Size(260, 24);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 3;
            // lblPassword
            this.lblPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblPassword.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblPassword.Location = new System.Drawing.Point(400, 145);
            this.lblPassword.Size = new System.Drawing.Size(110, 24);
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 4;
            // btnLogin
            this.btnLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top));
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogin.Location = new System.Drawing.Point(130, 195);
            this.btnLogin.Size = new System.Drawing.Size(380, 34);
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Location = new System.Drawing.Point(100, 20);
            this.pnlCard.Size = new System.Drawing.Size(440, 260);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.TabIndex = 6;
            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(640, 310);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Currency Converter Application";
            this.AcceptButton = this.btnLogin;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.pnlCard);
            this.Name = "LoginForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel pnlCard;
    }
}
