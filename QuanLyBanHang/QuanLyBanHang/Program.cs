using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Forms;
using QuanLyBanHang.Services;

namespace QuanLyBanHang
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Áp dụng các Migration đã tạo (xem README.md để tạo Migration lần đầu)
                using var db = new AppDbContext();
                db.Database.Migrate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối / khởi tạo cơ sở dữ liệu:\n" + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Vòng lặp: đăng nhập -> form chính -> (đăng xuất thì quay lại đăng nhập)
            var taiKhoanService = new TaiKhoanService();
            while (true)
            {
                using (var dangNhap = new FormDangNhap(!taiKhoanService.CoTaiKhoan()))
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) return;
                }

                using var chinh = new FormChinh();
                Application.Run(chinh);
                PhienDangNhap.KetThuc();
                if (!chinh.DangXuat) return;
            }
        }
    }
}
