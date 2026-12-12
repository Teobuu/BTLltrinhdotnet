using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;

namespace BTL_Net.Forms
{
    /// <summary>
    /// frmDangKy – Quản lý đăng ký, duyệt, từ chối, chuyển lớp và hủy đăng ký.
    /// Đã chuẩn hóa theo bộ nhận diện thương hiệu Brand.cs và kích thước chuẩn 1745 x 627.
    /// </summary>
    public partial class frmDangKy : Form
    {
        // ===== Mã trạng thái khớp bảng TRANG_THAI_DANG_KY (IDENTITY(0,1)) =====
        const int TT_CHO_DUYET = 0;         // Chờ duyệt
        const int TT_DA_DUYET = 1;          // Đã duyệt
        const int TT_DA_DONG_PHI = 2;       // Đã đóng học phí
        const int TT_DA_HUY = 3;            // Đã hủy đăng ký

        bool dangNap = false;
        int maDKDangChon = 0;
        DataTable bangDangKy;

        public frmDangKy()
        {
            InitializeComponent();
            ApDungNhanDienThuongHieu();
        }

        // Gắn Tag vai trò cho các control có sẵn từ Designer và gọi Class.Brand.Apply(this)
        private void ApDungNhanDienThuongHieu()
        {
            this.ClientSize = new Size(1745, 627);

            // Gắn vai trò cho các nút chức năng theo quy chuẩn Brand.cs
            btnLoc.Tag = "outline";
            btnDangKyMoi.Tag = "primary";
            btnDuyet.Tag = "accent";
            btnTuChoi.Tag = "outline";
            btnChuyenLop.Tag = "accent";
            btnHuyDangKy.Tag = "danger";

            // Gắn Tag "card" cho các khung nền trắng bên trong pnlKhung (trừ thanh tiêu đề trên cùng)
            Control thanhTieuDe = (lblTieuDe.Parent != pnlKhung) ? lblTieuDe.Parent : null;
            foreach (Control c in pnlKhung.Controls)
            {
                if (c is Panel && c != thanhTieuDe)
                {
                    c.Tag = "card";
                }
            }

            // Phủ toàn bộ màu sắc, font chữ, viền khung và style lưới theo Brand.cs
            Class.Brand.Apply(this);

            // Giữ thanh tiêu đề trên cùng nổi bật với nền NavyBlue và chữ trắng
            if (thanhTieuDe != null)
            {
                thanhTieuDe.BackColor = Class.Brand.NavyBlue;
                lblTieuDe.Font = Class.Brand.FormTitle;
                lblTieuDe.ForeColor = Class.Brand.White;
            }
            else
            {
                lblTieuDe.Font = Class.Brand.FormTitle;
                lblTieuDe.ForeColor = Class.Brand.NavyBlue;
            }

            Class.Brand.StyleGrid(dgvDangKy);
        }

        // =====================================================================
        // 1. MỞ FORM & KIỂM TRA QUYỀN
        // =====================================================================
        private void frmDangKy_Load(object sender, EventArgs e)
        {
            if (!CoQuyen())
            {
                MessageBox.Show("Vai trò \"" + Class.Session.VaiTro + "\" không có quyền truy cập Quản lý đăng ký!",
                                "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblTieuDe.Text = "QUẢN LÝ ĐĂNG KÝ – DUYỆT – CHUYỂN LỚP – HỦY (" + Class.Session.VaiTro + ")";

            if (this.TopLevel)
            {
                Rectangle vung = Screen.FromControl(this).WorkingArea;
                if (this.Width > vung.Width || this.Height > vung.Height)
                {
                    this.Size = new Size(Math.Min(this.Width, vung.Width), Math.Min(this.Height, vung.Height));
                    this.Location = vung.Location;
                }
            }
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
            int x = Math.Max(16, (this.ClientSize.Width - pnlKhung.Width) / 2);
            int y = Math.Max(16, (this.ClientSize.Height - pnlKhung.Height) / 2);
            pnlKhung.Location = new Point(x + this.AutoScrollPosition.X, y + this.AutoScrollPosition.Y);
        }

        private bool CoQuyen()
        {
            return Class.Session.CoVaiTro(Class.Session.VT_ADMIN, Class.Session.VT_TUYENSINH);
        }

        private void ThongBaoKhongQuyen()
        {
            MessageBox.Show("Bạn không có quyền thực hiện thao tác này!\nChỉ Admin và Nhân viên tuyển sinh được quản lý đăng ký.",
                            "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void NapBoLoc()
        {
            DataTable dtLop = LayBang("SELECT 0 AS MaLop, N'Tất cả lớp' AS TenLop UNION ALL SELECT MaLop, TenLop FROM LOP_HOC ORDER BY MaLop");
            cboLocLop.DataSource = dtLop;
            cboLocLop.DisplayMember = "TenLop";
            cboLocLop.ValueMember = "MaLop";
            cboLocLop.SelectedIndex = 0;

            DataTable dtTT = LayBang("SELECT -1 AS MaTrangThai, N'Tất cả trạng thái' AS TenTrangThai UNION ALL SELECT MaTrangThai, TenTrangThai FROM TRANG_THAI_DANG_KY ORDER BY MaTrangThai");
            cboLocTrangThai.DataSource = dtTT;
            cboLocTrangThai.DisplayMember = "TenTrangThai";
            cboLocTrangThai.ValueMember = "MaTrangThai";
            cboLocTrangThai.SelectedIndex = 0;
        }

        // =====================================================================
        // 2. NẠP DANH SÁCH & LỌC
        // =====================================================================
        private void LoadDanhSach(int maDKCanChon)
        {
            try
            {
                dangNap = true;

                int maLop = (cboLocLop.SelectedValue != null) ? Convert.ToInt32(cboLocLop.SelectedValue) : 0;
                int maTT = (cboLocTrangThai.SelectedValue != null) ? Convert.ToInt32(cboLocTrangThai.SelectedValue) : -1;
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
                    "SELECT CAST(0 AS bit) AS Chon, dk.MaDK, hv.HoTen, l.TenLop, dk.NgayDangKy, tt.TenTrangThai, " +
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

                // Tránh lỗi DataGridView column bound to a read-only field
                dgvDangKy.ReadOnly = true;
                if (bangDangKy.Columns.Contains("Chon"))
                    bangDangKy.Columns["Chon"].ReadOnly = false;

                dgvDangKy.DataSource = bangDangKy;
                CauHinhLuoi();

                dgvDangKy.ReadOnly = false;
                foreach (DataGridViewColumn col in dgvDangKy.Columns)
                {
                    col.ReadOnly = (col.Name != "Chon");
                }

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

            Class.Brand.StyleGrid(dgvDangKy);

            dgvDangKy.Columns["Chon"].HeaderText = "Chọn";
            dgvDangKy.Columns["MaDK"].HeaderText = "Mã ĐK";
            dgvDangKy.Columns["HoTen"].HeaderText = "Học viên";
            dgvDangKy.Columns["TenLop"].HeaderText = "Lớp";
            dgvDangKy.Columns["NgayDangKy"].HeaderText = "Ngày ĐK";
            dgvDangKy.Columns["TenTrangThai"].HeaderText = "Trạng thái";

            dgvDangKy.Columns["NgayDangKy"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDangKy.Columns["MaDK"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDangKy.Columns["NgayDangKy"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvDangKy.Columns["Chon"].FillWeight = 45;
            dgvDangKy.Columns["MaDK"].FillWeight = 65;
            dgvDangKy.Columns["HoTen"].FillWeight = 180;
            dgvDangKy.Columns["TenLop"].FillWeight = 160;
            dgvDangKy.Columns["NgayDangKy"].FillWeight = 100;
            dgvDangKy.Columns["TenTrangThai"].FillWeight = 135;

            foreach (DataGridViewColumn col in dgvDangKy.Columns)
            {
                col.ReadOnly = (col.Name != "Chon");
            }

            string[] cotAn = { "MaHV", "MaLop", "MaKhoa", "MaTrangThai", "SiSoHienTai", "SiSoToiDa", "HocPhiPhaiDong", "NgayBatDau", "LyDoHuy", "SDT" };
            foreach (string c in cotAn)
            {
                if (dgvDangKy.Columns.Contains(c)) dgvDangKy.Columns[c].Visible = false;
            }

            foreach (DataGridViewRow r in dgvDangKy.Rows)
            {
                int tt = Convert.ToInt32(r.Cells["MaTrangThai"].Value);
                if (tt == TT_DA_HUY) r.DefaultCellStyle.ForeColor = Class.Brand.TextSecondary;
                else if (tt == TT_DA_DONG_PHI) r.DefaultCellStyle.ForeColor = Class.Brand.PrimaryBlue;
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
        // 3. CHI TIẾT DÒNG ĐANG CHỌN & BẬT/TẮT NÚT THEO BRAND.CS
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
            lblSiSo.ForeColor = (hienTai >= toiDa && toiDa > 0) ? Class.Brand.Danger : Class.Brand.TextPrimary;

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
            bool coDongTich = LayDanhSachMaDKDuocTich().Count > 0;

            Class.Brand.SetButtonState(btnDangKyMoi, true);
            Class.Brand.SetButtonState(btnDuyet, choDuyet || coDongTich);
            Class.Brand.SetButtonState(btnTuChoi, choDuyet);
            Class.Brand.SetButtonState(btnChuyenLop, daDuyetHoacDongPhi);
            Class.Brand.SetButtonState(btnHuyDangKy, daDuyetHoacDongPhi);

            txtLyDoTuChoi.ReadOnly = !choDuyet;
            txtLyDoTuChoi.BackColor = choDuyet ? Class.Brand.White : Class.Brand.Background;
        }

        private List<int> LayDanhSachMaDKDuocTich()
        {
            List<int> ds = new List<int>();
            if (dgvDangKy.Rows.Count == 0 || !dgvDangKy.Columns.Contains("Chon")) return ds;
            foreach (DataGridViewRow r in dgvDangKy.Rows)
            {
                if (r.Cells["Chon"].Value != null && Convert.ToBoolean(r.Cells["Chon"].Value))
                {
                    ds.Add(Convert.ToInt32(r.Cells["MaDK"].Value));
                }
            }
            return ds;
        }

        // =====================================================================
        // 4. NGHIỆP VỤ 1: ĐĂNG KÝ MỚI
        // =====================================================================
        private void btnDangKyMoi_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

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
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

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
                using (DbTransaction tran = Class.Functions.Conn.BeginTransaction())
                {
                    try
                    {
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
                        if (siSo >= toiDa)
                        {
                            loiList.Add("Phiếu #" + maDK + ": lớp " + tenLop + " đã đủ sĩ số tối đa (" + siSo + "/" + toiDa + ")!");
                            tran.Rollback();
                            continue;
                        }

                        ChayLenhTran(tran,
                            "UPDATE PHIEU_DANG_KY SET MaTrangThai = @TT, NgayDuyet = CAST(GETDATE() AS DATE), MaNV = @MaNV " +
                            "WHERE MaDK = @MaDK AND MaTrangThai = 0",
                            "@TT", TT_DA_DUYET,
                            "@MaNV", Class.Session.MaNV > 0 ? (object)Class.Session.MaNV : DBNull.Value,
                            "@MaDK", maDK);

                        ChayLenhTran(tran,
                            "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLop AND SiSoHienTai < SiSoToiDa",
                            "@MaLop", maLop);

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
        // 6. NGHIỆP VỤ 3: TỪ CHỐI ĐĂNG KÝ
        // =====================================================================
        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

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
                ChayLenh(
                    "UPDATE PHIEU_DANG_KY SET MaTrangThai = @TT, LyDoHuy = @LyDo, NgayHuy = CAST(GETDATE() AS DATE), MaNV = @MaNV " +
                    "WHERE MaDK = @MaDK AND MaTrangThai = 0",
                    "@TT", TT_DA_HUY,
                    "@LyDo", "Từ chối: " + lyDo,
                    "@MaNV", Class.Session.MaNV > 0 ? (object)Class.Session.MaNV : DBNull.Value,
                    "@MaDK", maDKDangChon);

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
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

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
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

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
        // 9. HÀM HỖ TRỢ TRUY CẬP CSDL
        // =====================================================================
        internal void BaoLoi(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        internal DbCommand TaoLenh(string sql, DbTransaction tran, params object[] thamSo)
        {
            DbCommand cmd = Class.Functions.Conn.CreateCommand();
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
    }

    // =========================================================================
    // HỘP THOẠI NHỎ 1: ĐĂNG KÝ MỚI (đồng bộ màu Brand.cs)
    // =========================================================================
    internal class DlgDangKyMoi : Form
    {
        private readonly frmDangKy parent;
        private ComboBox cboHocVien;
        private ComboBox cboLopHoc;
        private Label lblSiSo;
        private Label lblHocPhi;
        private Button btnLuu;
        private Button btnHuy;

        private DataTable dtLop;
        private decimal hocPhiHienTai = 0;
        public int MaDKMoi { get; private set; }

        public DlgDangKyMoi(frmDangKy parentForm)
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
            this.BackColor = Class.Brand.Background;
            this.ForeColor = Class.Brand.TextPrimary;
            this.Font = Class.Brand.Body;

            Label l1 = new Label { Text = "Học viên:", Location = new Point(20, 24), AutoSize = true };
            cboHocVien = new ComboBox { Location = new Point(130, 20), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };

            Label l2 = new Label { Text = "Lớp đăng ký:", Location = new Point(20, 66), AutoSize = true };
            cboLopHoc = new ComboBox { Location = new Point(130, 62), Size = new Size(315, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLopHoc.SelectedIndexChanged += cboLopHoc_SelectedIndexChanged;

            Label l3 = new Label { Text = "Sĩ số lớp:", Location = new Point(20, 108), AutoSize = true };
            lblSiSo = new Label { Text = "---", Location = new Point(130, 108), AutoSize = true, Font = Class.Brand.BodyBold };

            Label l4 = new Label { Text = "Học phí áp dụng:", Location = new Point(20, 144), AutoSize = true };
            lblHocPhi = new Label { Text = "0 VNĐ", Location = new Point(130, 144), AutoSize = true, Font = Class.Brand.BodyBold, ForeColor = Class.Brand.PrimaryBlue };

            btnLuu = new Button
            {
                Text = "Tạo phiếu đăng ký",
                Location = new Point(185, 198),
                Size = new Size(160, 38),
                Tag = "primary"
            };
            btnLuu.Click += btnLuu_Click;

            btnHuy = new Button
            {
                Text = "Hủy",
                Location = new Point(355, 198),
                Size = new Size(90, 38),
                Tag = "outline",
                DialogResult = DialogResult.Cancel
            };

            this.Controls.AddRange(new Control[] { l1, cboHocVien, l2, cboLopHoc, l3, lblSiSo, l4, lblHocPhi, btnLuu, btnHuy });
            this.CancelButton = btnHuy;
            Class.Brand.Apply(this);
        }

        private void NapDuLieu()
        {
            DataTable dtHV = parent.LayBang(
                "SELECT MaHV, CAST(MaHV AS nvarchar(10)) + N' - ' + HoTen + N' (' + SDT + N')' AS HienThi " +
                "FROM HOC_VIEN ORDER BY HoTen");
            cboHocVien.DataSource = dtHV;
            cboHocVien.DisplayMember = "HienThi";
            cboHocVien.ValueMember = "MaHV";

            dtLop = parent.LayBang(
                "SELECT l.MaLop, l.TenLop + N' (' + CAST(l.SiSoHienTai AS varchar(10)) + '/' + CAST(l.SiSoToiDa AS varchar(10)) + N')' AS HienThi, " +
                "       l.MaKhoa, l.SiSoHienTai, l.SiSoToiDa, " +
                "       ISNULL((SELECT TOP 1 SoTien FROM MUC_HOC_PHI m WHERE m.MaKhoa = l.MaKhoa AND m.NgayApDung <= CAST(GETDATE() AS DATE) " +
                "               AND (m.NgayHetHan IS NULL OR m.NgayHetHan >= CAST(GETDATE() AS DATE)) ORDER BY m.NgayApDung DESC), 0) AS HocPhi " +
                "FROM LOP_HOC l " +
                "WHERE l.TinhTrang = N'Đang tuyển sinh' " +
                "ORDER BY l.TenLop");
            cboLopHoc.DataSource = dtLop;
            cboLopHoc.DisplayMember = "HienThi";
            cboLopHoc.ValueMember = "MaLop";

            if (dtLop.Rows.Count > 0) CapNhatThongTinLop();
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinLop();
        }

        private void CapNhatThongTinLop()
        {
            DataRowView r = cboLopHoc.SelectedItem as DataRowView;
            if (r == null) return;

            int hienTai = Convert.ToInt32(r["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(r["SiSoToiDa"]);
            hocPhiHienTai = Convert.ToDecimal(r["HocPhi"]);

            lblSiSo.Text = hienTai + " / " + toiDa + (hienTai >= toiDa ? " (ĐÃ ĐỦ SĨ SỐ)" : " (Còn " + (toiDa - hienTai) + " chỗ)");
            lblSiSo.ForeColor = (hienTai >= toiDa) ? Class.Brand.Danger : Class.Brand.TextPrimary;
            lblHocPhi.Text = hocPhiHienTai.ToString("#,##0") + " VNĐ";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboHocVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboLopHoc.SelectedValue == null)
            {
                MessageBox.Show("Không có lớp đang tuyển sinh để đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rLop = cboLopHoc.SelectedItem as DataRowView;
            int maHV = Convert.ToInt32(cboHocVien.SelectedValue);
            int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);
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
                int trung = Convert.ToInt32(parent.LayMotGiaTri(
                    "SELECT COUNT(*) FROM PHIEU_DANG_KY WHERE MaHV = @MaHV AND MaLop = @MaLop AND MaTrangThai IN (0, 1, 2)",
                    "@MaHV", maHV, "@MaLop", maLop));
                if (trung > 0)
                {
                    MessageBox.Show("Học viên này đã có phiếu đăng ký còn hiệu lực ở lớp này!", "Trùng đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                object moi = parent.LayMotGiaTri(
                    "INSERT INTO PHIEU_DANG_KY (MaHV, MaLop, MaNV, MaTrangThai, NgayDangKy, HocPhiPhaiDong) " +
                    "VALUES (@MaHV, @MaLop, NULL, 0, CAST(GETDATE() AS DATE), @HocPhi); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS int);",
                    "@MaHV", maHV, "@MaLop", maLop, "@HocPhi", hocPhiHienTai);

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
    // HỘP THOẠI NHỎ 2: CHUYỂN LỚP (QT3 – đồng bộ màu Brand.cs)
    // =========================================================================
    internal class DlgChuyenLop : Form
    {
        private readonly frmDangKy parent;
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

        public DlgChuyenLop(frmDangKy parentForm, DataRowView dong)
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

            Label lblInfo = new Label
            {
                Text = "Học viên: " + tenHV + "  |  Lớp hiện tại: " + tenLopCu,
                Location = new Point(20, 18),
                AutoSize = true,
                Tag = "value"
            };

            Label l1 = new Label { Text = "Chuyển sang lớp:", Location = new Point(20, 56), AutoSize = true };
            cboLopMoi = new ComboBox { Location = new Point(150, 52), Size = new Size(325, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboLopMoi.SelectedIndexChanged += (s, e) => CapNhatTrangThaiLopMoi();

            lblTrangThaiLopMoi = new Label { Text = "Chỉ chuyển trong cùng khóa học, giữ nguyên học phí.", Location = new Point(150, 86), AutoSize = true, Tag = "muted" };

            Label l2 = new Label { Text = "Buổi cuối lớp cũ:", Location = new Point(20, 120), AutoSize = true };
            numBuoiCuoi = new NumericUpDown { Location = new Point(150, 116), Size = new Size(100, 27), Minimum = 0, Maximum = 100 };

            Label l3 = new Label { Text = "Lý do chuyển:", Location = new Point(20, 158), AutoSize = true };
            txtLyDo = new TextBox { Location = new Point(150, 154), Size = new Size(325, 68), Multiline = true, MaxLength = 255 };

            btnXacNhan = new Button
            {
                Text = "Xác nhận chuyển lớp",
                Location = new Point(205, 246),
                Size = new Size(170, 38),
                Tag = "accent"
            };
            btnXacNhan.Click += btnXacNhan_Click;

            Button btnHuy = new Button { Text = "Hủy", Location = new Point(385, 246), Size = new Size(90, 38), Tag = "outline", DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblInfo, l1, cboLopMoi, lblTrangThaiLopMoi, l2, numBuoiCuoi, l3, txtLyDo, btnXacNhan, btnHuy });
            this.CancelButton = btnHuy;
            Class.Brand.Apply(this);
        }

        private void NapDuLieu()
        {
            DataTable dt = parent.LayBang(
                "SELECT MaLop, TenLop + N' (' + CAST(SiSoHienTai AS varchar(10)) + '/' + CAST(SiSoToiDa AS varchar(10)) + N' - ' + TinhTrang + N')' AS HienThi, " +
                "       SiSoHienTai, SiSoToiDa " +
                "FROM LOP_HOC " +
                "WHERE MaKhoa = @MaKhoa AND MaLop <> @MaLopCu AND TinhTrang IN (N'Đang tuyển sinh', N'Đang diễn ra') " +
                "ORDER BY TenLop",
                "@MaKhoa", maKhoa, "@MaLopCu", maLopCu);

            cboLopMoi.DataSource = dt;
            cboLopMoi.DisplayMember = "HienThi";
            cboLopMoi.ValueMember = "MaLop";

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
            DataRowView r = cboLopMoi.SelectedItem as DataRowView;
            if (r == null)
            {
                lblTrangThaiLopMoi.Text = "Không có lớp khác cùng khóa học để chuyển!";
                lblTrangThaiLopMoi.ForeColor = Class.Brand.Danger;
                Class.Brand.SetButtonState(btnXacNhan, false);
                return;
            }
            int hienTai = Convert.ToInt32(r["SiSoHienTai"]);
            int toiDa = Convert.ToInt32(r["SiSoToiDa"]);
            if (hienTai >= toiDa)
            {
                lblTrangThaiLopMoi.Text = "Sĩ số " + hienTai + "/" + toiDa + ". Lớp đã đủ sĩ số tối đa, không thể chuyển!";
                lblTrangThaiLopMoi.ForeColor = Class.Brand.Danger;
                Class.Brand.SetButtonState(btnXacNhan, false);
            }
            else
            {
                lblTrangThaiLopMoi.Text = "Lớp mới còn " + (toiDa - hienTai) + " chỗ trống, đủ điều kiện chuyển lớp.";
                lblTrangThaiLopMoi.ForeColor = Class.Brand.PrimaryBlue;
                Class.Brand.SetButtonState(btnXacNhan, true);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboLopMoi.SelectedValue == null) return;
            int maLopMoi = Convert.ToInt32(cboLopMoi.SelectedValue);
            int buoiCuoi = (int)numBuoiCuoi.Value;
            string lyDo = txtLyDo.Text.Trim();

            if (lyDo == "")
            {
                MessageBox.Show("Vui lòng nhập lý do chuyển lớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus();
                return;
            }

            using (DbTransaction tran = Class.Functions.Conn.BeginTransaction())
            {
                try
                {
                    DataTable dtMoi = parent.LayBangTran(tran,
                        "SELECT SiSoHienTai, SiSoToiDa, MaKhoa FROM LOP_HOC WITH (UPDLOCK, ROWLOCK) WHERE MaLop = @MaLopMoi",
                        "@MaLopMoi", maLopMoi);

                    if (dtMoi.Rows.Count == 0 || Convert.ToInt32(dtMoi.Rows[0]["MaKhoa"]) != maKhoa)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lớp đích không thuộc cùng khóa học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Convert.ToInt32(dtMoi.Rows[0]["SiSoHienTai"]) >= Convert.ToInt32(dtMoi.Rows[0]["SiSoToiDa"]))
                    {
                        tran.Rollback();
                        MessageBox.Show("Lớp mới đã đủ sĩ số tối đa, không thể chuyển!", "Lỗi sĩ số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int rCu = parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLop = @MaLopCu AND SiSoHienTai > 0",
                        "@MaLopCu", maLopCu);

                    int rMoi = parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLopMoi AND SiSoHienTai < SiSoToiDa",
                        "@MaLopMoi", maLopMoi);

                    if (rCu == 0 || rMoi == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("Không thể cập nhật sĩ số 2 lớp nhất quán. Giao dịch đã được hoàn tác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    parent.ChayLenhTran(tran,
                        "UPDATE PHIEU_DANG_KY SET MaLop = @MaLopMoi WHERE MaDK = @MaDK",
                        "@MaLopMoi", maLopMoi, "@MaDK", maDK);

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
    // HỘP THOẠI NHỎ 3: HỦY ĐĂNG KÝ & HOÀN PHÍ (QT4 – đồng bộ màu Brand.cs)
    // =========================================================================
    internal class DlgHuyDangKy : Form
    {
        private readonly frmDangKy parent;
        private readonly int maDK;
        private readonly int maLop;
        private readonly int maTrangThai;
        private readonly string tenHV;
        private readonly string tenLop;
        private readonly decimal hocPhi;
        private readonly DateTime ngayBatDau;

        private decimal soTienHoan = 0;
        private int tyLeHoan = 0;

        private ComboBox cboHinhThucHoan;
        private TextBox txtLyDo;

        public DlgHuyDangKy(frmDangKy parentForm, DataRowView dong)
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

        private void TinhHoanPhi()
        {
            if (maTrangThai != 2)
            {
                tyLeHoan = 0;
                soTienHoan = 0;
                return;
            }

            object daThuObj = parent.LayMotGiaTri(
                "SELECT TOP 1 SoTien FROM PHIEU_THANH_TOAN WHERE MaDK = @MaDK AND LoaiPhieu = N'Thu'",
                "@MaDK", maDK);
            decimal soTienDaThu = (daThuObj != null && daThuObj != DBNull.Value) ? Convert.ToDecimal(daThuObj) : hocPhi;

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

            Label lblInfo = new Label
            {
                Text = "Học viên: " + tenHV + "  |  Lớp: " + tenLop,
                Location = new Point(20, 16),
                AutoSize = true,
                Tag = "value"
            };

            Label lblQuyTac = new Label
            {
                Text = "Quy tắc hoàn phí (áp dụng khi Đã đóng học phí):\n" +
                       "• Trước khai giảng (" + ngayBatDau.ToString("dd/MM/yyyy") + "): Hoàn 100%\n" +
                       "• Trong 14 ngày đầu từ ngày khai giảng: Hoàn 50%  |  Từ ngày 15 trở đi: 0%",
                Location = new Point(20, 44),
                AutoSize = true,
                Tag = "note"
            };

            Label lblKetQua = new Label
            {
                Text = "Tỷ lệ hoàn: " + tyLeHoan + "%   |   Số tiền hoàn dự kiến: " + soTienHoan.ToString("#,##0") + " VNĐ",
                Location = new Point(20, 112),
                AutoSize = true,
                Tag = "value"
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
                Tag = "danger"
            };
            btnXacNhan.Click += btnXacNhan_Click;

            Button btnBoQua = new Button { Text = "Đóng", Location = new Point(395, 286), Size = new Size(90, 38), Tag = "outline", DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblInfo, lblQuyTac, lblKetQua, lHT, cboHinhThucHoan, lLyDo, txtLyDo, btnXacNhan, btnBoQua });
            this.CancelButton = btnBoQua;
            Class.Brand.Apply(this);

            lblKetQua.ForeColor = (soTienHoan > 0) ? Class.Brand.PrimaryBlue : Class.Brand.TextSecondary;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string lyDo = txtLyDo.Text.Trim();
            if (lyDo == "")
            {
                MessageBox.Show("Vui lòng nhập lý do hủy đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus();
                return;
            }

            if (MessageBox.Show("Xác nhận hủy phiếu đăng ký #" + maDK + " và giảm sĩ số lớp " + tenLop + "?",
                                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (DbTransaction tran = Class.Functions.Conn.BeginTransaction())
            {
                try
                {
                    int kq = parent.ChayLenhTran(tran,
                        "UPDATE PHIEU_DANG_KY SET MaTrangThai = 3, LyDoHuy = @LyDo, NgayHuy = CAST(GETDATE() AS DATE) " +
                        "WHERE MaDK = @MaDK AND MaTrangThai IN (1, 2)",
                        "@LyDo", lyDo, "@MaDK", maDK);

                    if (kq == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("Phiếu đăng ký không ở trạng thái hợp lệ để hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    parent.ChayLenhTran(tran,
                        "UPDATE LOP_HOC SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLop = @MaLop AND SiSoHienTai > 0",
                        "@MaLop", maLop);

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

                        int maNV = (Class.Session.MaNV > 0) ? Class.Session.MaNV : 1;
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