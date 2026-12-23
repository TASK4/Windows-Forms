using Microsoft.EntityFrameworkCore;
using QLTK.Models;

namespace QLTK.Forms
{
    public partial class frmQuanLyGiaoDich : Form
    {
        private const string NhanTien = "Nhận tiền";
        private const string RutTien = "Rút tiền";

        public frmQuanLyGiaoDich()
        {
            InitializeComponent();
        }

        // ===== Câu 2: Load form =====
        private void frmQuanLyGiaoDich_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTaiKhoan();
                LoadGiaoDich();
                ResetInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu: " + ex.Message);
            }
        }

        private void LoadTaiKhoan()
        {
            using var db = new QLTKContext();
            cboSTK.DisplayMember = "STK";
            cboSTK.ValueMember = "STK";
            cboSTK.DataSource = db.TaiKhoans.AsNoTracking().OrderBy(t => t.STK).ToList();
        }

        private void LoadGiaoDich(bool chiGuiTien = false)
        {
            using var db = new QLTKContext();
            var query = db.GiaoDiches.AsNoTracking();
            if (chiGuiTien)
                query = query.Where(g => g.SoTien > 0);

            dgvGiaoDich.DataSource = query
                .OrderBy(g => g.Id)
                .Select(g => new GiaoDichView
                {
                    Id = g.Id,
                    LoaiGD = g.SoTien > 0 ? NhanTien : RutTien,
                    SoTien = Math.Abs(g.SoTien),
                    NoiDung = g.NoiDung,
                    STK = g.STK
                })
                .ToList();
        }

        private void ResetInput()
        {
            if (cboSTK.Items.Count > 0)
                cboSTK.SelectedIndex = 0;
            cboLoaiGD.SelectedIndex = 0;
            txtSoTien.Clear();
            txtNoiDung.Clear();
            dgvGiaoDich.ClearSelection();
        }

        // Không tự chọn dòng đầu khi vừa nạp dữ liệu
        private void dgvGiaoDich_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvGiaoDich.ClearSelection();
        }

        // ===== Câu 3: Click dòng =====
        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvGiaoDich.Rows[e.RowIndex].DataBoundItem is not GiaoDichView gd) return;

            cboSTK.SelectedValue = gd.STK;
            cboLoaiGD.SelectedItem = gd.LoaiGD;
            txtSoTien.Text = gd.SoTien.ToString();
            txtNoiDung.Text = gd.NoiDung;
        }

        // ===== Câu 4: Thêm mới =====
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoTien.Text.Trim(), out int soTien) || soTien < 1 || soTien > 100000000)
            {
                MessageBox.Show("Vui lòng nhập số tiền từ 1-100000000!");
                txtSoTien.Focus();
                return;
            }

            if (cboSTK.SelectedValue is not string stk)
            {
                MessageBox.Show("Vui lòng chọn số tài khoản!");
                return;
            }

            bool laRutTien = cboLoaiGD.SelectedItem?.ToString() == RutTien;

            try
            {
                using (var db = new QLTKContext())
                {
                    if (laRutTien && soTien > TinhSoDu(db, stk))
                    {
                        MessageBox.Show("Tài khoản không đủ số tiền để rút!");
                        return;
                    }

                    db.GiaoDiches.Add(new GiaoDich
                    {
                        STK = stk,
                        SoTien = laRutTien ? -soTien : soTien,
                        NoiDung = string.IsNullOrWhiteSpace(txtNoiDung.Text) ? null : txtNoiDung.Text.Trim()
                    });
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm mới giao dịch thành công!");
                LoadGiaoDich();
                ResetInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Số dư cuối kỳ = số dư đầu kỳ + tổng giao dịch (rút đã lưu số âm)
        private static decimal TinhSoDu(QLTKContext db, string stk)
        {
            decimal dauKy = db.TaiKhoans.Where(t => t.STK == stk).Select(t => t.SoDuDauKy).Single();
            long tong = db.GiaoDiches.Where(g => g.STK == stk).Sum(g => (long?)g.SoTien) ?? 0;
            return dauKy + tong;
        }

        // ===== Câu 5: Menu =====
        private void mnuGuiTien_Click(object sender, EventArgs e)
        {
            try
            {
                LoadGiaoDich(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void mnuSoDu_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new QLTKContext();
                var dsSTK = db.TaiKhoans.OrderBy(t => t.STK).Select(t => t.STK).ToList();
                var dong = dsSTK.Select((stk, i) => $"{i + 1}. TK {stk} - SDCK: {TinhSoDu(db, stk):0}");

                MessageBox.Show("Số dư cuối kỳ:" + Environment.NewLine
                    + string.Join(Environment.NewLine, dong));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            using var frm = new frmSaoKe();
            frm.ShowDialog(this);
        }
    }
}
