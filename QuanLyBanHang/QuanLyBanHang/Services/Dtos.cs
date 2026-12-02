namespace QuanLyBanHang.Services
{
    /// <summary>Dòng trong giỏ hàng tạm (FormTaoDonHang).</summary>
    public class GioHangItem
    {
        public int SanPhamId { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    /// <summary>Dòng master của FormDanhSachDonHang.</summary>
    public class DonHangRow
    {
        public int Id { get; set; }
        public string KhachHang { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    /// <summary>Dòng detail của FormDanhSachDonHang.</summary>
    public class ChiTietRow
    {
        public string TenSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGiaLucBan { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaLucBan;
    }
}
