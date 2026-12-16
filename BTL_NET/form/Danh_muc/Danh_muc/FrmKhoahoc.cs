using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BTL_NET.Functions;

namespace BTL_NET.form
{
    /// <summary>
    /// FrmKhoahoc – Quản lý danh mục khóa học (Hướng A: giữ nguyên bảng KHOA_HOC 4 cột,
    /// MaKhoa tự tăng không cho sửa, nút Xóa kiểm tra ràng buộc khóa ngoại LOP_HOC và MUC_HOC_PHI).
    /// Tích hợp nút "Lớp học" để mở FrmLophoc lọc sẵn theo khóa học đang chọn.
    /// Phân quyền 2 lớp (Giao diện + FuncKhoahoc):
    ///   - Admin: Toàn quyền (Xem, Tìm kiếm, Lớp học, Thêm, Sửa, Xóa theo ràng buộc).
    ///   - Nhân viên tuyển sinh: Chỉ Xem, Tìm kiếm và Lớp học (khóa Thêm, Sửa, Xóa).
    ///   - Các vai trò khác (Kế toán, Giảng viên): Chặn truy cập ngay khi mở form.
    /// </summary>
    public partial class FrmKhoahoc : Form
    {
        enum CheDo { Xem, Them, Sua }
        CheDo cheDo = CheDo.Xem;

        bool dangNap = false;
        int maKhoaDangChon = 0;
        DataTable bangKhoaHoc;

        public FrmKhoahoc()
        {
            InitializeComponent();
            DongBoCoChuGiaoDien();

            // Gắn sự kiện cho các điều khiển
            this.btnTim.Click += new EventHandler(this.btnTim_Click);
            this.btnLamMoi.Click += new EventHandler(this.btnLamMoi_Click);
            this.btnXemLop.Click += new EventHandler(this.btnXemLop_Click);
            this.txtTim.KeyDown += new KeyEventHandler(this.txtTim_KeyDown);
            this.dgvKhoaHoc.SelectionChanged += new EventHandler(this.dgvKhoaHoc_SelectionChanged);
            this.btnThem.Click += new EventHandler(this.btnThem_Click);
            this.btnSua.Click += new EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new EventHandler(this.btnXoa_Click);
            this.btnLuu.Click += new EventHandler(this.btnLuu_Click);
            this.btnHuy.Click += new EventHandler(this.btnHuy_Click);
            this.FormClosed += new FormClosedEventHandler(this.FrmKhoahoc_FormClosed);
        }

        // Đồng bộ cỡ chữ giống FrmLophoc: nhãn 10pt, ô nhập liệu 11pt
        private void DongBoCoChuGiaoDien()
        {
            Font fontNhan = new Font("Segoe UI", 10F, FontStyle.Regular);
            Font fontONhap = new Font("Segoe UI", 11F, FontStyle.Regular);

            lblTim.Font = fontNhan;
            txtTim.Font = fontONhap;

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
                else if (c is Label || c is RadioButton || c is CheckBox)
                {
                    c.Font = fontNhan;
                }
            }
        }

        // =====================================================================
        // 1. MỞ FORM, KIỂM TRA PHÂN QUYỀN & ĐĂNG KÝ ĐỒNG BỘ SỐ LỚP
        // =====================================================================
        private void FrmKhoahoc_Load(object sender, EventArgs e)
        {
            if (!FuncKhoahoc.CoQuyenXem())
            {
                MessageBox.Show("Vai trò \"" + FuncKhoahoc.LayVaiTroHienTai() + "\" không có quyền truy cập Quản lý khóa học!",
                                "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            if (!FuncKhoahoc.CoQuyenChinhSua())
            {
                lblMoTaTieuDe.Text = "Quản lý danh mục khóa học và số buổi đào tạo (Chế độ chỉ xem – " + FuncKhoahoc.LayVaiTroHienTai() + ")";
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

            FuncLophoc.DuLieuLopHocThayDoi -= XuLyDongBoSoLop;
            FuncLophoc.DuLieuLopHocThayDoi += XuLyDongBoSoLop;

            LoadDanhSach(0);
        }

        private void FrmKhoahoc_FormClosed(object sender, FormClosedEventArgs e)
        {
            FuncLophoc.DuLieuLopHocThayDoi -= XuLyDongBoSoLop;
        }

        private void XuLyDongBoSoLop()
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(XuLyDongBoSoLop));
                return;
            }
            if (cheDo == CheDo.Xem)
            {
                LoadDanhSach(maKhoaDangChon);
            }
        }

        private void ThongBaoKhongQuyenSua()
        {
            MessageBox.Show("Bạn không có quyền thực hiện thao tác này!\nChỉ Admin mới được thêm, sửa hoặc xóa khóa học.",
                            "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        // =====================================================================
        // 2. NẠP DANH SÁCH, TÌM KIẾM & XEM LỚP HỌC THEO KHÓA
        // =====================================================================
        public void LoadDanhSach(int maKhoaCanChon)
        {
            try
            {
                dangNap = true;

                bangKhoaHoc = FuncKhoahoc.LayDanhSachKhoaHoc(txtTim.Text);
                dgvKhoaHoc.RowTemplate.Height = 36;
                dgvKhoaHoc.DataSource = bangKhoaHoc;
                CauHinhLuoi();

                lblTongSo.Text = "Có (" + bangKhoaHoc.Rows.Count + ") khóa học";

                ChonDong(maKhoaCanChon > 0 ? maKhoaCanChon : maKhoaDangChon);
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
            if (dgvKhoaHoc.Columns.Count == 0) return;


            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvKhoaHoc.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvKhoaHoc.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgvKhoaHoc.ColumnHeadersHeight = 40;
            dgvKhoaHoc.RowTemplate.Height = 36;

            dgvKhoaHoc.Columns["MaKhoaHT"].HeaderText = "Mã khóa";
            dgvKhoaHoc.Columns["TenKhoaHoc"].HeaderText = "Tên khóa học";
            dgvKhoaHoc.Columns["SoBuoiHoc"].HeaderText = "Số buổi";
            dgvKhoaHoc.Columns["SoLop"].HeaderText = "Số lớp";
            dgvKhoaHoc.Columns["HocPhiHienHanh"].HeaderText = "Học phí hiện hành";

            dgvKhoaHoc.Columns["MaKhoaHT"].MinimumWidth = 80;
            dgvKhoaHoc.Columns["MaKhoaHT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.Columns["SoBuoiHoc"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.Columns["SoLop"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhoaHoc.Columns["HocPhiHienHanh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvKhoaHoc.Columns["HocPhiHienHanh"].DefaultCellStyle.Format = "#,##0";
            dgvKhoaHoc.Columns["HocPhiHienHanh"].DefaultCellStyle.NullValue = "Chưa thiết lập";

            dgvKhoaHoc.Columns["MaKhoaHT"].FillWeight = 72;
            dgvKhoaHoc.Columns["TenKhoaHoc"].FillWeight = 220;
            dgvKhoaHoc.Columns["SoBuoiHoc"].FillWeight = 72;
            dgvKhoaHoc.Columns["SoLop"].FillWeight = 68;
            dgvKhoaHoc.Columns["HocPhiHienHanh"].FillWeight = 135;

            foreach (string ten in new string[] { "MaKhoa", "MoTa" })
            {
                if (dgvKhoaHoc.Columns.Contains(ten)) dgvKhoaHoc.Columns[ten].Visible = false;
            }

            foreach (DataGridViewRow dong in dgvKhoaHoc.Rows)
            {
                dong.Height = 36;
            }
        }

        private void ChonDong(int maKhoa)
        {
            if (maKhoa <= 0) return;
            foreach (DataGridViewRow dong in dgvKhoaHoc.Rows)
            {
                if (Convert.ToInt32(dong.Cells["MaKhoa"].Value) == maKhoa)
                {
                    dgvKhoaHoc.CurrentCell = dong.Cells["MaKhoaHT"];
                    dong.Selected = true;
                    return;
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSach(0);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            LoadDanhSach(0);
        }

        private void btnXemLop_Click(object sender, EventArgs e)
        {
            if (maKhoaDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một khóa học để xem danh sách lớp!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FrmLophoc frm = new FrmLophoc(maKhoaDangChon))
            {
                frm.ShowDialog(this);
            }

            // Nạp lại danh sách để cập nhật cột "Số lớp" nếu vừa thêm/sửa lớp bên FrmLophoc
            LoadDanhSach(maKhoaDangChon);
        }

        private void txtTim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadDanhSach(0);
            }
        }

        // =====================================================================
        // 3. CHI TIẾT DÒNG ĐANG CHỌN & TRẠNG THÁI GIAO DIỆN
        // =====================================================================
        private void dgvKhoaHoc_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || cheDo != CheDo.Xem) return;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private DataRowView DongDangChon()
        {
            if (dgvKhoaHoc.CurrentRow == null) return null;
            return dgvKhoaHoc.CurrentRow.DataBoundItem as DataRowView;
        }

        private void HienThiChiTiet()
        {
            DataRowView dong = DongDangChon();
            if (dong == null)
            {
                maKhoaDangChon = 0;
                XoaTrangChiTiet();
                return;
            }

            maKhoaDangChon = Convert.ToInt32(dong["MaKhoa"]);
            txtMaKhoa.Text = Convert.ToString(dong["MaKhoaHT"]);
            txtTenKhoa.Text = Convert.ToString(dong["TenKhoaHoc"]);

            decimal soBuoi = Convert.ToDecimal(dong["SoBuoiHoc"]);
            if (soBuoi < numSoBuoi.Minimum) soBuoi = numSoBuoi.Minimum;
            if (soBuoi > numSoBuoi.Maximum) soBuoi = numSoBuoi.Maximum;
            numSoBuoi.Value = soBuoi;

            txtSoLop.Text = Convert.ToString(dong["SoLop"]);

            if (dong["HocPhiHienHanh"] != DBNull.Value)
                txtHocPhi.Text = Convert.ToDecimal(dong["HocPhiHienHanh"]).ToString("#,##0");
            else
                txtHocPhi.Text = "Chưa thiết lập";

            txtMoTa.Text = dong["MoTa"] == DBNull.Value ? "" : Convert.ToString(dong["MoTa"]);
        }

        private void XoaTrangChiTiet()
        {
            txtMaKhoa.Text = "";
            txtTenKhoa.Text = "";
            numSoBuoi.Value = 12;
            txtSoLop.Text = "0";
            txtHocPhi.Text = "";
            txtMoTa.Text = "";
        }

        private void CapNhatGiaoDien()
        {
            bool duocSua = FuncKhoahoc.CoQuyenChinhSua();
            bool dangNhap = (cheDo != CheDo.Xem) && duocSua;
            Color nenO = dangNhap ? Color.White : Color.FromArgb(240, 244, 248);

            // Mã khóa (tự tăng), Số lớp mở, Học phí hiện hành LUÔN chỉ đọc
            txtMaKhoa.ReadOnly = true;
            txtMaKhoa.BackColor = Color.FromArgb(240, 244, 248);
            txtSoLop.ReadOnly = true;
            txtSoLop.BackColor = Color.FromArgb(240, 244, 248);
            txtHocPhi.ReadOnly = true;
            txtHocPhi.BackColor = Color.FromArgb(240, 244, 248);

            txtTenKhoa.ReadOnly = !dangNhap;
            txtTenKhoa.BackColor = nenO;
            numSoBuoi.Enabled = dangNhap;
            txtMoTa.ReadOnly = !dangNhap;
            txtMoTa.BackColor = nenO;

            // Khóa vùng tìm kiếm và danh sách khi đang Thêm/Sửa
            txtTim.Enabled = !dangNhap;
            dgvKhoaHoc.Enabled = !dangNhap;
            DatTrangThaiNut(btnTim, !dangNhap);
            DatTrangThaiNut(btnLamMoi, !dangNhap);

            bool coDong = (maKhoaDangChon > 0);
            DatTrangThaiNut(btnXemLop, !dangNhap && coDong);
            DatTrangThaiNut(btnThem, !dangNhap && duocSua);
            DatTrangThaiNut(btnSua, !dangNhap && coDong && duocSua);
            DatTrangThaiNut(btnXoa, !dangNhap && coDong && duocSua);
            DatTrangThaiNut(btnLuu, dangNhap);
            DatTrangThaiNut(btnHuy, dangNhap);
        }

        // =====================================================================
        // 4. CÁC NÚT THAO TÁC: THÊM – SỬA – XÓA – LƯU – BỎ QUA
        // =====================================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncKhoahoc.CoQuyenChinhSua()) { ThongBaoKhongQuyenSua(); return; }

            cheDo = CheDo.Them;
            XoaTrangChiTiet();
            txtMaKhoa.Text = "(tự động)";
            txtHocPhi.Text = "Thiết lập tại Mức học phí";
            CapNhatGiaoDien();
            txtTenKhoa.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncKhoahoc.CoQuyenChinhSua()) { ThongBaoKhongQuyenSua(); return; }
            if (maKhoaDangChon == 0)
            {
                MessageBox.Show("Bạn chưa chọn khóa học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cheDo = CheDo.Sua;
            CapNhatGiaoDien();
            txtTenKhoa.Focus();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            cheDo = CheDo.Xem;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FuncKhoahoc.CoQuyenChinhSua()) { ThongBaoKhongQuyenSua(); return; }

            string tenKhoa = txtTenKhoa.Text.Trim();
            int soBuoi = (int)numSoBuoi.Value;
            string moTa = txtMoTa.Text.Trim();

            if (tenKhoa == "")
            {
                Canh("Bạn phải nhập tên khóa học!", txtTenKhoa);
                return;
            }
            if (soBuoi <= 0)
            {
                Canh("Số buổi học phải lớn hơn 0!", numSoBuoi);
                return;
            }

            int maKhoa = (cheDo == CheDo.Sua) ? maKhoaDangChon : 0;

            try
            {
                if (FuncKhoahoc.KiemTraTrungTen(tenKhoa, maKhoa))
                {
                    Canh("Tên khóa học này đã tồn tại, vui lòng nhập tên khác!", txtTenKhoa);
                    return;
                }

                if (cheDo == CheDo.Sua)
                {
                    int maxBuoiDaXep = FuncKhoahoc.LayBuoiHocLonNhatDaXep(maKhoa);
                    if (maxBuoiDaXep > 0 && soBuoi < maxBuoiDaXep)
                    {
                        Canh("Khóa học đang có lớp đã xếp lịch đến buổi " + maxBuoiDaXep +
                             ". Không thể giảm số buổi học xuống nhỏ hơn " + maxBuoiDaXep + "!", numSoBuoi);
                        return;
                    }

                    int soDong = FuncKhoahoc.CapNhatKhoaHoc(maKhoa, tenKhoa, soBuoi, moTa);
                    if (soDong == 0)
                    {
                        MessageBox.Show("Không tìm thấy khóa học cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    cheDo = CheDo.Xem;
                    LoadDanhSach(maKhoa);
                    FuncKhoahoc.ThongBaoKhoaHocThayDoi();
                    MessageBox.Show("Cập nhật khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int maMoi = FuncKhoahoc.ThemKhoaHoc(tenKhoa, soBuoi, moTa);

                    txtTim.Clear();
                    cheDo = CheDo.Xem;
                    LoadDanhSach(maMoi);
                    FuncKhoahoc.ThongBaoKhoaHocThayDoi();
                    MessageBox.Show("Đã thêm khóa học mới (mã KH" + maMoi.ToString("00") + ")!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FuncKhoahoc.CoQuyenChinhSua()) { ThongBaoKhongQuyenSua(); return; }
            if (maKhoaDangChon == 0)
            {
                MessageBox.Show("Bạn chưa chọn khóa học nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Kiểm tra ràng buộc khóa ngoại trước khi hiện hộp thoại xác nhận xóa
                int[] dem = FuncKhoahoc.DemDuLieuLienQuan(maKhoaDangChon);
                if (dem[0] > 0 || dem[1] > 0)
                {
                    MessageBox.Show(
                        "Không thể xóa khóa học \"" + txtTenKhoa.Text + "\"!\n" +
                        "Lý do: Khóa học đang có " + dem[0] + " lớp học và " + dem[1] + " mức học phí liên quan.",
                        "Ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult kq = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khóa học \"" + txtTenKhoa.Text + "\" (" + txtMaKhoa.Text + ") không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;

                int soDong = FuncKhoahoc.XoaKhoaHoc(maKhoaDangChon);
                if (soDong > 0)
                {
                    maKhoaDangChon = 0;
                    LoadDanhSach(0);
                    FuncKhoahoc.ThongBaoKhoaHocThayDoi();
                    MessageBox.Show("Đã xóa khóa học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void DatTrangThaiNut(FontAwesome.Sharp.IconButton nut, bool bat)
        {
            nut.Enabled = bat;
            if (!bat)
            {
                nut.BackColor = Color.FromArgb(213, 222, 232);
                nut.ForeColor = Color.FromArgb(100, 116, 139);
                nut.IconColor = nut.ForeColor;
                nut.FlatAppearance.BorderSize = 0;
                return;
            }

            switch (Convert.ToString(nut.Tag))
            {
                case "outline":
                    nut.BackColor = Color.White;
                    nut.ForeColor = Color.FromArgb(17, 44, 74);
                    nut.FlatAppearance.BorderSize = 1;
                    break;
                case "danger":
                    nut.BackColor = Color.White;
                    nut.ForeColor = Color.FromArgb(200, 40, 40);
                    nut.FlatAppearance.BorderSize = 1;
                    break;
                case "accent":
                    nut.BackColor = Color.FromArgb(40, 120, 184);
                    nut.ForeColor = Color.White;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
                default:
                    nut.BackColor = Color.FromArgb(17, 44, 74);
                    nut.ForeColor = Color.White;
                    nut.FlatAppearance.BorderSize = 0;
                    break;
            }
            nut.IconColor = nut.ForeColor;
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
