using QuanLyBanHang.Models;

namespace QuanLyBanHang.Services
{
    /// <summary>Người đang đăng nhập và các kiểm tra quyền.</summary>
    public static class PhienDangNhap
    {
        public static TaiKhoan NguoiDung { get; private set; }

        public static bool LaQuanLy => NguoiDung?.VaiTro == VaiTro.QuanLy;

        public static void BatDau(TaiKhoan taiKhoan) => NguoiDung = taiKhoan;

        public static void KetThuc() => NguoiDung = null;

        public static void YeuCauQuanLy()
        {
            if (!LaQuanLy)
                throw new InvalidOperationException("Chỉ Quản lý mới được thực hiện chức năng này.");
        }
    }
}
