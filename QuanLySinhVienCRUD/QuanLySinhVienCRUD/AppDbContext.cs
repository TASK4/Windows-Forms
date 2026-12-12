using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVienCRUD
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Đổi chuỗi kết nối nếu dùng SQL Server khác LocalDB
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVienDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
