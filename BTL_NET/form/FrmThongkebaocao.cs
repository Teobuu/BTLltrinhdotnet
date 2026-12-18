using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
    public partial class FrmThongkebaocao : Form
    {
        private readonly Chart bieuDo = new Chart();
        private readonly Button btnChuyenCan = new Button();
        private readonly Button btnDoanhThu = new Button();
        private readonly Label lblGiaTri = new Label();
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private Users Nguoidung;
        private DataSet baoCao;
        private DateTime tuNgay, denNgay;
        private bool xemDoanhThu, dangNap, datKy;

        public FrmThongkebaocao() : this(null)
        {
        }

        public FrmThongkebaocao(Users user)
        {
            InitializeComponent();
            lblKpiHocPhi.Text = "THỰC THU HỌC PHÍ";
            Nguoidung = user;
            CauHinhGridDashboard(dgvTrangthai, 160);
            CauHinhGridDashboard(dgvChuyencan, 185);
            dgvTrangthai.CellPainting += (s, e) => VeThanhProgress(dgvTrangthai, e, "TyLe");
            dgvChuyencan.CellPainting += (s, e) => VeThanhProgress(dgvChuyencan, e, "TyLe");
            lblTrangThaiTitle.Text = "Phiếu đăng ký theo trạng thái";
            dgvSiSoLopvaChuyencan.Hide();
            txtSiSoGioiHan.Left = 15;
            cbochonlop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKyBaoCao.Items.Clear();
            cboKyBaoCao.Items.AddRange(new object[] { "Tháng này", "7 ngày gần nhất", "Tùy chọn" });
            cboKyBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpTuNgay.Format = dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            btnApDung.Click += (s, e) => NapTheoBoLoc();
            btnXuatBaoCao.Click += (s, e) => XuatBaoCao();
            btnXuatBaoCao.Enabled = false;
            cboKyBaoCao.SelectedIndexChanged += (s, e) => CapNhatKhoangNgay();
            dtpTuNgay.ValueChanged += (s, e) => ChonKyTuyChinh();
            dtpDenNgay.ValueChanged += (s, e) => ChonKyTuyChinh();

            ThemNut(pnlFilters, new Button(), "Đặt lại", 0, 0, (s, e) => DatLai());
            ThemNut(pnlBangLop, btnChuyenCan, "Chuyên cần", 0, 10, (s, e) => DoiCheDo(false));
            ThemNut(pnlBangLop, btnDoanhThu, "Doanh thu", 0, 10, (s, e) => DoiCheDo(true));
            var lamMoi = new Button();
            ThemNut(pnlBangLop, lamMoi, "Làm mới", 0, 10, (s, e) =>
            {
                if (baoCao == null) NapTheoBoLoc();
                else NapBaoCao(tuNgay, denNgay);
            });
            lblGiaTri.AutoSize = true;
            lblGiaTri.Font = lblBangLopTitle.Font;
            pnlBangLop.Controls.Add(lblGiaTri);

            var area = new ChartArea();
            area.AxisX.LabelStyle.Format = "dd/MM";
            area.AxisX.IsMarginVisible = true;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.Minimum = 0;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            bieuDo.ChartAreas.Add(area);
            pnlBangLop.Controls.Add(bieuDo);
            cbochonlop.SelectedIndexChanged += (s, e) => { if (!dangNap) VeBieuDo(); };


            pnlContent.ClientSizeChanged += (s, e) => BoTriBaoCao(lamMoi);
            Load += (s, e) =>
            {
                BoTriBaoCao(lamMoi);
                ApDungPhanQuyen();

                if (Nguoidung != null)
                    DatLai();
            };
        }

        // Phân quyền hiển thị các khu vực thống kê theo vai trò giống FrmTrangchu.
        private void ApDungPhanQuyen()
        {
            if (Nguoidung == null)
            {
                MessageBox.Show(this,
                    "Không xác định được tài khoản đăng nhập.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                Close();
                return;
            }

            bool laAdmin = PermissionManager.IsAdmin(Nguoidung);
            bool laNVTS = PermissionManager.IsNhanvienTS(Nguoidung);
            bool laGiangVien = PermissionManager.IsGiangvien(Nguoidung);
            bool laKeToan = PermissionManager.IsKeToan(Nguoidung);

            // Các thẻ KPI
            pnlKpiHocPhi.Visible = laAdmin || laKeToan;
            pnlKpiSiSo.Visible = laAdmin || laNVTS || laGiangVien;
            pnlKpiHocVien.Visible = laAdmin || laNVTS;
            pnlKpiChuyenCan.Visible = laAdmin || laGiangVien;

            // Các bảng thống kê
            pnlTrangThai.Visible = laAdmin || laNVTS;
            pnlChuyenCanLop.Visible = laAdmin || laGiangVien;

            // Khu vực biểu đồ
            pnlBangLop.Visible = laAdmin || laGiangVien || laKeToan;
            // Hai nút chuyển chế độ luôn hiển thị trong khu vực biểu đồ.
            // Quyền truy cập từng chế độ sẽ được kiểm tra khi nhấn.
            btnChuyenCan.Visible = true;
            btnDoanhThu.Visible = true;

            // Nút xuất báo cáo hiển thị để người dùng có thể nhấn
            // và nhận thông báo nếu không có quyền.
            btnXuatBaoCao.Visible = true;

            // Kế toán mở mặc định biểu đồ doanh thu; các vai trò khác mở chuyên cần.
            if (laKeToan && !laAdmin)
                DoiCheDo(true);
            else
                DoiCheDo(false);
        }

        private static void ThemNut(Control parent, Button button, string text, int x, int y, EventHandler click)
        {
            button.Text = text;
            button.SetBounds(x, y, 105, 32);
            button.Click += click;
            parent.Controls.Add(button);
        }

        private void BoTriBaoCao(Button lamMoi)
        {
            int rong = Math.Max(820, pnlContent.ClientSize.Width - 22);

            int trong = rong - 52;
            pnlFilters.SetBounds(26, 65, trong, 79);
            Control[] nhan = { lblKyBaoCao, lblTuNgay, lblDenNgay };
            Control[] loc = { cboKyBaoCao, dtpTuNgay, dtpDenNgay };
            for (int i = 0; i < loc.Length; i++)
            {
                nhan[i].Location = new Point(14 + i * 143, 9);
                loc[i].SetBounds(14 + i * 143, 35, 130, 30);
            }
            btnApDung.SetBounds(443, 33, 90, 32);
            btnXuatBaoCao.SetBounds(643, 33, 115, 32);
            pnlFilters.Controls.OfType<Button>().First(b => b.Text == "Đặt lại").SetBounds(543, 33, 90, 32);
            Panel[] the = { pnlKpiHocPhi, pnlKpiSiSo, pnlKpiHocVien, pnlKpiChuyenCan };
            int cot = (trong - 30) / 4;
            for (int i = 0; i < the.Length; i++)
                the[i].SetBounds(26 + i * (cot + 10), 156, cot, 88);
            int trai = (trong - 10) / 2;
            pnlTrangThai.SetBounds(26, 254, trai, 187);
            pnlChuyenCanLop.SetBounds(36 + trai, 254, trong - trai - 10, 187);
            dgvTrangthai.SetBounds(12, 39, pnlTrangThai.ClientSize.Width - 24, 141);
            dgvChuyencan.SetBounds(12, 39, pnlChuyenCanLop.ClientSize.Width - 24, 141);
            pnlBangLop.SetBounds(26, 451, trong, 326);
            lamMoi.Left = trong - 120;
            btnDoanhThu.Left = lamMoi.Left - 113;
            btnChuyenCan.Left = btnDoanhThu.Left - 113;
            panel5.SetBounds(10, 42, 241, 58);
            lblGiaTri.Location = new Point(263, 64);
            bieuDo.SetBounds(12, 104, trong - 26, 206);

            pnlContent.AutoScrollMinSize = new Size(820, 793);
        }

        private void DatLai()
        {
            cboKyBaoCao.SelectedIndex = 0;
            CapNhatKhoangNgay();
            NapTheoBoLoc();
        }

        private void CapNhatKhoangNgay()
        {
            if (cboKyBaoCao.SelectedIndex < 0 || cboKyBaoCao.SelectedIndex == 2) return;
            datKy = true;
            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = cboKyBaoCao.SelectedIndex == 0
                ? new DateTime(homNay.Year, homNay.Month, 1) : homNay.AddDays(-6);
            dtpDenNgay.Value = homNay;
            datKy = false;
        }

        private void ChonKyTuyChinh()
        {
            if (!datKy) cboKyBaoCao.SelectedIndex = 2;
        }

        private void NapTheoBoLoc()
        {
            var tu = dtpTuNgay.Value.Date;
            var den = dtpDenNgay.Value.Date;
            if (tu > den)
            {
                MessageBox.Show(this, "Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.", Text);
                return;
            }
            NapBaoCao(tu, den);
        }

        private const string SqlBaoCao = @"
            SELECT MaLop, TenLop, SiSoHienTai, SiSoToiDa FROM dbo.LOP_HOC ORDER BY TenLop, MaLop;
            SELECT TT.TenTrangThai, COUNT(DK.MaDK) SoPhieu
            FROM dbo.TRANG_THAI_DANG_KY TT
            LEFT JOIN dbo.PHIEU_DANG_KY DK ON DK.MaTrangThai = TT.MaTrangThai
                AND DK.NgayDangKy >= @Tu AND DK.NgayDangKy < @Den
            GROUP BY TT.MaTrangThai, TT.TenTrangThai ORDER BY TT.MaTrangThai;
            SELECT LH.MaLop, LH.NgayHoc, LH.BuoiSo, COUNT(DD.MaDD) DaCham,
                   SUM(CASE WHEN DD.TrangThaiDiemDanh = N'Có' THEN 1 ELSE 0 END) CoMat
            FROM dbo.LICH_HOC LH LEFT JOIN dbo.PHIEU_DIEM_DANH DD ON DD.MaLichHoc = LH.MaLichHoc
            WHERE LH.NgayHoc >= @Tu AND LH.NgayHoc < @Den AND LH.NgayHoc <= @HomNay
            GROUP BY LH.MaLop, LH.NgayHoc, LH.BuoiSo, LH.MaLichHoc
            ORDER BY LH.NgayHoc, LH.BuoiSo, LH.MaLichHoc;
            SELECT CAST(NgayThanhToan AS date) Ngay, SUM(SoTien) SoTien
            FROM dbo.PHIEU_THANH_TOAN
            WHERE NgayThanhToan >= @Tu AND NgayThanhToan < @Den
            GROUP BY CAST(NgayThanhToan AS date) ORDER BY Ngay;
            SELECT COUNT(DISTINCT DK.MaHV) DangHoc FROM dbo.PHIEU_DANG_KY DK
            JOIN dbo.LOP_HOC L ON L.MaLop = DK.MaLop
            WHERE DK.MaTrangThai = 2 AND L.TinhTrang = N'Đang diễn ra';";

        private void NapBaoCao(DateTime tu, DateTime den)
        {
            try
            {
                Function.Connect();
                var ketQua = new DataSet();
                using (var cmd = new SqlCommand(SqlBaoCao, Function.Conn))
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add("@Tu", SqlDbType.Date).Value = tu;
                    cmd.Parameters.Add("@Den", SqlDbType.Date).Value = den.AddDays(1);
                    cmd.Parameters.Add("@HomNay", SqlDbType.Date).Value = DateTime.Today;
                    adapter.Fill(ketQua);
                }
                dangNap = true;
                object lopCu = cbochonlop.SelectedValue;
                baoCao = ketQua;
                tuNgay = tu;
                denNgay = den;
                cbochonlop.DisplayMember = "TenLop";
                cbochonlop.ValueMember = "MaLop";
                cbochonlop.DataSource = baoCao.Tables[0];
                if (lopCu is int && baoCao.Tables[0].AsEnumerable().Any(r => r.Field<int>("MaLop") == (int)lopCu))
                    cbochonlop.SelectedValue = lopCu;
                NapTongQuan();
                btnXuatBaoCao.Enabled = true;
                VeBieuDo();
            }
            catch (Exception e)
            {
                MessageBox.Show(this, "Không tải được báo cáo.\n" + e.Message, "Thống kê báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dangNap = false; }
        }

        private static decimal? TyLe(int co, int daCham)
        {
            return daCham == 0 ? (decimal?)null : 100m * co / daCham;
        }

        private string PhanTram(decimal? giaTri)
        {
            return giaTri.HasValue ? giaTri.Value.ToString("0.#", vi) + "%" : "—";
        }

        private string Tien(decimal giaTri)
        {
            return giaTri.ToString("N0", vi) + " ₫";
        }

        private static DataTable BangThanhTienDo()
        {
            var bang = new DataTable();
            bang.Columns.Add("TenHienThi", typeof(string));
            bang.Columns.Add("TyLe", typeof(decimal));
            bang.Columns.Add("NhanSoLieu", typeof(string));
            return bang;
        }

        private void NapTongQuan()
        {
            var lop = baoCao.Tables[0].AsEnumerable();
            var phieu = baoCao.Tables[1].AsEnumerable();
            var buoi = baoCao.Tables[2].AsEnumerable();
            txtGiaTriHocPhi.Text = Tien(baoCao.Tables[3].AsEnumerable().Sum(r => r.Field<decimal>("SoTien")));
            txtSiSoGioiHan.Text = lop.Sum(r => r.Field<int>("SiSoHienTai")) + " / " + lop.Sum(r => r.Field<int>("SiSoToiDa"));
            txtSoLuongDangHoc.Text = baoCao.Tables[4].Rows[0]["DangHoc"].ToString();
            txtChuyenCan.Text = PhanTram(TyLe(buoi.Sum(r => r.Field<int>("CoMat")), buoi.Sum(r => r.Field<int>("DaCham"))));
            var trangThai = BangThanhTienDo();
            int tongPhieu = phieu.Sum(r => r.Field<int>("SoPhieu"));
            foreach (DataRow r in phieu)
                trangThai.Rows.Add(r["TenTrangThai"], TyLe(r.Field<int>("SoPhieu"), tongPhieu) ?? 0, r["SoPhieu"] + " phiếu");
            dgvTrangthai.DataSource = trangThai;
            var chuyenCan = BangThanhTienDo();
            var diemTheoLop = buoi.ToLookup(r => r.Field<int>("MaLop"));
            foreach (DataRow r in lop)
            {
                var nhom = diemTheoLop[r.Field<int>("MaLop")];
                var tyLe = TyLe(nhom.Sum(b => b.Field<int>("CoMat")), nhom.Sum(b => b.Field<int>("DaCham")));
                chuyenCan.Rows.Add(r["TenLop"], tyLe ?? 0, PhanTram(tyLe));
            }
            dgvChuyencan.DataSource = chuyenCan;
        }

        private void DoiCheDo(bool doanhThu)
        {
            if (Nguoidung == null)
                return;

            bool laAdmin = PermissionManager.IsAdmin(Nguoidung);
            bool laGiangVien = PermissionManager.IsGiangvien(Nguoidung);
            bool laKeToan = PermissionManager.IsKeToan(Nguoidung);

            // Kiểm tra quyền xem chế độ doanh thu
            if (doanhThu && !(laAdmin || laKeToan))
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền xem báo cáo doanh thu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Kiểm tra quyền xem chế độ chuyên cần
            if (!doanhThu && !(laAdmin || laGiangVien))
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền xem báo cáo chuyên cần!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            xemDoanhThu = doanhThu;

            panel5.Visible = !doanhThu;

            lblBangLopTitle.Text = doanhThu
                ? "Thực thu theo thời gian"
                : "Sĩ số và tỷ lệ chuyên cần chi tiết";

            btnChuyenCan.BackColor = doanhThu
                ? SystemColors.Control
                : Color.LightSteelBlue;

            btnDoanhThu.BackColor = doanhThu
                ? Color.LightSteelBlue
                : SystemColors.Control;

            VeBieuDo();
        }
        private DataRow[] BuoiCuaLop()
        {
            return cbochonlop.SelectedValue is int
                ? baoCao.Tables[2].AsEnumerable().Where(r => r.Field<int>("MaLop") == (int)cbochonlop.SelectedValue).ToArray()
                : new DataRow[0];
        }

        private (DateTime Ngay, decimal SoTien)[] DoanhThuTheoNgay()
        {
            var thu = baoCao.Tables[3].AsEnumerable().ToDictionary(r => r.Field<DateTime>("Ngay"), r => r.Field<decimal>("SoTien"));
            return Enumerable.Range(0, (denNgay - tuNgay).Days + 1)
                .Select(i => tuNgay.AddDays(i)).Select(ngay => (ngay, thu.TryGetValue(ngay, out decimal tien) ? tien : 0m)).ToArray();
        }

        private void VeBieuDo()
        {
            bieuDo.Series.Clear();
            lblGiaTri.Text = "";
            if (baoCao == null) return;
            var truc = bieuDo.ChartAreas[0];
            truc.AxisY.Minimum = xemDoanhThu ? double.NaN : 0;
            truc.AxisY.Maximum = xemDoanhThu ? double.NaN : 100;
            truc.AxisY.LabelStyle.Format = xemDoanhThu ? "N0" : "0'%'";
            truc.AxisY.Title = xemDoanhThu ? "₫" : "";
            var duong = new Series
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Circle,
                Color = xemDoanhThu ? Color.SeaGreen : Color.SteelBlue,
                IsXValueIndexed = true
            };
            duong.EmptyPointStyle.Color = Color.Transparent;
            bieuDo.Series.Add(duong);
            if (xemDoanhThu)
            {
                var ngay = DoanhThuTheoNgay();
                lblGiaTri.Text = Tien(ngay.Sum(r => r.SoTien));
                foreach (var r in ngay)
                {
                    int i = duong.Points.AddY((double)r.SoTien);
                    duong.Points[i].AxisLabel = r.Ngay.ToString("dd/MM");
                    duong.Points[i].ToolTip = r.Ngay.ToString("dd/MM/yyyy") + " · " + Tien(r.SoTien);
                }
            }
            else
            {
                var buoi = BuoiCuaLop();
                var lop = (cbochonlop.SelectedItem as DataRowView)?.Row;
                if (lop != null)
                    lblGiaTri.Text = "Sĩ số " + lop["SiSoHienTai"] + " / " + lop["SiSoToiDa"] + "    " +
                        PhanTram(TyLe(buoi.Sum(r => r.Field<int>("CoMat")), buoi.Sum(r => r.Field<int>("DaCham"))));
                foreach (var r in buoi)
                {
                    int co = r.Field<int>("CoMat"), cham = r.Field<int>("DaCham");
                    int i = duong.Points.AddY((double)(TyLe(co, cham) ?? 0));
                    var diem = duong.Points[i];
                    diem.AxisLabel = r.Field<DateTime>("NgayHoc").ToString("dd/MM");
                    diem.IsEmpty = cham == 0;
                    diem.ToolTip = cham == 0 ? "Chưa điểm danh" : "Buổi " + r["BuoiSo"] + " · " + co + "/" + cham;
                }
            }
            truc.AxisX.Interval = Math.Max(1, Math.Ceiling(duong.Points.Count / 10d));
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

        private void FrmThongkebaocao_Load(object sender, EventArgs e)
        {

        }

        private void XuatBaoCao()
        {
            if (baoCao == null || Nguoidung == null)
                return;

            bool duocXuat = xemDoanhThu
                ? PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsKeToan(Nguoidung)
                : PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung);

            if (!duocXuat)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền xuất báo cáo ở chế độ này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string ten = xemDoanhThu ? "Doanh thu" : "Chuyên cần";
            using (var hopThoai = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true,
                FileName = "BaoCao_" + (xemDoanhThu ? "DoanhThu" : "ChuyenCan") + "_" + denNgay.ToString("yyyyMMdd") + ".xlsx"
            })
            {
                if (hopThoai.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var dong = new System.Collections.Generic.List<object[]>
                    {
                        new object[] { ten, xemDoanhThu ? "Toàn trung tâm" : cbochonlop.Text },
                        new object[] { "Từ ngày", tuNgay, "Đến ngày", denNgay }
                    };
                    if (xemDoanhThu)
                    {
                        var ngay = DoanhThuTheoNgay();
                        dong.Add(new object[] { "Tổng thực thu học phí", ngay.Sum(r => r.SoTien) });
                        dong.Add(new object[] { "Ngày", "Thực thu học phí (VND)" });
                        dong.AddRange(ngay.Select(r => new object[] { r.Ngay, r.SoTien }));
                    }
                    else
                    {
                        dong.Add(new object[] { "Ngày", "Buổi", "Có mặt", "Đã chấm", "Chuyên cần (%)" });
                        foreach (var r in BuoiCuaLop())
                        {
                            int co = r.Field<int>("CoMat"), cham = r.Field<int>("DaCham");
                            var tyLe = TyLe(co, cham);
                            dong.Add(new object[] { r.Field<DateTime>("NgayHoc"), r["BuoiSo"], co, cham,
                                tyLe.HasValue ? (object)Math.Round(tyLe.Value, 2) : null });
                        }
                    }
                    GhiExcel(hopThoai.FileName, ten, dong.ToArray());
                    MessageBox.Show(this, "Đã lưu báo cáo Excel.", "Xuất báo cáo");
                }
                catch (Exception e)
                {
                    MessageBox.Show(this, "Không lưu được báo cáo.\n" + e.Message, "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void GhiExcel(string duongDan, string ten, object[][] duLieu)
        {
            XNamespace s = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
            XNamespace rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
            XNamespace pkg = "http://schemas.openxmlformats.org/package/2006/relationships";
            XNamespace ct = "http://schemas.openxmlformats.org/package/2006/content-types";
            var sheet = new XElement(s + "worksheet",
                new XElement(s + "cols", new XElement(s + "col", new XAttribute("min", 1),
                    new XAttribute("max", 5), new XAttribute("width", 24), new XAttribute("customWidth", 1))),
                new XElement(s + "sheetData", duLieu.Select(dong => new XElement(s + "row", dong.Select(v =>
                {
                    if (v == null) return new XElement(s + "c");
                    if (v is DateTime ngay)
                        return new XElement(s + "c", new XAttribute("s", 1), new XElement(s + "v", ngay.ToOADate()));
                    if (v is string chu)
                        return new XElement(s + "c", new XAttribute("t", "inlineStr"), new XElement(s + "is", new XElement(s + "t", chu)));
                    return new XElement(s + "c", new XElement(s + "v", v));
                })))));
            var styles = new XElement(s + "styleSheet",
                new XElement(s + "numFmts", new XAttribute("count", 1),
                    new XElement(s + "numFmt", new XAttribute("numFmtId", 164), new XAttribute("formatCode", "dd/mm/yyyy"))),
                new XElement(s + "fonts", new XAttribute("count", 1), new XElement(s + "font")),
                new XElement(s + "fills", new XAttribute("count", 2),
                    new XElement(s + "fill", new XElement(s + "patternFill", new XAttribute("patternType", "none"))),
                    new XElement(s + "fill", new XElement(s + "patternFill", new XAttribute("patternType", "gray125")))),
                new XElement(s + "borders", new XAttribute("count", 1), new XElement(s + "border")),
                new XElement(s + "cellStyleXfs", new XAttribute("count", 1), new XElement(s + "xf")),
                new XElement(s + "cellXfs", new XAttribute("count", 2), new XElement(s + "xf"),
                    new XElement(s + "xf", new XAttribute("numFmtId", 164), new XAttribute("applyNumberFormat", 1))));
            Func<string, string, string, XElement> link = (id, type, target) =>
                new XElement(pkg + "Relationship", new XAttribute("Id", id),
                    new XAttribute("Type", rel.NamespaceName + "/" + type), new XAttribute("Target", target));
            Func<string, string, XElement> content = (path, kind) => new XElement(ct + "Override",
                new XAttribute("PartName", path), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml." + kind + "+xml"));
            string tam = Path.Combine(Path.GetDirectoryName(duongDan), Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var file = File.Create(tam))
                using (var zip = new ZipArchive(file, ZipArchiveMode.Create))
                {
                    ThemXml(zip, "[Content_Types].xml", new XElement(ct + "Types",
                        new XElement(ct + "Default", new XAttribute("Extension", "rels"), new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
                        content("/xl/workbook.xml", "sheet.main"), content("/xl/worksheets/sheet1.xml", "worksheet"), content("/xl/styles.xml", "styles")));
                    ThemXml(zip, "_rels/.rels", new XElement(pkg + "Relationships", link("rId1", "officeDocument", "xl/workbook.xml")));
                    ThemXml(zip, "xl/_rels/workbook.xml.rels", new XElement(pkg + "Relationships",
                        link("rId1", "worksheet", "worksheets/sheet1.xml"), link("rId2", "styles", "styles.xml")));
                    ThemXml(zip, "xl/workbook.xml", new XElement(s + "workbook", new XElement(s + "sheets",
                        new XElement(s + "sheet", new XAttribute("name", ten), new XAttribute("sheetId", 1), new XAttribute(rel + "id", "rId1")))));
                    ThemXml(zip, "xl/styles.xml", styles);
                    ThemXml(zip, "xl/worksheets/sheet1.xml", sheet);
                }
                if (File.Exists(duongDan)) File.Replace(tam, duongDan, null);
                else File.Move(tam, duongDan);
            }
            finally
            {
                if (File.Exists(tam)) File.Delete(tam);
            }
        }

        private static void ThemXml(ZipArchive zip, string path, XElement xml)
        {
            using (var entry = zip.CreateEntry(path).Open())
                new XDocument(xml).Save(entry);
        }

    }
}


