namespace QuanLyBanHang.Forms
{
    partial class FormQuanLySanPham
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
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            pnlTrai = new Panel();
            lblThongTin = new Label();
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblTenSP = new Label();
            txtTenSP = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            lblSoLuongTon = new Label();
            txtSoLuongTon = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlPhai = new Panel();
            dgvSanPham = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuongTon = new DataGridViewTextBoxColumn();
            lblTong = new Label();
            pnlHeader.SuspendLayout();
            pnlTrai.SuspendLayout();
            pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(880, 60);
            pnlHeader.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "QUẢN LÝ SẢN PHẨM";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlTrai
            //
            pnlTrai.BackColor = Color.FromArgb(248, 249, 250);
            pnlTrai.Controls.Add(lblThongTin);
            pnlTrai.Controls.Add(lblMaSP);
            pnlTrai.Controls.Add(txtMaSP);
            pnlTrai.Controls.Add(lblTenSP);
            pnlTrai.Controls.Add(txtTenSP);
            pnlTrai.Controls.Add(lblDonGia);
            pnlTrai.Controls.Add(txtDonGia);
            pnlTrai.Controls.Add(lblSoLuongTon);
            pnlTrai.Controls.Add(txtSoLuongTon);
            pnlTrai.Controls.Add(btnThem);
            pnlTrai.Controls.Add(btnSua);
            pnlTrai.Controls.Add(btnXoa);
            pnlTrai.Controls.Add(btnLamMoi);
            pnlTrai.Dock = DockStyle.Left;
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(270, 480);
            pnlTrai.TabIndex = 1;
            //
            // lblThongTin
            //
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThongTin.Location = new Point(16, 14);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Text = "Thông Tin Sản Phẩm";
            //
            // lblMaSP
            //
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(16, 48);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Text = "Mã SP:";
            //
            // txtMaSP
            //
            txtMaSP.Location = new Point(16, 68);
            txtMaSP.MaxLength = 50;
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(238, 23);
            txtMaSP.TabIndex = 0;
            //
            // lblTenSP
            //
            lblTenSP.AutoSize = true;
            lblTenSP.Location = new Point(16, 104);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Text = "Tên sản phẩm:";
            //
            // txtTenSP
            //
            txtTenSP.Location = new Point(16, 124);
            txtTenSP.MaxLength = 200;
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(238, 23);
            txtTenSP.TabIndex = 1;
            //
            // lblDonGia
            //
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(16, 160);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Text = "Đơn giá:";
            //
            // txtDonGia
            //
            txtDonGia.Location = new Point(16, 180);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(238, 23);
            txtDonGia.TabIndex = 2;
            txtDonGia.TextAlign = HorizontalAlignment.Right;
            //
            // lblSoLuongTon
            //
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Location = new Point(16, 216);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Text = "Số lượng tồn:";
            //
            // txtSoLuongTon
            //
            txtSoLuongTon.Location = new Point(16, 236);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.Size = new Size(238, 23);
            txtSoLuongTon.TabIndex = 3;
            txtSoLuongTon.TextAlign = HorizontalAlignment.Right;
            //
            // btnThem
            //
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 288);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(116, 36);
            btnThem.TabIndex = 4;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(138, 288);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(116, 36);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(16, 334);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(116, 36);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "✕ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(138, 334);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(116, 36);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "↺ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // pnlPhai
            //
            pnlPhai.Controls.Add(dgvSanPham);
            pnlPhai.Controls.Add(lblTong);
            pnlPhai.Dock = DockStyle.Fill;
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(12);
            pnlPhai.Size = new Size(610, 480);
            pnlPhai.TabIndex = 2;
            //
            // dgvSanPham
            //
            dgvSanPham.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDonGia, colSoLuongTon });
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.TabIndex = 0;
            dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
            //
            // colMaSP
            //
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.HeaderText = "Mã SP";
            colMaSP.Name = "colMaSP";
            colMaSP.FillWeight = 20F;
            colMaSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colTenSP
            //
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.Name = "colTenSP";
            colTenSP.FillWeight = 40F;
            colTenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colDonGia
            //
            colDonGia.DataPropertyName = "DonGia";
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.FillWeight = 22F;
            colDonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDonGia.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colSoLuongTon
            //
            colSoLuongTon.DataPropertyName = "SoLuongTon";
            colSoLuongTon.HeaderText = "SL tồn";
            colSoLuongTon.Name = "colSoLuongTon";
            colSoLuongTon.FillWeight = 18F;
            colSoLuongTon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSoLuongTon.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };
            //
            // lblTong
            //
            lblTong.Dock = DockStyle.Top;
            lblTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(13, 71, 161);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(586, 28);
            lblTong.Text = "Tổng số sản phẩm: 0";
            lblTong.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FormQuanLySanPham
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 540);
            Controls.Add(pnlPhai);
            Controls.Add(pnlTrai);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(760, 480);
            Name = "FormQuanLySanPham";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Sản phẩm";
            Load += FormQuanLySanPham_Load;
            pnlHeader.ResumeLayout(false);
            pnlTrai.ResumeLayout(false);
            pnlTrai.PerformLayout();
            pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Panel pnlTrai;
        private Label lblThongTin;
        private Label lblMaSP;
        private TextBox txtMaSP;
        private Label lblTenSP;
        private TextBox txtTenSP;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Label lblSoLuongTon;
        private TextBox txtSoLuongTon;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlPhai;
        private DataGridView dgvSanPham;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuongTon;
        private Label lblTong;
    }
}
