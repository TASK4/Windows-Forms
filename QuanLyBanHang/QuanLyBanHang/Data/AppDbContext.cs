using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Models;

namespace QuanLyBanHang.Data
{
    public class AppDbContext : DbContext
    {
        // Đổi chuỗi kết nối tại đây nếu không dùng SQL Server LocalDB
        public const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyBanHangDb;Trusted_Connection=True;TrustServerCertificate=True";

        public DbSet<SanPham> SanPhams => Set<SanPham>();
        public DbSet<KhachHang> KhachHangs => Set<KhachHang>();
        public DbSet<DonHang> DonHangs => Set<DonHang>();
        public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();

        public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaiKhoan>(e =>
            {
                e.Property(x => x.TenDangNhap).IsRequired().HasMaxLength(50);
                e.HasIndex(x => x.TenDangNhap).IsUnique();
                e.Property(x => x.MatKhauHash).IsRequired().HasMaxLength(200);
                e.Property(x => x.HoTen).IsRequired().HasMaxLength(150);
                e.Property(x => x.VaiTro).IsRequired().HasMaxLength(20);
            });

            modelBuilder.Entity<SanPham>(e =>
            {
                e.Property(x => x.MaSP).IsRequired().HasMaxLength(50);
                e.HasIndex(x => x.MaSP).IsUnique();
                e.Property(x => x.TenSP).IsRequired().HasMaxLength(200);
                e.Property(x => x.DonGia).HasPrecision(18, 2);
                // Chống 2 đơn cùng lúc trừ kho vượt mức
                e.Property(x => x.SoLuongTon).IsConcurrencyToken();
            });

            modelBuilder.Entity<KhachHang>(e =>
            {
                e.Property(x => x.HoTen).IsRequired().HasMaxLength(150);
                e.Property(x => x.SoDienThoai).IsRequired().HasMaxLength(10);
            });

            modelBuilder.Entity<DonHang>(e =>
            {
                e.Property(x => x.TrangThai).IsRequired().HasMaxLength(30);

                // 1 DonHang - nhiều ChiTietDonHang (xóa đơn thì xóa chi tiết)
                e.HasMany(x => x.ChiTiets)
                 .WithOne(c => c.DonHang)
                 .HasForeignKey(c => c.DonHangId)
                 .OnDelete(DeleteBehavior.Cascade);

                // Không cho xóa khách hàng đã có đơn
                e.HasOne(x => x.KhachHang)
                 .WithMany(k => k.DonHangs)
                 .HasForeignKey(x => x.KhachHangId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ChiTietDonHang>(e =>
            {
                e.Property(x => x.DonGiaLucBan).HasPrecision(18, 2);

                // Không cho xóa sản phẩm đã nằm trong đơn
                e.HasOne(x => x.SanPham)
                 .WithMany(s => s.ChiTietDonHangs)
                 .HasForeignKey(x => x.SanPhamId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
