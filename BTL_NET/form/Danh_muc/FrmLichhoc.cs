using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BTL_NET.Functions;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
    public partial class FrmLichhoc : Form
    {
        private Users Nguoidung;
        public FrmLichhoc(Users user) : this()
        {
            Nguoidung = user;
        }
        private void ApDungPhanQuyen()
        {
            bool dangNhap = cheDo != "";
            bool duocThem = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Them);
            bool duocSua = FuncPhanquyen.CoQuyen( Nguoidung, DoiTuong.LichHoc, ThaoTac.Sua);
            bool duocXoa = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xoa);
            bool coDong = dgridLichhoc.CurrentRow != null && !string.IsNullOrWhiteSpace(txtMalichhoc.Text);

            btnThem.Enabled = !dangNhap;
            btnSua.Enabled = !dangNhap && coDong;
            btnXoa.Enabled = !dangNhap && coDong;

            btnLuu.Enabled = dangNhap &&
                ((cheDo == "them" && duocThem) ||
                 (cheDo == "sua" && duocSua));

            btnBoqua.Enabled = dangNhap;

            dgridLichhoc.Enabled = !dangNhap;
            txtTimkiem.Enabled = !dangNhap;
            cboLoclop.Enabled = !dangNhap;
            cboLocca.Enabled = !dangNhap;
            dtpLocNgay.Enabled = !dangNhap;
            btnXuat.Enabled = !dangNhap && FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem);
            btnLammoi.Enabled = !dangNhap;

            cboLophoc.Enabled = dangNhap && cheDo == "them";
            dtpNgayhoc.Enabled = dangNhap;
            nudBuoiso.Enabled = dangNhap;
            rdoCasang.Enabled = dangNhap;
            rdoCachieu.Enabled = dangNhap;
            rdoCatoi.Enabled = dangNhap;
            cboPhonghoc.Enabled = dangNhap;
        }
        string cheDo = "";      // "them" hoặc "sua"
        bool daNap = false;     // tránh lọc khi form chưa nạp xong

        // Giá trị ca học phải giống hệt ràng buộc CHECK trong bảng LICH_HOC
        const string PLACEHOLDER = "Tìm lớp, phòng, GV...";
        const string CA_SANG = "Ca sáng (8:00–10:00)";
        const string CA_CHIEU = "Ca chiều (15:00–17:00)";
        const string CA_TOI = "Ca tối (19:00–21:00)";

        public FrmLichhoc()
        {
            InitializeComponent();
        }

        private void FrmLichhoc_Load(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
            {
                Close();
                return;
            }
            Function.Connect();

            // 1. Nạp danh sách lớp cho ô lọc Lớp học (cboLoclop)
            DataTable tblLopLoc = MaiHuong.GetDataToTable("select MaLop, TenLop from Lop_Hoc order by TenLop");
            DataRow rowAll = tblLopLoc.NewRow();
            rowAll["MaLop"] = 0;
            rowAll["TenLop"] = "Tất cả lớp";
            tblLopLoc.Rows.InsertAt(rowAll, 0);

            cboLoclop.DataSource = tblLopLoc;
            cboLoclop.DisplayMember = "TenLop";
            cboLoclop.ValueMember = "MaLop";
            cboLoclop.SelectedIndex = 0;

            // 2. Nạp danh sách ca cho ô lọc Ca học (cboLocca)
            cboLocca.Items.Clear();
            cboLocca.Items.AddRange(new object[] { "Tất cả", "Sáng", "Chiều", "Tối" });
            cboLocca.SelectedIndex = 0;

            // 3. Cấu hình ô lọc Ngày học (dtpLocNgay)
            dtpLocNgay.ShowCheckBox = true;
            dtpLocNgay.Checked = false;
            dtpLocNgay.Format = DateTimePickerFormat.Custom;
            dtpLocNgay.CustomFormat = "dd/MM/yyyy";
            dtpLocNgay.ValueChanged -= dtpLocNgay_ValueChanged;
            dtpLocNgay.ValueChanged += dtpLocNgay_ValueChanged;

            // 4. Placeholder cho ô tìm kiếm
            ThietLapPlaceholder();

            // 5. Nạp danh sách lớp cho khung nhập Thông tin (cboLophoc)
            MaiHuong.FillCombo("select MaLop, TenLop from Lop_Hoc order by TenLop",
                               cboLophoc, "MaLop", "TenLop");
            cboLophoc.SelectedIndex = -1;

            cboPhonghoc.DropDownStyle = ComboBoxStyle.DropDown;
            LoadPhongHoc();

            txtMalichhoc.ReadOnly = true;
            txtMalichhoc.Enabled = false;
            txtMalichhoc.TabStop = false;

            txtGiangvien.ReadOnly = true;
            txtGiangvien.Enabled = false;
            txtGiangvien.TabStop = false;

            txtThoigian.ReadOnly = true;
            txtThoigian.Enabled = false;
            txtThoigian.TabStop = false;

            StyleDataGridView(dgridLichhoc);

            daNap = true;
            Loaddanhsach();
            BatTatNhap(false);
        }

        // ================= HÀM CỦA FORM =================

        private void HienThiChiTiet()
        {
            if (dgridLichhoc.CurrentRow == null || !dgridLichhoc.Columns.Contains("DiemDanh")) return;
            DataGridViewRow r = dgridLichhoc.CurrentRow;
            txtMalichhoc.Text = r.Cells["MaLichHoc"].Value.ToString();
            cboLophoc.SelectedValue = r.Cells["MaLop"].Value;
            dtpNgayhoc.Value = Convert.ToDateTime(r.Cells["NgayHoc"].Value);
            nudBuoiso.Value = Convert.ToInt32(r.Cells["BuoiSo"].Value);
            string ca = r.Cells["CaHoc"].Value.ToString();
            rdoCasang.Checked = ca == "Sáng";
            rdoCachieu.Checked = ca == "Chiều";
            rdoCatoi.Checked = ca == "Tối";
            cboPhonghoc.Text = r.Cells["PhongHoc"].Value.ToString();
        }

        private void ResetValues()
        {
            txtMalichhoc.Text = "";
            cboLophoc.SelectedIndex = -1;
            txtGiangvien.Text = "";
            txtThoigian.Text = "";
            dtpNgayhoc.Value = DateTime.Today;
            nudBuoiso.Value = 1;
            rdoCasang.Checked = false;
            rdoCachieu.Checked = false;
            rdoCatoi.Checked = false;
            cboPhonghoc.Text = "";
        }

        private void BatTatNhap(bool dangNhap)
        {
            ApDungPhanQuyen();
        }

        private string LayCaHoc()
        {
            if (rdoCasang.Checked) return CA_SANG;
            if (rdoCachieu.Checked) return CA_CHIEU;
            if (rdoCatoi.Checked) return CA_TOI;
            return "";
        }

        private void Loaddanhsach()
        {
            if (!FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem)) return;
            string sql = "select lh.MaLichHoc, lh.MaLop, l.TenLop, lh.BuoiSo, lh.NgayHoc, " +
                         "case when lh.CaHoc like N'Ca sáng%' then N'Sáng' when lh.CaHoc like N'Ca chiều%' then N'Chiều' else N'Tối' end as CaHoc, " +
                         "lh.PhongHoc, nv.HoTen as GiangVien, " +
                         "case when exists (select 1 from Phieu_Diem_Danh dd where dd.MaLichHoc = lh.MaLichHoc) " +
                         "then N'Đã điểm danh' else N'Chưa' end as DiemDanh " +
                         "from Lich_Hoc lh join Lop_Hoc l on lh.MaLop = l.MaLop " +
                         "left join Nhan_Vien nv on l.MaNV = nv.MaNV where 1 = 1";

            // 1. Tìm kiếm tự do (Lớp, Phòng, Giảng viên)
            string tk = txtTimkiem.Text.Trim();
            if (tk == PLACEHOLDER) tk = "";
            tk = tk.Replace("'", "''");
            if (tk != "")
                sql += " and (l.TenLop like N'%" + tk + "%' or lh.PhongHoc like N'%" + tk + "%' or nv.HoTen like N'%" + tk + "%')";

            // 2. Lọc theo Lớp học
            if (cboLoclop.SelectedValue != null && !(cboLoclop.SelectedValue is DataRowView))
            {
                int maLopLoc = Convert.ToInt32(cboLoclop.SelectedValue);
                if (maLopLoc > 0)
                    sql += " and lh.MaLop = " + maLopLoc;
            }

            // 3. Lọc theo Ca học
            if (cboLocca.SelectedIndex > 0)
                sql += " and lh.CaHoc like N'Ca " + cboLocca.Text.ToLower() + "%'";

            // 4. Lọc theo Ngày học (khi có tích vào checkbox)
            if (dtpLocNgay.Checked)
                sql += " and CAST(lh.NgayHoc AS DATE) = " + MaiHuong.NgaySQL(dtpLocNgay.Value);

            sql += " order by l.TenLop, lh.BuoiSo";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridLichhoc.SelectionChanged -= dgridLichhoc_SelectionChanged;

            dgridLichhoc.Columns.Clear();
            dgridLichhoc.AutoGenerateColumns = true;
            dgridLichhoc.DataSource = tbl;

            // Ẩn cột tiêu đề dòng
            dgridLichhoc.RowHeadersVisible = false;

            // Đặt tên tiêu đề tiếng Việt
            dgridLichhoc.Columns["MaLichHoc"].HeaderText = "Mã lịch";
            dgridLichhoc.Columns["MaLop"].Visible = false;
            dgridLichhoc.Columns["TenLop"].HeaderText = "Lớp học";
            dgridLichhoc.Columns["BuoiSo"].HeaderText = "Buổi";
            dgridLichhoc.Columns["NgayHoc"].HeaderText = "Ngày học";
            dgridLichhoc.Columns["CaHoc"].HeaderText = "Ca học";
            dgridLichhoc.Columns["PhongHoc"].HeaderText = "Phòng";
            dgridLichhoc.Columns["GiangVien"].HeaderText = "Giảng viên";
            dgridLichhoc.Columns["DiemDanh"].HeaderText = "Điểm danh";

            // Định dạng ngày và căn chỉnh độ rộng cột
            dgridLichhoc.Columns["NgayHoc"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridLichhoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgridLichhoc.Columns["MaLichHoc"].FillWeight = 55;
            dgridLichhoc.Columns["TenLop"].FillWeight = 135;
            dgridLichhoc.Columns["BuoiSo"].FillWeight = 45;
            dgridLichhoc.Columns["NgayHoc"].FillWeight = 90;
            dgridLichhoc.Columns["CaHoc"].FillWeight = 55;
            dgridLichhoc.Columns["PhongHoc"].FillWeight = 55;
            dgridLichhoc.Columns["GiangVien"].FillWeight = 115;
            dgridLichhoc.Columns["DiemDanh"].FillWeight = 85;

            dgridLichhoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgridLichhoc.AllowUserToAddRows = false;
            dgridLichhoc.ReadOnly = true;

            foreach (DataGridViewRow r in dgridLichhoc.Rows)
                if (r.Cells["DiemDanh"].Value.ToString() == "Đã điểm danh")
                    r.DefaultCellStyle.ForeColor = Color.Gray;

            dgridLichhoc.SelectionChanged += dgridLichhoc_SelectionChanged;

            // Hiển thị tổng số buổi trên tiêu đề GroupBox
            grpDanhsach.Text = "DANH SÁCH LỊCH HỌC (" + tbl.Rows.Count + " buổi)";

            if (tbl.Rows.Count > 0)
            {
                int viTri = 0;
                int maxId = 0;
                for (int i = 0; i < dgridLichhoc.Rows.Count; i++)
                {
                    int id = Convert.ToInt32(dgridLichhoc.Rows[i].Cells["MaLichHoc"].Value);
                    if (id > maxId)
                    {
                        maxId = id;
                        viTri = i;
                    }
                }
                dgridLichhoc.CurrentCell = dgridLichhoc.Rows[viTri].Cells["TenLop"];
                dgridLichhoc.Rows[viTri].Selected = true;
                dgridLichhoc.FirstDisplayedScrollingRowIndex = viTri;
                HienThiChiTiet();
            }
            else
            {
                ResetValues();
            }
            ApDungPhanQuyen();
        }

        private void LoadPhongHoc()
        {
            cboPhonghoc.Items.Clear();
            DataTable tbl = MaiHuong.GetDataToTable("select distinct PhongHoc from Lich_Hoc order by PhongHoc");
            foreach (DataRow r in tbl.Rows)
                cboPhonghoc.Items.Add(r["PhongHoc"].ToString());
        }

        // ================= SỰ KIỆN =================

        private void dgridLichhoc_SelectionChanged(object sender, EventArgs e)
        {
            if (cheDo != "") return;

            HienThiChiTiet();
            ApDungPhanQuyen();
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            if (!daNap) return;

            if (!FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
                return;

            Loaddanhsach();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
                return;
            daNap = false;
            txtTimkiem.Text = PLACEHOLDER;
                txtTimkiem.ForeColor = Color.Gray;
            cboLoclop.SelectedIndex = 0;
            cboLocca.SelectedIndex = 0;
                dtpLocNgay.Checked = false;
            daNap = true;
            Loaddanhsach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Them))
                return;
            cheDo = "them";
            ResetValues();
            BatTatNhap(true);
            cboLophoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Sua))
                return;
            if (txtMalichhoc.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn buổi học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MaiHuong.DaDiemDanh(txtMalichhoc.Text))
            {
                MessageBox.Show("Buổi học đã điểm danh, không thể sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            cheDo = "sua";
            BatTatNhap(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xoa))
                return;
            if (txtMalichhoc.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn buổi học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MaiHuong.DaDiemDanh(txtMalichhoc.Text))
            {
                MessageBox.Show("Buổi học đã điểm danh, không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa buổi học " + txtMalichhoc.Text + " không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            string sql = "delete from Lich_Hoc where MaLichHoc = " + txtMalichhoc.Text;
            if (MaiHuong.Runsql(sql))
                MessageBox.Show("Xóa buổi học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Loaddanhsach();
            BatTatNhap(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cheDo == "them")
            {
                if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Them))
                    return;
            }
            else if (cheDo == "sua")
            {
                if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Sua))
                    return;
            }
            else
            {
                return;
            }
            string maLop = cboLophoc.SelectedValue == null ? "" : cboLophoc.SelectedValue.ToString();
            string ca = LayCaHoc();
            string loi = MaiHuong.KiemTraLichHoc(cheDo, txtMalichhoc.Text, maLop, dtpNgayhoc.Value, ca, cboPhonghoc.Text, (int)nudBuoiso.Value);
            if (loi != "")
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cheDo == "them" && dtpNgayhoc.Value.Date < DateTime.Today)
            {
                if (MessageBox.Show("Ngày học đã qua. Bạn vẫn muốn thêm?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            }

            string ngay = MaiHuong.NgaySQL(dtpNgayhoc.Value);
            string phong = cboPhonghoc.Text.Trim().Replace("'", "''");
            string sql;
            if (cheDo == "them")
            {
                sql = "insert into Lich_Hoc(MaLop, NgayHoc, CaHoc, PhongHoc, BuoiSo) values(" +
                      maLop + ", " + ngay + ", N'" + ca + "', N'" + phong + "', " + nudBuoiso.Value + ")";
            }
            else
            {
                sql = "update Lich_Hoc set NgayHoc = " + ngay + ", CaHoc = N'" + ca + "', PhongHoc = N'" + phong +
                      "', BuoiSo = " + nudBuoiso.Value + " where MaLichHoc = " + txtMalichhoc.Text +
                      " and not exists (select 1 from Phieu_Diem_Danh where MaLichHoc = " + txtMalichhoc.Text + ")";
            }

            if (MaiHuong.Runsql(sql))
            {
                MessageBox.Show("Lưu lịch học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cheDo = "";

                // Reset bộ lọc để hiện tất cả lịch học (tránh bị ẩn dòng vừa thêm)
                daNap = false;
                txtTimkiem.Text = PLACEHOLDER;
                txtTimkiem.ForeColor = Color.Gray;
                cboLoclop.SelectedIndex = 0;
                cboLocca.SelectedIndex = 0;
                dtpLocNgay.Checked = false;
                daNap = true;

                LoadPhongHoc();
                Loaddanhsach();
                BatTatNhap(false);
            }
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            cheDo = "";
            HienThiChiTiet();
            BatTatNhap(false);
        }

        private void cboLocca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!daNap) return;

            if (!FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
                return;

            Loaddanhsach();
        }

        private void cboLoclop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!daNap) return;

            if (!FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
                return;

            Loaddanhsach();
        }

        private void cboLophoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLophoc.SelectedValue == null || cboLophoc.SelectedValue is DataRowView)
            {
                txtGiangvien.Text = "";
                txtThoigian.Text = "";
                return;
            }
            DataTable tbl = MaiHuong.GetDataToTable("select nv.HoTen, l.NgayBatDau, l.NgayKetThuc, k.SoBuoiHoc, " +
                "(select isnull(max(BuoiSo), 0) from Lich_Hoc where MaLop = l.MaLop) as BuoiCuoi " +
                "from Lop_Hoc l join Khoa_Hoc k on l.MaKhoa = k.MaKhoa join Nhan_Vien nv on l.MaNV = nv.MaNV " +
                "where l.MaLop = " + cboLophoc.SelectedValue);
            if (tbl.Rows.Count == 0) return;
            DataRow r = tbl.Rows[0];
            txtGiangvien.Text = r["HoTen"].ToString();
            txtThoigian.Text = Convert.ToDateTime(r["NgayBatDau"]).ToString("dd/MM/yyyy") + " - " +
                               Convert.ToDateTime(r["NgayKetThuc"]).ToString("dd/MM/yyyy");

            if (cheDo == "them")
            {
                int buoiTiep = Convert.ToInt32(r["BuoiCuoi"]) + 1;
                if (buoiTiep > Convert.ToInt32(r["SoBuoiHoc"]))
                    MessageBox.Show("Lớp này đã xếp đủ số buổi của khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    nudBuoiso.Value = buoiTiep;
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;

            // Tiêu đề cột xanh navy đậm, giữ nguyên màu khi chọn dòng
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(17, 44, 74);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(17, 44, 74);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;

            // Dòng dữ liệu & màu chọn xanh nhạt
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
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

        private void ThietLapPlaceholder()
        {
            txtTimkiem.Text = PLACEHOLDER;
            txtTimkiem.ForeColor = Color.Gray;

            txtTimkiem.Enter += (s, e) =>
            {
                if (txtTimkiem.Text == PLACEHOLDER)
                {
                    txtTimkiem.Text = "";
                    txtTimkiem.ForeColor = Color.Black;
                }
            };
            txtTimkiem.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTimkiem.Text))
                {
                    txtTimkiem.Text = PLACEHOLDER;
                    txtTimkiem.ForeColor = Color.Gray;
                }
            };
        }

        private void dtpLocNgay_ValueChanged(object sender, EventArgs e)
        {
            if (!daNap) return;
            Loaddanhsach();
        }

        private static string CsvCell(object value)
        {
            string t = Convert.ToString(value) ?? "";
            if (t.Length > 0 && "=+-@".IndexOf(t[0]) >= 0) t = "'" + t;
            return "\"" + t.Replace("\"", "\"\"") + "\"";
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem)) return;
            if (dgridLichhoc.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu lịch học để xuất!");
                return;
            }
            using (var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", DefaultExt = "csv", AddExtension = true,
                FileName = "LichDay_" + DateTime.Now.ToString("ddMMyyyy") + ".csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (var sw = new System.IO.StreamWriter(sfd.FileName, false, new System.Text.UTF8Encoding(true)))
                    {
                        sw.WriteLine("Mã lịch,Lớp học,Buổi,Ngày học,Ca học,Phòng,Giảng viên,Điểm danh");
                        foreach (DataGridViewRow r in dgridLichhoc.Rows)
                        {
                            if (r.IsNewRow) continue;
                            sw.WriteLine(string.Join(",", new string[] {
                                CsvCell(r.Cells["MaLichHoc"].Value), CsvCell(r.Cells["TenLop"].Value),
                                CsvCell(r.Cells["BuoiSo"].Value), CsvCell(Convert.ToDateTime(r.Cells["NgayHoc"].Value).ToString("dd/MM/yyyy")),
                                CsvCell(r.Cells["CaHoc"].Value), CsvCell(r.Cells["PhongHoc"].Value),
                                CsvCell(r.Cells["GiangVien"].Value), CsvCell(r.Cells["DiemDanh"].Value)
                            }));
                        }
                    }
                    MessageBox.Show("Xuất lịch học thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Không thể xuất lịch học: " + ex.Message); }
            }
        }
    }
}