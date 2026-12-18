
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using BTL_NET;
using BTL_NET.Functions;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmThuhocphi : Form
    {
        private Users Nguoidung;
        private int? MaNV;
        private string HoTenNV = "";

        bool daNap = false;
        bool choPhepLapPhieu = false;

        int maTrangThaiDK = 0;
        decimal hocPhiPhaiDong = 0;
        decimal soTienGiaoDich = 0;
        int tyLeHoan = 0;

        DateTime ngayDangKy;
        DateTime ngayBatDau;
        DateTime? ngayHuy = null;

        PrintDocument printDoc = new PrintDocument();
        PrintPreviewDialog printPreview = new PrintPreviewDialog();

        public FrmThuhocphi()
        {
            InitializeComponent();

            printDoc.DefaultPageSettings.PaperSize =
                new PaperSize("A5", 583, 827);

            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        public FrmThuhocphi(Users user) : this()
        {
            Nguoidung = user;
        }

        // ================= PHÂN QUYỀN =================

        private bool CoQuyen(ThaoTac thaoTac)
        {
            return FuncPhanquyen.CoQuyen(
                Nguoidung,
                DoiTuong.PhieuThu,
                thaoTac);
        }

        private bool KiemTraQuyen(ThaoTac thaoTac)
        {
            return FuncPhanquyen.KiemTraQuyen(
                Nguoidung,
                DoiTuong.PhieuThu,
                thaoTac);
        }

        private bool LaAdmin()
        {
            // Theo ma trận hiện tại, chỉ Admin có quyền xóa Phiếu thu.
            return CoQuyen(ThaoTac.Xoa);
        }

        private bool LayThongTinNhanVien()
        {
            if (Nguoidung == null)
                return false;

            string sql =
                "SELECT MaNV, HoTen " +
                "FROM dbo.NHAN_VIEN " +
                "WHERE MaTK = " + Convert.ToString(Nguoidung.MaTK);

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            if (tbl.Rows.Count > 0)
            {
                MaNV = Convert.ToInt32(tbl.Rows[0]["MaNV"]);
                HoTenNV = tbl.Rows[0]["HoTen"].ToString();
                return true;
            }

            // Admin không bắt buộc phải liên kết với nhân viên.
            if (LaAdmin())
            {
                MaNV = null;

                HoTenNV = !string.IsNullOrWhiteSpace(Nguoidung.HoTen)
                    ? Nguoidung.HoTen
                    : Nguoidung.TenDangNhap;

                return true;
            }

            MessageBox.Show(
                "Tài khoản kế toán chưa được liên kết với nhân viên!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void ApDungPhanQuyen()
        {
            bool xem = CoQuyen(ThaoTac.Xem);

            // Danh sách
            dgridDangky.Enabled = xem;
            dgridLichsu.Enabled = xem;

            // Bộ lọc
            txtTimkiem.Enabled = xem;
            cboTrangthai.Enabled = xem;
            btnLamMoi.Enabled = xem;

            // Thông tin lập phiếu
            mskNgaylap.Enabled = xem && choPhepLapPhieu;
            cboHinhthuc.Enabled = xem && choPhepLapPhieu;

            // Cho phép nhấn nút để kiểm tra quyền trong sự kiện Click.
            btnLuuphieu.Enabled = xem && choPhepLapPhieu;

            btnInphieu.Enabled =
                xem && dgridLichsu.Rows.Count > 0;
        }
        private void FrmThuhocphi_Load(object sender, EventArgs e)
        {
            if (Nguoidung == null)
            {
                MessageBox.Show(
                    "Không xác định được người dùng đăng nhập!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            if (!KiemTraQuyen(ThaoTac.Xem))
            {
                Close();
                return;
            }

            Function.Connect();

            if (!LayThongTinNhanVien())
            {
                Close();
                return;
            }

            cboTrangthai.Items.Clear();
            cboTrangthai.Items.AddRange(new object[]
            {
                "Tất cả trạng thái",
                "Đã duyệt",
                "Đã đóng học phí",
                "Đã hủy đăng ký"
            });

            cboTrangthai.SelectedIndex = 0;

            cboHinhthuc.Items.Clear();
            cboHinhthuc.Items.AddRange(new object[]
            {
                "Tiền mặt",
                "Chuyển khoản"
            });

            cboHinhthuc.SelectedIndex = 0;

            TextBox[] readOnlyBoxes =
            {
                txtMadangky, txtHocvien, txtLophoc, txtKhaigiang,
                txtHocphi, txtNgayhuy, txtLoaiphieu, txtTylehoan,
                txtSotien, txtNhanvien
            };

            foreach (TextBox txt in readOnlyBoxes)
            {
                txt.ReadOnly = true;
                txt.TabStop = false;
                txt.BackColor = Color.FromArgb(245, 246, 248);
            }

            txtNhanvien.Text = HoTenNV;

            daNap = true;

            StyleDataGridView(dgridDangky);
            StyleDataGridView(dgridLichsu);
            LoadDanhSachDangKy();
            ApDungPhanQuyen();
        }

        // ================= TẢI DANH SÁCH ĐĂNG KÝ =================

        private void LoadDanhSachDangKy(int maDKCanChon = 0)
        {
            if (!CoQuyen(ThaoTac.Xem))
                return;

            string sql =
                "SELECT dk.MaDK, hv.HoTen AS TenHocVien, l.TenLop, dk.HocPhiPhaiDong, " +
                "tt.TenTrangThai AS TrangThai, dk.MaTrangThai, dk.NgayDangKy, " +
                "l.NgayBatDau, dk.NgayHuy, dk.MaLop " +
                "FROM dbo.PHIEU_DANG_KY dk " +
                "JOIN dbo.HOC_VIEN hv ON dk.MaHV = hv.MaHV " +
                "JOIN dbo.LOP_HOC l ON dk.MaLop = l.MaLop " +
                "JOIN dbo.TRANG_THAI_DANG_KY tt ON dk.MaTrangThai = tt.MaTrangThai " +
                "WHERE dk.MaTrangThai <> 0 ";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");

            if (tk != "")
            {
                sql += " AND (CAST(dk.MaDK AS NVARCHAR) LIKE N'%" + tk +
                       "%' OR hv.HoTen LIKE N'%" + tk + "%')";
            }

            if (cboTrangthai.SelectedIndex > 0)
            {
                sql += " AND tt.TenTrangThai = N'" +
                       cboTrangthai.Text.Replace("'", "''") + "'";
            }

            sql += " ORDER BY dk.MaDK DESC";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridDangky.SelectionChanged -= dgridDangky_SelectionChanged;

            dgridDangky.Columns.Clear();
            dgridDangky.AutoGenerateColumns = true;
            dgridDangky.DataSource = tbl;
            dgridDangky.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgridDangky.Columns["MaDK"].HeaderText = "Mã ĐK";
            dgridDangky.Columns["MaDK"].FillWeight = 50;

            dgridDangky.Columns["TenHocVien"].HeaderText = "Học viên";
            dgridDangky.Columns["TenHocVien"].FillWeight = 130;

            dgridDangky.Columns["TenLop"].HeaderText = "Lớp học";
            dgridDangky.Columns["TenLop"].FillWeight = 95;

            dgridDangky.Columns["HocPhiPhaiDong"].HeaderText =
                "Học phí phải đóng";

            dgridDangky.Columns["HocPhiPhaiDong"].DefaultCellStyle.Format = "N0";
            dgridDangky.Columns["HocPhiPhaiDong"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgridDangky.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgridDangky.Columns["TrangThai"].FillWeight = 95;

            string[] cotAn =
            {
                "MaTrangThai", "NgayDangKy", "NgayBatDau",
                "NgayHuy", "MaLop"
            };

            foreach (string col in cotAn)
                dgridDangky.Columns[col].Visible = false;

            dgridDangky.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgridDangky.AllowUserToAddRows = false;
            dgridDangky.ReadOnly = true;

            foreach (DataGridViewRow r in dgridDangky.Rows)
            {
                int maTT = Convert.ToInt32(r.Cells["MaTrangThai"].Value);

                if (maTT == 3)
                    r.DefaultCellStyle.ForeColor = Color.Crimson;
                else if (maTT == 2)
                    r.DefaultCellStyle.ForeColor = Color.SeaGreen;
            }

            grpDanhsach.Text =
                "Danh sách phiếu đăng ký (" + tbl.Rows.Count + ")";

            int dongChon = 0;

            if (maDKCanChon > 0)
            {
                for (int i = 0; i < dgridDangky.Rows.Count; i++)
                {
                    if (Convert.ToInt32(
                        dgridDangky.Rows[i].Cells["MaDK"].Value) == maDKCanChon)
                    {
                        dongChon = i;
                        break;
                    }
                }
            }

            dgridDangky.SelectionChanged += dgridDangky_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridDangky.ClearSelection();
                dgridDangky.Rows[dongChon].Selected = true;
                dgridDangky.CurrentCell =
                    dgridDangky.Rows[dongChon].Cells["MaDK"];

                HienThiChiTietDangKy();
            }
            else
            {
                ResetThongTin();
            }

            ApDungPhanQuyen();
        }

        // ================= HIỂN THỊ CHI TIẾT ĐĂNG KÝ =================

        private void HienThiChiTietDangKy()
        {
            if (dgridDangky.CurrentRow == null)
                return;

            DataGridViewRow r = dgridDangky.CurrentRow;

            string maDK = r.Cells["MaDK"].Value.ToString();

            txtMadangky.Text = maDK;
            txtHocvien.Text = r.Cells["TenHocVien"].Value.ToString();
            txtLophoc.Text = r.Cells["TenLop"].Value.ToString();

            hocPhiPhaiDong =
                Convert.ToDecimal(r.Cells["HocPhiPhaiDong"].Value);

            txtHocphi.Text = hocPhiPhaiDong.ToString("N0");

            ngayDangKy =
                Convert.ToDateTime(r.Cells["NgayDangKy"].Value);

            ngayBatDau =
                Convert.ToDateTime(r.Cells["NgayBatDau"].Value);

            txtKhaigiang.Text = ngayBatDau.ToString("dd/MM/yyyy");

            ngayHuy = r.Cells["NgayHuy"].Value == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(r.Cells["NgayHuy"].Value);

            txtNgayhuy.Text = ngayHuy?.ToString("dd/MM/yyyy") ?? "";

            maTrangThaiDK =
                Convert.ToInt32(r.Cells["MaTrangThai"].Value);

            DataTable tblLichSu = LoadLichSuThanhToan(maDK);

            ThietLapPhieuThanhToan(tblLichSu);
            ApDungPhanQuyen();
        }

        // ================= LỊCH SỬ THANH TOÁN =================

        private DataTable LoadLichSuThanhToan(string maDK)
        {
            string sql =
                "SELECT tt.MaTT, tt.LoaiPhieu, tt.SoTien, tt.NgayThanhToan, " +
                "tt.HinhThucThanhToan AS HinhThuc, nv.HoTen AS TenNV " +
                "FROM dbo.PHIEU_THANH_TOAN tt " +
                "LEFT JOIN dbo.NHAN_VIEN nv ON tt.MaNV = nv.MaNV " +
                "WHERE tt.MaDK = " + maDK +
                " ORDER BY tt.MaTT ASC";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridLichsu.SelectionChanged -= dgridLichsu_SelectionChanged;

            dgridLichsu.Columns.Clear();
            dgridLichsu.AutoGenerateColumns = true;
            dgridLichsu.DataSource = tbl;
            dgridLichsu.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgridLichsu.Columns["MaTT"].HeaderText = "Mã TT";
            dgridLichsu.Columns["MaTT"].FillWeight = 55;

            dgridLichsu.Columns["LoaiPhieu"].HeaderText = "Loại phiếu";
            dgridLichsu.Columns["LoaiPhieu"].FillWeight = 75;

            dgridLichsu.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgridLichsu.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgridLichsu.Columns["SoTien"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgridLichsu.Columns["NgayThanhToan"].HeaderText =
                "Ngày thanh toán";

            dgridLichsu.Columns["NgayThanhToan"].DefaultCellStyle.Format =
                "dd/MM/yyyy";

            dgridLichsu.Columns["HinhThuc"].HeaderText = "Hình thức";
            dgridLichsu.Columns["TenNV"].HeaderText = "NV lập";

            dgridLichsu.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgridLichsu.AllowUserToAddRows = false;
            dgridLichsu.ReadOnly = true;

            if (tbl.Rows.Count > 0)
            {
                int lastRow = tbl.Rows.Count - 1;

                dgridLichsu.ClearSelection();
                dgridLichsu.Rows[lastRow].Selected = true;

                dgridLichsu.CurrentCell =
                    dgridLichsu.Rows[lastRow].Cells["MaTT"];
            }

            dgridLichsu.SelectionChanged += dgridLichsu_SelectionChanged;

            btnInphieu.Enabled =
                CoQuyen(ThaoTac.Xem) && tbl.Rows.Count > 0;

            return tbl;
        }

        // ================= THIẾT LẬP PHIẾU THANH TOÁN =================

        private void ThietLapPhieuThanhToan(DataTable tblLichSu)
        {
            mskNgaylap.Text = DateTime.Today.ToString("dd/MM/yyyy");
            cboHinhthuc.SelectedIndex = 0;
            txtNhanvien.Text = HoTenNV;

            bool daThu = false;
            bool daHoan = false;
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

            // 1. Đã duyệt -> Lập phiếu thu
            if (maTrangThaiDK == 1 && !daThu)
            {
                txtLoaiphieu.Text = "Thu học phí";

                tyLeHoan = 0;
                txtTylehoan.Text = "";

                soTienGiaoDich = hocPhiPhaiDong;
                txtSotien.Text = soTienGiaoDich.ToString("N0");

                KhoaNhapPhieu(CoQuyen(ThaoTac.Them), "Lưu phiếu thu");
            }
            // 2. Đã hủy, đã đóng phí và chưa hoàn -> Lập phiếu hoàn
            else if (maTrangThaiDK == 3 && daThu && !daHoan)
            {
                txtLoaiphieu.Text = "Hoàn học phí";

                DateTime mocHuy = ngayHuy ?? DateTime.Today;

                int soNgaySauKG =
                    (mocHuy.Date - ngayBatDau.Date).Days;

                tyLeHoan =
                    (mocHuy.Date < ngayBatDau.Date)
                    ? 100
                    : (soNgaySauKG <= 14 ? 50 : 0);

                txtTylehoan.Text = tyLeHoan + "%";

                if (tyLeHoan > 0)
                {
                    soTienGiaoDich =
                        -Math.Round(soTienDaThu * tyLeHoan / 100m, 0);

                    txtSotien.Text = soTienGiaoDich.ToString("N0");

                    KhoaNhapPhieu(
                        CoQuyen(ThaoTac.Them),
                        "Lưu phiếu hoàn");
                }
                else
                {
                    soTienGiaoDich = 0;
                    txtSotien.Text = "0 (Hủy sau 14 ngày - không hoàn)";

                    KhoaNhapPhieu(false, "Không hoàn phí");
                }
            }
            // 3. Các trường hợp đã xử lý xong
            else
            {
                soTienGiaoDich = 0;
                txtTylehoan.Text = "";

                KhoaNhapPhieu(false, "Lưu phiếu");

                if (tblLichSu.Rows.Count > 0)
                {
                    HienThiDongLichSu(dgridLichsu.CurrentRow);
                }
                else
                {
                    txtLoaiphieu.Text = "Chưa đóng phí";
                    txtSotien.Text = "0";
                }
            }
        }
        private void KhoaNhapPhieu(bool choPhep, string textNut)
        {
            choPhepLapPhieu = choPhep;

            mskNgaylap.Enabled = choPhepLapPhieu;
            cboHinhthuc.Enabled = choPhepLapPhieu;
            btnLuuphieu.Enabled = choPhepLapPhieu;

            btnLuuphieu.Text = textNut;
        }
        private void HienThiDongLichSu(DataGridViewRow r)
        {
            if (r == null)
                return;

            string loai = r.Cells["LoaiPhieu"].Value.ToString();

            txtLoaiphieu.Text =
                (loai == "Thu")
                ? "Thu học phí (Đã lưu)"
                : "Hoàn học phí (Đã lưu)";

            mskNgaylap.Text =
                Convert.ToDateTime(r.Cells["NgayThanhToan"].Value)
                .ToString("dd/MM/yyyy");

            cboHinhthuc.Text = r.Cells["HinhThuc"].Value.ToString();

            txtSotien.Text =
                Convert.ToDecimal(r.Cells["SoTien"].Value).ToString("N0");

            if (r.Cells["TenNV"].Value != DBNull.Value)
                txtNhanvien.Text = r.Cells["TenNV"].Value.ToString();
        }

        private void ResetThongTin()
        {
            txtMadangky.Text = "";
            txtHocvien.Text = "";
            txtLophoc.Text = "";
            txtKhaigiang.Text = "";

            txtHocphi.Text = "";
            txtNgayhuy.Text = "";
            txtLoaiphieu.Text = "";
            txtTylehoan.Text = "";
            txtSotien.Text = "";

            txtNhanvien.Text = HoTenNV;

            choPhepLapPhieu = false;

            dgridLichsu.DataSource = null;

            btnLuuphieu.Enabled = false;
            btnInphieu.Enabled = false;
        }

        // ================= SỰ KIỆN LỌC & LÀM MỚI =================

        private void dgridDangky_SelectionChanged(object sender, EventArgs e)
        {
            if (daNap && CoQuyen(ThaoTac.Xem))
                HienThiChiTietDangKy();
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            if (daNap && CoQuyen(ThaoTac.Xem))
                LoadDanhSachDangKy();
        }

        private void cboTrangthai_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (daNap && CoQuyen(ThaoTac.Xem))
                LoadDanhSachDangKy();
        }

        private void dgridLichsu_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Xem))
                return;

            daNap = false;

            txtTimkiem.Text = "";
            cboTrangthai.SelectedIndex = 0;

            daNap = true;

            LoadDanhSachDangKy();
        }

        // ================= LƯU PHIẾU =================

        private void btnLuuphieu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Them))
                return;

            if (!choPhepLapPhieu)
            {
                MessageBox.Show(
                    "Phiếu hiện tại không đủ điều kiện để lập!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(txtMadangky.Text))
                return;

            if (MaNV == null && !LaAdmin())
            {
                MessageBox.Show(
                    "Không xác định được nhân viên lập phiếu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (txtLoaiphieu.Text != "Thu học phí" &&
                txtLoaiphieu.Text != "Hoàn học phí")
            {
                MessageBox.Show(
                    "Phiếu thanh toán hiện tại không hợp lệ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!DateTime.TryParseExact(
                mskNgaylap.Text,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime ngayLap))
            {
                MessageBox.Show(
                    "Ngày lập phiếu không hợp lệ (dd/MM/yyyy)!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                mskNgaylap.Focus();
                return;
            }

            if (ngayLap.Date < ngayDangKy.Date)
            {
                MessageBox.Show(
                    "Ngày lập phiếu không được trước ngày đăng ký!",
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cboHinhthuc.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn hình thức thanh toán!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int maDK = int.Parse(txtMadangky.Text);

            bool laPhieuThu = txtLoaiphieu.Text == "Thu học phí";

            string loaiDB = laPhieuThu ? "Thu" : "Hoàn";

            string hinhThuc =
                cboHinhthuc.Text.Replace("'", "''");

            string ngaySQL = ngayLap.ToString("yyyy-MM-dd");

            string soTienSQL =
                soTienGiaoDich.ToString(CultureInfo.InvariantCulture);

            string maNVSQL = MaNV.HasValue
                ? MaNV.Value.ToString()
                : "NULL";

            string hoi = laPhieuThu
                ? $"Xác nhận THU {soTienGiaoDich:N0} VNĐ của học viên {txtHocvien.Text}?"
                : $"Xác nhận HOÀN {Math.Abs(soTienGiaoDich):N0} VNĐ ({tyLeHoan}%) cho học viên {txtHocvien.Text}?";

            if (MessageBox.Show(
                hoi,
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            string sqlUpdateDK = laPhieuThu
                ? $"UPDATE dbo.PHIEU_DANG_KY SET MaTrangThai = 2 WHERE MaDK = {maDK};"
                : "";

            string sqlTran = $@"
                BEGIN TRY
                    BEGIN TRANSACTION;

                    INSERT INTO dbo.PHIEU_THANH_TOAN
                    (MaDK, MaNV, LoaiPhieu, SoTien, NgayThanhToan, HinhThucThanhToan)
                    VALUES
                    ({maDK}, {maNVSQL}, N'{loaiDB}', {soTienSQL}, '{ngaySQL}', N'{hinhThuc}');

                    {sqlUpdateDK}

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
                    RAISERROR(@Err, 16, 1);
                END CATCH";

            if (MaiHuong.Runsql(sqlTran))
            {
                MessageBox.Show(
                    $"Đã lưu phiếu {loaiDB.ToLower()} thành công cho học viên {txtHocvien.Text}!",
                    "Hoàn tất",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                daNap = false;
                cboTrangthai.SelectedIndex = 0;
                daNap = true;

                LoadDanhSachDangKy(maDK);
            }
        }

        // ================= IN BIÊN LAI =================

        private void btnInphieu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Xem))
                return;

            if (dgridLichsu.CurrentRow == null)
                return;

            printPreview.Document = printDoc;
            printPreview.Width = 850;
            printPreview.Height = 620;

            printPreview.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            DataGridViewRow r = dgridLichsu.CurrentRow;

            if (r == null)
                return;

            string maTT = r.Cells["MaTT"].Value.ToString();
            string loai = r.Cells["LoaiPhieu"].Value.ToString();

            decimal soTien = Math.Abs(
                Convert.ToDecimal(r.Cells["SoTien"].Value));

            string ngayTT =
                Convert.ToDateTime(r.Cells["NgayThanhToan"].Value)
                .ToString("dd/MM/yyyy");

            string hinhThuc = r.Cells["HinhThuc"].Value.ToString();

            string nvLap =
                r.Cells["TenNV"].Value != DBNull.Value
                ? r.Cells["TenNV"].Value.ToString()
                : HoTenNV;

            Graphics g = e.Graphics;

            Font fTitle = new Font("Segoe UI", 15, FontStyle.Bold);
            Font fBold = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fReg = new Font("Segoe UI", 10, FontStyle.Regular);
            Font fItalic = new Font("Segoe UI", 9, FontStyle.Italic);

            int x = 60;
            int y = 45;

            g.DrawString(
                "TRUNG TÂM ĐÀO TẠO TIN HỌC & NGOẠI NGỮ",
                fBold, Brushes.DarkBlue, x, y);

            y += 20;

            g.DrawString(
                "Địa chỉ: Khương Đình, Thanh Xuân, Hà Nội",
                fItalic, Brushes.DimGray, x, y);

            y += 35;

            string tieuDe = loai == "Thu"
                ? "BIÊN LAI THU HỌC PHÍ"
                : "PHIẾU CHI HOÀN HỌC PHÍ";

            g.DrawString(
                tieuDe, fTitle, Brushes.Black, x + 190, y);

            y += 28;

            g.DrawString(
                $"Số phiếu: TT-{maTT}   |   Ngày lập: {ngayTT}",
                fItalic, Brushes.Black, x + 220, y);

            y += 30;

            g.DrawLine(Pens.Gray, x, y, x + 680, y);
            y += 18;

            g.DrawString(
                $"Mã đăng ký:   {txtMadangky.Text}",
                fReg, Brushes.Black, x, y);

            y += 26;

            g.DrawString(
                $"Học viên:       {txtHocvien.Text}",
                fBold, Brushes.Black, x, y);

            y += 26;

            g.DrawString(
                $"Lớp học:        {txtLophoc.Text} (Khai giảng: {txtKhaigiang.Text})",
                fReg, Brushes.Black, x, y);

            y += 26;

            g.DrawString(
                $"Hình thức:      {hinhThuc}",
                fReg, Brushes.Black, x, y);

            y += 26;

            g.DrawString(
                $"Số tiền:          {soTien:N0} VNĐ",
                fBold, Brushes.DarkRed, x, y);

            y += 30;

            g.DrawLine(Pens.Gray, x, y, x + 680, y);
            y += 25;

            g.DrawString(
                "Học viên / Người nộp",
                fBold, Brushes.Black, x + 50, y);

            g.DrawString(
                "Người lập phiếu",
                fBold, Brushes.Black, x + 450, y);

            y += 75;

            g.DrawString(
                txtHocvien.Text,
                fReg, Brushes.Black, x + 65, y);

            g.DrawString(
                nvLap,
                fBold, Brushes.Black, x + 455, y);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Xem))
                return;

            btnLamMoi_Click(sender, e);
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
    }
}
