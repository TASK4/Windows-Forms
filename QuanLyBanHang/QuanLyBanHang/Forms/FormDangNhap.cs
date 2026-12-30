using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    /// <summary>Đăng nhập. Lần chạy đầu (chưa có tài khoản) thì dùng để tạo tài khoản Quản lý.</summary>
    public partial class FormDangNhap : Form
    {
        private readonly TaiKhoanService _service = new();
        private readonly bool _taoQuanTri;

        public FormDangNhap(bool taoQuanTri)
        {
            InitializeComponent();
            _taoQuanTri = taoQuanTri;
            lblNhapLai.Visible = txtNhapLai.Visible = taoQuanTri;
            lblHoTen.Visible = txtHoTen.Visible = taoQuanTri;
            if (taoQuanTri)
            {
                Text = lblTieuDe.Text = "TẠO TÀI KHOẢN QUẢN LÝ";
                btnDangNhap.Text = "Tạo tài khoản";
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (_taoQuanTri)
                {
                    if (txtMatKhau.Text != txtNhapLai.Text)
                        throw new InvalidOperationException("Mật khẩu nhập lại không khớp.");
                    _service.TaoQuanLyDauTien(txtTenDangNhap.Text, txtHoTen.Text, txtMatKhau.Text);
                }
                PhienDangNhap.BatDau(_service.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text));
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                txtMatKhau.SelectAll();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
