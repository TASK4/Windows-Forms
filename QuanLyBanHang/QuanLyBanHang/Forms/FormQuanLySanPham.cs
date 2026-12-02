using System.Globalization;
using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormQuanLySanPham : Form
    {
        private readonly BanHangService _service = new();
        private bool _loading;

        public FormQuanLySanPham()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvSanPham, UiHelper.GridHeaderBlue);
        }

        private void FormQuanLySanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _loading = true;
            try
            {
                var list = _service.GetSanPhams();
                dgvSanPham.DataSource = list;
                dgvSanPham.ClearSelection();
                lblTong.Text = $"Tổng số sản phẩm: {list.Count}";
            }
            finally
            {
                _loading = false;
            }
            ClearInputs();
        }

        private SanPham GetSelected() =>
            dgvSanPham.SelectedRows.Count > 0 ? dgvSanPham.SelectedRows[0].DataBoundItem as SanPham : null;

        private void ClearInputs()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Clear();
            txtSoLuongTon.Clear();
        }

        // Chọn dòng -> tự điền vào ô nhập liệu
        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            var sp = GetSelected();
            if (sp == null) return;
            txtMaSP.Text = sp.MaSP;
            txtTenSP.Text = sp.TenSP;
            txtDonGia.Text = sp.DonGia.ToString("0.##", CultureInfo.CurrentCulture);
            txtSoLuongTon.Text = sp.SoLuongTon.ToString();
        }

        // Validate: Mã SP, Tên SP không trống; Đơn giá, SL tồn là số hợp lệ
        private bool TryReadInputs(out SanPham sp)
        {
            sp = null;
            string ma = txtMaSP.Text.Trim();
            string ten = txtTenSP.Text.Trim();

            if (ma.Length == 0)
            {
                Warn("Mã SP không được để trống.", txtMaSP);
                return false;
            }
            if (ten.Length == 0)
            {
                Warn("Tên sản phẩm không được để trống.", txtTenSP);
                return false;
            }
            if (!decimal.TryParse(txtDonGia.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal donGia) || donGia < 0)
            {
                Warn("Đơn giá phải là số hợp lệ (không âm).", txtDonGia);
                return false;
            }
            if (!int.TryParse(txtSoLuongTon.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int slTon) || slTon < 0)
            {
                Warn("Số lượng tồn phải là số nguyên hợp lệ (không âm).", txtSoLuongTon);
                return false;
            }

            sp = new SanPham { MaSP = ma, TenSP = ten, DonGia = donGia, SoLuongTon = slTon };
            return true;
        }

        private static void Warn(string message, Control focus)
        {
            MessageBox.Show(message, "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus?.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out var sp)) return;
            try
            {
                _service.AddSanPham(sp);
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
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!TryReadInputs(out var sp)) return;
            sp.Id = selected.Id;
            try
            {
                _service.UpdateSanPham(sp);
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
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm '{selected.TenSP}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.DeleteSanPham(selected.Id);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Làm mới: xóa trắng ô nhập liệu, bỏ chọn dòng trên DataGridView
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
            ClearInputs();
            txtMaSP.Focus();
        }
    }
}
