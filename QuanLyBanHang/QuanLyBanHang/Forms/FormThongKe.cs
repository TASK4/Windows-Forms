using QuanLyBanHang.Helpers;
using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormThongKe : Form
    {
        private readonly ThongKeService _service = new();

        public FormThongKe()
        {
            InitializeComponent();
            UiHelper.StyleGrid(dgvThoiGian, UiHelper.GridHeaderBlue);
            UiHelper.StyleGrid(dgvBanChay, UiHelper.GridHeaderGreen);
            UiHelper.StyleGrid(dgvSapHet, UiHelper.GridHeaderBlue);
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            // Mặc định: từ đầu tháng này đến hôm nay
            dtpTu.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDen.Value = DateTime.Today;
            TaiThongKe();
        }

        private void TaiThongKe()
        {
            try
            {
                var dong = _service.GetDongBan(dtpTu.Value, dtpDen.Value);
                dgvThoiGian.DataSource = TongHopDoanhThu.TheoThoiGian(dong, chkTheoThang.Checked);
                dgvBanChay.DataSource = TongHopDoanhThu.BanChay(dong);
                dgvSapHet.DataSource = _service.GetSapHetHang((int)numNguong.Value);

                decimal tong = dong.Sum(d => d.SoLuong * d.DonGia);
                int soDon = dong.Select(d => d.DonHangId).Distinct().Count();
                lblTong.Text = $"Doanh thu: {UiHelper.Money(tong)}   |   Số đơn: {soDon}   |   " +
                               $"Sản phẩm đã bán: {dong.Sum(d => d.SoLuong)}";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            TaiThongKe();
        }
    }
}
