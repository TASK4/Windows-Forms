using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class FormNhanVien : Form
    {
        private readonly List<string> dsMaDaCo;

        public FormNhanVien() : this(new List<string>()) { }

        public FormNhanVien(List<string> dsMa)
        {
            InitializeComponent();
            dsMaDaCo = dsMa;
        }

        public string MSNV
        {
            get { return txtMSNV.Text.Trim(); }
            set { txtMSNV.Text = value; }
        }

        public string TenNV
        {
            get { return txtTenNV.Text.Trim(); }
            set { txtTenNV.Text = value; }
        }

        public string LuongCB
        {
            get { return txtLuong.Text.Trim(); }
            set { txtLuong.Text = value; }
        }

        // true: đang sửa -> không cho đổi MSNV
        public bool ChoSua
        {
            set { txtMSNV.ReadOnly = value; }
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (MSNV == "")
            {
                MessageBox.Show("Vui lòng nhập MSNV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSNV.Focus();
                return;
            }
            if (dsMaDaCo.Exists(m => string.Equals(m, MSNV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("MSNV đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSNV.Focus();
                return;
            }
            if (TenNV == "")
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            decimal luong;
            if (!decimal.TryParse(LuongCB, out luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuong.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
