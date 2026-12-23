using QLTK.Forms;

namespace QLTK
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmQuanLyGiaoDich());
        }
    }
}
