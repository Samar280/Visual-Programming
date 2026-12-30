namespace CurrencyConverter.Forms
{
    partial class RatesForm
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
            this.lblDate = new System.Windows.Forms.Label();
            this.cboDate = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblDataDate = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.dlgImport = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 10);
            this.lblTitle.Size = new System.Drawing.Size(420, 34);
            this.lblTitle.Text = "أسعار العملات اليومية";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // lblDate
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblDate.Location = new System.Drawing.Point(555, 60);
            this.lblDate.Size = new System.Drawing.Size(65, 24);
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 1;
            // cboDate
            this.cboDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cboDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDate.Location = new System.Drawing.Point(365, 60);
            this.cboDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboDate.Size = new System.Drawing.Size(185, 24);
            this.cboDate.FormatString = "dd-MM-yyyy";
            this.cboDate.FormattingEnabled = true;
            this.cboDate.Name = "cboDate";
            this.cboDate.TabIndex = 2;
            this.cboDate.SelectedIndexChanged += new System.EventHandler(this.cboDate_SelectedIndexChanged);
            // btnImport
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnImport.Location = new System.Drawing.Point(20, 56);
            this.btnImport.Size = new System.Drawing.Size(160, 32);
            this.btnImport.Text = "استيراد JSON";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Name = "btnImport";
            this.btnImport.TabIndex = 3;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // colCode
            this.colCode.HeaderText = "الرمز";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // colName
            this.colName.HeaderText = "العملة";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // colRate
            this.colRate.HeaderText = "لكل دولار";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            this.colRate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // dgvRates
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvRates.AutoGenerateColumns = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvRates.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvRates.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvRates.ColumnHeadersHeight = 32;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.Location = new System.Drawing.Point(20, 96);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowTemplate.Height = 26;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(600, 322);
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colName, this.colRate });
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.TabIndex = 4;
            // lblCount
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.lblCount.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblCount.Location = new System.Drawing.Point(440, 418);
            this.lblCount.Size = new System.Drawing.Size(180, 24);
            this.lblCount.Text = "";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCount.Name = "lblCount";
            this.lblCount.TabIndex = 5;
            // lblDataDate
            this.lblDataDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.lblDataDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblDataDate.Location = new System.Drawing.Point(170, 418);
            this.lblDataDate.Size = new System.Drawing.Size(260, 24);
            this.lblDataDate.Text = "";
            this.lblDataDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDataDate.Name = "lblDataDate";
            this.lblDataDate.TabIndex = 6;
            // lblMessage
            this.lblMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblMessage.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblMessage.Location = new System.Drawing.Point(20, 444);
            this.lblMessage.Size = new System.Drawing.Size(600, 30);
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 7;
            // dlgImport
            this.dlgImport.Filter = "JSON files (*.json)|*.json";
            this.dlgImport.Multiselect = true;
            this.dlgImport.Title = "استيراد ملفات الأسعار";
            // RatesForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "أسعار العملات اليومية";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cboDate);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblDataDate);
            this.Controls.Add(this.lblMessage);
            this.Name = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cboDate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblDataDate;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.OpenFileDialog dlgImport;
    }
}
