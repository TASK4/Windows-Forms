using Microsoft.EntityFrameworkCore;
using QuanLySinhVienCRUD.Entities;

namespace QuanLySinhVienCRUD.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVienDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
