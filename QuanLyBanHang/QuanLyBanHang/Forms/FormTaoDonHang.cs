using System.ComponentModel;
using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormTaoDonHang : Form
    {
        private readonly BanHangService _service = new();

        // Giỏ hàng tạm: chỉ nằm trong bộ nhớ, chỉ ghi xuống CSDL khi bấm "Đặt hàng"
        private readonly BindingList<GioHangItem> _gioHang = new();

        private List<SanPham> _sanPhams = new();
        private bool _choPhepDong;   // true sau khi đặt hàng thành công -> không hỏi xác nhận khi đóng

        public FormTaoDonHang()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvGioHang, UiHelper.GridHeaderBlue);
            dgvGioHang.DataSource = _gioHang;
        }

        private void FormTaoDonHang_Load(object sender, EventArgs e)
        {
            try
            {
                // Chọn khách hàng: ComboBox hiển thị danh sách khách hàng có sẵn
                var khachHangs = _service.GetKhachHangs();
                cboKhachHang.DataSource = khachHangs;
                cboKhachHang.DisplayMember = nameof(KhachHang.HienThi);
                cboKhachHang.ValueMember = nameof(KhachHang.Id);
                cboKhachHang.SelectedIndex = -1;

                _sanPhams = _service.GetSanPhams();
                cboSanPham.DataSource = _sanPhams;
                cboSanPham.DisplayMember = nameof(SanPham.TenSP);
                cboSanPham.ValueMember = nameof(SanPham.Id);
                cboSanPham.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            CapNhatTongTien();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTonKho.Text = cboSanPham.SelectedItem is SanPham sp
                ? $"Tồn kho: {sp.SoLuongTon}  |  Đơn giá: {UiHelper.Money(sp.DonGia)}"
                : string.Empty;
        }

        private void CapNhatTongTien()
        {
            decimal tong = _gioHang.Sum(g => g.ThanhTien);        // Σ Số lượng × Đơn giá
            lblTongTien.Text = $"Tổng tiền: {UiHelper.Money(tong)}";
        }

        // Thêm vào giỏ - không cho trùng 1 sản phẩm 2 lần: nếu đã có thì cộng dồn số lượng
        private void btnThemVao_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not SanPham sp)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;
            var daCo = _gioHang.FirstOrDefault(g => g.SanPhamId == sp.Id);
            int tongSauKhiThem = (daCo?.SoLuong ?? 0) + soLuong;

            if (tongSauKhiThem > sp.SoLuongTon)
            {
                MessageBox.Show(
                    $"Sản phẩm '{sp.TenSP}' chỉ còn {sp.SoLuongTon} trong kho (trong giỏ đã có {daCo?.SoLuong ?? 0}).",
                    "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (daCo != null)
            {
                daCo.SoLuong = tongSauKhiThem;                    // cộng dồn thay vì tạo dòng mới
                _gioHang.ResetBindings();
            }
            else
            {
                _gioHang.Add(new GioHangItem
                {
                    SanPhamId = sp.Id,
                    TenSP = sp.TenSP,
                    SoLuong = soLuong,
                    DonGia = sp.DonGia
                });
            }

            nudSoLuong.Value = 1;
            CapNhatTongTien();
        }

        private void btnXoaKhoiGio_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow?.DataBoundItem is not GioHangItem item)
            {
                MessageBox.Show("Vui lòng chọn một dòng trong giỏ hàng để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _gioHang.Remove(item);
            CapNhatTongTien();
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedItem is not KhachHang kh)
            {
                MessageBox.Show("Vui lòng chọn khách hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHang.Focus();
                return;
            }
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng phải có ít nhất một sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tong = _gioHang.Sum(g => g.ThanhTien);
            var confirm = MessageBox.Show(
                $"Xác nhận đặt hàng cho khách '{kh.HoTen}'?\nTổng tiền: {UiHelper.Money(tong)}",
                "Xác nhận đặt hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                int maDon = _service.TaoDonHang(kh.Id, _gioHang);
                MessageBox.Show($"Đặt hàng thành công. Mã đơn: {maDon}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _choPhepDong = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                // "Tất cả hoặc không gì": thiếu tồn kho ở bất kỳ sản phẩm nào thì không tạo đơn
                MessageBox.Show(ex.Message, "Không thể đặt hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _sanPhams = _service.GetSanPhams();               // tải lại tồn kho mới nhất
                cboSanPham.DataSource = _sanPhams;
                cboSanPham.SelectedIndex = -1;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();   // phần hỏi xác nhận nằm trong FormClosing
        }

        // Đóng Form mà không lưu: hỏi xác nhận nếu giỏ hàng đang có sản phẩm
        private void FormTaoDonHang_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_choPhepDong || _gioHang.Count == 0) return;

            var confirm = MessageBox.Show(
                "Giỏ hàng đang có sản phẩm. Bạn có chắc muốn đóng mà không lưu đơn hàng?",
                "Xác nhận đóng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) e.Cancel = true;
        }
    }
}
