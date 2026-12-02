namespace QuanLyBanHang.Models
{
    public class ChiTietDonHang
    {
        public int Id { get; set; }
        public int DonHangId { get; set; }
        public int SanPhamId { get; set; }
        public int SoLuong { get; set; }

        // Đơn giá được "chụp lại" tại thời điểm bán.
        // KHÔNG đọc lại SanPham.DonGia vì giá sản phẩm có thể đổi sau này.
        public decimal DonGiaLucBan { get; set; }

        public DonHang DonHang { get; set; }
        public SanPham SanPham { get; set; }
    }
}
