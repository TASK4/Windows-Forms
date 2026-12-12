namespace QuanLySinhVienCRUD
{
    // Entity: ánh xạ tới bảng Students trong SQL Server
    public class Student
    {
        public int Id { get; set; }                 // Khóa chính (tự tăng)
        public string FullName { get; set; } = "";  // Họ tên
        public double Grade { get; set; }           // Điểm
    }
}
