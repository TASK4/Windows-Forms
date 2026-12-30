namespace QuanLyBanHang.Forms
{
    partial class FormQuanLyTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvTaiKhoan = new DataGridView();
            colTen = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colVaiTro = new DataGridViewTextBoxColumn();
            colHoatDong = new DataGridViewCheckBoxColumn();
            pnlNhap = new Panel();
            lblTen = new Label();
            txtTenDangNhap = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            chkHoatDong = new CheckBox();
            lblGhiChu = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            SuspendLayout();
            //
            // dgvTaiKhoan
            //
            dgvTaiKhoan.Columns.AddRange(new DataGridViewColumn[] { colTen, colHoTen, colVaiTro, colHoatDong });
            dgvTaiKhoan.Location = new Point(12, 12);
            dgvTaiKhoan.Size = new Size(736, 270);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.SelectionChanged += dgvTaiKhoan_SelectionChanged;
            dgvTaiKhoan.TabIndex = 0;
            //
            // colTen
            //
            colTen.DataPropertyName = "TenDangNhap";
            colTen.HeaderText = "Tên đăng nhập";
            colTen.Name = "colTen";
            colTen.FillWeight = 25F;
            colTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colHoTen
            //
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.FillWeight = 40F;
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colVaiTro
            //
            colVaiTro.DataPropertyName = "VaiTro";
            colVaiTro.HeaderText = "Vai trò";
            colVaiTro.Name = "colVaiTro";
            colVaiTro.FillWeight = 20F;
            colVaiTro.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colHoatDong
            //
            colHoatDong.DataPropertyName = "DangHoatDong";
            colHoatDong.HeaderText = "Hoạt động";
            colHoatDong.Name = "colHoatDong";
            colHoatDong.FillWeight = 15F;
            colHoatDong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // pnlNhap
            //
            pnlNhap.Location = new Point(12, 290);
            pnlNhap.Size = new Size(736, 198);
            pnlNhap.Name = "pnlNhap";
            pnlNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlNhap.Controls.Add(btnDong);
            pnlNhap.Controls.Add(btnLamMoi);
            pnlNhap.Controls.Add(btnSua);
            pnlNhap.Controls.Add(btnThem);
            pnlNhap.Controls.Add(lblGhiChu);
            pnlNhap.Controls.Add(chkHoatDong);
            pnlNhap.Controls.Add(cboVaiTro);
            pnlNhap.Controls.Add(lblVaiTro);
            pnlNhap.Controls.Add(txtMatKhau);
            pnlNhap.Controls.Add(lblMatKhau);
            pnlNhap.Controls.Add(txtHoTen);
            pnlNhap.Controls.Add(lblHoTen);
            pnlNhap.Controls.Add(txtTenDangNhap);
            pnlNhap.Controls.Add(lblTen);
            //
            // lblTen
            //
            lblTen.Location = new Point(0, 6);
            lblTen.Size = new Size(140, 23);
            lblTen.Name = "lblTen";
            lblTen.Text = "Tên đăng nhập";
            lblTen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(150, 6);
            txtTenDangNhap.Size = new Size(200, 23);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.TabIndex = 1;
            //
            // lblHoTen
            //
            lblHoTen.Location = new Point(380, 6);
            lblHoTen.Size = new Size(110, 23);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên";
            lblHoTen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(500, 6);
            txtHoTen.Size = new Size(230, 23);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.MaxLength = 150;
            txtHoTen.TabIndex = 2;
            //
            // lblMatKhau
            //
            lblMatKhau.Location = new Point(0, 44);
            lblMatKhau.Size = new Size(140, 23);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(150, 44);
            txtMatKhau.Size = new Size(200, 23);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.TabIndex = 3;
            //
            // lblVaiTro
            //
            lblVaiTro.Location = new Point(380, 44);
            lblVaiTro.Size = new Size(110, 23);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò";
            lblVaiTro.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cboVaiTro
            //
            cboVaiTro.Location = new Point(500, 44);
            cboVaiTro.Size = new Size(230, 23);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.TabIndex = 4;
            //
            // chkHoatDong
            //
            chkHoatDong.Location = new Point(150, 80);
            chkHoatDong.Size = new Size(260, 23);
            chkHoatDong.Name = "chkHoatDong";
            chkHoatDong.Text = "Đang hoạt động (bỏ chọn = khóa)";
            chkHoatDong.TabIndex = 5;
            //
            // lblGhiChu
            //
            lblGhiChu.Location = new Point(0, 114);
            lblGhiChu.Size = new Size(500, 23);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Khi sửa: để trống Mật khẩu nếu không muốn đặt lại.";
            lblGhiChu.ForeColor = Color.FromArgb(108, 117, 125);
            //
            // btnThem
            //
            btnThem.Location = new Point(0, 150);
            btnThem.Size = new Size(110, 34);
            btnThem.Name = "btnThem";
            btnThem.Text = "Thêm";
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            btnThem.TabIndex = 6;
            //
            // btnSua
            //
            btnSua.Location = new Point(120, 150);
            btnSua.Size = new Size(110, 34);
            btnSua.Name = "btnSua";
            btnSua.Text = "Lưu sửa";
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            btnSua.TabIndex = 7;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(240, 150);
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            btnLamMoi.TabIndex = 8;
            //
            // btnDong
            //
            btnDong.Location = new Point(620, 150);
            btnDong.Size = new Size(110, 34);
            btnDong.Name = "btnDong";
            btnDong.Text = "Đóng";
            btnDong.BackColor = Color.FromArgb(108, 117, 125);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            btnDong.TabIndex = 9;
            //
            // FormQuanLyTaiKhoan
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 500);
            Controls.Add(pnlNhap);
            Controls.Add(dgvTaiKhoan);
            MinimumSize = new Size(700, 440);
            Name = "FormQuanLyTaiKhoan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Tài khoản";
            Load += FormQuanLyTaiKhoan_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvTaiKhoan;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colVaiTro;
        private DataGridViewCheckBoxColumn colHoatDong;
        private Panel pnlNhap;
        private Label lblTen;
        private TextBox txtTenDangNhap;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private CheckBox chkHoatDong;
        private Label lblGhiChu;
        private Button btnThem;
        private Button btnSua;
        private Button btnLamMoi;
        private Button btnDong;
    }
}
