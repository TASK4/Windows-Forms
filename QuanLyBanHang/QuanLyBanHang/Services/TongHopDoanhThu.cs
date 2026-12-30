namespace QuanLyBanHang.Services
{
    /// <summary>Một dòng bán hàng (của đơn chưa hủy) dùng để tổng hợp.</summary>
    public record DongBan(int DonHangId, DateTime NgayDat, int SanPhamId, string MaSP, string TenSP, int SoLuong, decimal DonGia);

    public class DoanhThuRow
    {
        public string ThoiGian { get; set; } = string.Empty;
        public int SoDon { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class BanChayRow
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    /// <summary>Phép tính thuần, không đụng CSDL.</summary>
    public static class TongHopDoanhThu
    {
        public static List<DoanhThuRow> TheoThoiGian(IEnumerable<DongBan> dong, bool theoThang) =>
            dong.GroupBy(d => theoThang ? new DateTime(d.NgayDat.Year, d.NgayDat.Month, 1) : d.NgayDat.Date)
                .OrderBy(g => g.Key)
                .Select(g => new DoanhThuRow
                {
                    ThoiGian = g.Key.ToString(theoThang ? "MM'/'yyyy" : "dd'/'MM'/'yyyy"),
                    SoDon = g.Select(d => d.DonHangId).Distinct().Count(),
                    SoLuongBan = g.Sum(d => d.SoLuong),
                    DoanhThu = g.Sum(d => d.SoLuong * d.DonGia)
                })
                .ToList();

        public static List<BanChayRow> BanChay(IEnumerable<DongBan> dong) =>
            dong.GroupBy(d => d.SanPhamId)
                .Select(g => new BanChayRow
                {
                    MaSP = g.First().MaSP,
                    TenSP = g.First().TenSP,
                    SoLuongBan = g.Sum(d => d.SoLuong),
                    DoanhThu = g.Sum(d => d.SoLuong * d.DonGia)
                })
                .OrderByDescending(r => r.SoLuongBan).ThenByDescending(r => r.DoanhThu)
                .ToList();
    }
}
