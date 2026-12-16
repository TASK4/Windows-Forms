#nullable disable
namespace QuanLySinhVienCRUD.GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblHoTen = new Label();
            lblDiem = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLoc = new Button();
            dgvSinhVien = new DataGridView();
            lblTrangThai = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(0, 12);
            lblTieuDe.Size = new Size(640, 40);
            lblTieuDe.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ)";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(25, 66);
            lblHoTen.Text = "Họ tên:";

            // txtHoTen
            txtHoTen.Location = new Point(85, 62);
            txtHoTen.Size = new Size(260, 27);

            // lblDiem
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(365, 66);
            lblDiem.Text = "Điểm:";

            // txtDiem
            txtDiem.Location = new Point(420, 62);
            txtDiem.Size = new Size(80, 27);

            // btnThem
            btnThem.Location = new Point(25, 102);
            btnThem.Size = new Size(100, 32);
            btnThem.Text = "➕ Thêm";
            btnThem.Click += btnThem_Click;

            // btnSua
            btnSua.Location = new Point(135, 102);
            btnSua.Size = new Size(100, 32);
            btnSua.Text = "✏️ Sửa";
            btnSua.Click += btnSua_Click;

            // btnXoa
            btnXoa.Location = new Point(245, 102);
            btnXoa.Size = new Size(100, 32);
            btnXoa.Text = "🗑 Xóa";
            btnXoa.Click += btnXoa_Click;

            // btnTaiLai
            btnTaiLai.Location = new Point(355, 102);
            btnTaiLai.Size = new Size(110, 32);
            btnTaiLai.Text = "🔄 Tải lại DS";
            btnTaiLai.Click += btnTaiLai_Click;

            // btnLoc
            btnLoc.Location = new Point(475, 102);
            btnLoc.Size = new Size(140, 32);
            btnLoc.Text = "Lọc SV đạt (LINQ)";
            btnLoc.Click += btnLoc_Click;

            // dgvSinhVien
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.Location = new Point(25, 146);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(590, 230);
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(25, 388);
            lblTrangThai.Text = "Sẵn sàng.";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 425);
            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(txtDiem);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnTaiLai);
            Controls.Add(btnLoc);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblTrangThai);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên - EF Core CRUD";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Label lblHoTen;
        private Label lblDiem;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLoc;
        private DataGridView dgvSinhVien;
        private Label lblTrangThai;
    }
}
