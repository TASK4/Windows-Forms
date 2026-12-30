namespace QuanLyBanHang.Models
{
    public static class VaiTro
    {
        public const string QuanLy = "Quản lý";
        public const string NhanVien = "Nhân viên";
    }

    public class TaiKhoan
    {
        public int Id { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauHash { get; set; } = string.Empty;   // không bao giờ lưu mật khẩu gốc
        public string HoTen { get; set; } = string.Empty;
        public string VaiTro { get; set; } = Models.VaiTro.NhanVien;
        public bool DangHoatDong { get; set; } = true;
    }
}
