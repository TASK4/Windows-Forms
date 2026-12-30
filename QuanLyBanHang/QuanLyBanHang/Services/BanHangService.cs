using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Models;

namespace QuanLyBanHang.Services
{
    /// <summary>
    /// Toàn bộ nghiệp vụ nằm ở đây, Form chỉ gọi service.
    /// Mọi lỗi nghiệp vụ được ném ra dưới dạng InvalidOperationException (Message là tiếng Việt, hiển thị thẳng cho người dùng).
    /// </summary>
    public class BanHangService
    {
        // ===================== SẢN PHẨM =====================

        public List<SanPham> GetSanPhams()
        {
            using var db = new AppDbContext();
            return db.SanPhams.AsNoTracking().OrderBy(s => s.MaSP).ToList();
        }

        public void AddSanPham(SanPham sp)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            if (db.SanPhams.Any(s => s.MaSP == sp.MaSP))
                throw new InvalidOperationException($"Mã sản phẩm '{sp.MaSP}' đã tồn tại.");
            db.SanPhams.Add(new SanPham
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                DonGia = sp.DonGia,
                SoLuongTon = sp.SoLuongTon
            });
            db.SaveChanges();
        }

        public void UpdateSanPham(SanPham sp)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            var entity = db.SanPhams.Find(sp.Id)
                         ?? throw new InvalidOperationException("Sản phẩm không còn tồn tại.");
            if (db.SanPhams.Any(s => s.MaSP == sp.MaSP && s.Id != sp.Id))
                throw new InvalidOperationException($"Mã sản phẩm '{sp.MaSP}' đã tồn tại.");

            // Đổi giá ở đây KHÔNG ảnh hưởng đơn cũ vì ChiTietDonHang đã lưu DonGiaLucBan
            entity.MaSP = sp.MaSP;
            entity.TenSP = sp.TenSP;
            entity.DonGia = sp.DonGia;
            entity.SoLuongTon = sp.SoLuongTon;
            try { db.SaveChanges(); }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Tồn kho vừa bị thay đổi bởi thao tác khác, vui lòng tải lại và thử lại.");
            }
        }

        public void DeleteSanPham(int id)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            if (db.ChiTietDonHangs.Any(c => c.SanPhamId == id))
                throw new InvalidOperationException("Sản phẩm đã có trong đơn hàng nên không thể xóa.");
            var entity = db.SanPhams.Find(id);
            if (entity == null) return;
            db.SanPhams.Remove(entity);
            db.SaveChanges();
        }

        // ===================== KHÁCH HÀNG =====================

        public List<KhachHang> GetKhachHangs()
        {
            using var db = new AppDbContext();
            return db.KhachHangs.AsNoTracking().OrderBy(k => k.HoTen).ToList();
        }

        public void AddKhachHang(KhachHang kh)
        {
            using var db = new AppDbContext();
            db.KhachHangs.Add(new KhachHang { HoTen = kh.HoTen, SoDienThoai = kh.SoDienThoai });
            db.SaveChanges();
        }

        public void UpdateKhachHang(KhachHang kh)
        {
            using var db = new AppDbContext();
            var entity = db.KhachHangs.Find(kh.Id)
                         ?? throw new InvalidOperationException("Khách hàng không còn tồn tại.");
            entity.HoTen = kh.HoTen;
            entity.SoDienThoai = kh.SoDienThoai;
            db.SaveChanges();
        }

        public void DeleteKhachHang(int id)
        {
            using var db = new AppDbContext();
            if (db.DonHangs.Any(d => d.KhachHangId == id))
                throw new InvalidOperationException("Khách hàng đã có đơn hàng nên không thể xóa.");
            var entity = db.KhachHangs.Find(id);
            if (entity == null) return;
            db.KhachHangs.Remove(entity);
            db.SaveChanges();
        }

        // ===================== ĐƠN HÀNG =====================

        /// <summary>
        /// Tạo đơn "tất cả hoặc không gì": kiểm tra tồn kho cho TỪNG sản phẩm, trừ kho,
        /// ghi đơn giá tại thời điểm bán - tất cả trong 1 transaction.
        /// Chỉ cần 1 sản phẩm thiếu hàng là rollback toàn bộ.
        /// </summary>
        public int TaoDonHang(int khachHangId, IEnumerable<GioHangItem> gioHang)
        {
            var items = gioHang?.ToList() ?? new List<GioHangItem>();
            if (items.Count == 0)
                throw new InvalidOperationException("Giỏ hàng đang trống.");

            using var db = new AppDbContext();
            using var tx = db.Database.BeginTransaction();

            if (!db.KhachHangs.Any(k => k.Id == khachHangId))
                throw new InvalidOperationException("Khách hàng không tồn tại.");

            var donHang = new DonHang
            {
                KhachHangId = khachHangId,
                NgayDat = DateTime.Now,
                TrangThai = TrangThaiDonHang.DangXuLy
            };

            // Gộp theo sản phẩm phòng trường hợp giỏ hàng bị trùng dòng
            foreach (var g in items.GroupBy(i => i.SanPhamId))
            {
                int soLuong = g.Sum(x => x.SoLuong);
                if (soLuong <= 0)
                    throw new InvalidOperationException("Số lượng phải lớn hơn 0.");

                var sp = db.SanPhams.Find(g.Key)
                         ?? throw new InvalidOperationException("Có sản phẩm trong giỏ không còn tồn tại.");

                if (sp.SoLuongTon < soLuong)
                    throw new InvalidOperationException(
                        $"Sản phẩm '{sp.TenSP}' không đủ tồn kho (cần {soLuong}, còn {sp.SoLuongTon}).");

                sp.SoLuongTon -= soLuong;                       // tự động trừ kho

                donHang.ChiTiets.Add(new ChiTietDonHang
                {
                    SanPhamId = sp.Id,
                    SoLuong = soLuong,
                    DonGiaLucBan = sp.DonGia                    // giá tại thời điểm bán
                });
            }

            db.DonHangs.Add(donHang);
            try
            {
                db.SaveChanges();
                tx.Commit();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Tồn kho vừa thay đổi do thao tác khác, vui lòng thử đặt hàng lại.");
            }
            return donHang.Id;
        }

        /// <summary>Hủy đơn: hoàn kho đúng số lượng của từng dòng chi tiết.</summary>
        public void HuyDonHang(int donHangId)
        {
            PhienDangNhap.YeuCauQuanLy();
            using var db = new AppDbContext();
            using var tx = db.Database.BeginTransaction();

            var donHang = db.DonHangs.Include(d => d.ChiTiets).FirstOrDefault(d => d.Id == donHangId)
                          ?? throw new InvalidOperationException("Đơn hàng không tồn tại.");

            if (donHang.TrangThai == TrangThaiDonHang.DaHuy)
                throw new InvalidOperationException("Đơn hàng này đã được hủy trước đó.");

            foreach (var ct in donHang.ChiTiets)
            {
                var sp = db.SanPhams.Find(ct.SanPhamId);
                if (sp != null) sp.SoLuongTon += ct.SoLuong;    // hoàn kho
            }

            donHang.TrangThai = TrangThaiDonHang.DaHuy;
            try
            {
                db.SaveChanges();
                tx.Commit();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException("Tồn kho vừa thay đổi do thao tác khác, vui lòng thử hủy lại.");
            }
        }

        public List<DonHangRow> GetDonHangs()
        {
            using var db = new AppDbContext();
            return db.DonHangs.AsNoTracking()
                .OrderByDescending(d => d.Id)
                .Select(d => new DonHangRow
                {
                    Id = d.Id,
                    KhachHang = d.KhachHang.HoTen,
                    NgayDat = d.NgayDat,
                    TrangThai = d.TrangThai
                }).ToList();
        }

        public List<ChiTietRow> GetChiTiet(int donHangId)
        {
            using var db = new AppDbContext();
            return db.ChiTietDonHangs.AsNoTracking()
                .Where(c => c.DonHangId == donHangId)
                .Select(c => new ChiTietRow
                {
                    TenSP = c.SanPham.TenSP,
                    SoLuong = c.SoLuong,
                    DonGiaLucBan = c.DonGiaLucBan
                }).ToList();
        }
    }
}
