namespace CurrencyConverter.Forms
{
    partial class FavoritesForm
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
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 10);
            this.lblTitle.Size = new System.Drawing.Size(420, 34);
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // btnUse
            this.btnUse.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnUse.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnUse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUse.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnUse.Location = new System.Drawing.Point(440, 56);
            this.btnUse.Size = new System.Drawing.Size(180, 32);
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = false;
            this.btnUse.Name = "btnUse";
            this.btnUse.TabIndex = 1;
            this.btnUse.Click += new System.EventHandler(this.btnUse_Click);
            // btnDelete
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDelete.Location = new System.Drawing.Point(245, 56);
            this.btnDelete.Size = new System.Drawing.Size(180, 32);
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // colFrom
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            this.colFrom.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // colTo
            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            this.colTo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // dgvFavorites
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AllowUserToResizeRows = false;
            this.dgvFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvFavorites.AutoGenerateColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(27, 67, 50);
            this.dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvFavorites.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvFavorites.ColumnHeadersHeight = 32;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFavorites.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.Location = new System.Drawing.Point(20, 100);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowTemplate.Height = 26;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(600, 310);
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFrom, this.colTo });
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.TabIndex = 3;
            this.dgvFavorites.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);
            // lblHint
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.lblHint.Location = new System.Drawing.Point(170, 425);
            this.lblHint.Size = new System.Drawing.Size(450, 24);
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 4;
            // FavoritesForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "التحويلات المفضلة";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnUse);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            this.Name = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Label lblHint;
    }
}
