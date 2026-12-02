namespace QuanLyBanHang.Forms
{
    partial class FormTaoDonHang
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
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            lblKhachHang = new Label();
            cboKhachHang = new ComboBox();
            lblSanPham = new Label();
            cboSanPham = new ComboBox();
            lblSL = new Label();
            nudSoLuong = new NumericUpDown();
            btnThemVao = new Button();
            lblTonKho = new Label();
            dgvGioHang = new DataGridView();
            colSanPham = new DataGridViewTextBoxColumn();
            colSL = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            btnXoaKhoiGio = new Button();
            lblTongTien = new Label();
            btnDatHang = new Button();
            btnDong = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(750, 60);
            pnlHeader.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "TẠO ĐƠN HÀNG MỚI";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblKhachHang
            //
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(24, 82);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Text = "Khách hàng:";
            //
            // cboKhachHang
            //
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.Location = new Point(110, 78);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(300, 23);
            cboKhachHang.TabIndex = 0;
            //
            // lblSanPham
            //
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(24, 122);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Text = "Sản phẩm:";
            //
            // cboSanPham
            //
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(110, 118);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(300, 23);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            //
            // lblSL
            //
            lblSL.AutoSize = true;
            lblSL.Location = new Point(430, 122);
            lblSL.Name = "lblSL";
            lblSL.Text = "SL:";
            //
            // nudSoLuong
            //
            nudSoLuong.Location = new Point(460, 118);
            nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(70, 23);
            nudSoLuong.TabIndex = 2;
            nudSoLuong.TextAlign = HorizontalAlignment.Right;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnThemVao
            //
            btnThemVao.BackColor = Color.FromArgb(13, 110, 253);
            btnThemVao.FlatAppearance.BorderSize = 0;
            btnThemVao.FlatStyle = FlatStyle.Flat;
            btnThemVao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemVao.ForeColor = Color.White;
            btnThemVao.Location = new Point(546, 114);
            btnThemVao.Name = "btnThemVao";
            btnThemVao.Size = new Size(110, 32);
            btnThemVao.TabIndex = 3;
            btnThemVao.Text = "+ Thêm vào";
            btnThemVao.UseVisualStyleBackColor = false;
            btnThemVao.Click += btnThemVao_Click;
            //
            // lblTonKho
            //
            lblTonKho.AutoSize = true;
            lblTonKho.ForeColor = Color.FromArgb(108, 117, 125);
            lblTonKho.Location = new Point(110, 146);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Text = "";
            //
            // dgvGioHang
            //
            dgvGioHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGioHang.Columns.AddRange(new DataGridViewColumn[] { colSanPham, colSL, colDonGia, colThanhTien });
            dgvGioHang.Location = new Point(24, 176);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.Size = new Size(702, 270);
            dgvGioHang.TabIndex = 4;
            //
            // colSanPham
            //
            colSanPham.DataPropertyName = "TenSP";
            colSanPham.HeaderText = "Sản phẩm";
            colSanPham.Name = "colSanPham";
            colSanPham.FillWeight = 40F;
            colSanPham.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colSL
            //
            colSL.DataPropertyName = "SoLuong";
            colSL.HeaderText = "SL";
            colSL.Name = "colSL";
            colSL.FillWeight = 12F;
            colSL.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSL.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };
            //
            // colDonGia
            //
            colDonGia.DataPropertyName = "DonGia";
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.FillWeight = 22F;
            colDonGia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDonGia.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colThanhTien
            //
            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.FillWeight = 26F;
            colThanhTien.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colThanhTien.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // btnXoaKhoiGio
            //
            btnXoaKhoiGio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaKhoiGio.BackColor = Color.FromArgb(220, 53, 69);
            btnXoaKhoiGio.FlatAppearance.BorderSize = 0;
            btnXoaKhoiGio.FlatStyle = FlatStyle.Flat;
            btnXoaKhoiGio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaKhoiGio.ForeColor = Color.White;
            btnXoaKhoiGio.Location = new Point(24, 456);
            btnXoaKhoiGio.Name = "btnXoaKhoiGio";
            btnXoaKhoiGio.Size = new Size(130, 34);
            btnXoaKhoiGio.TabIndex = 5;
            btnXoaKhoiGio.Text = "✕ Xóa khỏi giỏ";
            btnXoaKhoiGio.UseVisualStyleBackColor = false;
            btnXoaKhoiGio.Click += btnXoaKhoiGio_Click;
            //
            // lblTongTien
            //
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(220, 53, 69);
            lblTongTien.Location = new Point(366, 456);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(360, 34);
            lblTongTien.Text = "Tổng tiền: 0đ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnDatHang
            //
            btnDatHang.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDatHang.BackColor = Color.FromArgb(25, 135, 84);
            btnDatHang.FlatAppearance.BorderSize = 0;
            btnDatHang.FlatStyle = FlatStyle.Flat;
            btnDatHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDatHang.ForeColor = Color.White;
            btnDatHang.Location = new Point(466, 502);
            btnDatHang.Name = "btnDatHang";
            btnDatHang.Size = new Size(124, 40);
            btnDatHang.TabIndex = 6;
            btnDatHang.Text = "Đặt hàng";
            btnDatHang.UseVisualStyleBackColor = false;
            btnDatHang.Click += btnDatHang_Click;
            //
            // btnDong
            //
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.BackColor = Color.FromArgb(108, 117, 125);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(602, 502);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(124, 40);
            btnDong.TabIndex = 7;
            btnDong.Text = "✕ Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            //
            // FormTaoDonHang
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(750, 560);
            Controls.Add(pnlHeader);
            Controls.Add(lblKhachHang);
            Controls.Add(cboKhachHang);
            Controls.Add(lblSanPham);
            Controls.Add(cboSanPham);
            Controls.Add(lblSL);
            Controls.Add(nudSoLuong);
            Controls.Add(btnThemVao);
            Controls.Add(lblTonKho);
            Controls.Add(dgvGioHang);
            Controls.Add(btnXoaKhoiGio);
            Controls.Add(lblTongTien);
            Controls.Add(btnDatHang);
            Controls.Add(btnDong);
            MinimumSize = new Size(700, 540);
            Name = "FormTaoDonHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tạo Đơn Hàng";
            FormClosing += FormTaoDonHang_FormClosing;
            Load += FormTaoDonHang_Load;
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblKhachHang;
        private ComboBox cboKhachHang;
        private Label lblSanPham;
        private ComboBox cboSanPham;
        private Label lblSL;
        private NumericUpDown nudSoLuong;
        private Button btnThemVao;
        private Label lblTonKho;
        private DataGridView dgvGioHang;
        private DataGridViewTextBoxColumn colSanPham;
        private DataGridViewTextBoxColumn colSL;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Button btnXoaKhoiGio;
        private Label lblTongTien;
        private Button btnDatHang;
        private Button btnDong;
    }
}
