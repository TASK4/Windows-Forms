using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormQuanLyTaiKhoan : Form
    {
        private readonly TaiKhoanService _service = new();
        private bool _loading;

        public FormQuanLyTaiKhoan()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvTaiKhoan, UiHelper.GridHeaderBlue);
            cboVaiTro.Items.AddRange(new object[] { VaiTro.NhanVien, VaiTro.QuanLy });
        }

        private void FormQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _loading = true;
            try
            {
                dgvTaiKhoan.DataSource = _service.GetTaiKhoans();
                dgvTaiKhoan.ClearSelection();
            }
            finally
            {
                _loading = false;
            }
            ClearInputs();
        }

        private TaiKhoan GetSelected() =>
            dgvTaiKhoan.SelectedRows.Count > 0 ? dgvTaiKhoan.SelectedRows[0].DataBoundItem as TaiKhoan : null;

        private void ClearInputs()
        {
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            txtHoTen.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedItem = VaiTro.NhanVien;
            chkHoatDong.Checked = true;
            chkHoatDong.Enabled = false;      // tài khoản mới luôn hoạt động
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            var tk = GetSelected();
            if (tk == null) return;
            txtTenDangNhap.Text = tk.TenDangNhap;
            txtTenDangNhap.ReadOnly = true;
            txtHoTen.Text = tk.HoTen;
            txtMatKhau.Clear();
            cboVaiTro.SelectedItem = tk.VaiTro;
            chkHoatDong.Checked = tk.DangHoatDong;
            chkHoatDong.Enabled = true;
        }

        private void ThucHien(Action action)
        {
            try
            {
                action();
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể lưu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Đang xem 1 tài khoản có sẵn thì tên đăng nhập trùng -> service sẽ báo lỗi
            ThucHien(() => _service.ThemTaiKhoan(txtTenDangNhap.Text, txtHoTen.Text, txtMatKhau.Text, (string)cboVaiTro.SelectedItem));
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var tk = GetSelected();
            if (tk == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ThucHien(() => _service.CapNhatTaiKhoan(tk.Id, txtHoTen.Text, (string)cboVaiTro.SelectedItem,
                                                    chkHoatDong.Checked, txtMatKhau.Text));
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
