using Microsoft.EntityFrameworkCore;

namespace QLTK.Models
{
    public class QLTKContext : DbContext
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=TestQLTK;Trusted_Connection=True;TrustServerCertificate=True";

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<GiaoDich> GiaoDiches { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Quan hệ 1-n: một tài khoản có nhiều giao dịch
            modelBuilder.Entity<GiaoDich>()
                .HasOne(g => g.TaiKhoan)
                .WithMany(t => t.GiaoDiches)
                .HasForeignKey(g => g.STK)
                .IsRequired();

            // Dữ liệu mẫu
            modelBuilder.Entity<TaiKhoan>().HasData(
                new TaiKhoan { STK = "1111111746", TenNH = "VCB - Ngân hàng TMCP Ngoại thương Việt Nam", SoDuDauKy = 200 },
                new TaiKhoan { STK = "1111111812", TenNH = "VietinBank-Ngân hàng TMCP Công Thương Việt Nam", SoDuDauKy = 100 });

            modelBuilder.Entity<GiaoDich>().HasData(
                new GiaoDich { Id = 1, SoTien = 100, NoiDung = "Ủng hộ miền trung", STK = "1111111746" },
                new GiaoDich { Id = 2, SoTien = -50, NoiDung = "Rút chi tiền đợt 1", STK = "1111111746" },
                new GiaoDich { Id = 3, SoTien = 120, NoiDung = "ủng hộ miền trung", STK = "1111111746" },
                new GiaoDich { Id = 4, SoTien = 80, NoiDung = "ủng hộ miền trung 812", STK = "1111111812" },
                new GiaoDich { Id = 5, SoTien = 180, NoiDung = "ủng hộ miền trung tk812", STK = "1111111812" });
        }
    }
}
