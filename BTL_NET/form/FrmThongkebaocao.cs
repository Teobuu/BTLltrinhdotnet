using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTL_NET.form
{
    public partial class FrmThongkebaocao : Form
    {
        public FrmThongkebaocao()
        {
            InitializeComponent();
            this.Load += FrmThongkebaocao_Load;

        }
        private void FrmThongkebaocao_Load(object sender, EventArgs e)
        {
            Function.Connect();

            // Bật DoubleBuffered để DataGridView vẽ thanh progress mượt, không bị nháy hình
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, dgvTrangthai, new object[] { true });
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, dgvChuyencan, new object[] { true });

            // Gắn sự kiện tự vẽ thanh màu xanh
            dgvTrangthai.CellPainting += (s, ev) => VeThanhProgress(dgvTrangthai, ev, "TyLe");
            dgvChuyencan.CellPainting += (s, ev) => VeThanhProgress(dgvChuyencan, ev, "TyLe");

            LoadThongKeDashboard();
            string sqlLop = "SELECT MaLop, CAST(MaLop AS NVARCHAR) + N' - ' + TenLop AS HienThi FROM dbo.LOP_HOC ORDER BY MaLop";
            KimThiLan.FillCombo(sqlLop, cbochonlop, "MaLop", "HienThi");
            cbochonlop.SelectedIndex = -1; // Để trống lúc mới mở, chưa chọn lớp nào
            txtsiso.Text = "0";
        }

        private void CauHinhGridDashboard(DataGridView dgv, int doRongCotTen)
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();

            // Cột 1: Tự động render tên trạng thái / tên lớp từ dữ liệu
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenHienThi",
                DataPropertyName = "TenHienThi",
                Width = doRongCotTen
            });

            // Cột 2: Cột chứa giá trị % để CellPainting vẽ thanh xanh
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TyLe",
                DataPropertyName = "TyLe",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            // Cột 3: Hiện số lượng / % bên phải thanh (nếu muốn giống hệt ảnh thì đổi Visible = false)
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NhanSoLieu",
                DataPropertyName = "NhanSoLieu",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // Làm phẳng giao diện cho giống hệt card mockup
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.ReadOnly = true;
            dgv.RowTemplate.Height = 36;
            dgv.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // Tắt màu xanh bôi đen mặc định khi bấm chọn ô
            dgv.DefaultCellStyle.SelectionBackColor = Color.White;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void VeThanhProgress(DataGridView dgv, DataGridViewCellPaintingEventArgs e, string colTyLe)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].Name != colTyLe) return;

            e.PaintBackground(e.CellBounds, true);

            double percent = 0;
            if (e.Value != null && e.Value != DBNull.Value)
                double.TryParse(e.Value.ToString(), out percent);

            percent = Math.Max(0, Math.Min(100, percent));

            int barHeight = 16;
            int paddingX = 8;
            int barWidth = e.CellBounds.Width - paddingX * 2;
            int barX = e.CellBounds.X + paddingX;
            int barY = e.CellBounds.Y + (e.CellBounds.Height - barHeight) / 2;

            if (barWidth > 0)
            {
                // 1. Vẽ khung nền màu xám nhạt
                Rectangle bgRect = new Rectangle(barX, barY, barWidth, barHeight);
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(228, 228, 228)))
                using (Pen borderPen = new Pen(Color.FromArgb(195, 195, 195)))
                {
                    e.Graphics.FillRectangle(bgBrush, bgRect);
                    e.Graphics.DrawRectangle(borderPen, bgRect);
                }

                // 2. Vẽ phần thanh màu xanh lá theo tỷ lệ %
                int fillWidth = (int)Math.Round(barWidth * (percent / 100.0));
                if (fillWidth > 0)
                {
                    Rectangle fillRect = new Rectangle(barX, barY, fillWidth, barHeight);
                    using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(16, 175, 36)))
                    {
                        e.Graphics.FillRectangle(fillBrush, fillRect);
                    }
                }
            }

            e.Handled = true; // Chặn WinForms in đè con số thô lên thanh màu
        }

        private void LoadThongKeDashboard()
        {
            // 1. Bảng Học viên theo trạng thái
            CauHinhGridDashboard(dgvTrangthai, 145);
            string sqlTrangThai = @"
        SELECT 
            TT.TenTrangThai AS TenHienThi,
            ISNULL(CAST(ROUND(COUNT(DK.MaDK) * 100.0 / NULLIF((SELECT COUNT(*) FROM dbo.PHIEU_DANG_KY), 0), 1) AS DECIMAL(5,1)), 0) AS TyLe,
            CAST(COUNT(DK.MaDK) AS NVARCHAR) + N' HV' AS NhanSoLieu
        FROM dbo.TRANG_THAI_DANG_KY TT
        LEFT JOIN dbo.PHIEU_DANG_KY DK ON TT.MaTrangThai = DK.MaTrangThai
        GROUP BY TT.MaTrangThai, TT.TenTrangThai
        ORDER BY TT.MaTrangThai";
            dgvTrangthai.DataSource = KimThiLan.GetDataToTable(sqlTrangThai);

            // 2. Bảng Tỷ lệ chuyên cần theo lớp
            CauHinhGridDashboard(dgvChuyencan, 175);
            string sqlChuyenCanLop = @"
        SELECT 
            LOP.TenLop AS TenHienThi,
            ISNULL(CAST(ROUND(SUM(CASE WHEN DD.TrangThaiDiemDanh = N'Có' THEN 1.0 ELSE 0 END) * 100.0 / NULLIF(COUNT(DD.MaDD), 0), 1) AS DECIMAL(5,1)), 0) AS TyLe,
            CAST(ISNULL(CAST(ROUND(SUM(CASE WHEN DD.TrangThaiDiemDanh = N'Có' THEN 1.0 ELSE 0 END) * 100.0 / NULLIF(COUNT(DD.MaDD), 0), 0) AS INT), 0) AS NVARCHAR) + N'%' AS NhanSoLieu
        FROM dbo.LOP_HOC LOP
        LEFT JOIN dbo.PHIEU_DANG_KY DK ON LOP.MaLop = DK.MaLop AND DK.MaTrangThai = 2
        LEFT JOIN dbo.PHIEU_DIEM_DANH DD ON DK.MaDK = DD.MaDK
        WHERE LOP.TinhTrang IN (N'Đang diễn ra', N'Đã kết thúc')
        GROUP BY LOP.MaLop, LOP.TenLop
        ORDER BY LOP.MaLop";
            dgvChuyencan.DataSource = KimThiLan.GetDataToTable(sqlChuyenCanLop);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
