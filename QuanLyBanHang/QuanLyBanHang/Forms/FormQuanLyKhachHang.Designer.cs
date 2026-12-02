namespace QuanLyBanHang.Forms
{
    partial class FormQuanLyKhachHang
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
            pnlTrai = new Panel();
            lblThongTin = new Label();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlPhai = new Panel();
            dgvKhachHang = new DataGridView();
            colHoTen = new DataGridViewTextBoxColumn();
            colSoDienThoai = new DataGridViewTextBoxColumn();
            lblTong = new Label();
            pnlHeader.SuspendLayout();
            pnlTrai.SuspendLayout();
            pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(232, 240, 254);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(760, 60);
            pnlHeader.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(21, 101, 192);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "QUẢN LÝ KHÁCH HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlTrai
            //
            pnlTrai.BackColor = Color.FromArgb(248, 249, 250);
            pnlTrai.Controls.Add(lblThongTin);
            pnlTrai.Controls.Add(lblHoTen);
            pnlTrai.Controls.Add(txtHoTen);
            pnlTrai.Controls.Add(lblSoDienThoai);
            pnlTrai.Controls.Add(txtSoDienThoai);
            pnlTrai.Controls.Add(btnThem);
            pnlTrai.Controls.Add(btnSua);
            pnlTrai.Controls.Add(btnXoa);
            pnlTrai.Controls.Add(btnLamMoi);
            pnlTrai.Dock = DockStyle.Left;
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(270, 400);
            pnlTrai.TabIndex = 1;
            //
            // lblThongTin
            //
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThongTin.Location = new Point(16, 14);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Text = "Thông Tin Khách Hàng";
            //
            // lblHoTen
            //
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(16, 48);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên:";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(16, 68);
            txtHoTen.MaxLength = 150;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(238, 23);
            txtHoTen.TabIndex = 0;
            //
            // lblSoDienThoai
            //
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(16, 104);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Text = "Số điện thoại:";
            //
            // txtSoDienThoai
            //
            txtSoDienThoai.Location = new Point(16, 124);
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(238, 23);
            txtSoDienThoai.TabIndex = 1;
            //
            // btnThem
            //
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(16, 176);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(116, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(138, 176);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(116, 36);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(16, 222);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(116, 36);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "✕ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(138, 222);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(116, 36);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "↺ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // pnlPhai
            //
            pnlPhai.Controls.Add(dgvKhachHang);
            pnlPhai.Controls.Add(lblTong);
            pnlPhai.Dock = DockStyle.Fill;
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(12);
            pnlPhai.Size = new Size(490, 400);
            pnlPhai.TabIndex = 2;
            //
            // dgvKhachHang
            //
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { colHoTen, colSoDienThoai });
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.TabIndex = 0;
            dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
            //
            // colHoTen
            //
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.FillWeight = 55F;
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colSoDienThoai
            //
            colSoDienThoai.DataPropertyName = "SoDienThoai";
            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.Name = "colSoDienThoai";
            colSoDienThoai.FillWeight = 45F;
            colSoDienThoai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // lblTong
            //
            lblTong.Dock = DockStyle.Top;
            lblTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(13, 71, 161);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(466, 28);
            lblTong.Text = "Tổng số khách hàng: 0";
            lblTong.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FormQuanLyKhachHang
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 460);
            Controls.Add(pnlPhai);
            Controls.Add(pnlTrai);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(680, 420);
            Name = "FormQuanLyKhachHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Khách hàng";
            Load += FormQuanLyKhachHang_Load;
            pnlHeader.ResumeLayout(false);
            pnlTrai.ResumeLayout(false);
            pnlTrai.PerformLayout();
            pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Panel pnlTrai;
        private Label lblThongTin;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSoDienThoai;
        private TextBox txtSoDienThoai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlPhai;
        private DataGridView dgvKhachHang;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private Label lblTong;
    }
}
