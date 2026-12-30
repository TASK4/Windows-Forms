using QuanLyBanHang.Services;

namespace QuanLyBanHang.Forms
{
    public partial class FormDoiMatKhau : Form
    {
        private readonly TaiKhoanService _service = new();

        public FormDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMoi.Text != txtNhapLai.Text)
                    throw new InvalidOperationException("Mật khẩu nhập lại không khớp.");
                _service.DoiMatKhau(txtCu.Text, txtMoi.Text);
                MessageBox.Show("Đã đổi mật khẩu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Không thể đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
