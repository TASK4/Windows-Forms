using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;

namespace QuanLyBanHang.Services
{
    public class TaiKhoanService
    {
        public const int DoDaiMatKhauToiThieu = 6;

        public bool CoTaiKhoan()
        {
            using var db = new AppDbContext();
            return db.TaiKhoans.Any();
        }

        /// <summary>Lần chạy đầu tiên: tạo tài khoản Quản lý (chỉ khi chưa có tài khoản nào).</summary>
        public void TaoQuanLyDauTien(string tenDangNhap, string hoTen, string matKhau)
        {
            using var db = new AppDbContext();
            if (db.TaiKhoans.Any())
                throw new InvalidOperationException("Hệ thống đã có tài khoản.");
            Them(db, tenDangNhap, hoTen, matKhau, VaiTro.QuanLy);
        }

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            using var db = new AppDbContext();
            string ten = (tenDangNhap ?? string.Empty).Trim();
            var tk = db.TaiKhoans.AsNoTracking().FirstOrDefault(t => t.TenDangNhap == ten);
            if (tk == null || !MatKhauHelper.KiemTra(matKhau, tk.MatKhauHash))
                throw new InvalidOperationException("Sai tên đăng nhập hoặc mật khẩu.");
            if (!tk.DangHoatDong)
                throw new InvalidOperationException("Tài khoản đã bị khóa.");
            return tk;
        }

        public List<TaiKhoan> GetTaiKhoans()
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            return db.TaiKhoans.AsNoTracking().OrderBy(t => t.TenDangNhap).ToList();
        }

        public void ThemTaiKhoan(string tenDangNhap, string hoTen, string matKhau, string vaiTro)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            Them(db, tenDangNhap, hoTen, matKhau, vaiTro);
        }

        /// <summary>Sửa họ tên, vai trò, khóa/mở. matKhauMoi để trống = giữ mật khẩu cũ.</summary>
        public void CapNhatTaiKhoan(int id, string hoTen, string vaiTro, bool dangHoatDong, string matKhauMoi)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            var tk = db.TaiKhoans.Find(id)
                     ?? throw new InvalidOperationException("Tài khoản không còn tồn tại.");

            // Không tự khóa / tự hạ quyền mình => hệ thống luôn còn ít nhất 1 Quản lý
            if (id == PhienDangNhap.NguoiDung.Id && (!dangHoatDong || vaiTro != VaiTro.QuanLy))
                throw new InvalidOperationException("Không thể tự khóa hoặc hạ quyền tài khoản đang đăng nhập.");
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new InvalidOperationException("Họ tên không được để trống.");
            KiemTraVaiTro(vaiTro);

            tk.HoTen = hoTen.Trim();
            tk.VaiTro = vaiTro;
            tk.DangHoatDong = dangHoatDong;
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                KiemTraMatKhau(matKhauMoi);
                tk.MatKhauHash = MatKhauHelper.Bam(matKhauMoi);
            }
            db.SaveChanges();
            if (id == PhienDangNhap.NguoiDung.Id) PhienDangNhap.BatDau(tk);   // cập nhật tên trên form chính
        }

        public void DoiMatKhau(string matKhauCu, string matKhauMoi)
        {
            using var db = new AppDbContext();
            var tk = db.TaiKhoans.Find(PhienDangNhap.NguoiDung.Id)
                     ?? throw new InvalidOperationException("Tài khoản không còn tồn tại.");
            if (!MatKhauHelper.KiemTra(matKhauCu, tk.MatKhauHash))
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            KiemTraMatKhau(matKhauMoi);
            tk.MatKhauHash = MatKhauHelper.Bam(matKhauMoi);
            db.SaveChanges();
        }

        private static void Them(AppDbContext db, string tenDangNhap, string hoTen, string matKhau, string vaiTro)
        {
            string ten = (tenDangNhap ?? string.Empty).Trim();
            if (ten.Length == 0 || string.IsNullOrWhiteSpace(hoTen))
                throw new InvalidOperationException("Tên đăng nhập và họ tên không được để trống.");
            KiemTraMatKhau(matKhau);
            KiemTraVaiTro(vaiTro);
            if (db.TaiKhoans.Any(t => t.TenDangNhap == ten))
                throw new InvalidOperationException($"Tên đăng nhập '{ten}' đã tồn tại.");

            db.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = ten,
                HoTen = hoTen.Trim(),
                MatKhauHash = MatKhauHelper.Bam(matKhau),
                VaiTro = vaiTro
            });
            db.SaveChanges();
        }

        private static void KiemTraMatKhau(string matKhau)
        {
            if (matKhau == null || matKhau.Length < DoDaiMatKhauToiThieu)
                throw new InvalidOperationException($"Mật khẩu phải có ít nhất {DoDaiMatKhauToiThieu} ký tự.");
        }

        private static void KiemTraVaiTro(string vaiTro)
        {
            if (vaiTro != VaiTro.QuanLy && vaiTro != VaiTro.NhanVien)
                throw new InvalidOperationException("Vai trò không hợp lệ.");
        }
    }
}
