using QuanLySinhVienCRUD.DAL;
using QuanLySinhVienCRUD.Entities;

namespace QuanLySinhVienCRUD.BLL
{
    // Chứa quy tắc nghiệp vụ: kiểm tra dữ liệu, ngưỡng điểm đạt...
    // Vi phạm quy tắc -> ném ArgumentException để GUI hiển thị.
    public class StudentService
    {
        public const double DiemDat = 5;

        private readonly StudentRepository _repo = new StudentRepository();

        public Task<List<Student>> LayDanhSachAsync() => _repo.GetAllAsync();

        public Task<List<Student>> LocSinhVienDatAsync() => _repo.GetByMinGradeAsync(DiemDat);

        public async Task ThemAsync(string hoTen, double diem)
        {
            KiemTra(hoTen, diem);
            await _repo.AddAsync(new Student { FullName = hoTen.Trim(), Grade = diem });
        }

        public async Task SuaAsync(int id, string hoTen, double diem)
        {
            KiemTra(hoTen, diem);
            bool ok = await _repo.UpdateAsync(id, hoTen.Trim(), diem);
            if (!ok) throw new ArgumentException("Không tìm thấy sinh viên cần sửa!");
        }

        public async Task XoaAsync(int id)
        {
            bool ok = await _repo.DeleteAsync(id);
            if (!ok) throw new ArgumentException("Không tìm thấy sinh viên cần xóa!");
        }

        private static void KiemTra(string hoTen, double diem)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new ArgumentException("Vui lòng nhập họ tên!");
            if (diem < 0 || diem > 10)
                throw new ArgumentException("Điểm phải nằm trong khoảng từ 0 đến 10!");
        }
    }
}
