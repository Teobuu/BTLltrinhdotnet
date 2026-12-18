using BTL_NET;
using BTL_NET.form;
using BTL_NET.Models;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmThuhocphi : Form
    {
        private Users Nguoidung;   // người dùng đang đăng nhập, dùng để kiểm tra quyền

        // 1. BIẾN TRẠNG THÁI & THÔNG TIN PHIẾU ĐANG CHỌN       
        bool daNap = false;
        int maTrangThaiDK = 0;          // 1: Đã duyệt, 2: Đã đóng học phí, 3: Đã hủy đăng ký
        decimal hocPhiPhaiDong = 0;
        decimal soTienGiaoDich = 0;     // Dương: Thu học phí | Âm: Hoàn học phí
        int tyLeHoan = 0;               // Tỷ lệ hoàn phí: 100%, 50% hoặc 0%
        DateTime ngayDangKy;
        DateTime ngayBatDau;
        DateTime? ngayHuy = null;

        PrintDocument printDoc = new PrintDocument();
        PrintPreviewDialog printPreview = new PrintPreviewDialog();

        // [CHỖ SỬA KHI GHÉP ĐĂNG NHẬP]: Thay bằng biến Session dùng chung của toàn dự án
        public static class Session
        {
            public static int MaNV { get; set; } = 4;
            public static string HoTen { get; set; } = "Phạm Thu Hà";
            public static string TenVaiTro { get; set; } = "Kế toán";
        }

        public FrmThuhocphi()
        {
            InitializeComponent();

            // [CHỖ SỬA KHỔ GIẤY IN]: Đổi kích thước hoặc hướng giấy (Landscape) tại đây
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("A5", 583, 827);
            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.PrintPage += PrintDoc_PrintPage;
        }
        public FrmThuhocphi(Users user) : this()
        {
            Nguoidung = user;
        }

        // 2. KHỞI TẠO FORM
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

            // Khóa toàn bộ các ô chỉ xem (Enabled = false -> không cho click chuột đặt con trỏ)
            TextBox[] readOnlyBoxes = {
                txtMadangky, txtHocvien, txtLophoc, txtKhaigiang,
                txtHocphi, txtNgayhuy, txtLoaiphieu, txtTylehoan, txtSotien, txtNhanvien
            };
            foreach (TextBox txt in readOnlyBoxes)
            {
                txt.Enabled = false;
                txt.TabStop = false;
            }

            txtNhanvien.Text = Session.HoTen;
            btnLuuphieu.Enabled = CoQuyenKeToan();

            StyleDataGridView(dgridDangky);
            StyleDataGridView(dgridLichsu);

            daNap = true;
            LoadDanhSachDangKy();
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;

            // Tiêu đề cột xanh navy đậm, giữ nguyên màu khi chọn dòng
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(17, 44, 74);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(17, 44, 74);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 48;

            // Dòng dữ liệu & màu chọn xanh nhạt
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 238, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.RowTemplate.Height = 32;

            // Viền & nền
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = Color.FromArgb(180, 180, 180);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
        }

        // [CHỖ SỬA PHÂN QUYỀN]: Thêm/bớt vai trò được phép lập phiếu thu/hoàn tại đây
        private bool CoQuyenKeToan()
        {
            return Session.TenVaiTro == "Kế toán" || Session.TenVaiTro == "Admin";
        }

        // 3. TẢI DỮ LIỆU & HIỂN THỊ BẢNG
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

            // Tô màu phân biệt trạng thái: Đã đóng (Xanh lá) | Đã hủy (Đỏ)
            foreach (DataGridViewRow r in dgridDangky.Rows)
            {
                int maTT = Convert.ToInt32(r.Cells["MaTrangThai"].Value);
                if (maTT == 3) r.DefaultCellStyle.ForeColor = Color.Crimson;
                else if (maTT == 2) r.DefaultCellStyle.ForeColor = Color.SeaGreen;
            }

            grpDanhsach.Text = $"DANH SÁCH PHIẾU ĐĂNG KÝ ({tbl.Rows.Count})";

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

        // 4. NGHIỆP VỤ TÍNH TIỀN THU / HOÀN HỌC PHÍ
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

            // TRƯỜNG HỢP 1: Đã duyệt và chưa đóng tiền -> Cho lập phiếu THU
            if (maTrangThaiDK == 1 && !daThu)
            {
                txtLoaiphieu.Text = "Thu học phí";
                tyLeHoan = 0;
                txtTylehoan.Text = "";
                soTienGiaoDich = hocPhiPhaiDong;
                txtSotien.Text = soTienGiaoDich.ToString("N0");
                KhoaNhapPhieu(CoQuyenKeToan(), "Lưu phiếu thu");
            }
            // TRƯỜNG HỢP 2: Đã hủy đăng ký, đã từng đóng tiền và chưa hoàn -> Cho lập phiếu HOÀN
            else if (maTrangThaiDK == 3 && daThu && !daHoan)
            {
                txtLoaiphieu.Text = "Hoàn học phí";
                DateTime mocHuy = ngayHuy ?? DateTime.Today;
                int soNgaySauKG = (mocHuy.Date - ngayBatDau.Date).Days;

                // [CHỖ SỬA CHÍNH SÁCH HOÀN TIỀN]:
                // - Trước ngày khai giảng: 100%
                // - Trong 14 ngày đầu (0 đến 13 ngày sau khai giảng): 50%
                // - Sau 14 ngày: 0%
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
            // TRƯỜNG HỢP 3: Đã hoàn tất giao dịch -> Chỉ cho xem lại và in biên lai
            else
            {
                soTienGiaoDich = 0;
                KhoaNhapPhieu(false, "Lưu phiếu");

                if (tblLichSu.Rows.Count > 0)
                    HienThiDongLichSu(dgridLichsu.CurrentRow);
                else
                {
                    txtTylehoan.Text = "";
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
            if (r == null || !dgridLichsu.Columns.Contains("LoaiPhieu")) return;
            string loai = r.Cells["LoaiPhieu"].Value.ToString();
            txtLoaiphieu.Text = (loai == "Thu") ? "Thu học phí (Đã lưu)" : "Hoàn học phí (Đã lưu)";
            mskNgaylap.Text = Convert.ToDateTime(r.Cells["NgayThanhToan"].Value).ToString("dd/MM/yyyy");
            cboHinhthuc.Text = r.Cells["HinhThuc"].Value.ToString();
            txtSotien.Text = Convert.ToDecimal(r.Cells["SoTien"].Value).ToString("N0");

            // Hiện lại tỷ lệ hoàn khi xem dòng phiếu "Hoàn"
            if (loai == "Hoàn")
            {
                DateTime mocHuy = ngayHuy ?? Convert.ToDateTime(r.Cells["NgayThanhToan"].Value);
                int soNgaySauKG = (mocHuy.Date - ngayBatDau.Date).Days;
                int tyLe = (mocHuy.Date < ngayBatDau.Date) ? 100 : (soNgaySauKG <= 13 ? 50 : 0);
                txtTylehoan.Text = tyLe + "%";
            }
            else
            {
                txtTylehoan.Text = "";
            }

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

        // 5. SỰ KIỆN LỌC, CHỌN DÒNG & LÀM MỚI
        private void dgridDangky_SelectionChanged(object sender, EventArgs e)
        {
            if (daNap) HienThiChiTietDangKy();
        }

        private void dgridLichsu_SelectionChanged(object sender, EventArgs e)
        {
            if (daNap && !btnLuuphieu.Enabled && dgridLichsu.CurrentRow != null)
                HienThiDongLichSu(dgridLichsu.CurrentRow);
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            if (daNap) LoadDanhSachDangKy();
        }

        private void cboTrangthai_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (daNap) LoadDanhSachDangKy();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            daNap = false;
            txtTimkiem.Text = "";
            cboTrangthai.SelectedIndex = 0;
            daNap = true;
            LoadDanhSachDangKy();
        }

        // 6. LƯU PHIẾU THANH TOÁN (DÙNG TRANSACTION ĐẢM BẢO TOÀN VẸN)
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

            // [CHỖ SỬA RÀNG BUỘC NGÀY]: Ngày lập không được trước ngày đăng ký / ngày hủy
            if (ngayLap.Date < ngayDangKy.Date)
            {
                MessageBox.Show("Ngày lập phiếu không được trước ngày đăng ký!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool laPhieuThu = (txtLoaiphieu.Text == "Thu học phí");
            if (!laPhieuThu && ngayHuy.HasValue && ngayLap.Date < ngayHuy.Value.Date)
            {
                MessageBox.Show("Ngày lập phiếu hoàn không được trước ngày hủy đăng ký!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDK = int.Parse(txtMadangky.Text);
            string loaiDB = laPhieuThu ? "Thu" : "Hoàn";
            string hinhThuc = cboHinhthuc.Text.Replace("'", "''");
            string ngaySQL = ngayLap.ToString("yyyy-MM-dd");

            string hoi = laPhieuThu
                ? $"Xác nhận THU {soTienGiaoDich:N0} VNĐ của học viên {txtHocvien.Text}?"
                : $"Xác nhận HOÀN {Math.Abs(soTienGiaoDich):N0} VNĐ ({tyLeHoan}%) cho học viên {txtHocvien.Text}?";

            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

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

        // 7. IN BIÊN LAI / PHIẾU CHI HOÀN HỌC PHÍ (A5 NGANG)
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

            // [CHỖ SỬA THÔNG TIN TRUNG TÂM]: Đổi tên/địa chỉ hiển thị trên phiếu in tại đây
            g.DrawString("TRUNG TÂM ĐÀO TẠO NGẮN HẠN EDUCARE ", fBold, Brushes.DarkBlue, x, y); y += 20;
            g.DrawString("Địa chỉ: 12 Chùa Bộc, Kim Liên, Hà Nội", fItalic, Brushes.DimGray, x, y); y += 35;

            string tieuDe = (loai == "Thu") ? "BIÊN LAI THU HỌC PHÍ" : "PHIẾU CHI HOÀN HỌC PHÍ";
            g.DrawString(tieuDe, fTitle, Brushes.Black, x + 190, y); y += 28;
            g.DrawString($"Số phiếu: TT-{maTT}   |   Ngày lập: {ngayTT}", fItalic, Brushes.Black, x + 220, y); y += 30;

            g.DrawLine(Pens.Gray, x, y, x + 680, y); y += 18;
            g.DrawString($"Mã đăng ký:   {txtMadangky.Text}", fReg, Brushes.Black, x, y); y += 26;
            g.DrawString($"Học viên:       {txtHocvien.Text}", fBold, Brushes.Black, x, y); y += 26;
            g.DrawString($"Lớp học:        {txtLophoc.Text} (Khai giảng: {txtKhaigiang.Text})", fReg, Brushes.Black, x, y); y += 26;
            if (loai == "Hoàn" && !string.IsNullOrEmpty(txtTylehoan.Text))
            {
                g.DrawString($"Tỷ lệ hoàn:     {txtTylehoan.Text}", fReg, Brushes.Black, x, y); y += 26;
            }
            g.DrawString($"Hình thức:      {hinhThuc}", fReg, Brushes.Black, x, y); y += 26;
            g.DrawString($"Số tiền:          {soTien:N0} VNĐ", fBold, Brushes.DarkRed, x, y); y += 30;
            g.DrawLine(Pens.Gray, x, y, x + 680, y); y += 25;

            g.DrawString("Học viên / Người nộp", fBold, Brushes.Black, x + 50, y);
            g.DrawString("Người lập phiếu", fBold, Brushes.Black, x + 450, y); y += 75;
            g.DrawString(txtHocvien.Text, fReg, Brushes.Black, x + 65, y);
            g.DrawString(nvLap, fBold, Brushes.Black, x + 455, y);
        }
    }
}