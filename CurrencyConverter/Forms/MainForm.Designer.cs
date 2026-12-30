namespace CurrencyConverter.Forms
{
    partial class MainForm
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();

            this.btnMenu = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // pnlContent
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 0;
            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Size = new System.Drawing.Size(180, 480);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.TabIndex = 1;
            // btnMenu
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnMenu.Location = new System.Drawing.Point(0, 5);
            this.btnMenu.Size = new System.Drawing.Size(180, 40);
            this.btnMenu.Text = "القائمة";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            this.pnlSidebar.Controls.Add(this.btnMenu);
            // btnHome
            this.btnHome.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnHome.Location = new System.Drawing.Point(0, 50);
            this.btnHome.Size = new System.Drawing.Size(180, 40);
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.Name = "btnHome";
            this.btnHome.TabIndex = 1;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            this.pnlSidebar.Controls.Add(this.btnHome);
            // btnRates
            this.btnRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnRates.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnRates.Location = new System.Drawing.Point(0, 92);
            this.btnRates.Size = new System.Drawing.Size(180, 40);
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = false;
            this.btnRates.FlatAppearance.BorderSize = 0;
            this.btnRates.Name = "btnRates";
            this.btnRates.TabIndex = 2;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            this.pnlSidebar.Controls.Add(this.btnRates);
            // btnConvert
            this.btnConvert.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnConvert.Location = new System.Drawing.Point(0, 134);
            this.btnConvert.Size = new System.Drawing.Size(180, 40);
            this.btnConvert.Text = "تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            this.pnlSidebar.Controls.Add(this.btnConvert);
            // btnFavorites
            this.btnFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnFavorites.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnFavorites.Location = new System.Drawing.Point(0, 176);
            this.btnFavorites.Size = new System.Drawing.Size(180, 40);
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            // btnHistory
            this.btnHistory.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnHistory.Location = new System.Drawing.Point(0, 218);
            this.btnHistory.Size = new System.Drawing.Size(180, 40);
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnLogout.Location = new System.Drawing.Point(0, 260);
            this.btnLogout.Size = new System.Drawing.Size(180, 40);
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Currency Converter Application";
            this.MinimumSize = new System.Drawing.Size(836, 519);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainForm";

            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlSidebar;
    }
}
