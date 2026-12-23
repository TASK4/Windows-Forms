namespace QLTK.Forms
{
    partial class frmSaoKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblSTK = new System.Windows.Forms.Label();
            this.cboSTK = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblSTK);
            this.pnlTop.Controls.Add(this.cboSTK);
            this.pnlTop.Controls.Add(this.btnXem);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(724, 55);
            this.pnlTop.TabIndex = 0;
            // 
            // lblSTK
            // 
            this.lblSTK.AutoSize = true;
            this.lblSTK.Location = new System.Drawing.Point(214, 16);
            this.lblSTK.Name = "lblSTK";
            this.lblSTK.Text = "Số TK";
            // 
            // cboSTK
            // 
            this.cboSTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSTK.Location = new System.Drawing.Point(264, 13);
            this.cboSTK.Name = "cboSTK";
            this.cboSTK.Size = new System.Drawing.Size(150, 23);
            this.cboSTK.TabIndex = 0;
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(422, 12);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(75, 25);
            this.btnXem.TabIndex = 1;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // pnlReport
            // 
            this.pnlReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReport.Location = new System.Drawing.Point(0, 55);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Size = new System.Drawing.Size(724, 406);
            this.pnlReport.TabIndex = 1;
            // 
            // frmSaoKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 461);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmSaoKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.frmSaoKe_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblSTK;
        private System.Windows.Forms.ComboBox cboSTK;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Panel pnlReport;
    }
}
