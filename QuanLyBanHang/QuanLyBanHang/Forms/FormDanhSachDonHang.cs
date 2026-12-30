using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    /// <summary>Master-Detail: chọn đơn ở lưới trên -> lưới dưới hiện chi tiết của đúng đơn đó.</summary>
    public partial class FormDanhSachDonHang : Form
    {
        private readonly BanHangService _service = new();
        private bool _loading;

        public FormDanhSachDonHang()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvDonHang, UiHelper.GridHeaderBlue);
            UiHelper.StyleGrid(dgvChiTiet, UiHelper.GridHeaderGreen);
        }

        private void FormDanhSachDonHang_Load(object sender, EventArgs e)
        {
            btnHuyDon.Visible = PhienDangNhap.LaQuanLy;   // chỉ Quản lý được hủy đơn
            LoadDonHang(null);
        }

        private void LoadDonHang(int? chonLaiId)
        {
            _loading = true;
            List<DonHangRow> list;
            try
            {
                list = _service.GetDonHangs();
                dgvDonHang.DataSource = list;
                lblTongDon.Text = $"Tổng số đơn hàng: {list.Count}";

                dgvDonHang.ClearSelection();
                if (chonLaiId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvDonHang.Rows)
                    {
                        if (row.DataBoundItem is DonHangRow r && r.Id == chonLaiId.Value)
                        {
                            row.Selected = true;
                            dgvDonHang.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }
                else if (dgvDonHang.Rows.Count > 0)
                {
                    dgvDonHang.Rows[0].Selected = true;
                    dgvDonHang.CurrentCell = dgvDonHang.Rows[0].Cells[0];
                }
            }
            finally
            {
                _loading = false;
            }
            LoadChiTiet();
        }

        private DonHangRow GetSelected() =>
            dgvDonHang.SelectedRows.Count > 0 ? dgvDonHang.SelectedRows[0].DataBoundItem as DonHangRow : null;

        private void LoadChiTiet()
        {
            var dh = GetSelected();
            dgvChiTiet.DataSource = dh == null ? new List<ChiTietRow>() : _service.GetChiTiet(dh.Id);
            dgvChiTiet.ClearSelection();
        }

        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            LoadChiTiet();
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            var dh = GetSelected();
            if (dh == null)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dh.TrangThai == TrangThaiDonHang.DaHuy)
            {
                MessageBox.Show("Đơn hàng này đã được hủy trước đó.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Hủy đơn hàng #{dh.Id}? Số lượng sản phẩm trong đơn sẽ được hoàn lại kho.",
                "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                _service.HuyDonHang(dh.Id);      // hoàn kho đúng từng sản phẩm trong đơn
                LoadDonHang(dh.Id);
                MessageBox.Show("Đã hủy đơn hàng và hoàn kho.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDonHang(GetSelected()?.Id);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
