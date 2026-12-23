using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QLTK.Models;

namespace QLTK.Forms
{
    public partial class frmSaoKe : Form
    {
        private readonly ReportViewer reportViewer;

        public frmSaoKe()
        {
            InitializeComponent();
            reportViewer = new ReportViewer { Dock = DockStyle.Fill };
            reportViewer.LocalReport.ReportEmbeddedResource = "QLTK.Reports.rptSaoKe.rdlc";
            pnlReport.Controls.Add(reportViewer);
        }

        private void frmSaoKe_Load(object sender, EventArgs e)
        {
            try
            {
                using var db = new QLTKContext();
                cboSTK.DisplayMember = "STK";
                cboSTK.ValueMember = "STK";
                cboSTK.DataSource = db.TaiKhoans.AsNoTracking().OrderBy(t => t.STK).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cboSTK.SelectedItem is not TaiKhoan tk) return;

            try
            {
                using var db = new QLTKContext();
                var ds = db.GiaoDiches.AsNoTracking()
                    .Where(g => g.STK == tk.STK)
                    .OrderBy(g => g.Id)
                    .ToList();

                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource("dsGiaoDich", ds));
                reportViewer.LocalReport.SetParameters(new[]
                {
                    new ReportParameter("TenNH", tk.TenNH),
                    new ReportParameter("STK", tk.STK)
                });
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
