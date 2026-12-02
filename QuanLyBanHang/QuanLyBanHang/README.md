# Quản Lý Bán Hàng (WinForms + EF Core)

Ứng dụng bán hàng nhỏ: quản lý Sản phẩm, Khách hàng, lập Đơn hàng (tự động trừ kho / hoàn kho khi hủy).

## Yêu cầu
- Visual Studio 2022 (workload *.NET desktop development*) hoặc .NET 8 SDK trên Windows
- SQL Server LocalDB (đi kèm Visual Studio). Nếu dùng SQL Server khác, sửa `ConnectionString` trong `Data/AppDbContext.cs`.

## Chạy lần đầu (tạo Migration)

Package Manager Console (Visual Studio):

```powershell
Add-Migration InitialCreate
Update-Database
```

hoặc dùng CLI:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Sau đó nhấn F5. `Program.cs` cũng tự gọi `Database.Migrate()` mỗi lần mở app.

## Cấu trúc

| Thư mục | Nội dung |
|---|---|
| `Models/` | `SanPham`, `KhachHang`, `DonHang`, `ChiTietDonHang` |
| `Data/AppDbContext.cs` | Cấu hình quan hệ 1 DonHang – nhiều ChiTietDonHang (Fluent API) |
| `Services/BanHangService.cs` | Toàn bộ nghiệp vụ: CRUD, `TaoDonHang`, `HuyDonHang` |
| `Forms/` | 5 Form, mỗi Form có `.cs` + `.Designer.cs` |

## Điểm nghiệp vụ quan trọng
1. **Đơn giá tại thời điểm bán**: `ChiTietDonHang.DonGiaLucBan` được lưu lúc tạo đơn; đổi giá sản phẩm sau đó không ảnh hưởng đơn cũ.
2. **Tạo đơn = "tất cả hoặc không gì"**: kiểm tra tồn kho từng sản phẩm + trừ kho + lưu đơn nằm trong 1 transaction.
3. **Hủy đơn**: hoàn kho đúng số lượng từng dòng chi tiết, đổi trạng thái thành "Đã hủy" (không hủy 2 lần).
4. **Giỏ hàng không trùng sản phẩm**: chọn lại sản phẩm đã có thì cộng dồn số lượng (và kiểm tra không vượt tồn kho).
5. Không cho xóa Sản phẩm / Khách hàng đã phát sinh đơn hàng.
6. `SoLuongTon` là concurrency token để tránh 2 đơn cùng lúc trừ kho vượt mức.
