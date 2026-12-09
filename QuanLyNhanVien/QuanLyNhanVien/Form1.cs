using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Dữ liệu mẫu như đề bài
            dgvNhanVien.Rows.Add("NV001", "Nguyễn Thị Thu Hiền", "8500000");
        }

        // Lấy danh sách MSNV đang có (để kiểm tra trùng)
        private List<string> LayDanhSachMa(int boQuaDong = -1)
        {
            var ds = new List<string>();
            foreach (DataGridViewRow r in dgvNhanVien.Rows)
                if (r.Index != boQuaDong)
                    ds.Add(Convert.ToString(r.Cells["colMSNV"].Value));
            return ds;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (FormNhanVien f = new FormNhanVien(LayDanhSachMa()))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    int i = dgvNhanVien.Rows.Add(f.MSNV, f.TenNV, f.LuongCB);
                    dgvNhanVien.ClearSelection();
                    dgvNhanVien.Rows[i].Selected = true;
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvNhanVien.CurrentRow;
            using (FormNhanVien f = new FormNhanVien(LayDanhSachMa(row.Index)))
            {
                f.MSNV = Convert.ToString(row.Cells["colMSNV"].Value);
                f.TenNV = Convert.ToString(row.Cells["colTenNV"].Value);
                f.LuongCB = Convert.ToString(row.Cells["colLuongCB"].Value);
                f.ChoSua = true; // khóa ô MSNV khi sửa

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    row.Cells["colMSNV"].Value = f.MSNV;
                    row.Cells["colTenNV"].Value = f.TenNV;
                    row.Cells["colLuongCB"].Value = f.LuongCB;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvNhanVien.Rows.RemoveAt(dgvNhanVien.CurrentRow.Index);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
