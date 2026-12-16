using Microsoft.EntityFrameworkCore;
using QuanLySinhVienCRUD.Entities;

namespace QuanLySinhVienCRUD.DAL
{
    // Chỉ làm việc với CSDL: không kiểm tra nghiệp vụ, không đụng tới giao diện
    public class StudentRepository
    {
        public async Task<List<Student>> GetAllAsync()
        {
            using var context = new AppDbContext();
            return await context.Students.AsNoTracking().OrderBy(s => s.Id).ToListAsync();
        }

        public async Task<List<Student>> GetByMinGradeAsync(double minGrade)
        {
            using var context = new AppDbContext();
            return await context.Students
                .AsNoTracking()
                .Where(s => s.Grade >= minGrade)
                .OrderByDescending(s => s.Grade)
                .ToListAsync();
        }

        public async Task AddAsync(Student sv)
        {
            using var context = new AppDbContext();
            context.Students.Add(sv);
            await context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, string fullName, double grade)
        {
            using var context = new AppDbContext();
            Student? sv = await context.Students.FindAsync(id);
            if (sv == null) return false;

            sv.FullName = fullName;
            sv.Grade = grade;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var context = new AppDbContext();
            Student? sv = await context.Students.FindAsync(id);
            if (sv == null) return false;

            context.Students.Remove(sv);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
