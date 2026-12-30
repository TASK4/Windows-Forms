using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Models;

namespace QuanLyBanHang.Services
{
    public class ThongKeService
    {
        /// <summary>Các dòng bán từ ngày tuNgay đến hết ngày denNgay, bỏ đơn đã hủy.</summary>
        public List<DongBan> GetDongBan(DateTime tuNgay, DateTime denNgay)
        {
            PhienDangNhap.YeuCauQuanLy();
            if (tuNgay.Date > denNgay.Date)
                throw new InvalidOperationException("'Từ ngày' phải nhỏ hơn hoặc bằng 'Đến ngày'.");

            DateTime tu = tuNgay.Date, den = denNgay.Date.AddDays(1);
            using var db = new AppDbContext();
            return db.ChiTietDonHangs.AsNoTracking()
                .Where(c => c.DonHang.NgayDat >= tu && c.DonHang.NgayDat < den
                            && c.DonHang.TrangThai != TrangThaiDonHang.DaHuy)
                .Select(c => new DongBan(c.DonHangId, c.DonHang.NgayDat, c.SanPhamId,
                                         c.SanPham.MaSP, c.SanPham.TenSP, c.SoLuong, c.DonGiaLucBan))
                .ToList();
        }

        public List<SanPham> GetSapHetHang(int nguong)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            return db.SanPhams.AsNoTracking()
                .Where(s => s.SoLuongTon <= nguong)
                .OrderBy(s => s.SoLuongTon).ThenBy(s => s.MaSP)
                .ToList();
        }
    }
}
