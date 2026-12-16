# Mô hình 3 lớp - Quản lý sinh viên

GUI (Form1)  ->  BLL (StudentService)  ->  DAL (StudentRepository, AppDbContext)  ->  SQL Server
                       Entities (Student) dùng chung cho các lớp

Quy tắc: lớp trên chỉ gọi lớp ngay dưới nó. GUI không được gọi thẳng DAL/AppDbContext.

## Chạy
1. Mở QuanLySinhVienCRUD.sln trong Visual Studio
2. Package Manager Console (Default project: QuanLySinhVienCRUD):
     Add-Migration InitialCreate
     Update-Database
3. F5
