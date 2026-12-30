namespace CurrencyConverter.Forms
{
    partial class HistoryForm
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cboCurrency = new System.Windows.Forms.ComboBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.chartRates = new CurrencyConverter.Controls.LineChartControl();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();

            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 10);
            this.lblTitle.Size = new System.Drawing.Size(420, 34);
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // lblFrom
            this.lblFrom.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblFrom.Location = new System.Drawing.Point(540, 56);
            this.lblFrom.Size = new System.Drawing.Size(80, 24);
            this.lblFrom.Text = "من تاريخ";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 1;
            // dtpFrom
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(350, 56);
            this.dtpFrom.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpFrom.Size = new System.Drawing.Size(180, 24);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.TabIndex = 2;
            // lblTo
            this.lblTo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblTo.Location = new System.Drawing.Point(540, 92);
            this.lblTo.Size = new System.Drawing.Size(80, 24);
            this.lblTo.Text = "إلى تاريخ";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 3;
            // dtpTo
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(350, 92);
            this.dtpTo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtpTo.Size = new System.Drawing.Size(180, 24);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.TabIndex = 4;
            // lblCurrency
            this.lblCurrency.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblCurrency.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblCurrency.Location = new System.Drawing.Point(210, 56);
            this.lblCurrency.Size = new System.Drawing.Size(70, 24);
            this.lblCurrency.Text = "العملة";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.TabIndex = 5;
            // cboCurrency
            this.cboCurrency.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cboCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCurrency.Location = new System.Drawing.Point(20, 56);
            this.cboCurrency.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboCurrency.Size = new System.Drawing.Size(180, 24);
            this.cboCurrency.Name = "cboCurrency";
            this.cboCurrency.TabIndex = 6;
            // btnShow
            this.btnShow.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnShow.Location = new System.Drawing.Point(20, 90);
            this.btnShow.Size = new System.Drawing.Size(180, 30);
            this.btnShow.Text = "عرض الرسم";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Name = "btnShow";
            this.btnShow.TabIndex = 7;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // chartRates
            this.chartRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.chartRates.Location = new System.Drawing.Point(20, 132);
            this.chartRates.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chartRates.Size = new System.Drawing.Size(600, 285);
            this.chartRates.Name = "chartRates";
            this.chartRates.TabIndex = 8;
            // lblStats
            this.lblStats.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblStats.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblStats.Location = new System.Drawing.Point(20, 422);
            this.lblStats.Size = new System.Drawing.Size(600, 24);
            this.lblStats.Text = "";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStats.Name = "lblStats";
            this.lblStats.TabIndex = 9;
            // lblMessage
            this.lblMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblMessage.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblMessage.Location = new System.Drawing.Point(20, 448);
            this.lblMessage.Size = new System.Drawing.Size(600, 28);
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 10;
            // HistoryForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "التحليل التاريخي مقابل الدولار";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.cboCurrency);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.chartRates);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.lblMessage);
            this.Name = "HistoryForm";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cboCurrency;
        private System.Windows.Forms.Button btnShow;
        private CurrencyConverter.Controls.LineChartControl chartRates;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblMessage;
    }
}
