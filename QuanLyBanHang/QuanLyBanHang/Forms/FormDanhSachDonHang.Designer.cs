namespace QuanLyBanHang.Forms
{
    partial class FormDanhSachDonHang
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
            pnlBody = new Panel();
            lblDanhSach = new Label();
            dgvDonHang = new DataGridView();
            colMaDH = new DataGridViewTextBoxColumn();
            colKhachHang = new DataGridViewTextBoxColumn();
            colNgayDat = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            lblTongDon = new Label();
            lblChiTiet = new Label();
            dgvChiTiet = new DataGridView();
            colSanPham = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colDonGiaLucBan = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            btnHuyDon = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(820, 60);
            pnlHeader.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "DANH SÁCH ĐƠN HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlBody
            //
            pnlBody.Controls.Add(dgvChiTiet);
            pnlBody.Controls.Add(pnlBottom);
            pnlBody.Controls.Add(lblChiTiet);
            pnlBody.Controls.Add(lblTongDon);
            pnlBody.Controls.Add(dgvDonHang);
            pnlBody.Controls.Add(lblDanhSach);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(12);
            pnlBody.TabIndex = 1;
            //
            // lblDanhSach
            //
            lblDanhSach.Dock = DockStyle.Top;
            lblDanhSach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(13, 71, 161);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(796, 26);
            lblDanhSach.Text = "Danh sách Đơn hàng";
            lblDanhSach.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dgvDonHang
            //
            dgvDonHang.Columns.AddRange(new DataGridViewColumn[] { colMaDH, colKhachHang, colNgayDat, colTrangThai });
            dgvDonHang.Dock = DockStyle.Top;
            dgvDonHang.Name = "dgvDonHang";
            dgvDonHang.Size = new Size(796, 210);
            dgvDonHang.TabIndex = 0;
            dgvDonHang.SelectionChanged += dgvDonHang_SelectionChanged;
            //
            // colMaDH
            //
            colMaDH.DataPropertyName = "Id";
            colMaDH.HeaderText = "Mã ĐH";
            colMaDH.Name = "colMaDH";
            colMaDH.FillWeight = 12F;
            colMaDH.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colKhachHang
            //
            colKhachHang.DataPropertyName = "KhachHang";
            colKhachHang.HeaderText = "Khách hàng";
            colKhachHang.Name = "colKhachHang";
            colKhachHang.FillWeight = 34F;
            colKhachHang.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colNgayDat
            //
            colNgayDat.DataPropertyName = "NgayDat";
            colNgayDat.HeaderText = "Ngày đặt";
            colNgayDat.Name = "colNgayDat";
            colNgayDat.FillWeight = 32F;
            colNgayDat.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNgayDat.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" };
            //
            // colTrangThai
            //
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.FillWeight = 22F;
            colTrangThai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // lblTongDon
            //
            lblTongDon.Dock = DockStyle.Top;
            lblTongDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongDon.ForeColor = Color.FromArgb(13, 71, 161);
            lblTongDon.Name = "lblTongDon";
            lblTongDon.Size = new Size(796, 26);
            lblTongDon.Text = "Tổng số đơn hàng: 0";
            lblTongDon.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblChiTiet
            //
            lblChiTiet.Dock = DockStyle.Top;
            lblChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChiTiet.ForeColor = Color.FromArgb(13, 71, 161);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(796, 26);
            lblChiTiet.Text = "Chi tiết Đơn hàng đang chọn";
            lblChiTiet.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(btnHuyDon);
            pnlBottom.Controls.Add(btnLamMoi);
            pnlBottom.Controls.Add(btnDong);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(796, 52);
            pnlBottom.TabIndex = 3;
            //
            // btnHuyDon
            //
            btnHuyDon.BackColor = Color.FromArgb(220, 53, 69);
            btnHuyDon.FlatAppearance.BorderSize = 0;
            btnHuyDon.FlatStyle = FlatStyle.Flat;
            btnHuyDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuyDon.ForeColor = Color.White;
            btnHuyDon.Location = new Point(0, 12);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(140, 34);
            btnHuyDon.TabIndex = 0;
            btnHuyDon.Text = "✕ Hủy đơn hàng";
            btnHuyDon.UseVisualStyleBackColor = false;
            btnHuyDon.Click += btnHuyDon_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.FromArgb(13, 110, 253);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(150, 12);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "↺ Tải lại";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // btnDong
            //
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.BackColor = Color.FromArgb(108, 117, 125);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(686, 12);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(110, 34);
            btnDong.TabIndex = 2;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            //
            // dgvChiTiet
            //
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colSanPham, colSL, colDonGiaLucBan, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.TabIndex = 2;
            //
            // colSanPham
            //
            colSanPham.DataPropertyName = "TenSP";
            colSanPham.HeaderText = "Sản phẩm";
            colSanPham.Name = "colSanPham";
            colSanPham.FillWeight = 40F;
            colSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colSL
            //
            colSL.DataPropertyName = "SoLuong";
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.FillWeight = 12F;
            colSL.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSL.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };
            //
            // colDonGiaLucBan
            //
            colDonGiaLucBan.DataPropertyName = "DonGiaLucBan";
            colDonGiaLucBan.HeaderText = "Đơn giá lúc bán";
            colDonGiaLucBan.Name = "colDonGiaLucBan";
            colDonGiaLucBan.FillWeight = 24F;
            colDonGiaLucBan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDonGiaLucBan.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colThanhTien
            //
            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.FillWeight = 24F;
            colThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colThanhTien.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // FormDanhSachDonHang
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 600);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(720, 540);
            Name = "FormDanhSachDonHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Danh sách Đơn hàng";
            Load += FormDanhSachDonHang_Load;
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Panel pnlBody;
        private Label lblDanhSach;
        private DataGridView dgvDonHang;
        private DataGridViewTextBoxColumn colMaDH;
        private DataGridViewTextBoxColumn colKhachHang;
        private DataGridViewTextBoxColumn colNgayDat;
        private DataGridViewTextBoxColumn colTrangThai;
        private Label lblTongDon;
        private Label lblChiTiet;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colSanPham;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colDonGiaLucBan;
        private DataGridViewTextBoxColumn colThanhTien;
        private Panel pnlBottom;
        private Button btnHuyDon;
        private Button btnLamMoi;
        private Button btnDong;
    }
}
