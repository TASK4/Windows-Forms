using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Forms;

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

            Application.Run(new FormChinh());
        }
    }
}
