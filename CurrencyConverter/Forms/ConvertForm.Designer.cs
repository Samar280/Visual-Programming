namespace CurrencyConverter.Forms
{
    partial class ConvertForm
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
            this.lblLatest = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cboFrom = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.cboTo = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();

            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 10);
            this.lblTitle.Size = new System.Drawing.Size(420, 34);
            this.lblTitle.Text = "تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // lblLatest
            this.lblLatest.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblLatest.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblLatest.Location = new System.Drawing.Point(240, 46);
            this.lblLatest.Size = new System.Drawing.Size(380, 24);
            this.lblLatest.Text = "";
            this.lblLatest.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLatest.Name = "lblLatest";
            this.lblLatest.TabIndex = 1;
            // lblFrom
            this.lblFrom.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblFrom.Location = new System.Drawing.Point(480, 85);
            this.lblFrom.Size = new System.Drawing.Size(140, 24);
            this.lblFrom.Text = "من عملة";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 2;
            // cboFrom
            this.cboFrom.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cboFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFrom.Location = new System.Drawing.Point(170, 85);
            this.cboFrom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboFrom.Size = new System.Drawing.Size(300, 24);
            this.cboFrom.Name = "cboFrom";
            this.cboFrom.TabIndex = 3;
            this.cboFrom.SelectedIndexChanged += new System.EventHandler(this.InputChanged);
            // lblAmount
            this.lblAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblAmount.Location = new System.Drawing.Point(480, 125);
            this.lblAmount.Size = new System.Drawing.Size(140, 24);
            this.lblAmount.Text = "المبلغ";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 4;
            // txtAmount
            this.txtAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.txtAmount.Location = new System.Drawing.Point(170, 125);
            this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAmount.Size = new System.Drawing.Size(300, 24);
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.TabIndex = 5;
            this.txtAmount.TextChanged += new System.EventHandler(this.InputChanged);
            // btnSwap
            this.btnSwap.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSwap.Location = new System.Drawing.Point(170, 162);
            this.btnSwap.Size = new System.Drawing.Size(300, 32);
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // lblTo
            this.lblTo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblTo.Location = new System.Drawing.Point(480, 207);
            this.lblTo.Size = new System.Drawing.Size(140, 24);
            this.lblTo.Text = "إلى عملة";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 7;
            // cboTo
            this.cboTo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cboTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTo.Location = new System.Drawing.Point(170, 207);
            this.cboTo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboTo.Size = new System.Drawing.Size(300, 24);
            this.cboTo.Name = "cboTo";
            this.cboTo.TabIndex = 8;
            this.cboTo.SelectedIndexChanged += new System.EventHandler(this.InputChanged);
            // lblResult
            this.lblResult.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblResult.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblResult.Location = new System.Drawing.Point(480, 247);
            this.lblResult.Size = new System.Drawing.Size(140, 24);
            this.lblResult.Text = "المبلغ بعد التحويل";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.Name = "lblResult";
            this.lblResult.TabIndex = 9;
            // txtResult
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.txtResult.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtResult.Location = new System.Drawing.Point(170, 247);
            this.txtResult.ReadOnly = true;
            this.txtResult.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtResult.Size = new System.Drawing.Size(300, 24);
            this.txtResult.TabStop = false;
            this.txtResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtResult.Name = "txtResult";
            this.txtResult.TabIndex = 10;
            // btnConvert
            this.btnConvert.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnConvert.Location = new System.Drawing.Point(170, 290);
            this.btnConvert.Size = new System.Drawing.Size(120, 32);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.TabIndex = 11;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // btnAddFavorite
            this.btnAddFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnAddFavorite.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAddFavorite.Location = new System.Drawing.Point(300, 290);
            this.btnAddFavorite.Size = new System.Drawing.Size(170, 32);
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.TabIndex = 12;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // lblRate
            this.lblRate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblRate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblRate.Location = new System.Drawing.Point(170, 335);
            this.lblRate.Size = new System.Drawing.Size(300, 24);
            this.lblRate.Text = "";
            this.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblRate.Name = "lblRate";
            this.lblRate.TabIndex = 13;
            // lblMessage
            this.lblMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblMessage.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblMessage.Location = new System.Drawing.Point(20, 370);
            this.lblMessage.Size = new System.Drawing.Size(600, 40);
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 14;
            // ConvertForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "تحويل العملات";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblLatest);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.cboFrom);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.cboTo);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.lblMessage);
            this.Name = "ConvertForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLatest;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cboFrom;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cboTo;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblMessage;
    }
}
