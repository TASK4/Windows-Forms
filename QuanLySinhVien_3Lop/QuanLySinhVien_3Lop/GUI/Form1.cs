using QuanLySinhVienCRUD.BLL;
using QuanLySinhVienCRUD.Entities;

namespace QuanLySinhVienCRUD.GUI
{
    // Chỉ xử lý giao diện: đọc ô nhập, gọi BLL, hiển thị kết quả.
    // KHÔNG dùng AppDbContext hay LINQ truy vấn CSDL ở đây.
    public partial class Form1 : Form
    {
        private readonly StudentService _service = new StudentService();

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private void BaoThanhCong(string msg)
        {
            lblTrangThai.Text = msg;
            lblTrangThai.ForeColor = System.Drawing.Color.DarkGreen;
        }

        private void BaoLoi(string msg)
        {
            lblTrangThai.Text = "Lỗi: " + msg;
            lblTrangThai.ForeColor = System.Drawing.Color.Red;
        }

        // ===== READ =====
        private async Task TaiDanhSach()
        {
            try
            {
                dgvSinhVien.DataSource = await _service.LayDanhSachAsync();
                dgvSinhVien.CurrentCell = null;
            }
            catch (Exception ex)
            {
                BaoLoi(ex.Message);
            }
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            await TaiDanhSach();
        }

        private void dgvSinhVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is Student sv)
            {
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
            }
        }

        // ===== CREATE =====
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                await _service.ThemAsync(txtHoTen.Text, diem);
                BaoThanhCong("Đã thêm sinh viên mới!");
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                BaoLoi(ex.Message);
            }
        }

        // ===== UPDATE =====
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diemMoi))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            try
            {
                await _service.SuaAsync(svDangChon.Id, txtHoTen.Text, diemMoi);
                BaoThanhCong("Đã cập nhật thông tin!");
                await TaiDanhSach();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                BaoLoi(ex.Message);
            }
        }

        // ===== DELETE =====
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svDangChon)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa \"{svDangChon.FullName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes) return;

            try
            {
                await _service.XoaAsync(svDangChon.Id);
                BaoThanhCong("Đã xóa sinh viên!");
                txtHoTen.Clear();
                txtDiem.Clear();
                await TaiDanhSach();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                BaoLoi(ex.Message);
            }
        }

        // ===== Lọc SV đạt (LINQ nằm ở DAL) =====
        private async void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                var dat = await _service.LocSinhVienDatAsync();
                dgvSinhVien.DataSource = dat;
                dgvSinhVien.CurrentCell = null;
                lblTrangThai.Text = $"Có {dat.Count} sinh viên đạt (điểm >= {StudentService.DiemDat}).";
                lblTrangThai.ForeColor = System.Drawing.Color.DarkBlue;
            }
            catch (Exception ex)
            {
                BaoLoi(ex.Message);
            }
        }
    }
}
