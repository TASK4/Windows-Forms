using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
            ApDungPhanQuyen();
        }

        /// <summary>true khi người dùng chọn "Đăng xuất" (Program sẽ mở lại màn hình đăng nhập).</summary>
        public bool DangXuat { get; private set; }

        private void ApDungPhanQuyen()
        {
            bool quanLy = PhienDangNhap.LaQuanLy;
            mnuQuanLySanPham.Visible = quanLy;
            mnuQuanTri.Visible = quanLy;
            var nd = PhienDangNhap.NguoiDung;
            Text = $"Quản Lý Bán Hàng - {nd?.HoTen} ({nd?.VaiTro})";
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            using var f = new FormThongKe();
            f.ShowDialog(this);
        }

        private void mnuQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLyTaiKhoan();
            f.ShowDialog(this);
            ApDungPhanQuyen();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using var f = new FormDoiMatKhau();
            f.ShowDialog(this);
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuQuanLySanPham_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLySanPham();
            f.ShowDialog(this);
        }

        private void mnuQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLyKhachHang();
            f.ShowDialog(this);
        }

        private void mnuTaoDonHang_Click(object sender, EventArgs e)
        {
            using var f = new FormTaoDonHang();
            f.ShowDialog(this);
        }

        private void mnuDanhSachDonHang_Click(object sender, EventArgs e)
        {
            using var f = new FormDanhSachDonHang();
            f.ShowDialog(this);
        }
    }
}
