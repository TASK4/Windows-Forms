using System.Text.RegularExpressions;
using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormQuanLyKhachHang : Form
    {
        private readonly BanHangService _service = new();
        private bool _loading;

        public FormQuanLyKhachHang()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvKhachHang, UiHelper.GridHeaderBlue);
        }

        private void FormQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _loading = true;
            try
            {
                var list = _service.GetKhachHangs();
                dgvKhachHang.DataSource = list;
                dgvKhachHang.ClearSelection();
                lblTong.Text = $"Tổng số khách hàng: {list.Count}";
            }
            finally
            {
                _loading = false;
            }
            ClearInputs();
        }

        private KhachHang GetSelected() =>
            dgvKhachHang.SelectedRows.Count > 0 ? dgvKhachHang.SelectedRows[0].DataBoundItem as KhachHang : null;

        private void ClearInputs()
        {
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
        }

        private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            var kh = GetSelected();
            if (kh == null) return;
            txtHoTen.Text = kh.HoTen;
            txtSoDienThoai.Text = kh.SoDienThoai;
        }

        // Validate: Họ tên không trống; SĐT chỉ gồm ký tự số và đủ 10 chữ số
        private bool TryReadInputs(out KhachHang kh)
        {
            kh = null;
            string ten = txtHoTen.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();

            if (ten.Length == 0)
            {
                Warn("Họ tên không được để trống.", txtHoTen);
                return false;
            }
            if (!Regex.IsMatch(sdt, @"^[0-9]{10}$"))
            {
                Warn("Số điện thoại chỉ chứa ký tự số và phải đủ 10 chữ số.", txtSoDienThoai);
                return false;
            }

            kh = new KhachHang { HoTen = ten, SoDienThoai = sdt };
            return true;
        }

        private static void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus?.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out var kh)) return;
            try
            {
                _service.AddKhachHang(kh);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!TryReadInputs(out var kh)) return;
            kh.Id = selected.Id;
            try
            {
                _service.UpdateKhachHang(kh);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trong danh sách để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{selected.HoTen}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.DeleteKhachHang(selected.Id);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvKhachHang.ClearSelection();
            dgvKhachHang.CurrentCell = null;
            ClearInputs();
            txtHoTen.Focus();
        }
    }
}
