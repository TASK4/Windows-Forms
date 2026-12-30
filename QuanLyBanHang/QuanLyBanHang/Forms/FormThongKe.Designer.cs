namespace QuanLyBanHang.Forms
{
    partial class FormThongKe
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
            pnlLoc = new Panel();
            lblTu = new Label();
            dtpTu = new DateTimePicker();
            lblDen = new Label();
            dtpDen = new DateTimePicker();
            chkTheoThang = new CheckBox();
            lblNguong = new Label();
            numNguong = new NumericUpDown();
            btnXem = new Button();
            lblTong = new Label();
            tabMain = new TabControl();
            tabThoiGian = new TabPage();
            tabBanChay = new TabPage();
            tabSapHet = new TabPage();
            dgvThoiGian = new DataGridView();
            colThoiGian = new DataGridViewTextBoxColumn();
            colSoDon = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDoanhThu = new DataGridViewTextBoxColumn();
            dgvBanChay = new DataGridView();
            colMa = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colSLBan = new DataGridViewTextBoxColumn();
            colDTSP = new DataGridViewTextBoxColumn();
            dgvSapHet = new DataGridView();
            colMaHet = new DataGridViewTextBoxColumn();
            colTenHet = new DataGridViewTextBoxColumn();
            colTon = new DataGridViewTextBoxColumn();
            SuspendLayout();
            //
            // pnlLoc
            //
            pnlLoc.Size = new Size(860, 96);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.BackColor = Color.FromArgb(232, 240, 254);
            pnlLoc.Controls.Add(lblTong);
            pnlLoc.Controls.Add(btnXem);
            pnlLoc.Controls.Add(numNguong);
            pnlLoc.Controls.Add(lblNguong);
            pnlLoc.Controls.Add(chkTheoThang);
            pnlLoc.Controls.Add(dtpDen);
            pnlLoc.Controls.Add(lblDen);
            pnlLoc.Controls.Add(dtpTu);
            pnlLoc.Controls.Add(lblTu);
            //
            // lblTu
            //
            lblTu.Location = new Point(12, 14);
            lblTu.Size = new Size(60, 23);
            lblTu.Name = "lblTu";
            lblTu.Text = "Từ ngày";
            lblTu.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dtpTu
            //
            dtpTu.Location = new Point(76, 14);
            dtpTu.Size = new Size(120, 23);
            dtpTu.Name = "dtpTu";
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.CustomFormat = "dd/MM/yyyy";
            dtpTu.TabIndex = 0;
            //
            // lblDen
            //
            lblDen.Location = new Point(210, 14);
            lblDen.Size = new Size(62, 23);
            lblDen.Name = "lblDen";
            lblDen.Text = "Đến ngày";
            lblDen.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dtpDen
            //
            dtpDen.Location = new Point(276, 14);
            dtpDen.Size = new Size(120, 23);
            dtpDen.Name = "dtpDen";
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.CustomFormat = "dd/MM/yyyy";
            dtpDen.TabIndex = 1;
            //
            // chkTheoThang
            //
            chkTheoThang.Location = new Point(414, 14);
            chkTheoThang.Size = new Size(130, 23);
            chkTheoThang.Name = "chkTheoThang";
            chkTheoThang.Text = "Gộp theo tháng";
            chkTheoThang.TabIndex = 2;
            //
            // lblNguong
            //
            lblNguong.Location = new Point(548, 14);
            lblNguong.Size = new Size(110, 23);
            lblNguong.Name = "lblNguong";
            lblNguong.Text = "Sắp hết khi tồn ≤";
            lblNguong.TextAlign = ContentAlignment.MiddleLeft;
            //
            // numNguong
            //
            numNguong.Location = new Point(662, 14);
            numNguong.Size = new Size(60, 23);
            numNguong.Name = "numNguong";
            numNguong.Maximum = 100000;
            numNguong.Value = 5;
            numNguong.TabIndex = 3;
            //
            // btnXem
            //
            btnXem.Location = new Point(738, 8);
            btnXem.Size = new Size(100, 34);
            btnXem.Name = "btnXem";
            btnXem.Text = "Xem";
            btnXem.BackColor = Color.FromArgb(13, 110, 253);
            btnXem.FlatAppearance.BorderSize = 0;
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXem.ForeColor = Color.White;
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            btnXem.TabIndex = 4;
            //
            // lblTong
            //
            lblTong.Location = new Point(12, 54);
            lblTong.Size = new Size(830, 32);
            lblTong.Name = "lblTong";
            lblTong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(21, 101, 192);
            //
            // tabMain
            //
            tabMain.Name = "tabMain";
            tabMain.Dock = DockStyle.Fill;
            tabMain.TabIndex = 5;
            tabMain.Controls.Add(tabThoiGian);
            tabMain.Controls.Add(tabBanChay);
            tabMain.Controls.Add(tabSapHet);
            //
            // tabThoiGian
            //
            tabThoiGian.Name = "tabThoiGian";
            tabThoiGian.Text = "Doanh thu theo thời gian";
            tabThoiGian.Controls.Add(dgvThoiGian);
            //
            // tabBanChay
            //
            tabBanChay.Name = "tabBanChay";
            tabBanChay.Text = "Sản phẩm bán chạy";
            tabBanChay.Controls.Add(dgvBanChay);
            //
            // tabSapHet
            //
            tabSapHet.Name = "tabSapHet";
            tabSapHet.Text = "Sắp hết hàng";
            tabSapHet.Controls.Add(dgvSapHet);
            //
            // dgvThoiGian
            //
            dgvThoiGian.Columns.AddRange(new DataGridViewColumn[] { colThoiGian, colSoDon, colSoLuong, colDoanhThu });
            dgvThoiGian.Name = "dgvThoiGian";
            dgvThoiGian.Dock = DockStyle.Fill;
            //
            // colThoiGian
            //
            colThoiGian.DataPropertyName = "ThoiGian";
            colThoiGian.HeaderText = "Thời gian";
            colThoiGian.Name = "colThoiGian";
            colThoiGian.FillWeight = 30F;
            colThoiGian.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colSoDon
            //
            colSoDon.DataPropertyName = "SoDon";
            colSoDon.HeaderText = "Số đơn";
            colSoDon.Name = "colSoDon";
            colSoDon.FillWeight = 20F;
            colSoDon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSoDon.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colSoLuong
            //
            colSoLuong.DataPropertyName = "SoLuongBan";
            colSoLuong.HeaderText = "SL bán";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.FillWeight = 20F;
            colSoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSoLuong.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colDoanhThu
            //
            colDoanhThu.DataPropertyName = "DoanhThu";
            colDoanhThu.HeaderText = "Doanh thu (đ)";
            colDoanhThu.Name = "colDoanhThu";
            colDoanhThu.FillWeight = 30F;
            colDoanhThu.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDoanhThu.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // dgvBanChay
            //
            dgvBanChay.Columns.AddRange(new DataGridViewColumn[] { colMa, colTenSP, colSLBan, colDTSP });
            dgvBanChay.Name = "dgvBanChay";
            dgvBanChay.Dock = DockStyle.Fill;
            //
            // colMa
            //
            colMa.DataPropertyName = "MaSP";
            colMa.HeaderText = "Mã SP";
            colMa.Name = "colMa";
            colMa.FillWeight = 18F;
            colMa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colTenSP
            //
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.Name = "colTenSP";
            colTenSP.FillWeight = 44F;
            colTenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colSLBan
            //
            colSLBan.DataPropertyName = "SoLuongBan";
            colSLBan.HeaderText = "SL bán";
            colSLBan.Name = "colSLBan";
            colSLBan.FillWeight = 14F;
            colSLBan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSLBan.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // colDTSP
            //
            colDTSP.DataPropertyName = "DoanhThu";
            colDTSP.HeaderText = "Doanh thu (đ)";
            colDTSP.Name = "colDTSP";
            colDTSP.FillWeight = 24F;
            colDTSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDTSP.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // dgvSapHet
            //
            dgvSapHet.Columns.AddRange(new DataGridViewColumn[] { colMaHet, colTenHet, colTon });
            dgvSapHet.Name = "dgvSapHet";
            dgvSapHet.Dock = DockStyle.Fill;
            //
            // colMaHet
            //
            colMaHet.DataPropertyName = "MaSP";
            colMaHet.HeaderText = "Mã SP";
            colMaHet.Name = "colMaHet";
            colMaHet.FillWeight = 20F;
            colMaHet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colTenHet
            //
            colTenHet.DataPropertyName = "TenSP";
            colTenHet.HeaderText = "Tên sản phẩm";
            colTenHet.Name = "colTenHet";
            colTenHet.FillWeight = 60F;
            colTenHet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //
            // colTon
            //
            colTon.DataPropertyName = "SoLuongTon";
            colTon.HeaderText = "Tồn kho";
            colTon.Name = "colTon";
            colTon.FillWeight = 20F;
            colTon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTon.DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" };
            //
            // FormThongKe
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 560);
            Controls.Add(tabMain);
            Controls.Add(pnlLoc);
            MinimumSize = new Size(800, 500);
            Name = "FormThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê doanh thu";
            Load += FormThongKe_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlLoc;
        private Label lblTu;
        private DateTimePicker dtpTu;
        private Label lblDen;
        private DateTimePicker dtpDen;
        private CheckBox chkTheoThang;
        private Label lblNguong;
        private NumericUpDown numNguong;
        private Button btnXem;
        private Label lblTong;
        private TabControl tabMain;
        private TabPage tabThoiGian;
        private TabPage tabBanChay;
        private TabPage tabSapHet;
        private DataGridView dgvThoiGian;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colSoDon;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDoanhThu;
        private DataGridView dgvBanChay;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSLBan;
        private DataGridViewTextBoxColumn colDTSP;
        private DataGridView dgvSapHet;
        private DataGridViewTextBoxColumn colMaHet;
        private DataGridViewTextBoxColumn colTenHet;
        private DataGridViewTextBoxColumn colTon;
    }
}
