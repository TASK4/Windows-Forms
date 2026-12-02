namespace QuanLyBanHang.Models
{
    public static class TrangThaiDonHang
    {
        public const string DangXuLy = "Đang xử lý";
        public const string DaHuy = "Đã hủy";
    }

    public class DonHang
    {
        public int Id { get; set; }
        public int KhachHangId { get; set; }
        public DateTime NgayDat { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = TrangThaiDonHang.DangXuLy;

        public KhachHang KhachHang { get; set; }

        // 1 DonHang - nhiều ChiTietDonHang
        public ICollection<ChiTietDonHang> ChiTiets { get; set; } = new List<ChiTietDonHang>();
    }
}
