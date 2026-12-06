using System;
using System.Windows.Forms;

namespace QuanLyHoTen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lvDanhSach.View = View.Details;
            lvDanhSach.FullRowSelect = true;
            lvDanhSach.GridLines = true;
            lvDanhSach.MultiSelect = false;

            lvDanhSach.Columns.Clear();
            lvDanhSach.Columns.Add("STT", 50);
            lvDanhSach.Columns.Add("Họ Lót", 150);
            lvDanhSach.Columns.Add("Tên", 100);
            lvDanhSach.Columns.Add("Họ và Tên", 200);
        }

        private void btnHoLot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Họ Lót: " + txtHoLot.Text);
        }

        private void btnTen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tên: " + txtTen.Text);
        }

        private void btnHoVaTen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Họ và Tên: " + txtHoLot.Text.Trim() + " " + txtTen.Text.Trim());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string hoLot = txtHoLot.Text.Trim();
            string ten = txtTen.Text.Trim();

            ListViewItem item = new ListViewItem((lvDanhSach.Items.Count + 1).ToString());
            item.SubItems.Add(hoLot);
            item.SubItems.Add(ten);
            item.SubItems.Add(hoLot + " " + ten);
            lvDanhSach.Items.Add(item);

            XoaTextBox();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng cần sửa!");
                return;
            }
            if (!KiemTraDuLieu()) return;

            string hoLot = txtHoLot.Text.Trim();
            string ten = txtTen.Text.Trim();

            ListViewItem item = lvDanhSach.SelectedItems[0];
            item.SubItems[1].Text = hoLot;
            item.SubItems[2].Text = ten;
            item.SubItems[3].Text = hoLot + " " + ten;

            XoaTextBox();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một dòng cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa dòng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);
                CapNhatSTT();
                XoaTextBox();
            }
        }

        // ===== CLICK VÀO DÒNG -> ĐỔ DỮ LIỆU LÊN TEXTBOX =====
        private void lvDanhSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDanhSach.SelectedItems[0];
                txtHoLot.Text = item.SubItems[1].Text;
                txtTen.Text = item.SubItems[2].Text;
            }
        }

        // ===== HÀM PHỤ =====
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoLot.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ Lót!");
                txtHoLot.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên!");
                txtTen.Focus();
                return false;
            }
            return true;
        }

        private void XoaTextBox()
        {
            txtHoLot.Clear();
            txtTen.Clear();
            txtHoLot.Focus();
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < lvDanhSach.Items.Count; i++)
                lvDanhSach.Items[i].Text = (i + 1).ToString();
        }
    }
}
