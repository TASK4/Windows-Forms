namespace QuanLyBanHang.Forms
{
    partial class FormDangNhap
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
            lblTieuDe = new Label();
            lblTen = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblNhapLai = new Label();
            txtNhapLai = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Size = new Size(400, 56);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "ĐĂNG NHẬP";
            lblTieuDe.BackColor = Color.FromArgb(232, 240, 254);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTen
            //
            lblTen.Location = new Point(24, 74);
            lblTen.Size = new Size(140, 23);
            lblTen.Name = "lblTen";
            lblTen.Text = "Tên đăng nhập";
            lblTen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(174, 74);
            txtTenDangNhap.Size = new Size(200, 23);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.TabIndex = 0;
            //
            // lblMatKhau
            //
            lblMatKhau.Location = new Point(24, 112);
            lblMatKhau.Size = new Size(140, 23);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";
            lblMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(174, 112);
            txtMatKhau.Size = new Size(200, 23);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.TabIndex = 1;
            //
            // lblNhapLai
            //
            lblNhapLai.Location = new Point(24, 150);
            lblNhapLai.Size = new Size(140, 23);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Text = "Nhập lại mật khẩu";
            lblNhapLai.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtNhapLai
            //
            txtNhapLai.Location = new Point(174, 150);
            txtNhapLai.Size = new Size(200, 23);
            txtNhapLai.Name = "txtNhapLai";
            txtNhapLai.UseSystemPasswordChar = true;
            txtNhapLai.TabIndex = 2;
            //
            // lblHoTen
            //
            lblHoTen.Location = new Point(24, 188);
            lblHoTen.Size = new Size(140, 23);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên";
            lblHoTen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(174, 188);
            txtHoTen.Size = new Size(200, 23);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.MaxLength = 150;
            txtHoTen.TabIndex = 3;
            //
            // btnDangNhap
            //
            btnDangNhap.Location = new Point(174, 236);
            btnDangNhap.Size = new Size(110, 34);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.BackColor = Color.FromArgb(13, 110, 253);
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            btnDangNhap.TabIndex = 4;
            //
            // btnThoat
            //
            btnThoat.Location = new Point(294, 236);
            btnThoat.Size = new Size(80, 34);
            btnThoat.Name = "btnThoat";
            btnThoat.Text = "Thoát";
            btnThoat.BackColor = Color.FromArgb(108, 117, 125);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThoat.ForeColor = Color.White;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            btnThoat.TabIndex = 5;
            //
            // FormDangNhap
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 290);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Controls.Add(txtNhapLai);
            Controls.Add(lblNhapLai);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTen);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTen;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblNhapLai;
        private TextBox txtNhapLai;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Button btnDangNhap;
        private Button btnThoat;
    }
}
