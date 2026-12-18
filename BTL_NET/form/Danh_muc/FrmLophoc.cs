using BTL_NET.Functions;
using BTL_NET.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{


    public partial class FrmLophoc : Form
    {
        private enum CheDo
        {
            Xem,
            Them,
            Sua
        }

        private CheDo cheDo = CheDo.Xem;

        private bool dangNap = false;
        private bool dangPhatSuKien = false;

        private int maLopDangChon = 0;
        private int maKhoaMacDinh = 0;

        private DataTable bangLop;
        private Users Nguoidung;
        private void ApDungPhanQuyen()
        {
            FuncPhanquyen.ApDungQuyenCRUD(Nguoidung, DoiTuong.LopHoc, btnThem, btnSua, null);
        }

        public FrmLophoc()
        {
            InitializeComponent();
            DongBoCoChuGiaoDien();

            // Giữ nguyên các đăng ký sự kiện hiện tại của bạn
            this.btnTim.Click += new EventHandler(this.btnTim_Click);
            this.btnLoc.Click += new EventHandler(this.btnLoc_Click);
            this.btnLamMoi.Click += new EventHandler(this.btnLamMoi_Click);
            this.btnInTKB.Click += new EventHandler(this.btnInTKB_Click);
            this.btnThem.Click += new EventHandler(this.btnThem_Click);
            this.btnSua.Click += new EventHandler(this.btnSua_Click);
            this.btnLuu.Click += new EventHandler(this.btnLuu_Click);
            this.btnBoQua.Click += new EventHandler(this.btnBoQua_Click);
            this.txtTim.KeyDown += new KeyEventHandler(this.txtTim_KeyDown);
            this.cboLocKhoa.SelectedIndexChanged += new EventHandler(this.BoLoc_SelectedIndexChanged);
            this.cboLocGiangVien.SelectedIndexChanged += new EventHandler(this.BoLoc_SelectedIndexChanged);
            this.cboKhoaHoc.SelectedIndexChanged += new EventHandler(this.cboKhoaHoc_SelectedIndexChanged);
            this.mskNgayBatDau.TextChanged += new EventHandler(this.NgayHoc_TextChanged);
            this.mskNgayKetThuc.TextChanged += new EventHandler(this.NgayHoc_TextChanged);
            this.dgvLopHoc.SelectionChanged += new EventHandler(this.dgvLopHoc_SelectionChanged);
            this.dgvLopHoc.CellClick += new DataGridViewCellEventHandler(this.dgvLopHoc_CellClick);
            this.FormClosed += new FormClosedEventHandler(this.FrmLophoc_FormClosed);
        }

        public FrmLophoc(Users user) : this()
        {
            Nguoidung = user;
        }

        public FrmLophoc(Users user, int maKhoaLoc) : this(user)
        {
            maKhoaMacDinh = maKhoaLoc;
        }

        // Constructor mở từ FrmKhoahoc để lọc sẵn danh sách lớp theo mã khóa học
        public FrmLophoc(int maKhoaLoc) : this()
        {
            this.maKhoaMacDinh = maKhoaLoc;
        }

        // Đồng bộ cỡ chữ: nhãn 10pt, riêng phần chữ gõ bên trong ô nhập 11pt cho to rõ
        private void DongBoCoChuGiaoDien()
        {
            Font fontNhan = new Font("Segoe UI", 10F, FontStyle.Regular);
            Font fontONhap = new Font("Segoe UI", 11F, FontStyle.Regular);

            lblTim.Font = fontNhan;
            txtTim.Font = fontONhap;
            lblLocKhoa.Font = fontNhan;
            cboLocKhoa.Font = fontONhap;
            lblLocGiangVien.Font = fontNhan;
            cboLocGiangVien.Font = fontONhap;

            ApFontChoKhung(grpThongTin, fontNhan, fontONhap);
        }

        private void ApFontChoKhung(Control cha, Font fontNhan, Font fontONhap)
        {
            foreach (Control c in cha.Controls)
            {
                if (c is Button) continue;

                if (c is GroupBox)
                {
                    c.Font = fontNhan;
                    ApFontChoKhung(c, fontNhan, fontONhap);
                }
                else if (c is TextBoxBase || c is ComboBox || c is NumericUpDown)
                {
                    c.Font = fontONhap;
                }
                else if (c is Label || c is RadioButton)
                {
                    c.Font = fontNhan;
                }
            }
        }

        // =====================================================================
        // 1. MỞ FORM, KIỂM TRA PHÂN QUYỀN & ĐĂNG KÝ ĐỒNG BỘ DỮ LIỆU
        // =====================================================================
        private void FrmLophoc_Load(object sender, EventArgs e)
        {
            Function.Connect();

            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
            {
                this.Close();
                return;
            }


            if (this.TopLevel)
            {
                Rectangle vung = Screen.FromControl(this).WorkingArea;
                if (this.Width > vung.Width || this.Height > vung.Height)
                {
                    this.Size = new Size(Math.Min(this.Width, vung.Width), Math.Min(this.Height, vung.Height));
                    this.CenterToScreen();
                }
            }

            // Lắng nghe thay đổi từ các form liên quan để tự cập nhật sĩ số và danh mục khóa học
            FuncLophoc.DuLieuLopHocThayDoi -= XuLyDongBoLopHoc;
            FuncLophoc.DuLieuLopHocThayDoi += XuLyDongBoLopHoc;
            FuncKhoahoc.DuLieuKhoaHocThayDoi -= XuLyDongBoKhoaHoc;
            FuncKhoahoc.DuLieuKhoaHocThayDoi += XuLyDongBoKhoaHoc;

            try
            {
                dangNap = true;
                NapComboBox();
                if (maKhoaMacDinh > 0)
                {
                    cboLocKhoa.SelectedValue = maKhoaMacDinh;
                }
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
            ApDungPhanQuyen();
        }

        private void FrmLophoc_FormClosed(object sender, FormClosedEventArgs e)
        {
            FuncLophoc.DuLieuLopHocThayDoi -= XuLyDongBoLopHoc;
            FuncKhoahoc.DuLieuKhoaHocThayDoi -= XuLyDongBoKhoaHoc;
        }

        private void XuLyDongBoLopHoc()
        {
            if (dangPhatSuKien || this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(XuLyDongBoLopHoc));
                return;
            }
            if (cheDo == CheDo.Xem)
            {
                LoadDanhSach(maLopDangChon);
            }
        }

        private void XuLyDongBoKhoaHoc()
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(XuLyDongBoKhoaHoc));
                return;
            }
            if (cheDo == CheDo.Xem)
            {
                int maKhoaLocCu = LayGiaTriCombo(cboLocKhoa);
                int maGVLocCu = LayGiaTriCombo(cboLocGiangVien);
                try
                {
                    dangNap = true;
                    NapComboBox();
                    ChonGiaTriComboAnToan(cboLocKhoa, maKhoaLocCu);
                    ChonGiaTriComboAnToan(cboLocGiangVien, maGVLocCu);
                }
                catch (Exception ex)
                {
                    BaoLoi(ex);
                }
                finally
                {
                    dangNap = false;
                }
                LoadDanhSach(maLopDangChon);
            }
        }

        private void NapComboBox()
        {
            // cboLocKhoa: Lọc theo Khóa học (FK MaKhoa)
            DataTable dtLocKhoa = FuncLophoc.LayBang(
                "SELECT 0 AS MaKhoa, N'Tất cả khóa học' AS TenKhoaHoc UNION ALL SELECT MaKhoa, TenKhoaHoc FROM KHOA_HOC ORDER BY MaKhoa");
            cboLocKhoa.DataSource = dtLocKhoa;
            cboLocKhoa.DisplayMember = "TenKhoaHoc";
            cboLocKhoa.ValueMember = "MaKhoa";
            cboLocKhoa.SelectedIndex = 0;

            // cboLocGiangVien: Lọc theo Giảng viên (FK MaNV)
            DataTable dtLocGV = FuncLophoc.LayBang(
                "SELECT 0 AS MaNV, N'Tất cả giảng viên' AS HoTen UNION ALL " +
                "SELECT nv.MaNV, nv.HoTen FROM NHAN_VIEN nv " +
                "JOIN CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu " +
                "WHERE cv.TenChucVu = N'Giảng viên' ORDER BY MaNV");
            cboLocGiangVien.DataSource = dtLocGV;
            cboLocGiangVien.DisplayMember = "HoTen";
            cboLocGiangVien.ValueMember = "MaNV";
            cboLocGiangVien.SelectedIndex = 0;

            // cboKhoaHoc: Chọn Khóa học khi thêm/sửa lớp
            DataTable dtKhoa = FuncLophoc.LayBang("SELECT MaKhoa, TenKhoaHoc FROM KHOA_HOC ORDER BY TenKhoaHoc");
            cboKhoaHoc.DataSource = dtKhoa;
            cboKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboKhoaHoc.ValueMember = "MaKhoa";
            cboKhoaHoc.SelectedIndex = -1;

            // cboGiangVien: Chọn Giảng viên phụ trách khi thêm/sửa lớp
            DataTable dtGV = FuncLophoc.LayBang(
                "SELECT nv.MaNV, nv.HoTen FROM NHAN_VIEN nv " +
                "JOIN CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu " +
                "WHERE cv.TenChucVu = N'Giảng viên' ORDER BY nv.HoTen");
            cboGiangVien.DataSource = dtGV;
            cboGiangVien.DisplayMember = "HoTen";
            cboGiangVien.ValueMember = "MaNV";
            cboGiangVien.SelectedIndex = -1;
        }

        private int LayGiaTriCombo(ComboBox cbo)
        {
            if (cbo.SelectedValue == null) return 0;
            int val;
            return int.TryParse(cbo.SelectedValue.ToString(), out val) ? val : 0;
        }

        private void ChonGiaTriComboAnToan(ComboBox cbo, int giaTri)
        {
            if (giaTri <= 0)
            {
                if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
                return;
            }
            cbo.SelectedValue = giaTri;
            if (cbo.SelectedIndex < 0 && cbo.Items.Count > 0)
            {
                cbo.SelectedIndex = 0;
            }
        }

        private void cboKhoaHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || cboKhoaHoc.SelectedValue == null) return;
            int maKhoa;
            if (!int.TryParse(cboKhoaHoc.SelectedValue.ToString(), out maKhoa)) return;
            CapNhatHocPhiTheoKhoa(maKhoa);
        }

        private void CapNhatHocPhiTheoKhoa(int maKhoa)
        {
            object hp = FuncLophoc.LayMotGiaTri(
                "SELECT TOP 1 SoTien FROM MUC_HOC_PHI " +
                "WHERE MaKhoa = @MaKhoa AND NgayApDung <= CAST(GETDATE() AS DATE) " +
                "  AND (NgayHetHan IS NULL OR NgayHetHan >= CAST(GETDATE() AS DATE)) " +
                "ORDER BY NgayApDung DESC",
                "@MaKhoa", maKhoa);
            if (hp != null && hp != DBNull.Value)
                txtHocPhi.Text = Convert.ToDecimal(hp).ToString("#,##0");
            else
                txtHocPhi.Text = "Chưa thiết lập";
        }

        private void NgayHoc_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || cheDo == CheDo.Xem) return;
            CapNhatTrangThaiTuDongTheoNgay();
        }

        // Tự động xác định trạng thái theo ngày bắt đầu và ngày kết thúc
        private void CapNhatTrangThaiTuDongTheoNgay()
        {
            DateTime khaiGiang, ketThuc;
            if (DateTime.TryParseExact(mskNgayBatDau.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out khaiGiang) &&
                DateTime.TryParseExact(mskNgayKetThuc.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ketThuc) &&
                ketThuc >= khaiGiang)
            {
                string tt = FuncLophoc.TinhTrangThaiLop(khaiGiang, ketThuc);
                HienThiRadioTrangThai(tt);
            }
        }

        private void HienThiRadioTrangThai(string tinhTrang)
        {
            rdoDangTuyenSinh.Checked = (tinhTrang == FuncLophoc.TT_TUYEN_SINH);
            rdoDangDienRa.Checked = (tinhTrang == FuncLophoc.TT_DIEN_RA);
            rdoDaKetThuc.Checked = (tinhTrang == FuncLophoc.TT_KET_THUC);
        }

        private string LayTrangThaiDangChon()
        {
            if (rdoDangTuyenSinh.Checked) return FuncLophoc.TT_TUYEN_SINH;
            if (rdoDangDienRa.Checked) return FuncLophoc.TT_DIEN_RA;
            if (rdoDaKetThuc.Checked) return FuncLophoc.TT_KET_THUC;
            return "";
        }

        // =====================================================================
        // 2. NẠP DANH SÁCH LỚP, TÌM KIẾM & LỌC KẾT HỢP (KHÓA HỌC + GIẢNG VIÊN)
        // =====================================================================
        public void LoadDanhSach(int maLopCanChon)
        {
            try
            {
                dangNap = true;

                string tuKhoa = txtTim.Text.Trim();
                string phanSo = tuKhoa.StartsWith("L", StringComparison.OrdinalIgnoreCase) ? tuKhoa.Substring(1) : tuKhoa;
                object maSo = DBNull.Value;
                int so;
                if (int.TryParse(phanSo, out so)) maSo = so;

                int maKhoaLoc = LayGiaTriCombo(cboLocKhoa);
                int maGVLoc = LayGiaTriCombo(cboLocGiangVien);

                bool laGiangVien = PermissionManager.IsGiangvien(Nguoidung);

                string sql =
                    "SELECT 'L' + FORMAT(l.MaLop, '00') AS MaLopHT, l.TenLop, k.TenKhoaHoc, nv.HoTen AS GiangVien, " +
                    "       CAST(l.SiSoHienTai AS varchar(10)) + '/' + CAST(l.SiSoToiDa AS varchar(10)) AS SiSo, " +
                    "       l.NgayBatDau, l.TinhTrang, " +
                    "       l.MaLop, l.MaKhoa, l.MaNV, l.SiSoHienTai, l.SiSoToiDa, l.NgayKetThuc " +
                    "FROM LOP_HOC l " +
                    "JOIN KHOA_HOC k ON k.MaKhoa = l.MaKhoa " +
                    "JOIN NHAN_VIEN nv ON nv.MaNV = l.MaNV " +
                    "WHERE (@TuKhoa = N'' OR l.TenLop LIKE N'%' + @TuKhoa + N'%' OR l.MaLop = @MaSo) " +
                    "  AND (@MaKhoa = 0 OR l.MaKhoa = @MaKhoa) " +
                    "  AND (@MaNV = 0 OR l.MaNV = @MaNV) " +
                    "  AND (@LaGiangVien = 0 OR EXISTS ( " +
                    "       SELECT 1 FROM NHAN_VIEN nvTK " +
                    "       WHERE nvTK.MaTK = @MaTK AND nvTK.MaNV = l.MaNV " +
                    "  )) " +
                    "ORDER BY l.MaLop";

                bangLop = FuncLophoc.LayBang(sql,
                    "@TuKhoa", tuKhoa,
                    "@MaSo", maSo,
                    "@MaKhoa", maKhoaLoc,
                    "@MaNV", maGVLoc,
                    "@LaGiangVien", laGiangVien ? 1 : 0,
                    "@MaTK", Nguoidung != null ? Nguoidung.MaTK : 0);
                dgvLopHoc.RowTemplate.Height = 36;
                dgvLopHoc.DataSource = bangLop;
                CauHinhLuoi();

                lblTongSo.Text = "Có (" + bangLop.Rows.Count + ") lớp học";

                ChonDong(maLopCanChon > 0 ? maLopCanChon : maLopDangChon);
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
            CapNhatGiaoDien();
        }

        private void CauHinhLuoi()
        {
            if (dgvLopHoc.Columns.Count == 0) return;


            // Tăng cỡ chữ bảng dữ liệu lên 10pt và chiều cao dòng thoáng hơn
            dgvLopHoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvLopHoc.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvLopHoc.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvLopHoc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLopHoc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLopHoc.ColumnHeadersHeight = 40;
            dgvLopHoc.RowTemplate.Height = 36;

            dgvLopHoc.Columns["MaLopHT"].HeaderText = "Mã lớp";
            dgvLopHoc.Columns["TenLop"].HeaderText = "Tên lớp";
            dgvLopHoc.Columns["TenKhoaHoc"].HeaderText = "Khóa học";
            dgvLopHoc.Columns["GiangVien"].HeaderText = "Giảng viên";
            dgvLopHoc.Columns["SiSo"].HeaderText = "Sĩ số";
            dgvLopHoc.Columns["NgayBatDau"].HeaderText = "Khai giảng";
            dgvLopHoc.Columns["TinhTrang"].HeaderText = "Trạng thái";

            dgvLopHoc.Columns["MaLopHT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLopHoc.Columns["NgayBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvLopHoc.Columns["SiSo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLopHoc.Columns["NgayBatDau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvLopHoc.Columns["MaLopHT"].MinimumWidth = 68;
            dgvLopHoc.Columns["TenLop"].MinimumWidth = 135;
            dgvLopHoc.Columns["TenKhoaHoc"].MinimumWidth = 140;
            dgvLopHoc.Columns["GiangVien"].MinimumWidth = 120;
            dgvLopHoc.Columns["SiSo"].MinimumWidth = 65;
            dgvLopHoc.Columns["NgayBatDau"].MinimumWidth = 96;
            dgvLopHoc.Columns["TinhTrang"].MinimumWidth = 122;

            dgvLopHoc.Columns["MaLopHT"].FillWeight = 68;
            dgvLopHoc.Columns["TenLop"].FillWeight = 140;
            dgvLopHoc.Columns["TenKhoaHoc"].FillWeight = 145;
            dgvLopHoc.Columns["GiangVien"].FillWeight = 125;
            dgvLopHoc.Columns["SiSo"].FillWeight = 68;
            dgvLopHoc.Columns["NgayBatDau"].FillWeight = 96;
            dgvLopHoc.Columns["TinhTrang"].FillWeight = 125;

            foreach (string ten in new string[] { "MaLop", "MaKhoa", "MaNV", "SiSoHienTai", "SiSoToiDa", "NgayKetThuc" })
            {
                if (dgvLopHoc.Columns.Contains(ten)) dgvLopHoc.Columns[ten].Visible = false;
            }

            foreach (DataGridViewRow dong in dgvLopHoc.Rows)
            {
                dong.Height = 36;
            }
        }

        private void ChonDong(int maLop)
        {
            if (maLop <= 0) return;
            foreach (DataGridViewRow dong in dgvLopHoc.Rows)
            {
                if (Convert.ToInt32(dong.Cells["MaLop"].Value) == maLop)
                {
                    dgvLopHoc.CurrentCell = dong.Cells["MaLopHT"];
                    dong.Selected = true;
                    return;
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                return;
            LoadDanhSach(0);
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                return;
            LoadDanhSach(0);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                return;

            try
            {
                dangNap = true;
                txtTim.Clear();

                if (cboLocKhoa.Items.Count > 0)
                    cboLocKhoa.SelectedIndex = 0;

                if (cboLocGiangVien.Items.Count > 0)
                    cboLocGiangVien.SelectedIndex = 0;
            }
            finally
            {
                dangNap = false;
            }

            LoadDanhSach(0);
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                    return;

                LoadDanhSach(0);
            }
        }

        private void BoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;

            if (!FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                return;

            LoadDanhSach(0);
        }

        // =====================================================================
        // 3. CHI TIẾT DÒNG ĐANG CHỌN & BẬT/TẮT CONTROL THEO QUYỀN
        // =====================================================================
        private void dgvLopHoc_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || cheDo != CheDo.Xem) return;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dangNap || cheDo != CheDo.Xem) return;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private DataRowView DongDangChon()
        {
            if (dgvLopHoc.CurrentRow == null) return null;
            return dgvLopHoc.CurrentRow.DataBoundItem as DataRowView;
        }

        private void HienThiChiTiet()
        {
            DataRowView dong = DongDangChon();
            if (dong == null)
            {
                maLopDangChon = 0;
                XoaTrangChiTiet();
                return;
            }

            maLopDangChon = Convert.ToInt32(dong["MaLop"]);
            txtMaLop.Text = Convert.ToString(dong["MaLopHT"]);
            txtTenLop.Text = Convert.ToString(dong["TenLop"]);

            int maKhoa = Convert.ToInt32(dong["MaKhoa"]);
            cboKhoaHoc.SelectedValue = maKhoa;
            CapNhatHocPhiTheoKhoa(maKhoa);

            cboGiangVien.SelectedValue = dong["MaNV"];

            DateTime ngayBD = Convert.ToDateTime(dong["NgayBatDau"]);
            DateTime ngayKT = Convert.ToDateTime(dong["NgayKetThuc"]);
            mskNgayBatDau.Text = ngayBD.ToString("dd/MM/yyyy");
            mskNgayKetThuc.Text = ngayKT.ToString("dd/MM/yyyy");

            decimal siSoToiDa = Convert.ToDecimal(dong["SiSoToiDa"]);
            if (siSoToiDa < numSiSoToiDa.Minimum) siSoToiDa = numSiSoToiDa.Minimum;
            if (siSoToiDa > numSiSoToiDa.Maximum) siSoToiDa = numSiSoToiDa.Maximum;
            numSiSoToiDa.Value = siSoToiDa;
            txtSiSoHienTai.Text = Convert.ToString(dong["SiSoHienTai"]);

            string tt = Convert.ToString(dong["TinhTrang"]);
            HienThiRadioTrangThai(tt);
            txtGhiChu.Text = "";
        }

        private void XoaTrangChiTiet()
        {
            txtMaLop.Text = "";
            txtTenLop.Text = "";
            cboKhoaHoc.SelectedIndex = -1;
            cboGiangVien.SelectedIndex = -1;
            txtHocPhi.Text = "";
            mskNgayBatDau.Text = "";
            mskNgayKetThuc.Text = "";
            numSiSoToiDa.Value = 20;
            txtSiSoHienTai.Text = "0";
            txtGhiChu.Text = "";
            rdoDangTuyenSinh.Checked = false;
            rdoDangDienRa.Checked = false;
            rdoDaKetThuc.Checked = false;
        }

        private void CapNhatGiaoDien()
        {
            bool duocThem = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LopHoc, ThaoTac.Them);

            bool duocSua = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LopHoc, ThaoTac.Sua);

            bool dangNhap = (cheDo == CheDo.Them && duocThem)
                         || (cheDo == CheDo.Sua && duocSua);

            Color nenO = dangNhap
                ? Color.White
                : Color.FromArgb(240, 244, 248);

            // Các trường luôn chỉ đọc
            txtMaLop.ReadOnly = true;
            txtMaLop.BackColor = Color.FromArgb(240, 244, 248);

            txtHocPhi.ReadOnly = true;
            txtHocPhi.BackColor = Color.FromArgb(240, 244, 248);

            txtSiSoHienTai.ReadOnly = true;
            txtSiSoHienTai.BackColor = Color.FromArgb(240, 244, 248);

            // Trạng thái được xác định tự động theo ngày học.
            grpTrangThai.Enabled = false;

            // Các trường được phép chỉnh sửa
            txtTenLop.ReadOnly = !dangNhap;
            txtTenLop.BackColor = nenO;

            cboKhoaHoc.Enabled = dangNhap;
            cboGiangVien.Enabled = dangNhap;

            mskNgayBatDau.ReadOnly = !dangNhap;
            mskNgayBatDau.BackColor = nenO;

            mskNgayKetThuc.ReadOnly = !dangNhap;
            mskNgayKetThuc.BackColor = nenO;

            numSiSoToiDa.Enabled = dangNhap;

            txtGhiChu.ReadOnly = !dangNhap;
            txtGhiChu.BackColor = nenO;

            // Khu vực tìm kiếm và lọc
            txtTim.Enabled = !dangNhap;
            cboLocKhoa.Enabled = !dangNhap;
            cboLocGiangVien.Enabled = !dangNhap;
            dgvLopHoc.Enabled = !dangNhap;

            DatTrangThaiNut(btnTim, !dangNhap);
            DatTrangThaiNut(btnLoc, !dangNhap);
            DatTrangThaiNut(btnLamMoi, !dangNhap);

            bool coDong = maLopDangChon > 0;

            DatTrangThaiNut(btnInTKB, !dangNhap && coDong);
            DatTrangThaiNut(btnThem, !dangNhap && duocThem);
            DatTrangThaiNut(btnSua, !dangNhap && coDong && duocSua);

            DatTrangThaiNut(btnLuu, dangNhap);
            DatTrangThaiNut(btnBoQua, dangNhap);
        }

        // =====================================================================
        // 4. CÁC NÚT: THÊM – SỬA – LƯU – BỎ QUA – IN TKB
        // =====================================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Them))
            {
                return;
            }
            // Kiểm tra điều kiện khóa ngoại bắt buộc: phải có Khóa học & Giảng viên trước khi mở lớp
            try
            {
                if (FuncLophoc.DemKhoaHoc() == 0)
                {
                    DialogResult kq = MessageBox.Show(
                        "Hệ thống chưa có khóa học nào!\nBạn cần thêm khóa học trước khi mở lớp học mới.\n\nBạn có muốn mở Form Quản lý khóa học ngay bây giờ không?",
                        "Thiếu dữ liệu khóa học", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (kq == DialogResult.Yes)
                    {
                        using (FrmKhoahoc frmKH = new FrmKhoahoc(Nguoidung))
                        {
                            frmKH.ShowDialog(this);
                        }
                        dangNap = true;
                        NapComboBox();
                        dangNap = false;
                    }
                    if (FuncLophoc.DemKhoaHoc() == 0) return;
                }

                if (FuncLophoc.DemGiangVien() == 0)
                {
                    MessageBox.Show(
                        "Hệ thống chưa có nhân viên chức vụ Giảng viên nào!\nVui lòng thêm giảng viên trước khi mở lớp học mới.",
                        "Thiếu dữ liệu giảng viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
                return;
            }

            cheDo = CheDo.Them;
            try
            {
                dangNap = true;
                XoaTrangChiTiet();
                txtMaLop.Text = "(tự động)";
                numSiSoToiDa.Value = 20;
                txtSiSoHienTai.Text = "0";

                // Mặc định ngày khai giảng sau 7 ngày để trạng thái tự động là "Đang tuyển sinh"
                DateTime macDinhBD = DateTime.Today.AddDays(7);
                DateTime macDinhKT = macDinhBD.AddMonths(2);
                mskNgayBatDau.Text = macDinhBD.ToString("dd/MM/yyyy");
                mskNgayKetThuc.Text = macDinhKT.ToString("dd/MM/yyyy");
                HienThiRadioTrangThai(FuncLophoc.TinhTrangThaiLop(macDinhBD, macDinhKT));

                // Nếu đang lọc theo một Khóa học hoặc Giảng viên cụ thể thì tự chọn sẵn khi thêm lớp
                int maKhoaLoc = LayGiaTriCombo(cboLocKhoa);
                if (maKhoaLoc > 0)
                {
                    cboKhoaHoc.SelectedValue = maKhoaLoc;
                    CapNhatHocPhiTheoKhoa(maKhoaLoc);
                }

                int maGVLoc = LayGiaTriCombo(cboLocGiangVien);
                if (maGVLoc > 0)
                {
                    cboGiangVien.SelectedValue = maGVLoc;
                }
            }
            finally
            {
                dangNap = false;
            }

            CapNhatGiaoDien();
            txtTenLop.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Sua))
                return;
            if (maLopDangChon == 0)
            {
                MessageBox.Show("Bạn chưa chọn lớp học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            cheDo = CheDo.Sua;
            CapNhatGiaoDien();
            txtTenLop.Focus();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            cheDo = CheDo.Xem;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cheDo == CheDo.Them)
            {
                if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Them))
                    return;
            }
            else if (cheDo == CheDo.Sua)
            {
                if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Sua))
                    return;
            }
            else
            {
                return;
            }
            string tenLop = txtTenLop.Text.Trim();
            int soToiDa = (int)numSiSoToiDa.Value;

            if (tenLop == "") { Canh("Bạn phải nhập tên lớp học!", txtTenLop); return; }
            if (cboKhoaHoc.SelectedValue == null) { Canh("Bạn phải chọn khóa học!", cboKhoaHoc); return; }
            if (cboGiangVien.SelectedValue == null) { Canh("Bạn phải chọn giảng viên phụ trách!", cboGiangVien); return; }

            DateTime khaiGiang, ketThuc;
            if (!DateTime.TryParseExact(mskNgayBatDau.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out khaiGiang))
            {
                Canh("Ngày bắt đầu không hợp lệ (định dạng dd/MM/yyyy)!", mskNgayBatDau);
                return;
            }
            if (!DateTime.TryParseExact(mskNgayKetThuc.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ketThuc))
            {
                Canh("Ngày kết thúc không hợp lệ (định dạng dd/MM/yyyy)!", mskNgayKetThuc);
                return;
            }
            if (ketThuc < khaiGiang)
            {
                Canh("Ngày kết thúc không được trước ngày bắt đầu!", mskNgayKetThuc);
                return;
            }
            if (soToiDa <= 0)
            {
                Canh("Sĩ số tối đa phải lớn hơn 0!", numSiSoToiDa);
                return;
            }

            // Xác định trạng thái theo ngày học và lưu vào cơ sở dữ liệu.
            string tinhTrang = FuncLophoc.TinhTrangThaiLop(khaiGiang, ketThuc);
            HienThiRadioTrangThai(tinhTrang);

            int maKhoa = Convert.ToInt32(cboKhoaHoc.SelectedValue);
            int maGV = Convert.ToInt32(cboGiangVien.SelectedValue);
            int maLop = (cheDo == CheDo.Sua) ? maLopDangChon : 0;

            try
            {
                object trung = FuncLophoc.LayMotGiaTri(
                    "SELECT TOP 1 MaLop FROM LOP_HOC WHERE TenLop = @TenLop AND MaLop <> @MaLop",
                    "@TenLop", tenLop, "@MaLop", maLop);
                if (trung != null) { Canh("Tên lớp này đã có, bạn phải nhập tên khác!", txtTenLop); return; }

                if (cheDo == CheDo.Sua)
                {
                    int hienTai = Convert.ToInt32(FuncLophoc.LayMotGiaTri(
                        "SELECT SiSoHienTai FROM LOP_HOC WHERE MaLop = @MaLop", "@MaLop", maLop));
                    if (soToiDa < hienTai)
                    {
                        Canh("Sĩ số tối đa (" + soToiDa + ") không được nhỏ hơn sĩ số hiện tại (" + hienTai + ")!", numSiSoToiDa);
                        return;
                    }

                    int lichLech = Convert.ToInt32(FuncLophoc.LayMotGiaTri(
                        "SELECT COUNT(*) FROM LICH_HOC WHERE MaLop = @MaLop AND (NgayHoc < @KhaiGiang OR NgayHoc > @KetThuc)",
                        "@MaLop", maLop, "@KhaiGiang", khaiGiang, "@KetThuc", ketThuc));
                    if (lichLech > 0)
                    {
                        Canh("Có " + lichLech + " buổi học đã xếp nằm ngoài khoảng ngày mới. Hãy chỉnh lịch học trước!", mskNgayBatDau);
                        return;
                    }

                    DataRowView dong = DongDangChon();
                    if (dong != null && maKhoa != Convert.ToInt32(dong["MaKhoa"]))
                    {
                        int[] dem = DemDuLieuLienQuan(maLop);
                        if (dem[0] + dem[1] + dem[2] > 0)
                        {
                            Canh("Lớp đã có phiếu đăng ký hoặc lịch học nên không được đổi khóa học!", cboKhoaHoc);
                            return;
                        }
                    }
                }

                if (cheDo == CheDo.Them)
                {
                    object moi = FuncLophoc.LayMotGiaTri(
                        "INSERT INTO LOP_HOC (TenLop, SiSoToiDa, SiSoHienTai, NgayBatDau, NgayKetThuc, TinhTrang, MaKhoa, MaNV) " +
                        "VALUES (@TenLop, @SiSoToiDa, 0, @NgayBatDau, @NgayKetThuc, @TinhTrang, @MaKhoa, @MaNV); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS int);",
                        "@TenLop", tenLop, "@SiSoToiDa", soToiDa, "@NgayBatDau", khaiGiang, "@NgayKetThuc", ketThuc,
                        "@TinhTrang", tinhTrang, "@MaKhoa", maKhoa, "@MaNV", maGV);
                    int maMoi = Convert.ToInt32(moi);

                    dangNap = true;
                    // Nếu đang lọc theo khóa học hoặc giảng viên khác lớp vừa tạo thì mở về Tất cả để nhìn thấy ngay
                    int maKhoaDangLoc = LayGiaTriCombo(cboLocKhoa);
                    if (maKhoaDangLoc > 0 && maKhoaDangLoc != maKhoa) cboLocKhoa.SelectedIndex = 0;

                    int maGVDangLoc = LayGiaTriCombo(cboLocGiangVien);
                    if (maGVDangLoc > 0 && maGVDangLoc != maGV) cboLocGiangVien.SelectedIndex = 0;

                    txtTim.Clear();
                    dangNap = false;

                    cheDo = CheDo.Xem;
                    LoadDanhSach(maMoi);
                    PhatTinHieuDongBo();
                    MessageBox.Show(
                        "Đã thêm lớp học mới (mã L" + maMoi.ToString("00") + " – Trạng thái: " + tinhTrang + ")!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int soDong = FuncLophoc.ChayLenh(
                        "UPDATE LOP_HOC SET TenLop = @TenLop, SiSoToiDa = @SiSoToiDa, NgayBatDau = @NgayBatDau, " +
                        "NgayKetThuc = @NgayKetThuc, TinhTrang = @TinhTrang, MaKhoa = @MaKhoa, MaNV = @MaNV WHERE MaLop = @MaLop",
                        "@TenLop", tenLop, "@SiSoToiDa", soToiDa, "@NgayBatDau", khaiGiang, "@NgayKetThuc", ketThuc,
                        "@TinhTrang", tinhTrang, "@MaKhoa", maKhoa, "@MaNV", maGV, "@MaLop", maLop);
                    if (soDong == 0)
                    {
                        MessageBox.Show("Không tìm thấy lớp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    cheDo = CheDo.Xem;
                    LoadDanhSach(maLop);
                    PhatTinHieuDongBo();
                    MessageBox.Show(
                        "Cập nhật lớp học thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Nút In thời khóa biểu: xuất CSV có định dạng ngày chuẩn Việt Nam tránh lỗi ######## trên Excel
        private void btnInTKB_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LopHoc, ThaoTac.Xem))
                return;
            if (maLopDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một lớp học để in thời khóa biểu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable dtLich = FuncLophoc.LayBang(
                    "SELECT BuoiSo, NgayHoc, CaHoc, PhongHoc FROM LICH_HOC WHERE MaLop = @MaLop ORDER BY BuoiSo",
                    "@MaLop", maLopDangChon);

                if (dtLich.Rows.Count == 0)
                {
                    MessageBox.Show("Lớp " + txtTenLop.Text + " chưa được xếp lịch học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel CSV (*.csv)|*.csv";
                    sfd.FileName = "ThoiKhoaBieu_" + txtMaLop.Text + ".csv";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("THỜI KHÓA BIỂU LỚP " + txtTenLop.Text + " (" + txtMaLop.Text + ")");
                    sb.AppendLine("Giảng viên:," + cboGiangVien.Text);
                    sb.AppendLine("Buổi số,Ngày học,Ca học,Phòng học");
                    foreach (DataRow r in dtLich.Rows)
                    {
                        sb.AppendLine(
                            r["BuoiSo"] + "," +
                            "=\"" + Convert.ToDateTime(r["NgayHoc"]).ToString("dd/MM/yyyy") + "\"," +
                            "\"" + r["CaHoc"] + "\"," +
                            "\"" + r["PhongHoc"] + "\"");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất thời khóa biểu thành công!\n" + sfd.FileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void PhatTinHieuDongBo()
        {
            try
            {
                dangPhatSuKien = true;
                FuncLophoc.ThongBaoLopHocThayDoi();
            }
            finally
            {
                dangPhatSuKien = false;
            }
        }

        private int[] DemDuLieuLienQuan(int maLop)
        {
            int soDangKy = Convert.ToInt32(FuncLophoc.LayMotGiaTri("SELECT COUNT(*) FROM PHIEU_DANG_KY WHERE MaLop = @MaLop", "@MaLop", maLop));
            int soLich = Convert.ToInt32(FuncLophoc.LayMotGiaTri("SELECT COUNT(*) FROM LICH_HOC WHERE MaLop = @MaLop", "@MaLop", maLop));
            int soChuyen = Convert.ToInt32(FuncLophoc.LayMotGiaTri("SELECT COUNT(*) FROM LICH_SU_CHUYEN_LOP WHERE MaLopCu = @MaLop OR MaLopMoi = @MaLop", "@MaLop", maLop));
            return new int[] { soDangKy, soLich, soChuyen };
        }

        private void DatTrangThaiNut(System.Windows.Forms.Button nut, bool bat)
        {
            nut.Enabled = bat;
            if (!bat)
            {
                nut.BackColor = Color.FromArgb(213, 222, 232);
                nut.ForeColor = Color.FromArgb(100, 116, 139);
                nut.FlatAppearance.BorderSize = 0;
                return;
            }

            switch (Convert.ToString(nut.Tag))
            {
                case "blue":
                    nut.BackColor = Color.RoyalBlue;
                    nut.ForeColor = Color.White;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
                case "orange":
                    nut.BackColor = Color.DarkOrange;
                    nut.ForeColor = Color.White;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
                case "danger":
                    nut.BackColor = Color.MistyRose;
                    nut.ForeColor = Color.Black;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
                default:
                    nut.BackColor = Color.FromArgb(17, 44, 74);
                    nut.ForeColor = Color.White;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
            }
        }

        private void Canh(string noiDung, Control oCanChinh)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oCanChinh.Focus();
        }

        private void BaoLoi(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


    }
}


