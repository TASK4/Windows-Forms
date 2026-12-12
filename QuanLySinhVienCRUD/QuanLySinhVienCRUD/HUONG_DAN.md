# Hướng dẫn Bước 2: Khung sườn EF Core (đúng thứ tự)

1. **Cài EF Core** (NuGet):
   - Microsoft.EntityFrameworkCore.SqlServer (10.0.9)
   - Microsoft.EntityFrameworkCore.Tools (10.0.9)
2. **Tạo Entity**: `Student.cs`
3. **Tạo DbContext**: `AppDbContext.cs`
4. **Chạy Migration** (Tools > NuGet Package Manager > Package Manager Console):
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
Sau đó nhấn F5 để chạy. (Form có `EnsureCreatedAsync` dự phòng; nếu dùng Migration thì bỏ dòng đó để tránh xung đột.)
