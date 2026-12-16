using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using BTL_NET;
using BTL_NET.form;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmThuhocphi : Form
    {
        bool daNap = false;
        int maTrangThaiDK = 0; // 1: Đã duyệt, 2: Đã đóng học phí, 3: Đã hủy đăng ký
        decimal hocPhiPhaiDong = 0;
        decimal soTienGiaoDich = 0;
        int tyLeHoan = 0;
        DateTime ngayDangKy;
        DateTime ngayBatDau;
        DateTime? ngayHuy = null;

        PrintDocument printDoc = new PrintDocument();
        PrintPreviewDialog printPreview = new PrintPreviewDialog();

        public static class Session
        {
            public static int MaNV { get; set; } = 4;
            public static string HoTen { get; set; } = "Phạm Thu Hà";
            public static string TenVaiTro { get; set; } = "Kế toán";
        }

        public FrmThuhocphi()
        {
            InitializeComponent();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("A5", 583, 827);
            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void FrmThuhocphi_Load(object sender, EventArgs e)
        {
            Function.Connect();

            cboTrangthai.Items.Clear();
            cboTrangthai.Items.AddRange(new object[] {
                "Tất cả trạng thái", "Đã duyệt", "Đã đóng học phí", "Đã hủy đăng ký"
            });
            cboTrangthai.SelectedIndex = 0;

            cboHinhthuc.Items.Clear();
            cboHinhthuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboHinhthuc.SelectedIndex = 0;

            TextBox[] readOnlyBoxes = {
                txtMadangky, txtHocvien, txtLophoc, txtKhaigiang,
                txtHocphi, txtNgayhuy, txtLoaiphieu, txtTylehoan, txtSotien, txtNhanvien
            };
            foreach (TextBox txt in readOnlyBoxes)
            {
                txt.ReadOnly = true;
                txt.TabStop = false;
                txt.BackColor = Color.FromArgb(245, 246, 248);
            }

            txtNhanvien.Text = Session.HoTen;
            btnLuuphieu.Enabled = CoQuyenKeToan();

            daNap = true;
            LoadDanhSachDangKy();
        }

        private bool CoQuyenKeToan() => Session.TenVaiTro == "Kế toán" || Session.TenVaiTro == "Admin";

        // ================= TẢI DỮ LIỆU & HIỂN THỊ =================

        private void LoadDanhSachDangKy(int maDKCanChon = 0)
        {
            string sql = @"
                SELECT dk.MaDK, hv.HoTen AS TenHocVien, l.TenLop, dk.HocPhiPhaiDong, 
                       tt.TenTrangThai AS TrangThai, dk.MaTrangThai, dk.NgayDangKy,
                       l.NgayBatDau, dk.NgayHuy, dk.MaLop
                FROM dbo.PHIEU_DANG_KY dk
                JOIN dbo.HOC_VIEN hv ON dk.MaHV = hv.MaHV
                JOIN dbo.LOP_HOC l ON dk.MaLop = l.MaLop
                JOIN dbo.TRANG_THAI_DANG_KY tt ON dk.MaTrangThai = tt.MaTrangThai
                WHERE dk.MaTrangThai <> 0 ";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");
            if (tk != "")
                sql += $" AND (CAST(dk.MaDK AS NVARCHAR) LIKE N'%{tk}%' OR hv.HoTen LIKE N'%{tk}%')";

            if (cboTrangthai.SelectedIndex > 0)
                sql += $" AND tt.TenTrangThai = N'{cboTrangthai.Text}'";

            sql += " ORDER BY dk.MaDK DESC";
            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridDangky.SelectionChanged -= dgridDangky_SelectionChanged;
            dgridDangky.Columns.Clear();
            dgridDangky.AutoGenerateColumns = true;
            dgridDangky.DataSource = tbl;
            dgridDangky.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgridDangky.Columns["MaDK"].HeaderText = "Mã ĐK";
            dgridDangky.Columns["MaDK"].FillWeight = 50;
            dgridDangky.Columns["TenHocVien"].HeaderText = "Học viên";
            dgridDangky.Columns["TenHocVien"].FillWeight = 130;
            dgridDangky.Columns["TenLop"].HeaderText = "Lớp học";
            dgridDangky.Columns["TenLop"].FillWeight = 95;
            dgridDangky.Columns["HocPhiPhaiDong"].HeaderText = "Học phí phải đóng";
            dgridDangky.Columns["HocPhiPhaiDong"].DefaultCellStyle.Format = "N0";
            dgridDangky.Columns["HocPhiPhaiDong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgridDangky.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgridDangky.Columns["TrangThai"].FillWeight = 95;

            string[] cotAn = { "MaTrangThai", "NgayDangKy", "NgayBatDau", "NgayHuy", "MaLop" };
            foreach (string col in cotAn) dgridDangky.Columns[col].Visible = false;

            dgridDangky.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgridDangky.AllowUserToAddRows = false;
            dgridDangky.ReadOnly = true;

            foreach (DataGridViewRow r in dgridDangky.Rows)
            {
                int maTT = Convert.ToInt32(r.Cells["MaTrangThai"].Value);
                if (maTT == 3) r.DefaultCellStyle.ForeColor = Color.Crimson; //đã hủy đỏ
                else if (maTT == 2) r.DefaultCellStyle.ForeColor = Color.SeaGreen; //Đã đóng xanh lá
            }

            grpDanhsach.Text = $"Danh sách phiếu đăng ký ({tbl.Rows.Count})";

            int dongChon = 0;
            for (int i = 0; i < dgridDangky.Rows.Count; i++)
            {
                if (Convert.ToInt32(dgridDangky.Rows[i].Cells["MaDK"].Value) == maDKCanChon)
                {
                    dongChon = i;
                    break;
                }
            }

            dgridDangky.SelectionChanged += dgridDangky_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridDangky.ClearSelection();
                dgridDangky.Rows[dongChon].Selected = true;
                dgridDangky.CurrentCell = dgridDangky.Rows[dongChon].Cells["MaDK"];
                HienThiChiTietDangKy();
            }
            else
            {
                ResetThongTin();
            }
        }

        private void HienThiChiTietDangKy()
        {
            if (dgridDangky.CurrentRow == null) return;
            DataGridViewRow r = dgridDangky.CurrentRow;

            string maDK = r.Cells["MaDK"].Value.ToString();
            txtMadangky.Text = maDK;
            txtHocvien.Text = r.Cells["TenHocVien"].Value.ToString();
            txtLophoc.Text = r.Cells["TenLop"].Value.ToString();

            hocPhiPhaiDong = Convert.ToDecimal(r.Cells["HocPhiPhaiDong"].Value);
            txtHocphi.Text = hocPhiPhaiDong.ToString("N0");

            ngayDangKy = Convert.ToDateTime(r.Cells["NgayDangKy"].Value);
            ngayBatDau = Convert.ToDateTime(r.Cells["NgayBatDau"].Value);
            txtKhaigiang.Text = ngayBatDau.ToString("dd/MM/yyyy");

            ngayHuy = (r.Cells["NgayHuy"].Value == DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(r.Cells["NgayHuy"].Value);
            txtNgayhuy.Text = ngayHuy?.ToString("dd/MM/yyyy") ?? "";
            maTrangThaiDK = Convert.ToInt32(r.Cells["MaTrangThai"].Value);

            DataTable tblLichSu = LoadLichSuThanhToan(maDK);
            ThietLapPhieuThanhToan(tblLichSu);
        }

        private DataTable LoadLichSuThanhToan(string maDK)
        {
            string sql = $@"
                SELECT tt.MaTT, tt.LoaiPhieu, tt.SoTien, tt.NgayThanhToan, 
                       tt.HinhThucThanhToan AS HinhThuc, nv.HoTen AS TenNV
                FROM dbo.PHIEU_THANH_TOAN tt
                LEFT JOIN dbo.NHAN_VIEN nv ON tt.MaNV = nv.MaNV
                WHERE tt.MaDK = {maDK} ORDER BY tt.MaTT ASC";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridLichsu.SelectionChanged -= dgridLichsu_SelectionChanged;
            dgridLichsu.Columns.Clear();
            dgridLichsu.AutoGenerateColumns = true;
            dgridLichsu.DataSource = tbl;
            dgridLichsu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgridLichsu.Columns["MaTT"].HeaderText = "Mã TT";
            dgridLichsu.Columns["MaTT"].FillWeight = 55;
            dgridLichsu.Columns["LoaiPhieu"].HeaderText = "Loại phiếu";
            dgridLichsu.Columns["LoaiPhieu"].FillWeight = 75;
            dgridLichsu.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgridLichsu.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgridLichsu.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgridLichsu.Columns["NgayThanhToan"].HeaderText = "Ngày thanh toán";
            dgridLichsu.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridLichsu.Columns["HinhThuc"].HeaderText = "Hình thức";
            dgridLichsu.Columns["TenNV"].HeaderText = "NV lập";

            dgridLichsu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgridLichsu.AllowUserToAddRows = false;
            dgridLichsu.ReadOnly = true;

            if (tbl.Rows.Count > 0)
            {
                int lastRow = tbl.Rows.Count - 1;
                dgridLichsu.ClearSelection();
                dgridLichsu.Rows[lastRow].Selected = true;
                dgridLichsu.CurrentCell = dgridLichsu.Rows[lastRow].Cells["MaTT"];
            }

            dgridLichsu.SelectionChanged += dgridLichsu_SelectionChanged;
            btnInphieu.Enabled = (tbl.Rows.Count > 0);
            return tbl;
        }

        private void ThietLapPhieuThanhToan(DataTable tblLichSu)
        {
            mskNgaylap.Text = DateTime.Today.ToString("dd/MM/yyyy");
            cboHinhthuc.SelectedIndex = 0;
            txtNhanvien.Text = Session.HoTen;

            bool daThu = false, daHoan = false;
            decimal soTienDaThu = 0;

            foreach (DataRow row in tblLichSu.Rows)
            {
                if (row["LoaiPhieu"].ToString() == "Thu")
                {
                    daThu = true;
                    soTienDaThu = Convert.ToDecimal(row["SoTien"]);
                }
                else if (row["LoaiPhieu"].ToString() == "Hoàn")
                {
                    daHoan = true;
                }
            }

            // 1. Đã duyệt -> Lập phiếu THU (QT2)
            if (maTrangThaiDK == 1 && !daThu)
            {
                txtLoaiphieu.Text = "Thu học phí";
                tyLeHoan = 0;
                txtTylehoan.Text = "";
                soTienGiaoDich = hocPhiPhaiDong;
                txtSotien.Text = soTienGiaoDich.ToString("N0");
                KhoaNhapPhieu(CoQuyenKeToan(), "Lưu phiếu thu");
            }
            // 2. Đã hủy & đã đóng phí & chưa hoàn -> Lập phiếu HOÀN (QT4)
            else if (maTrangThaiDK == 3 && daThu && !daHoan)
            {
                txtLoaiphieu.Text = "Hoàn học phí";
                DateTime mocHuy = ngayHuy ?? DateTime.Today;
                int soNgaySauKG = (mocHuy.Date - ngayBatDau.Date).Days;

                tyLeHoan = (mocHuy.Date < ngayBatDau.Date) ? 100 : (soNgaySauKG <= 13 ? 50 : 0);
                txtTylehoan.Text = tyLeHoan + "%";

                if (tyLeHoan > 0)
                {
                    soTienGiaoDich = -Math.Round(soTienDaThu * tyLeHoan / 100m, 0);
                    txtSotien.Text = soTienGiaoDich.ToString("N0");
                    KhoaNhapPhieu(CoQuyenKeToan(), "Lưu phiếu hoàn");
                }
                else
                {
                    soTienGiaoDich = 0;
                    txtSotien.Text = "0 (Hủy sau 14 ngày - không hoàn)";
                    KhoaNhapPhieu(false, "Không hoàn phí");
                }
            }
            // 3. Các trường hợp đã xử lý xong -> Khóa và hiển thị lại giao dịch gần nhất
            else
            {
                soTienGiaoDich = 0;
                txtTylehoan.Text = "";
                KhoaNhapPhieu(false, "Lưu phiếu");

                if (tblLichSu.Rows.Count > 0)
                    HienThiDongLichSu(dgridLichsu.CurrentRow);
                else
                {
                    txtLoaiphieu.Text = "Chưa đóng phí";
                    txtSotien.Text = "0";
                }
            }
        }

        private void KhoaNhapPhieu(bool choPhep, string textNut)
        {
            mskNgaylap.Enabled = choPhep;
            cboHinhthuc.Enabled = choPhep;
            btnLuuphieu.Enabled = choPhep;
            btnLuuphieu.Text = textNut;
        }

        private void HienThiDongLichSu(DataGridViewRow r)
        {
            if (r == null) return;
            string loai = r.Cells["LoaiPhieu"].Value.ToString();
            txtLoaiphieu.Text = (loai == "Thu") ? "Thu học phí (Đã lưu)" : "Hoàn học phí (Đã lưu)";
            mskNgaylap.Text = Convert.ToDateTime(r.Cells["NgayThanhToan"].Value).ToString("dd/MM/yyyy");
            cboHinhthuc.Text = r.Cells["HinhThuc"].Value.ToString();
            txtSotien.Text = Convert.ToDecimal(r.Cells["SoTien"].Value).ToString("N0");
            if (r.Cells["TenNV"].Value != DBNull.Value)
                txtNhanvien.Text = r.Cells["TenNV"].Value.ToString();
        }

        private void ResetThongTin()
        {
            txtMadangky.Text = txtHocvien.Text = txtLophoc.Text = txtKhaigiang.Text = "";
            txtHocphi.Text = txtNgayhuy.Text = txtLoaiphieu.Text = txtTylehoan.Text = txtSotien.Text = "";
            dgridLichsu.DataSource = null;
            btnLuuphieu.Enabled = btnInphieu.Enabled = false;
        }

        // ================= SỰ KIỆN LỌC & LÀM MỚI =================

        private void dgridDangky_SelectionChanged(object sender, EventArgs e) { if (daNap) HienThiChiTietDangKy(); }
        private void txtTimkiem_TextChanged(object sender, EventArgs e) { if (daNap) LoadDanhSachDangKy(); }
        private void cboTrangthai_SelectedIndexChanged_1(object sender, EventArgs e) { if (daNap) LoadDanhSachDangKy(); }

        private void dgridLichsu_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            daNap = false;
            txtTimkiem.Text = "";
            cboTrangthai.SelectedIndex = 0;
            daNap = true;
            LoadDanhSachDangKy();
        }

        // ================= LƯU PHIẾU (GỌN & AN TOÀN TRANSACTION) =================

        private void btnLuuphieu_Click(object sender, EventArgs e)
        {
            if (!CoQuyenKeToan())
            {
                MessageBox.Show("Bạn không có quyền lập phiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (txtMadangky.Text == "") return;

            if (!DateTime.TryParseExact(mskNgaylap.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngayLap))
            {
                MessageBox.Show("Ngày lập phiếu không hợp lệ (dd/MM/yyyy)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskNgaylap.Focus();
                return;
            }

            if (ngayLap.Date < ngayDangKy.Date)
            {
                MessageBox.Show("Ngày lập phiếu không được trước ngày đăng ký!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDK = int.Parse(txtMadangky.Text);
            bool laPhieuThu = (txtLoaiphieu.Text == "Thu học phí");
            string loaiDB = laPhieuThu ? "Thu" : "Hoàn";
            string hinhThuc = cboHinhthuc.Text.Replace("'", "''");
            string ngaySQL = ngayLap.ToString("yyyy-MM-dd");

            string hoi = laPhieuThu
                ? $"Xác nhận THU {soTienGiaoDich:N0} VNĐ của học viên {txtHocvien.Text}?"
                : $"Xác nhận HOÀN {Math.Abs(soTienGiaoDich):N0} VNĐ ({tyLeHoan}%) cho học viên {txtHocvien.Text}?";

            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            // Gộp chung Transaction: thêm phiếu thanh toán + cập nhật trạng thái nếu là phiếu Thu
            string sqlUpdateDK = laPhieuThu ? $"UPDATE dbo.PHIEU_DANG_KY SET MaTrangThai = 2 WHERE MaDK = {maDK};" : "";
            string sqlTran = $@"
                BEGIN TRY
                    BEGIN TRANSACTION;
                    INSERT INTO dbo.PHIEU_THANH_TOAN (MaDK, MaNV, LoaiPhieu, SoTien, NgayThanhToan, HinhThucThanhToan)
                    VALUES ({maDK}, {Session.MaNV}, N'{loaiDB}', {soTienGiaoDich:0}, '{ngaySQL}', N'{hinhThuc}');
                    {sqlUpdateDK}
                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
                    RAISERROR(@Err, 16, 1);
                END CATCH";

            if (MaiHuong.Runsql(sqlTran))
            {
                MessageBox.Show($"Đã lưu phiếu {loaiDB.ToLower()} thành công cho học viên {txtHocvien.Text}!",
                                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                daNap = false;
                cboTrangthai.SelectedIndex = 0;
                daNap = true;
                LoadDanhSachDangKy(maDK);
            }
        }

        // ================= IN BIÊN LAI (GỌN) =================

        private void btnInphieu_Click(object sender, EventArgs e)
        {
            if (dgridLichsu.CurrentRow == null) return;
            printPreview.Document = printDoc;
            printPreview.Width = 850;
            printPreview.Height = 620;
            printPreview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            DataGridViewRow r = dgridLichsu.CurrentRow;
            if (r == null) return;

            string maTT = r.Cells["MaTT"].Value.ToString();
            string loai = r.Cells["LoaiPhieu"].Value.ToString();
            decimal soTien = Math.Abs(Convert.ToDecimal(r.Cells["SoTien"].Value));
            string ngayTT = Convert.ToDateTime(r.Cells["NgayThanhToan"].Value).ToString("dd/MM/yyyy");
            string hinhThuc = r.Cells["HinhThuc"].Value.ToString();
            string nvLap = r.Cells["TenNV"].Value != DBNull.Value ? r.Cells["TenNV"].Value.ToString() : Session.HoTen;

            Graphics g = e.Graphics;
            Font fTitle = new Font("Segoe UI", 15, FontStyle.Bold);
            Font fBold = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fReg = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fItalic = new Font("Segoe UI", 9, FontStyle.Italic);

            int x = 60, y = 45;
            g.DrawString("TRUNG TÂM ĐÀO TẠO TIN HỌC & NGOẠI NGỮ", fBold, Brushes.DarkBlue, x, y); y += 20;
            g.DrawString("Địa chỉ: Khương Đình, Thanh Xuân, Hà Nội", fItalic, Brushes.DimGray, x, y); y += 35;

            string tieuDe = (loai == "Thu") ? "BIÊN LAI THU HỌC PHÍ" : "PHIẾU CHI HOÀN HỌC PHÍ";
            g.DrawString(tieuDe, fTitle, Brushes.Black, x + 190, y); y += 28;
            g.DrawString($"Số phiếu: TT-{maTT}   |   Ngày lập: {ngayTT}", fItalic, Brushes.Black, x + 220, y); y += 30;

            g.DrawLine(Pens.Gray, x, y, x + 680, y); y += 18;
            g.DrawString($"Mã đăng ký:   {txtMadangky.Text}", fReg, Brushes.Black, x, y); y += 26;
            g.DrawString($"Học viên:       {txtHocvien.Text}", fBold, Brushes.Black, x, y); y += 26;
            g.DrawString($"Lớp học:        {txtLophoc.Text} (Khai giảng: {txtKhaigiang.Text})", fReg, Brushes.Black, x, y); y += 26;
            g.DrawString($"Hình thức:      {hinhThuc}", fReg, Brushes.Black, x, y); y += 26;
            g.DrawString($"Số tiền:          {soTien:N0} VNĐ", fBold, Brushes.DarkRed, x, y); y += 30;
            g.DrawLine(Pens.Gray, x, y, x + 680, y); y += 25;

            g.DrawString("Học viên / Người nộp", fBold, Brushes.Black, x + 50, y);
            g.DrawString("Người lập phiếu", fBold, Brushes.Black, x + 450, y); y += 75;
            g.DrawString(txtHocvien.Text, fReg, Brushes.Black, x + 65, y);
            g.DrawString(nvLap, fBold, Brushes.Black, x + 455, y);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {

        }
    }
}