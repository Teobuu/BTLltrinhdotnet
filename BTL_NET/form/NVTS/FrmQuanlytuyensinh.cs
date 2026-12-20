using BTL_NET.Functions;
using BTL_NET.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form.NVTS
{
    public partial class FrmQuanlytuyensinh : Form
    {

        // ===== Mã trạng thái khớp bảng TRANG_THAI_DANG_KY (IDENTITY(0,1)) =====
        const int TT_CHO_DUYET = 0;         // Chờ duyệt
        const int TT_DA_DUYET = 1;          // Đã duyệt
        const int TT_DA_DONG_PHI = 2;       // Đã đóng học phí
        const int TT_DA_HUY = 3;            // Đã hủy đăng ký

        bool dangNap = false;
        int maDKDangChon = 0;
        int maNVDangNhap;
        DataTable bangDangKy;
        private readonly Users nguoiDung;
        private readonly Dictionary<Button, Tuple<Color, Color>> mauNutDesigner =
            new Dictionary<Button, Tuple<Color, Color>>();

        // ===== Màu nút =====
        static readonly Color MauXanhDuong = Color.FromArgb(59, 130, 246);
        static readonly Color MauXanhLa = Color.FromArgb(22, 163, 74);
        static readonly Color MauCam = Color.FromArgb(245, 158, 11);
        static readonly Color MauXanhDam = Color.FromArgb(37, 99, 235);
        static readonly Color MauDo = Color.FromArgb(220, 38, 38);
        static readonly Color MauTat = Color.FromArgb(229, 231, 235);
        static readonly Color MauChuTat = Color.FromArgb(156, 163, 175);

        public FrmQuanlytuyensinh()
            : this(null)
        {
        }

        public FrmQuanlytuyensinh(Users user)
        {
            InitializeComponent();
            foreach (Button nut in new[] { btnDangKyMoi, btnDuyet, btnTuChoi, btnChuyenLop, btnHuyDangKy })
                mauNutDesigner[nut] = Tuple.Create(nut.BackColor, nut.ForeColor);
            nguoiDung = user;
            GanSuKien();
            CanGiuaKhung();
        }

        private void GanSuKien()
        {
            this.Load += frmDangKy_Load;
            this.Resize += frmDangKy_Resize;

            btnLoc.Click += btnLoc_Click;
            btnDangKyMoi.Click += btnDangKyMoi_Click;
            btnDuyet.Click += btnDuyet_Click;
            btnTuChoi.Click += btnTuChoi_Click;
            btnChuyenLop.Click += btnChuyenLop_Click;
            btnHuyDangKy.Click += btnHuyDangKy_Click;

            cboLocLop.SelectionChangeCommitted += BoLoc_Changed;
            cboLocTrangThai.SelectionChangeCommitted += BoLoc_Changed;
            dtpTuNgay.ValueChanged += BoLoc_Changed;
            dtpDenNgay.ValueChanged += BoLoc_Changed;
            txtTim.KeyDown += txtTim_KeyDown;

            dgvDangKy.CurrentCellDirtyStateChanged += dgvDangKy_CurrentCellDirtyStateChanged;
            dgvDangKy.SelectionChanged += dgvDangKy_SelectionChanged;
            dgvDangKy.CurrentCellChanged += dgvDangKy_SelectionChanged;
            dgvDangKy.CellValueChanged += dgvDangKy_CellValueChanged;
        }

        private void dgvDangKy_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!dangNap && e.RowIndex >= 0)
                CapNhatNut();
        }

        // =====================================================================
        // 1. MỞ FORM & KIỂM TRA QUYỀN
        // =====================================================================
        private void frmDangKy_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (!CoQuyen(ThaoTac.Xem))
            {
                MessageBox.Show("Bạn không có quyền truy cập Quản lý đăng ký!",
                                "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            try
            {
                Function.Connect();
                object maNV = LayMotGiaTri(
                    "SELECT MaNV FROM NHAN_VIEN WHERE MaTK = @MaTK",
                    "@MaTK", nguoiDung == null ? (object)DBNull.Value : nguoiDung.MaTK);
                if (maNV != null && maNV != DBNull.Value)
                    maNVDangNhap = Convert.ToInt32(maNV);
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
                Close();
                return;
            }

            lbltuyensinh.Text = "Quản lý đăng ký";
            CanGiuaKhung();

            try
            {
                dangNap = true;
                NapBoLoc();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
            finally
            {
                dangNap = false;
            }

            LoadDanhSach(0);
        }

        private void frmDangKy_Resize(object sender, EventArgs e)
        {
            CanGiuaKhung();
        }

        private void CanGiuaKhung()
        {
            if (pnlKhung == null)
                return;

            const int canvasMinWidth = 1000;
            const int canvasMinHeight = 552;
            int width = Math.Max(canvasMinWidth, ClientSize.Width);
            int height = Math.Max(canvasMinHeight, ClientSize.Height);

            AutoScroll = true;
            AutoScrollMinSize = new Size(canvasMinWidth, canvasMinHeight);
            pnlKhung.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlKhung.Location = Point.Empty;
            pnlKhung.Size = new Size(width, height);
            pnlKhung.BorderStyle = BorderStyle.None;

            BoTriNoiDung(width, height);
        }

        private void BoTriNoiDung(int width, int height)
        {
            int margin = 24;
            int gap = 10;
            int rowLabelY = 74;
            int rowControlY = 100;

            lbltuyensinh.Location = new Point(margin, 20);
            lbltuyensinh.Font = new Font("Segoe UI", 19F, FontStyle.Bold);

            int x = margin;
            int lopWidth = 150;
            lblLocLop.Location = new Point(x, rowLabelY);
            cboLocLop.Location = new Point(x, rowControlY);
            cboLocLop.Size = new Size(lopWidth, 28);
            x += lopWidth + gap;

            int trangThaiWidth = 160;
            lblLocTrangThai.Location = new Point(x, rowLabelY);
            cboLocTrangThai.Location = new Point(x, rowControlY);
            cboLocTrangThai.Size = new Size(trangThaiWidth, 28);
            x += trangThaiWidth + gap;

            int dateWidth = 140;
            lblTuNgay.Location = new Point(x, rowLabelY);
            dtpTuNgay.Location = new Point(x, rowControlY);
            dtpTuNgay.Size = new Size(dateWidth, 28);
            dtpTuNgay.ShowCheckBox = true;
            x += dateWidth + gap;

            lblDenNgay.Location = new Point(x, rowLabelY);
            dtpDenNgay.Location = new Point(x, rowControlY);
            dtpDenNgay.Size = new Size(dateWidth, 28);
            dtpDenNgay.ShowCheckBox = true;
            x += dateWidth + gap;

            int buttonWidth = 86;
            int searchWidth = Math.Max(150, width - x - margin - gap - buttonWidth);
            lblTim.Location = new Point(x, rowLabelY);
            txtTim.Location = new Point(x, rowControlY);
            txtTim.Size = new Size(searchWidth, 28);
            x += searchWidth + gap;

            btnLoc.Location = new Point(x, rowControlY - 1);
            btnLoc.Size = new Size(buttonWidth, 34);

            int actionHeight = 40;
            int detailHeight = 138;
            int gridTop = 150;
            int actionTop = height - margin - actionHeight;
            int detailTop = actionTop - gap - detailHeight;
            int gridHeight = Math.Max(180, detailTop - gap - gridTop);

            dgvDangKy.Location = new Point(margin, gridTop);
            dgvDangKy.Size = new Size(width - margin * 2, gridHeight);
            dgvDangKy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDangKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDangKy.RowTemplate.Height = 32;

            grpChiTiet.Location = new Point(margin, detailTop);
            grpChiTiet.Size = new Size(width - margin * 2, detailHeight);
            grpChiTiet.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            int innerWidth = grpChiTiet.ClientSize.Width;
            int col1 = 16;
            int col2 = Math.Max(250, innerWidth / 4 - 4);
            int col3 = Math.Max(col2 + 16, innerWidth / 2 - 4);
            int col4 = Math.Max(col3 + 190, innerWidth * 3 / 4 - 4);

            lblNhanHocVien.Location = new Point(col1, 26);
            lblHocVien.Location = new Point(col1, 51);
            lblHocVien.AutoEllipsis = true;
            lblHocVien.MaximumSize = new Size(Math.Max(120, col2 - col1 - 18), 28);
            lblNhanLop.Location = new Point(col2, 26);
            lblLop.Location = new Point(col2, 51);
            lblLop.AutoEllipsis = true;
            lblLop.MaximumSize = new Size(Math.Max(100, col3 - col2 - 18), 28);
            lblNhanSiSo.Location = new Point(col3, 26);
            lblSiSo.Location = new Point(col3, 51);
            prgSiSo.Location = new Point(col3 + 76, 56);
            prgSiSo.Size = new Size(Math.Max(60, col4 - col3 - 88), 18);
            lblNhanHocPhi.Location = new Point(col4, 26);
            lblHocPhi.Location = new Point(col4, 51);

            lblNhanLyDo.Location = new Point(16, 91);
            txtLyDoTuChoi.Location = new Point(120, 86);
            txtLyDoTuChoi.Size = new Size(Math.Max(160, innerWidth - 144), 34);
            txtLyDoTuChoi.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            Button[] buttons = { btnDangKyMoi, btnDuyet, btnTuChoi, btnChuyenLop, btnHuyDangKy };
            int[] buttonWidths = { 128, 116, 123, 116, 124 };
            int buttonGap = 12;
            int totalWidth = buttonWidths.Sum() + buttonGap * (buttons.Length - 1);
            int buttonX = Math.Max(margin, (width - totalWidth) / 2);
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Location = new Point(buttonX, actionTop);
                buttons[i].Size = new Size(buttonWidths[i], actionHeight);
                buttonX += buttonWidths[i] + buttonGap;
            }
        }

        // Kiểm tra quyền theo từng thao tác trên đối tượng Đăng ký.
        private bool CoQuyen(ThaoTac thaoTac)
        {
            return nguoiDung != null &&
                   FuncPhanquyen.CoQuyen(nguoiDung, DoiTuong.DangKy, thaoTac);
        }

        private bool KiemTraQuyen(ThaoTac thaoTac)
        {
            if (nguoiDung == null ||
                !FuncPhanquyen.KiemTraQuyen(nguoiDung, DoiTuong.DangKy, thaoTac))
            {
                ThongBaoKhongQuyen();
                return false;
            }
            return true;
        }

        // Cho phép các hộp thoại con kiểm tra lại quyền ngay trước khi ghi CSDL.
        internal bool XacNhanQuyen(ThaoTac thaoTac)
        {
            return KiemTraQuyen(thaoTac);
        }

        private bool CoMaNhanVienDangNhap()
        {
            if (maNVDangNhap > 0)
                return true;

            MessageBox.Show("Tài khoản đăng nhập chưa được gắn với hồ sơ nhân viên trong cơ sở dữ liệu.",
                            "Thiếu thông tin nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        internal int MaNVDangNhap
        {
            get { return maNVDangNhap; }
        }

        private void ThongBaoKhongQuyen()
        {
            MessageBox.Show("Bạn không có quyền thực hiện thao tác này!\nChỉ Admin và Nhân viên tuyển sinh được quản lý đăng ký.",
                            "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        internal static void GanTimKiemCombo(ComboBox combo, DataTable bang, string cotTen, string cotMa,
            Action capNhat = null, bool batDauTrong = false, Action apDung = null)
        {
            var tatCa = bang.DefaultView.Cast<DataRowView>().ToArray();
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteMode = AutoCompleteMode.None;
            combo.AutoCompleteSource = AutoCompleteSource.None;
            combo.IntegralHeight = false;
            combo.MaxDropDownItems = 5;
            combo.DropDownHeight = combo.ItemHeight * 5 + 2;
            combo.DisplayMember = cotTen;
            combo.ValueMember = cotMa;
            combo.Items.AddRange(tatCa);
            if (!batDauTrong && combo.Items.Count > 0) combo.SelectedIndex = 0;

            bool dangLoc = false;
            int phienLoc = 0;

            void HienGoiY(string tuKhoa, int conTro, int doDaiVungChon)
            {
                string mau = tuKhoa.Trim();
                var ketQua = tatCa.Where(dong => Convert.ToString(dong[cotTen])
                    .IndexOf(mau, StringComparison.CurrentCultureIgnoreCase) >= 0).ToArray();

                dangLoc = true;
                try
                {
                    combo.BeginUpdate();
                    try
                    {
                        combo.SelectedIndex = -1;
                        combo.Items.Clear();
                        combo.Items.AddRange(ketQua);
                    }
                    finally { combo.EndUpdate(); }

                    combo.DroppedDown = ketQua.Length > 0;
                    if (combo.SelectedIndex != -1) combo.SelectedIndex = -1;
                    combo.Text = tuKhoa;
                    combo.SelectionStart = Math.Min(conTro, tuKhoa.Length);
                    combo.SelectionLength = Math.Min(doDaiVungChon, tuKhoa.Length - combo.SelectionStart);
                    capNhat?.Invoke();
                }
                finally { dangLoc = false; }
            }

            combo.Enter += (sender, args) =>
            {
                if (dangLoc || !batDauTrong || !combo.IsHandleCreated || combo.Text.Length != 0) return;
                int phien = ++phienLoc;
                combo.BeginInvoke((Action)(() =>
                {
                    if (!combo.IsDisposed && combo.Focused && phien == phienLoc && !combo.DroppedDown)
                        HienGoiY("", 0, 0);
                }));
            };

            combo.TextUpdate += (sender, args) =>
            {
                if (dangLoc || !combo.IsHandleCreated) return;
                string tuKhoa = combo.Text;
                int conTro = combo.SelectionStart;
                int doDaiVungChon = combo.SelectionLength;
                int phien = ++phienLoc;
                // Chờ WinForms xử lý xong phím trước khi đổi danh sách.
                combo.BeginInvoke((Action)(() =>
                {
                    if (!combo.IsDisposed && combo.Focused && phien == phienLoc)
                        HienGoiY(tuKhoa, conTro, doDaiVungChon);
                }));
            };

            combo.SelectionChangeCommitted += (sender, args) => { if (!dangLoc) ++phienLoc; };
            combo.KeyDown += (sender, args) =>
            {
                if (args.KeyCode != Keys.Enter) return;
                args.SuppressKeyPress = true;
                if (LayMaCombo(combo) == null) return;
                ++phienLoc;
                combo.DroppedDown = false;
                capNhat?.Invoke();
                apDung?.Invoke();
            };
        }

        internal static DataRowView LayDongCombo(ComboBox combo)
        {
            int index = combo.SelectedIndex;
            return index >= 0 && index < combo.Items.Count ? combo.Items[index] as DataRowView : null;
        }

        internal static object LayMaCombo(ComboBox combo)
        {
            int index = combo.SelectedIndex;
            if (index < 0 || index >= combo.Items.Count) return null;
            var dong = combo.Items[index] as DataRowView;
            if (dong == null || !string.Equals(combo.Text.Trim(), combo.GetItemText(dong).Trim(),
                StringComparison.CurrentCultureIgnoreCase))
                return null;
            return dong[combo.ValueMember];
        }

        internal static bool DaChonMuc(ComboBox combo)
        {
            return LayMaCombo(combo) != null;
        }

        private void NapBoLoc()
        {
            // ComboBox lọc Lớp
            DataTable dtLop = LayBang("SELECT 0 AS MaLop, N'Tất cả lớp' AS TenLop UNION ALL SELECT MaLop, TenLop FROM LOP_HOC ORDER BY MaLop");
            GanTimKiemCombo(cboLocLop, dtLop, "TenLop", "MaLop", apDung: () => LoadDanhSach(0));
            cboLocLop.SelectedIndex = 0;

            // ComboBox lọc Trạng thái
            DataTable dtTT = LayBang("SELECT -1 AS MaTrangThai, N'Tất cả trạng thái' AS TenTrangThai UNION ALL SELECT MaTrangThai, TenTrangThai FROM TRANG_THAI_DANG_KY ORDER BY MaTrangThai");
            GanTimKiemCombo(cboLocTrangThai, dtTT, "TenTrangThai", "MaTrangThai", apDung: () => LoadDanhSach(0));
            cboLocTrangThai.SelectedIndex = 0;
        }

        // =====================================================================
        // 2. NẠP DANH SÁCH & LỌC
        // =====================================================================
        private void LoadDanhSach(int maDKCanChon)
        {
            if (!CoQuyen(ThaoTac.Xem))
                return;

            try
            {
                dangNap = true;

                int maLop = DaChonMuc(cboLocLop) ? Convert.ToInt32(FrmQuanlytuyensinh.LayMaCombo(cboLocLop)) : 0;
                int maTT = DaChonMuc(cboLocTrangThai) ? Convert.ToInt32(FrmQuanlytuyensinh.LayMaCombo(cboLocTrangThai)) : -1;
                object tuNgay = dtpTuNgay.Checked ? (object)dtpTuNgay.Value.Date : DBNull.Value;
                object denNgay = dtpDenNgay.Checked ? (object)dtpDenNgay.Value.Date : DBNull.Value;
                string tuKhoa = txtTim.Text.Trim();

                if (dtpTuNgay.Checked && dtpDenNgay.Checked && dtpDenNgay.Value.Date < dtpTuNgay.Value.Date)
                {
                    MessageBox.Show("Đến ngày không được nhỏ hơn Từ ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                object maDKSo = DBNull.Value;
                int so;
                if (int.TryParse(tuKhoa, out so)) maDKSo = so;

                string sql =
                    "SELECT dk.MaDK, hv.HoTen, l.TenLop, dk.NgayDangKy, tt.TenTrangThai, " +
                    "       dk.MaHV, dk.MaLop, l.MaKhoa, dk.MaTrangThai, l.SiSoHienTai, l.SiSoToiDa, " +
                    "       dk.HocPhiPhaiDong, l.NgayBatDau, dk.LyDoHuy, hv.SDT " +
                    "FROM PHIEU_DANG_KY dk " +
                    "JOIN HOC_VIEN hv ON hv.MaHV = dk.MaHV " +
                    "JOIN LOP_HOC l ON l.MaLop = dk.MaLop " +
                    "JOIN TRANG_THAI_DANG_KY tt ON tt.MaTrangThai = dk.MaTrangThai " +
                    "WHERE (@MaLop = 0 OR dk.MaLop = @MaLop) " +
                    "  AND (@MaTT = -1 OR dk.MaTrangThai = @MaTT) " +
                    "  AND (@TuNgay IS NULL OR dk.NgayDangKy >= @TuNgay) " +
                    "  AND (@DenNgay IS NULL OR dk.NgayDangKy <= @DenNgay) " +
                    "  AND (@TuKhoa = N'' OR dk.MaDK = @MaDKSo OR hv.HoTen LIKE N'%' + @TuKhoa + N'%' OR hv.SDT LIKE '%' + @TuKhoa + '%' OR l.TenLop LIKE N'%' + @TuKhoa + N'%') " +
                    "ORDER BY dk.MaDK DESC";

                bangDangKy = LayBang(sql,
                    "@MaLop", maLop,
                    "@MaTT", maTT,
                    "@TuNgay", tuNgay,
                    "@DenNgay", denNgay,
                    "@TuKhoa", tuKhoa,
                    "@MaDKSo", maDKSo);

                DataColumn cotChon = new DataColumn("Chon", typeof(bool)) { DefaultValue = false };
                bangDangKy.Columns.Add(cotChon);
                cotChon.SetOrdinal(0);
                dgvDangKy.DataSource = bangDangKy;
                CauHinhLuoi();

                ChonDong(maDKCanChon > 0 ? maDKCanChon : maDKDangChon);
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
            finally
            {
                dangNap = false;
            }

            HienThiChiTiet();
            CapNhatNut();
        }

        private void CauHinhLuoi()
        {
            if (dgvDangKy.Columns.Count == 0) return;

            dgvDangKy.Columns["Chon"].HeaderText = "Chọn";
            dgvDangKy.Columns["MaDK"].HeaderText = "Mã ĐK";
            dgvDangKy.Columns["HoTen"].HeaderText = "Học viên";
            dgvDangKy.Columns["TenLop"].HeaderText = "Lớp";
            dgvDangKy.Columns["NgayDangKy"].HeaderText = "Ngày ĐK";
            dgvDangKy.Columns["TenTrangThai"].HeaderText = "Trạng thái";

            dgvDangKy.Columns["NgayDangKy"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvDangKy.Columns["Chon"].FillWeight = 60;
            dgvDangKy.Columns["MaDK"].FillWeight = 65;
            dgvDangKy.Columns["HoTen"].FillWeight = 180;
            dgvDangKy.Columns["TenLop"].FillWeight = 160;
            dgvDangKy.Columns["NgayDangKy"].FillWeight = 100;
            dgvDangKy.Columns["TenTrangThai"].FillWeight = 135;

            // Chỉ cho tích cột Chọn, các cột khác chỉ đọc
            foreach (DataGridViewColumn col in dgvDangKy.Columns)
            {
                col.ReadOnly = (col.Name != "Chon");
            }

            // Ẩn các cột phụ
            string[] cotAn = { "MaHV", "MaLop", "MaKhoa", "MaTrangThai", "SiSoHienTai", "SiSoToiDa", "HocPhiPhaiDong", "NgayBatDau", "LyDoHuy", "SDT" };
            foreach (string c in cotAn)
            {
                if (dgvDangKy.Columns.Contains(c)) dgvDangKy.Columns[c].Visible = false;
            }

            // Tô màu chữ nhẹ cho dòng Đã hủy
            foreach (DataGridViewRow r in dgvDangKy.Rows)
            {
                int tt = Convert.ToInt32(r.Cells["MaTrangThai"].Value);
                if (tt == TT_DA_HUY) r.DefaultCellStyle.ForeColor = Color.Gray;
                else if (tt == TT_DA_DONG_PHI) r.DefaultCellStyle.ForeColor = Color.FromArgb(21, 128, 61);
            }
        }

        private void ChonDong(int maDK)
        {
            if (maDK <= 0) return;
            foreach (DataGridViewRow r in dgvDangKy.Rows)
            {
                if (Convert.ToInt32(r.Cells["MaDK"].Value) == maDK)
                {
                    dgvDangKy.CurrentCell = r.Cells["MaDK"];
                    r.Selected = true;
                    return;
                }
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if ((!DaChonMuc(cboLocLop) && !string.IsNullOrWhiteSpace(cboLocLop.Text))
                || (!DaChonMuc(cboLocTrangThai) && !string.IsNullOrWhiteSpace(cboLocTrangThai.Text)))
            {
                MessageBox.Show(this, "Chọn một mục gợi ý hoặc xóa từ khóa để bỏ lọc.", "Bộ lọc");
                return;
            }
            LoadDanhSach(0);
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (dangNap) return;
            LoadDanhSach(0);
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadDanhSach(0);
            }
        }

        private void dgvDangKy_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDangKy.IsCurrentCellDirty)
                dgvDangKy.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvDangKy_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            HienThiChiTiet();
            CapNhatNut();
        }

        private DataRowView DongDangChon()
        {
            if (dgvDangKy.CurrentRow == null) return null;
            return dgvDangKy.CurrentRow.DataBoundItem as DataRowView;
        }

        // =====================================================================
        // 3. CHI TIẾT DÒNG ĐANG CHỌN & BẬT/TẮT NÚT THEO TRẠNG THÁI
        // =====================================================================
        private void HienThiChiTiet()
        {
            DataRowView dong = DongDangChon();
            if (dong == null)
            {
                maDKDangChon = 0;
                lblHocVien.Text = "---";
                lblLop.Text = "---";
                lblSiSo.Text = "0/0";
                prgSiSo.Maximum = 1;
                prgSiSo.Value = 0;
                lblHocPhi.Text = "0";
                txtLyDoTuChoi.Text = "";
                return;
            }

            maDKDangChon = Convert.ToInt32(dong["MaDK"]);
            lblHocVien.Text = Convert.ToString(dong["HoTen"]);
            lblLop.Text = Convert.ToString(dong["TenLop"]);

            int hienTai = Convert.ToInt32(dong["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(dong["SiSoToiDa"]);
            lblSiSo.Text = hienTai + "/" + toiDa;
            lblSiSo.ForeColor = (hienTai >= toiDa && toiDa > 0) ? MauDo : Color.FromArgb(17, 24, 39);

            prgSiSo.Maximum = Math.Max(1, toiDa);
            prgSiSo.Value = Math.Min(Math.Max(0, hienTai), prgSiSo.Maximum);

            decimal hocPhi = Convert.ToDecimal(dong["HocPhiPhaiDong"]);
            lblHocPhi.Text = hocPhi.ToString("#,##0");

            txtLyDoTuChoi.Text = Convert.ToString(dong["LyDoHuy"]);
        }

        private void CapNhatNut()
        {
            DataRowView dong = DongDangChon();
            int tt = (dong != null) ? Convert.ToInt32(dong["MaTrangThai"]) : -1;

            bool choDuyet = (tt == TT_CHO_DUYET);
            bool daDuyetHoacDongPhi = (tt == TT_DA_DUYET || tt == TT_DA_DONG_PHI);

            // Nếu người dùng tích nhiều dòng ở cột Chọn thì vẫn cho bấm Duyệt
            bool coDongTich = LayDanhSachMaDKDuocTich().Count > 0;

            bool coQuyenThem = CoQuyen(ThaoTac.Them);
            bool coQuyenXem = CoQuyen(ThaoTac.Xem);
            bool coQuyenSua = CoQuyen(ThaoTac.Sua);
            bool coQuyenXoa = CoQuyen(ThaoTac.Xoa);

            DatNut(btnDangKyMoi, coQuyenThem, MauXanhDuong);
            DatNut(btnDuyet, coQuyenSua && (choDuyet || coDongTich), MauXanhLa);
            DatNut(btnTuChoi, coQuyenXoa && choDuyet, MauCam);
            DatNut(btnChuyenLop, coQuyenSua && daDuyetHoacDongPhi, MauXanhDam);
            DatNut(btnHuyDangKy, coQuyenXoa && daDuyetHoacDongPhi, MauDo);

            txtLyDoTuChoi.ReadOnly = !(coQuyenXoa && choDuyet);
            txtLyDoTuChoi.BackColor = (coQuyenXoa && choDuyet) ? Color.White : Color.FromArgb(243, 244, 246);
        }

        private void DatNut(Button nut, bool bat, Color mauBat)
        {
            nut.Enabled = bat;
            Tuple<Color, Color> mau;
            bool coMau = mauNutDesigner.TryGetValue(nut, out mau);
            nut.BackColor = bat ? (coMau ? mau.Item1 : mauBat) : MauTat;
            nut.ForeColor = bat ? (coMau ? mau.Item2 : Color.White) : MauChuTat;
        }

        private List<int> LayDanhSachMaDKDuocTich()
        {
            List<int> ds = new List<int>();
            if (dgvDangKy.Rows.Count == 0 || !dgvDangKy.Columns.Contains("Chon")) return ds;
            foreach (DataGridViewRow r in dgvDangKy.Rows)
            {
                if (Convert.ToInt32(r.Cells["MaTrangThai"].Value) == TT_CHO_DUYET && r.Cells["Chon"].Value is bool daChon && daChon)
                {
                    ds.Add(Convert.ToInt32(r.Cells["MaDK"].Value));
                }
            }
            return ds;
        }

        // =====================================================================
        // 4. NGHIỆP VỤ 1: ĐĂNG KÝ MỚI (mở hộp thoại nhỏ)
        // =====================================================================
        private void btnDangKyMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Them)) return;

            using (DlgDangKyMoi dlg = new DlgDangKyMoi(this))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSach(dlg.MaDKMoi);
                }
            }
        }

        // =====================================================================
        // 5. NGHIỆP VỤ 2: DUYỆT ĐĂNG KÝ (Transaction + kiểm tra QT1 sĩ số)
        // =====================================================================
        private void btnDuyet_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Sua)) return;
            if (!CoMaNhanVienDangNhap()) return;

            List<int> dsMaDK = LayDanhSachMaDKDuocTich();
            if (dsMaDK.Count == 0)
            {
                if (maDKDangChon == 0)
                {
                    MessageBox.Show("Bạn chưa chọn phiếu đăng ký nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dsMaDK.Add(maDKDangChon);
            }

            if (MessageBox.Show("Xác nhận duyệt " + dsMaDK.Count + " phiếu đăng ký đã chọn?",
                                "Xác nhận duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int thanhCong = 0;
            List<string> loiList = new List<string>();
            int maDKCuoi = maDKDangChon;

            foreach (int maDK in dsMaDK)
            {
                using (DbTransaction tran = Function.Conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Khóa dòng phiếu đăng ký và kiểm tra trạng thái phải là Chờ duyệt (0)
                        DataTable dtDK = LayBangTran(tran,
                            "SELECT dk.MaLop, dk.MaTrangThai, l.TenLop, l.SiSoHienTai, l.SiSoToiDa, l.TinhTrang " +
                            "FROM PHIEU_DANG_KY dk WITH (UPDLOCK, ROWLOCK) " +
                            "JOIN LOP_HOC l WITH (UPDLOCK, ROWLOCK) ON l.MaLop = dk.MaLop " +
                            "WHERE dk.MaDK = @MaDK", "@MaDK", maDK);

                        if (dtDK.Rows.Count == 0)
                        {
                            loiList.Add("Phiếu #" + maDK + ": không tồn tại.");
                            tran.Rollback();
                            continue;
                        }

                        DataRow r = dtDK.Rows[0];
                        int tt = Convert.ToInt32(r["MaTrangThai"]);
                        int maLop = Convert.ToInt32(r["MaLop"]);
                        string tenLop = Convert.ToString(r["TenLop"]);
                        int siSo = Convert.ToInt32(r["SiSoHienTai"]);
                        int toiDa = Convert.ToInt32(r["SiSoToiDa"]);
                        string tinhTrangLop = Convert.ToString(r["TinhTrang"]);

                        if (tt != TT_CHO_DUYET)
                        {
                            loiList.Add("Phiếu #" + maDK + ": không ở trạng thái Chờ duyệt.");
                            tran.Rollback();
                            continue;
                        }
                        if (tinhTrangLop != "Đang tuyển sinh")
                        {
                            loiList.Add("Phiếu #" + maDK + ": lớp " + tenLop + " không còn tuyển sinh (" + tinhTrangLop + ").");
                            tran.Rollback();
                            continue;
                        }
                        // QUY TẮC 1: Không vượt sĩ số tối đa
                        if (siSo >= toiDa)
                        {
                            loiList.Add("Phiếu #" + maDK + ": lớp " + tenLop + " đã đủ sĩ số tối đa (" + siSo + "/" + toiDa + ")!");
                            tran.Rollback();
                            continue;
                        }

                        // 2. Cập nhật trạng thái sang Đã duyệt (1) và gán nhân viên duyệt
                        int soPhieu = ChayLenhTran(tran,
                            "UPDATE PHIEU_DANG_KY SET MaTrangThai = @TT, NgayDuyet = CAST(GETDATE() AS DATE), MaNV = @MaNV " +
                            "WHERE MaDK = @MaDK AND MaTrangThai = 0",
                            "@TT", TT_DA_DUYET,
                            "@MaNV", maNVDangNhap,
                            "@MaDK", maDK);

                        // 3. Tăng sĩ số hiện tại của lớp lên 1
                        int soLop = ChayLenhTran(tran,
                            "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLop AND SiSoHienTai < SiSoToiDa",
                            "@MaLop", maLop);

                        if (soPhieu == 0 || soLop == 0)
                            throw new InvalidOperationException("Không thể cập nhật đồng thời phiếu và sĩ số.");
                        tran.Commit();
                        thanhCong++;
                        maDKCuoi = maDK;
                    }
                    catch (Exception ex)
                    {
                        try { tran.Rollback(); } catch { }
                        loiList.Add("Phiếu #" + maDK + ": " + ex.Message);
                    }
                }
            }

            LoadDanhSach(maDKCuoi);

            string tb = "Đã duyệt thành công " + thanhCong + "/" + dsMaDK.Count + " phiếu.";
            if (loiList.Count > 0) tb += "\n\nChi tiết không duyệt được:\n- " + string.Join("\n- ", loiList);
            MessageBox.Show(tb, "Kết quả duyệt", MessageBoxButtons.OK,
                            loiList.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        // =====================================================================
        // 6. NGHIỆP VỤ 3: TỪ CHỐI ĐĂNG KÝ (chỉ khi Chờ duyệt)
        // =====================================================================
        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Xoa)) return;
            if (!CoMaNhanVienDangNhap()) return;

            DataRowView dong = DongDangChon();
            if (dong == null) return;
            if (Convert.ToInt32(dong["MaTrangThai"]) != TT_CHO_DUYET)
            {
                MessageBox.Show("Chỉ được từ chối phiếu ở trạng thái Chờ duyệt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = txtLyDoTuChoi.Text.Trim();
            if (lyDo == "")
            {
                MessageBox.Show("Vui lòng nhập Lý do từ chối trước khi bấm Từ chối!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDoTuChoi.Focus();
                return;
            }

            if (MessageBox.Show("Xác nhận từ chối phiếu đăng ký #" + maDKDangChon + " của học viên " + dong["HoTen"] + "?",
                                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // CK_PHIEU_DANG_KY_Huy yêu cầu MaTrangThai = 3 phải đi kèm NgayHuy NOT NULL.
                // Vì phiếu đang Chờ duyệt (chưa cộng sĩ số), nên không giảm SiSoHienTai.
                int soPhieu = ChayLenh(
                    "UPDATE PHIEU_DANG_KY SET MaTrangThai = @TT, LyDoHuy = @LyDo, NgayHuy = CAST(GETDATE() AS DATE), MaNV = @MaNV " +
                    "WHERE MaDK = @MaDK AND MaTrangThai = 0",
                    "@TT", TT_DA_HUY,
                    "@LyDo", "Từ chối: " + lyDo,
                    "@MaNV", maNVDangNhap,
                    "@MaDK", maDKDangChon);

                if (soPhieu == 0)
                {
                    MessageBox.Show("Phiếu đã thay đổi trạng thái. Danh sách sẽ được tải lại.");
                    LoadDanhSach(maDKDangChon);
                    return;
                }

                MessageBox.Show("Đã từ chối phiếu đăng ký #" + maDKDangChon + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach(maDKDangChon);
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // =====================================================================
        // 7. NGHIỆP VỤ 4: CHUYỂN LỚP (QT3: Transaction giảm lớp cũ, tăng lớp mới)
        // =====================================================================
        private void btnChuyenLop_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Sua)) return;

            DataRowView dong = DongDangChon();
            if (dong == null) return;

            int tt = Convert.ToInt32(dong["MaTrangThai"]);
            if (tt != TT_DA_DUYET && tt != TT_DA_DONG_PHI)
            {
                MessageBox.Show("Chỉ được chuyển lớp cho phiếu ở trạng thái Đã duyệt hoặc Đã đóng học phí!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (DlgChuyenLop dlg = new DlgChuyenLop(this, dong))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSach(maDKDangChon);
                }
            }
        }

        // =====================================================================
        // 8. NGHIỆP VỤ 5: HỦY ĐĂNG KÝ & HOÀN PHÍ (QT4: Transaction)
        // =====================================================================
        private void btnHuyDangKy_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen(ThaoTac.Xoa)) return;
            if (!CoMaNhanVienDangNhap()) return;

            DataRowView dong = DongDangChon();
            if (dong == null) return;

            int tt = Convert.ToInt32(dong["MaTrangThai"]);
            if (tt != TT_DA_DUYET && tt != TT_DA_DONG_PHI)
            {
                MessageBox.Show("Chỉ được hủy đăng ký cho phiếu ở trạng thái Đã duyệt hoặc Đã đóng học phí!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (DlgHuyDangKy dlg = new DlgHuyDangKy(this, dong))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadDanhSach(maDKDangChon);
                }
            }
        }

        // =====================================================================
        // 9. HÀM HỖ TRỢ TRUY CẬP CSDL (dùng chung cho form & 3 hộp thoại nhỏ)
        // =====================================================================
        internal void BaoLoi(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal DbCommand TaoLenh(string sql, DbTransaction tran, params object[] thamSo)
        {
            DbCommand cmd = Function.Conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = sql;
            for (int i = 0; i + 1 < thamSo.Length; i += 2)
            {
                DbParameter p = cmd.CreateParameter();
                p.ParameterName = Convert.ToString(thamSo[i]);
                p.Value = thamSo[i + 1] ?? DBNull.Value;
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        internal DataTable LayBang(string sql, params object[] thamSo)
        {
            return LayBangTran(null, sql, thamSo);
        }

        internal DataTable LayBangTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            using (DbDataReader dr = cmd.ExecuteReader())
            {
                DataTable bang = new DataTable();
                bang.Load(dr);
                return bang;
            }
        }

        internal object LayMotGiaTri(string sql, params object[] thamSo)
        {
            return LayMotGiaTriTran(null, sql, thamSo);
        }

        internal object LayMotGiaTriTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            {
                return cmd.ExecuteScalar();
            }
        }

        internal int ChayLenh(string sql, params object[] thamSo)
        {
            return ChayLenhTran(null, sql, thamSo);
        }

        internal int ChayLenhTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        private void FrmQuanlytuyensinh_Load(object sender, EventArgs e)
        {

        }
    }

    // =========================================================================
    // HỘP THOẠI NHỎ 1: ĐĂNG KÝ MỚI
    // =========================================================================
    internal class DlgDangKyMoi : Form
    {
        private readonly FrmQuanlytuyensinh parent;
        private ComboBox cboHocVien;
        private ComboBox cboLopHoc;
        private Label lblSiSo;
        private Label lblHocPhi;
        private Button btnLuu;
        private Button btnHuy;

        private DataTable dtLop;
        private decimal hocPhiHienTai = 0;
        public int MaDKMoi { get; private set; }

        public DlgDangKyMoi(FrmQuanlytuyensinh parentForm)
        {
            parent = parentForm;
            BuildUI();
            NapDuLieu();
        }

        private void BuildUI()
        {
            this.Text = "Đăng ký lớp học mới";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(470, 260);
            this.Font = new Font("Segoe UI", 10F);

            Label l1 = new Label { Text = "Học viên:", Location = new Point(20, 24), AutoSize = true };
            cboHocVien = new ComboBox { Location = new Point(130, 20), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };

            Label l2 = new Label { Text = "Lớp đăng ký:", Location = new Point(20, 66), AutoSize = true };
            cboLopHoc = new ComboBox { Location = new Point(130, 62), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLopHoc.SelectedIndexChanged += cboLopHoc_SelectedIndexChanged;

            Label l3 = new Label { Text = "Sĩ số lớp:", Location = new Point(20, 108), AutoSize = true };
            lblSiSo = new Label { Text = "---", Location = new Point(130, 108), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            Label l4 = new Label { Text = "Học phí áp dụng:", Location = new Point(20, 144), AutoSize = true };
            lblHocPhi = new Label { Text = "0 VNĐ", Location = new Point(130, 144), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74) };

            btnLuu = new Button
            {
                Text = "Tạo phiếu đăng ký",
                Location = new Point(185, 198),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += btnLuu_Click;

            btnHuy = new Button
            {
                Text = "Hủy",
                Location = new Point(355, 198),
                Size = new Size(90, 38),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { l1, cboHocVien, l2, cboLopHoc, l3, lblSiSo, l4, lblHocPhi, btnLuu, btnHuy });
            this.CancelButton = btnHuy;
        }

        private void NapDuLieu()
        {
            DataTable dtHV = parent.LayBang(
                "SELECT MaHV, CAST(MaHV AS nvarchar(10)) + N' - ' + HoTen + N' (' + SDT + N')' AS HienThi " +
                "FROM HOC_VIEN ORDER BY HoTen");
            FrmQuanlytuyensinh.GanTimKiemCombo(cboHocVien, dtHV, "HienThi", "MaHV", batDauTrong: true);

            dtLop = parent.LayBang(
                "SELECT l.MaLop, l.TenLop + N' (' + CAST(l.SiSoHienTai AS varchar(10)) + '/' + CAST(l.SiSoToiDa AS varchar(10)) + N')' AS HienThi, " +
                "       l.MaKhoa, l.SiSoHienTai, l.SiSoToiDa, " +
                "       ISNULL((SELECT TOP 1 SoTien FROM MUC_HOC_PHI m WHERE m.MaKhoa = l.MaKhoa AND m.NgayApDung <= CAST(GETDATE() AS DATE) " +
                "               AND (m.NgayHetHan IS NULL OR m.NgayHetHan >= CAST(GETDATE() AS DATE)) ORDER BY m.NgayApDung DESC), 0) AS HocPhi " +
                "FROM LOP_HOC l " +
                "WHERE l.TinhTrang = N'Đang tuyển sinh' " +
                "ORDER BY l.TenLop");
            FrmQuanlytuyensinh.GanTimKiemCombo(cboLopHoc, dtLop, "HienThi", "MaLop", CapNhatThongTinLop, batDauTrong: true);

            if (dtLop.Rows.Count > 0) CapNhatThongTinLop();
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinLop();
        }

        private void CapNhatThongTinLop()
        {
            DataRowView r = FrmQuanlytuyensinh.LayDongCombo(cboLopHoc);
            if (r == null)
            {
                hocPhiHienTai = 0;
                lblSiSo.Text = "—";
                lblHocPhi.Text = "—";
                return;
            }

            int hienTai = Convert.ToInt32(r["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(r["SiSoToiDa"]);
            hocPhiHienTai = Convert.ToDecimal(r["HocPhi"]);

            lblSiSo.Text = hienTai + " / " + toiDa + (hienTai >= toiDa ? " (ĐÃ ĐỦ SĨ SỐ)" : " (Còn " + (toiDa - hienTai) + " chỗ)");
            lblSiSo.ForeColor = (hienTai >= toiDa) ? Color.Red : Color.FromArgb(17, 24, 39);
            lblHocPhi.Text = hocPhiHienTai.ToString("#,##0") + " VNĐ";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!parent.XacNhanQuyen(ThaoTac.Them)) return;
            if (!FrmQuanlytuyensinh.DaChonMuc(cboHocVien))
            {
                MessageBox.Show("Vui lòng chọn học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!FrmQuanlytuyensinh.DaChonMuc(cboLopHoc))
            {
                MessageBox.Show("Không có lớp đang tuyển sinh để đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rLop = FrmQuanlytuyensinh.LayDongCombo(cboLopHoc);
            int maHV = Convert.ToInt32(FrmQuanlytuyensinh.LayMaCombo(cboHocVien));
            int maLop = Convert.ToInt32(FrmQuanlytuyensinh.LayMaCombo(cboLopHoc));
            int hienTai = Convert.ToInt32(rLop["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(rLop["SiSoToiDa"]);

            if (hienTai >= toiDa)
            {
                MessageBox.Show("Lớp này đã đủ sĩ số tối đa, không thể đăng ký thêm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (hocPhiHienTai <= 0)
            {
                MessageBox.Show("Khóa học của lớp này chưa thiết lập Mức học phí hiệu lực!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object moi = parent.LayMotGiaTri(
                    "INSERT INTO PHIEU_DANG_KY (MaHV, MaLop, MaNV, MaTrangThai, NgayDangKy, HocPhiPhaiDong) " +
                    "OUTPUT INSERTED.MaDK " +
                    "SELECT @MaHV, l.MaLop, @MaNV, 0, CAST(GETDATE() AS DATE), @HocPhi " +
                    "FROM LOP_HOC l WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE l.MaLop = @MaLop AND l.TinhTrang = N'Đang tuyển sinh' AND l.SiSoHienTai < l.SiSoToiDa " +
                    "AND NOT EXISTS (SELECT 1 FROM PHIEU_DANG_KY WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE MaHV = @MaHV AND MaLop = @MaLop AND MaTrangThai IN (0, 1, 2));",
                    "@MaHV", maHV, "@MaLop", maLop,
                    "@MaNV", parent.MaNVDangNhap > 0 ? (object)parent.MaNVDangNhap : DBNull.Value,
                    "@HocPhi", hocPhiHienTai);
                if (moi == null || moi == DBNull.Value)
                {
                    MessageBox.Show("Lớp đã đầy, đã ngừng tuyển sinh hoặc học viên đã có phiếu còn hiệu lực.");
                    return;
                }

                MaDKMoi = Convert.ToInt32(moi);
                MessageBox.Show("Đã tạo phiếu đăng ký #" + MaDKMoi + " (Trạng thái: Chờ duyệt)!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                parent.BaoLoi(ex);
            }
        }
    }

    // =========================================================================
    // HỘP THOẠI NHỎ 2: CHUYỂN LỚP (QT3 – SqlTransaction giảm cũ, tăng mới)
    // =========================================================================
    internal class DlgChuyenLop : Form
    {
        private readonly FrmQuanlytuyensinh parent;
        private readonly int maDK;
        private readonly int maLopCu;
        private readonly int maKhoa;
        private readonly string tenHV;
        private readonly string tenLopCu;

        private ComboBox cboLopMoi;
        private NumericUpDown numBuoiCuoi;
        private TextBox txtLyDo;
        private Label lblTrangThaiLopMoi;
        private Button btnXacNhan;

        public DlgChuyenLop(FrmQuanlytuyensinh parentForm, DataRowView dong)
        {
            parent = parentForm;
            maDK = Convert.ToInt32(dong["MaDK"]);
            maLopCu = Convert.ToInt32(dong["MaLop"]);
            maKhoa = Convert.ToInt32(dong["MaKhoa"]);
            tenHV = Convert.ToString(dong["HoTen"]);
            tenLopCu = Convert.ToString(dong["TenLop"]);

            BuildUI();
            NapDuLieu();
        }

        private void BuildUI()
        {
            this.Text = "Chuyển lớp học – Phiếu #" + maDK;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(500, 310);
            this.Font = new Font("Segoe UI", 10F);

            Label lblInfo = new Label
            {
                Text = "Học viên: " + tenHV + "  |  Lớp hiện tại: " + tenLopCu,
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            Label l1 = new Label { Text = "Chuyển sang lớp:", Location = new Point(20, 56), AutoSize = true };
            cboLopMoi = new ComboBox { Location = new Point(150, 52), Size = new Size(325, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLopMoi.SelectedIndexChanged += (s, e) => CapNhatTrangThaiLopMoi();

            lblTrangThaiLopMoi = new Label { Text = "Lớp đích phải cùng khóa học và cùng trạng thái.", Location = new Point(150, 86), AutoSize = true, ForeColor = Color.FromArgb(75, 85, 99) };

            Label l2 = new Label { Text = "Buổi cuối lớp cũ:", Location = new Point(20, 120), AutoSize = true };
            numBuoiCuoi = new NumericUpDown { Location = new Point(150, 116), Size = new Size(100, 27), Minimum = 0, Maximum = int.MaxValue };

            Label l3 = new Label { Text = "Lý do chuyển:", Location = new Point(20, 158), AutoSize = true };
            txtLyDo = new TextBox { Location = new Point(150, 154), Size = new Size(325, 68), Multiline = true, MaxLength = 255 };

            btnXacNhan = new Button
            {
                Text = "Xác nhận chuyển lớp",
                Location = new Point(205, 246),
                Size = new Size(170, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += btnXacNhan_Click;

            Button btnHuy = new Button { Text = "Hủy", Location = new Point(385, 246), Size = new Size(90, 38), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblInfo, l1, cboLopMoi, lblTrangThaiLopMoi, l2, numBuoiCuoi, l3, txtLyDo, btnXacNhan, btnHuy });
            this.CancelButton = btnHuy;
        }

        private void NapDuLieu()
        {
            // Lấy các lớp CÙNG KHÓA HỌC, khác lớp hiện tại, chưa kết thúc
            DataTable dt = parent.LayBang(
                "SELECT MaLop, TenLop + N' (' + CAST(SiSoHienTai AS varchar(10)) + '/' + CAST(SiSoToiDa AS varchar(10)) + N' - ' + TinhTrang + N')' AS HienThi, " +
                "       SiSoHienTai, SiSoToiDa " +
                "FROM LOP_HOC " +
                "WHERE MaKhoa = @MaKhoa AND MaLop <> @MaLopCu AND TinhTrang IN (N'Đang tuyển sinh', N'Đang diễn ra') AND TinhTrang = (SELECT TinhTrang FROM LOP_HOC WHERE MaLop = @MaLopCu) " +
                "ORDER BY TenLop",
                "@MaKhoa", maKhoa, "@MaLopCu", maLopCu);

            FrmQuanlytuyensinh.GanTimKiemCombo(cboLopMoi, dt, "HienThi", "MaLop", CapNhatTrangThaiLopMoi);

            // Tự gợi ý BuoiCuoiCung dựa vào buổi lớn nhất học viên đã điểm danh ở lớp cũ
            object buoiMax = parent.LayMotGiaTri(
                "SELECT ISNULL(MAX(lh.BuoiSo), 0) FROM PHIEU_DIEM_DANH dd " +
                "JOIN LICH_HOC lh ON lh.MaLichHoc = dd.MaLichHoc " +
                "WHERE dd.MaDK = @MaDK AND lh.MaLop = @MaLopCu",
                "@MaDK", maDK, "@MaLopCu", maLopCu);
            numBuoiCuoi.Value = Convert.ToDecimal(buoiMax ?? 0);

            CapNhatTrangThaiLopMoi();
        }

        private void CapNhatTrangThaiLopMoi()
        {
            DataRowView r = FrmQuanlytuyensinh.LayDongCombo(cboLopMoi);
            if (r == null)
            {
                lblTrangThaiLopMoi.Text = "Không có lớp khác cùng khóa học và cùng trạng thái.";
                lblTrangThaiLopMoi.ForeColor = Color.Red;
                btnXacNhan.Enabled = false;
                return;
            }
            int hienTai = Convert.ToInt32(r["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(r["SiSoToiDa"]);
            if (hienTai >= toiDa)
            {
                lblTrangThaiLopMoi.Text = "Sĩ số " + hienTai + "/" + toiDa + ". Lớp đã đủ sĩ số tối đa, không thể chuyển!";
                lblTrangThaiLopMoi.ForeColor = Color.Red;
                btnXacNhan.Enabled = false;
            }
            else
            {
                lblTrangThaiLopMoi.Text = "Lớp mới còn " + (toiDa - hienTai) + " chỗ trống, đủ điều kiện chuyển lớp.";
                lblTrangThaiLopMoi.ForeColor = Color.FromArgb(22, 163, 74);
                btnXacNhan.Enabled = true;
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!parent.XacNhanQuyen(ThaoTac.Sua)) return;
            if (!FrmQuanlytuyensinh.DaChonMuc(cboLopMoi)) return;
            int maLopMoi = Convert.ToInt32(FrmQuanlytuyensinh.LayMaCombo(cboLopMoi));
            int buoiCuoi = (int)numBuoiCuoi.Value;
            string lyDo = txtLyDo.Text.Trim();

            if (lyDo == "")
            {
                MessageBox.Show("Vui lòng nhập lý do chuyển lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus();
                return;
            }

            // QUY TẮC 3: Thực hiện đồng bộ trong cùng 1 Transaction
            using (DbTransaction tran = Function.Conn.BeginTransaction())
            {
                try
                {
                    // 1. Kiểm tra lại sĩ số lớp mới (khóa dòng tránh tranh chấp)
                    DataTable dtMoi = parent.LayBangTran(tran,
                        "SELECT SiSoHienTai, SiSoToiDa, MaKhoa FROM LOP_HOC WITH (UPDLOCK, ROWLOCK) WHERE MaLop = @MaLopMoi AND TinhTrang IN (N'Đang tuyển sinh', N'Đang diễn ra') AND TinhTrang = (SELECT TinhTrang FROM LOP_HOC WITH (UPDLOCK, ROWLOCK) WHERE MaLop = @MaLopCu)",
                        "@MaLopMoi", maLopMoi, "@MaLopCu", maLopCu);

                    if (dtMoi.Rows.Count == 0 || Convert.ToInt32(dtMoi.Rows[0]["MaKhoa"]) != maKhoa)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lớp đích phải cùng khóa học và cùng trạng thái đang tuyển sinh hoặc đang diễn ra. Hãy kiểm tra lại trạng thái hai lớp.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToInt32(dtMoi.Rows[0]["SiSoHienTai"]) >= Convert.ToInt32(dtMoi.Rows[0]["SiSoToiDa"]))
                    {
                        tran.Rollback();
                        MessageBox.Show("Lớp mới đã đủ sĩ số tối đa, không thể chuyển!", "Lỗi sĩ số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. Giảm sĩ số lớp cũ đi 1
                    int rCu = parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLop = @MaLopCu AND SiSoHienTai > 0",
                        "@MaLopCu", maLopCu);

                    // 3. Tăng sĩ số lớp mới lên 1
                    int rMoi = parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLopMoi AND SiSoHienTai < SiSoToiDa",
                        "@MaLopMoi", maLopMoi);

                    if (rCu == 0 || rMoi == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("Không thể cập nhật sĩ số 2 lớp nhất quán. Giao dịch đã được hoàn tác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int soPhieu = parent.ChayLenhTran(tran,
                        "UPDATE dk SET MaLop = @MaLopMoi FROM PHIEU_DANG_KY dk " +
                        "WHERE dk.MaDK = @MaDK AND dk.MaLop = @MaLopCu AND dk.MaTrangThai IN (1, 2) " +
                        "AND NOT EXISTS (SELECT 1 FROM PHIEU_DANG_KY p WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE p.MaHV = dk.MaHV AND p.MaLop = @MaLopMoi AND p.MaTrangThai IN (0, 1, 2));",
                        "@MaLopMoi", maLopMoi, "@MaLopCu", maLopCu, "@MaDK", maDK);
                    if (soPhieu == 0)
                        throw new InvalidOperationException("Phiếu đã thay đổi hoặc học viên đã có đăng ký ở lớp đích.");
                    // 5. Ghi nhận lịch sử chuyển lớp
                    parent.ChayLenhTran(tran,
                        "INSERT INTO LICH_SU_CHUYEN_LOP (MaDK, MaLopCu, MaLopMoi, BuoiCuoiCung, NgayChuyen, LyDo) " +
                        "VALUES (@MaDK, @MaLopCu, @MaLopMoi, @BuoiCuoi, CAST(GETDATE() AS DATE), @LyDo)",
                        "@MaDK", maDK, "@MaLopCu", maLopCu, "@MaLopMoi", maLopMoi, "@BuoiCuoi", buoiCuoi, "@LyDo", lyDo);

                    tran.Commit();
                    MessageBox.Show("Chuyển lớp thành công! Sĩ số lớp cũ đã giảm 1 và lớp mới đã tăng 1.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    parent.BaoLoi(ex);
                }
            }
        }
    }

    // =========================================================================
    // HỘP THOẠI NHỎ 3: HỦY ĐĂNG KÝ & HOÀN PHÍ (QT4 – Transaction)
    // =========================================================================
    internal class DlgHuyDangKy : Form
    {
        private readonly FrmQuanlytuyensinh parent;
        private readonly int maDK;
        private readonly int maLop;
        private readonly int maTrangThai;
        private readonly string tenHV;
        private readonly string tenLop;
        private readonly decimal hocPhi;
        private readonly DateTime ngayBatDau;

        private decimal soTienDaThu;
        private decimal soTienHoan = 0;
        private int tyLeHoan = 0;

        private ComboBox cboHinhThucHoan;
        private TextBox txtLyDo;

        public DlgHuyDangKy(FrmQuanlytuyensinh parentForm, DataRowView dong)
        {
            parent = parentForm;
            maDK = Convert.ToInt32(dong["MaDK"]);
            maLop = Convert.ToInt32(dong["MaLop"]);
            maTrangThai = Convert.ToInt32(dong["MaTrangThai"]);
            tenHV = Convert.ToString(dong["HoTen"]);
            tenLop = Convert.ToString(dong["TenLop"]);
            hocPhi = Convert.ToDecimal(dong["HocPhiPhaiDong"]);
            ngayBatDau = Convert.ToDateTime(dong["NgayBatDau"]).Date;

            TinhHoanPhi();
            BuildUI();
        }

        // Quy tắc hoàn phí (QT4 trong tài liệu nhóm):
        // - Chưa đóng học phí (MaTrangThai = 1): không hoàn tiền (0%)
        // - Đã đóng học phí (MaTrangThai = 2):
        //   + Hủy trước ngày khai giảng: Hoàn 100%
        //   + Hủy trong 14 ngày đầu kể từ ngày khai giảng: Hoàn 50%
        //   + Hủy từ ngày thứ 15 trở đi: Hoàn 0%
        private void TinhHoanPhi()
        {
            if (maTrangThai != 2)
            {
                tyLeHoan = 0;
                soTienHoan = 0;
                return;
            }

            // Lấy số tiền thực đã thu (nếu có phiếu Thu trong PHIEU_THANH_TOAN thì ưu tiên dùng số đó)
            object daThuObj = parent.LayMotGiaTri(
                "SELECT TOP 1 SoTien FROM PHIEU_THANH_TOAN WHERE MaDK = @MaDK AND LoaiPhieu = N'Thu'",
                "@MaDK", maDK);
            soTienDaThu = (daThuObj != null && daThuObj != DBNull.Value) ? Convert.ToDecimal(daThuObj) : 0m;

            DateTime homNay = DateTime.Today;
            if (homNay < ngayBatDau)
                tyLeHoan = 100;
            else if ((homNay - ngayBatDau).Days <= 14)
                tyLeHoan = 50;
            else
                tyLeHoan = 0;

            soTienHoan = Math.Round(soTienDaThu * tyLeHoan / 100m, 0);
        }

        private void BuildUI()
        {
            this.Text = "Hủy đăng ký & Hoàn phí – Phiếu #" + maDK;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(510, 355);
            this.Font = new Font("Segoe UI", 10F);

            Label lblInfo = new Label
            {
                Text = "Học viên: " + tenHV + "  |  Lớp: " + tenLop,
                Location = new Point(20, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            Label lblQuyTac = new Label
            {
                Text = "Quy tắc hoàn phí (áp dụng khi Đã đóng học phí):\n" +
                       "• Trước khai giảng (" + ngayBatDau.ToString("dd/MM/yyyy") + "): Hoàn 100%\n" +
                       "• Trong 14 ngày đầu từ ngày khai giảng: Hoàn 50%  |  Từ ngày 15 trở đi: 0%",
                Location = new Point(20, 44),
                AutoSize = true,
                ForeColor = Color.FromArgb(75, 85, 99),
                Font = new Font("Segoe UI", 9F)
            };

            Label lblKetQua = new Label
            {
                Text = "Tỷ lệ hoàn: " + tyLeHoan + "%   |   Số tiền hoàn dự kiến: " + soTienHoan.ToString("#,##0") + " VNĐ",
                Location = new Point(20, 112),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = (soTienHoan > 0) ? Color.FromArgb(22, 163, 74) : Color.FromArgb(180, 83, 9)
            };

            Label lHT = new Label { Text = "Hình thức hoàn:", Location = new Point(20, 152), AutoSize = true };
            cboHinhThucHoan = new ComboBox { Location = new Point(150, 148), Size = new Size(200, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboHinhThucHoan.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            cboHinhThucHoan.SelectedIndex = 0;
            cboHinhThucHoan.Enabled = (soTienHoan > 0);

            Label lLyDo = new Label { Text = "Lý do hủy (*):", Location = new Point(20, 192), AutoSize = true };
            txtLyDo = new TextBox { Location = new Point(150, 188), Size = new Size(335, 72), Multiline = true, MaxLength = 255 };

            Button btnXacNhan = new Button
            {
                Text = "Xác nhận hủy đăng ký",
                Location = new Point(215, 286),
                Size = new Size(170, 38),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += btnXacNhan_Click;

            Button btnBoQua = new Button { Text = "Đóng", Location = new Point(395, 286), Size = new Size(90, 38), DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblInfo, lblQuyTac, lblKetQua, lHT, cboHinhThucHoan, lLyDo, txtLyDo, btnXacNhan, btnBoQua });
            this.CancelButton = btnBoQua;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!parent.XacNhanQuyen(ThaoTac.Xoa)) return;
            string lyDo = txtLyDo.Text.Trim();
            if (lyDo == "")
            {
                MessageBox.Show("Vui lòng nhập lý do hủy đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus();
                return;
            }

            if (maTrangThai == 2 && soTienDaThu <= 0)
            {
                MessageBox.Show("Phiếu đã đóng học phí nhưng thiếu phiếu thu. Hãy đối soát trước khi hủy.");
                return;
            }

            if (MessageBox.Show("Xác nhận hủy phiếu đăng ký #" + maDK + " và giảm sĩ số lớp " + tenLop + "?",
                                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (DbTransaction tran = Function.Conn.BeginTransaction())
            {
                try
                {
                    // 1. Đổi trạng thái phiếu sang Đã hủy đăng ký (3) kèm NgayHuy & LyDoHuy
                    int kq = parent.ChayLenhTran(tran,
                        "UPDATE PHIEU_DANG_KY SET MaTrangThai = 3, LyDoHuy = @LyDo, NgayHuy = CAST(GETDATE() AS DATE) " +
                        "WHERE MaDK = @MaDK AND MaLop = @MaLop AND MaTrangThai = @TrangThai",
                        "@LyDo", lyDo, "@MaDK", maDK, "@MaLop", maLop, "@TrangThai", maTrangThai);

                    if (kq == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("Phiếu đăng ký không ở trạng thái hợp lệ để hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. Giảm sĩ số hiện tại của lớp đi 1
                    int soLop = parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLop = @MaLop AND SiSoHienTai > 0",
                        "@MaLop", maLop);

                    if (soLop == 0)
                        throw new InvalidOperationException("Không thể giảm sĩ số để hủy phiếu.");

                    if (maTrangThai == 2)
                    {
                        object phieuThu = parent.LayMotGiaTriTran(tran,
                            "SELECT SoTien FROM PHIEU_THANH_TOAN WITH (UPDLOCK, HOLDLOCK) WHERE MaDK = @MaDK AND LoaiPhieu = N'Thu'",
                            "@MaDK", maDK);
                        if (phieuThu == null || phieuThu == DBNull.Value || Convert.ToDecimal(phieuThu) != soTienDaThu)
                            throw new InvalidOperationException("Phiếu thu đã thay đổi. Hãy mở lại hộp thoại để tính lại phí hoàn.");
                    }

                    // 3. Nếu đã đóng học phí và được hoàn tiền -> ghi nhận phiếu Hoàn (SoTien âm) trong PHIEU_THANH_TOAN
                    if (maTrangThai == 2 && soTienHoan > 0)
                    {
                        int daHoan = Convert.ToInt32(parent.LayMotGiaTriTran(tran,
                            "SELECT COUNT(*) FROM PHIEU_THANH_TOAN WHERE MaDK = @MaDK AND LoaiPhieu = N'Hoàn'",
                            "@MaDK", maDK));
                        if (daHoan > 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Phiếu đăng ký này đã được lập phiếu hoàn tiền trước đó!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int maNV = parent.MaNVDangNhap;
                        parent.ChayLenhTran(tran,
                            "INSERT INTO PHIEU_THANH_TOAN (MaDK, MaNV, LoaiPhieu, SoTien, NgayThanhToan, HinhThucThanhToan) " +
                            "VALUES (@MaDK, @MaNV, N'Hoàn', @SoTienAm, CAST(GETDATE() AS DATE), @HinhThuc)",
                            "@MaDK", maDK,
                            "@MaNV", maNV,
                            "@SoTienAm", -soTienHoan,
                            "@HinhThuc", Convert.ToString(cboHinhThucHoan.SelectedItem));
                    }

                    tran.Commit();
                    string tb = "Đã hủy đăng ký #" + maDK + " và giảm sĩ số lớp thành công!";
                    if (maTrangThai == 2 && soTienHoan > 0)
                        tb += "\nĐã tạo phiếu hoàn học phí: -" + soTienHoan.ToString("#,##0") + " VNĐ.";
                    MessageBox.Show(tb, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    parent.BaoLoi(ex);
                }
            }
        }
    }
}






