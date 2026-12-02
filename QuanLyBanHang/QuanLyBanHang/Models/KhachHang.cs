namespace QuanLyBanHang.Models
{
    public class KhachHang
    {
        public int Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;

        // Chỉ dùng để hiển thị trong ComboBox (không map xuống CSDL vì không có setter)
        public string HienThi => $"{HoTen} - {SoDienThoai}";

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    }
}
