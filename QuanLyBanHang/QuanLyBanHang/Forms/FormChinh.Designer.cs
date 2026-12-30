namespace QuanLyBanHang.Forms
{
    partial class FormChinh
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
            menuStrip1 = new MenuStrip();
            mnuTep = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuQuanLyTaiKhoan = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuQuanLySanPham = new ToolStripMenuItem();
            mnuQuanLyKhachHang = new ToolStripMenuItem();
            mnuBanHang = new ToolStripMenuItem();
            mnuTaoDonHang = new ToolStripMenuItem();
            mnuDanhSachDonHang = new ToolStripMenuItem();
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            menuStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuTep, mnuDanhMuc, mnuBanHang, mnuQuanTri });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            //
            // mnuTep
            //
            mnuTep.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, mnuDangXuat, mnuThoat });
            mnuTep.Name = "mnuTep";
            mnuTep.Text = "Tệp";
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            //
            // mnuDanhMuc
            //
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLySanPham, mnuQuanLyKhachHang });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Text = "Danh mục";
            //
            // mnuQuanLySanPham
            //
            mnuQuanLySanPham.Name = "mnuQuanLySanPham";
            mnuQuanLySanPham.Text = "Quản lý Sản phẩm";
            mnuQuanLySanPham.Click += mnuQuanLySanPham_Click;
            //
            // mnuQuanLyKhachHang
            //
            mnuQuanLyKhachHang.Name = "mnuQuanLyKhachHang";
            mnuQuanLyKhachHang.Text = "Quản lý Khách hàng";
            mnuQuanLyKhachHang.Click += mnuQuanLyKhachHang_Click;
            //
            // mnuBanHang
            //
            mnuBanHang.DropDownItems.AddRange(new ToolStripItem[] { mnuTaoDonHang, mnuDanhSachDonHang });
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.Text = "Bán hàng";
            //
            // mnuTaoDonHang
            //
            mnuTaoDonHang.Name = "mnuTaoDonHang";
            mnuTaoDonHang.Text = "Tạo Đơn hàng";
            mnuTaoDonHang.Click += mnuTaoDonHang_Click;
            //
            // mnuDanhSachDonHang
            //
            mnuDanhSachDonHang.Name = "mnuDanhSachDonHang";
            mnuDanhSachDonHang.Text = "Danh sách Đơn hàng";
            mnuDanhSachDonHang.Click += mnuDanhSachDonHang_Click;
            //
            // mnuDoiMatKhau
            //
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            //
            // mnuDangXuat
            //
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            //
            // mnuThongKe
            //
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê doanh thu";
            mnuThongKe.Click += mnuThongKe_Click;
            //
            // mnuQuanLyTaiKhoan
            //
            mnuQuanLyTaiKhoan.Name = "mnuQuanLyTaiKhoan";
            mnuQuanLyTaiKhoan.Text = "Quản lý Tài khoản";
            mnuQuanLyTaiKhoan.Click += mnuQuanLyTaiKhoan_Click;
            //
            // mnuQuanTri
            //
            mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuQuanLyTaiKhoan });
            mnuQuanTri.Name = "mnuQuanTri";
            mnuQuanTri.Text = "Quản trị";
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(800, 90);
            pnlHeader.TabIndex = 1;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "HỆ THỐNG QUẢN LÝ BÁN HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FormChinh
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 480);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Bán Hàng";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuTep;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuQuanLySanPham;
        private ToolStripMenuItem mnuQuanLyKhachHang;
        private ToolStripMenuItem mnuBanHang;
        private ToolStripMenuItem mnuTaoDonHang;
        private ToolStripMenuItem mnuDanhSachDonHang;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuQuanTri;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuQuanLyTaiKhoan;
        private Panel pnlHeader;
        private Label lblTieuDe;
    }
}
