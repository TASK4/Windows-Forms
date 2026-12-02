using System.Globalization;

namespace QuanLyBanHang.Helpers
{
    public static class UiHelper
    {
        public static readonly Color HeaderBack = Color.FromArgb(232, 240, 254);
        public static readonly Color TitleBlue = Color.FromArgb(21, 101, 192);
        public static readonly Color GridHeaderBlue = Color.FromArgb(13, 71, 161);
        public static readonly Color GridHeaderGreen = Color.FromArgb(25, 135, 84);
        public static readonly Color BtnGreen = Color.FromArgb(25, 135, 84);
        public static readonly Color BtnBlue = Color.FromArgb(13, 110, 253);
        public static readonly Color BtnRed = Color.FromArgb(220, 53, 69);
        public static readonly Color BtnGray = Color.FromArgb(108, 117, 125);

        public static string Money(decimal value) =>
            value.ToString("N0", CultureInfo.InvariantCulture) + "đ";

        /// <summary>Style chung cho mọi DataGridView (chỉ đọc, chọn cả dòng).</summary>
        public static void StyleGrid(DataGridView g, Color headerColor)
        {
            g.AutoGenerateColumns = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 30;
            g.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerColor;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 251);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
        }
    }
}
