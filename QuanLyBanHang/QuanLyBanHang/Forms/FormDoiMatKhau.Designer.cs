namespace QuanLyBanHang.Forms
{
    partial class FormDoiMatKhau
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
            lblCu = new Label();
            txtCu = new TextBox();
            lblMoi = new Label();
            txtMoi = new TextBox();
            lblNhapLai = new Label();
            txtNhapLai = new TextBox();
            btnLuu = new Button();
            btnDong = new Button();
            SuspendLayout();
            //
            // lblCu
            //
            lblCu.Location = new Point(24, 20);
            lblCu.Size = new Size(140, 23);
            lblCu.Name = "lblCu";
            lblCu.Text = "Mật khẩu hiện tại";
            lblCu.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtCu
            //
            txtCu.Location = new Point(174, 20);
            txtCu.Size = new Size(200, 23);
            txtCu.Name = "txtCu";
            txtCu.UseSystemPasswordChar = true;
            txtCu.TabIndex = 0;
            //
            // lblMoi
            //
            lblMoi.Location = new Point(24, 58);
            lblMoi.Size = new Size(140, 23);
            lblMoi.Name = "lblMoi";
            lblMoi.Text = "Mật khẩu mới";
            lblMoi.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtMoi
            //
            txtMoi.Location = new Point(174, 58);
            txtMoi.Size = new Size(200, 23);
            txtMoi.Name = "txtMoi";
            txtMoi.UseSystemPasswordChar = true;
            txtMoi.TabIndex = 1;
            //
            // lblNhapLai
            //
            lblNhapLai.Location = new Point(24, 96);
            lblNhapLai.Size = new Size(148, 23);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Text = "Nhập lại mật khẩu mới";
            lblNhapLai.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtNhapLai
            //
            txtNhapLai.Location = new Point(174, 96);
            txtNhapLai.Size = new Size(200, 23);
            txtNhapLai.Name = "txtNhapLai";
            txtNhapLai.UseSystemPasswordChar = true;
            txtNhapLai.TabIndex = 2;
            //
            // btnLuu
            //
            btnLuu.Location = new Point(174, 138);
            btnLuu.Size = new Size(100, 34);
            btnLuu.Name = "btnLuu";
            btnLuu.Text = "Lưu";
            btnLuu.BackColor = Color.FromArgb(25, 135, 84);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            btnLuu.TabIndex = 3;
            //
            // btnDong
            //
            btnDong.Location = new Point(284, 138);
            btnDong.Size = new Size(90, 34);
            btnDong.Name = "btnDong";
            btnDong.Text = "Đóng";
            btnDong.BackColor = Color.FromArgb(108, 117, 125);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            btnDong.TabIndex = 4;
            //
            // FormDoiMatKhau
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 190);
            Controls.Add(btnDong);
            Controls.Add(btnLuu);
            Controls.Add(txtNhapLai);
            Controls.Add(lblNhapLai);
            Controls.Add(txtMoi);
            Controls.Add(lblMoi);
            Controls.Add(txtCu);
            Controls.Add(lblCu);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnLuu;
            CancelButton = btnDong;
            Name = "FormDoiMatKhau";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCu;
        private TextBox txtCu;
        private Label lblMoi;
        private TextBox txtMoi;
        private Label lblNhapLai;
        private TextBox txtNhapLai;
        private Button btnLuu;
        private Button btnDong;
    }
}
