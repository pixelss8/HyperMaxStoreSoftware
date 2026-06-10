namespace HyperMaxStore
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnExpiry = new System.Windows.Forms.Button();
            this.btnByCategory = new System.Windows.Forms.Button();
            this.btnByStaff = new System.Windows.Forms.Button();
            this.btnLowStock = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.panelHeader.Controls.Add(this.picLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(880, 60);
            this.panelHeader.TabIndex = 6;
            // 
            // btnExpiry
            // 
            this.btnExpiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.btnExpiry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpiry.ForeColor = System.Drawing.Color.White;
            this.btnExpiry.Location = new System.Drawing.Point(20, 75);
            this.btnExpiry.Name = "btnExpiry";
            this.btnExpiry.Size = new System.Drawing.Size(130, 32);
            this.btnExpiry.TabIndex = 0;
            this.btnExpiry.Text = "New Expiry (7d)";
            this.btnExpiry.UseVisualStyleBackColor = false;
            this.btnExpiry.Click += new System.EventHandler(this.btnExpiry_Click);
            // 
            // btnByCategory
            // 
            this.btnByCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.btnByCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnByCategory.ForeColor = System.Drawing.Color.White;
            this.btnByCategory.Location = new System.Drawing.Point(160, 75);
            this.btnByCategory.Name = "btnByCategory";
            this.btnByCategory.Size = new System.Drawing.Size(140, 32);
            this.btnByCategory.TabIndex = 1;
            this.btnByCategory.Text = "Sales By Category";
            this.btnByCategory.UseVisualStyleBackColor = false;
            this.btnByCategory.Click += new System.EventHandler(this.btnByCategory_Click);
            // 
            // btnByStaff
            // 
            this.btnByStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.btnByStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnByStaff.ForeColor = System.Drawing.Color.White;
            this.btnByStaff.Location = new System.Drawing.Point(310, 75);
            this.btnByStaff.Name = "btnByStaff";
            this.btnByStaff.Size = new System.Drawing.Size(120, 32);
            this.btnByStaff.TabIndex = 2;
            this.btnByStaff.Text = "Sales By Staff";
            this.btnByStaff.UseVisualStyleBackColor = false;
            this.btnByStaff.Click += new System.EventHandler(this.btnByStaff_Click);
            // 
            // btnLowStock
            // 
            this.btnLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.btnLowStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowStock.ForeColor = System.Drawing.Color.White;
            this.btnLowStock.Location = new System.Drawing.Point(440, 75);
            this.btnLowStock.Name = "btnLowStock";
            this.btnLowStock.Size = new System.Drawing.Size(110, 32);
            this.btnLowStock.TabIndex = 3;
            this.btnLowStock.Text = "Low Stock";
            this.btnLowStock.UseVisualStyleBackColor = false;
            this.btnLowStock.Click += new System.EventHandler(this.btnLowStock_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(560, 75);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 32);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.ColumnHeadersHeight = 29;
            this.dgvReport.Location = new System.Drawing.Point(20, 120);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersWidth = 51;
            this.dgvReport.Size = new System.Drawing.Size(830, 420);
            this.dgvReport.TabIndex = 5;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::HyperMaxStore.Properties.Resources.hypren;
            this.picLogo.Location = new System.Drawing.Point(20, 9);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(200, 42);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // ReportsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(880, 560);
            this.Controls.Add(this.btnExpiry);
            this.Controls.Add(this.btnByCategory);
            this.Controls.Add(this.btnByStaff);
            this.Controls.Add(this.btnLowStock);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.panelHeader);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HyperMax Store - Reports";
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnExpiry;
        private System.Windows.Forms.Button btnByCategory;
        private System.Windows.Forms.Button btnByStaff;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}