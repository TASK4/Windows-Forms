namespace QuanLyBanHang.Forms
{
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuQuanLySanPham_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLySanPham();
            f.ShowDialog(this);
        }

        private void mnuQuanLyKhachHang_Click(object sender, EventArgs e)
        {
            using var f = new FormQuanLyKhachHang();
            f.ShowDialog(this);
        }

        private void mnuTaoDonHang_Click(object sender, EventArgs e)
        {
            using var f = new FormTaoDonHang();
            f.ShowDialog(this);
        }

        private void mnuDanhSachDonHang_Click(object sender, EventArgs e)
        {
            using var f = new FormDanhSachDonHang();
            f.ShowDialog(this);
        }
    }
}
