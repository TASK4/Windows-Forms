namespace QuanLySinhVienCRUD.Entities
{
    // Entity: ánh xạ tới bảng Students (dùng chung cho cả 3 lớp)
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public double Grade { get; set; }
    }
}
