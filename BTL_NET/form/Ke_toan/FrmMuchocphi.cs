<<<<<<< Updated upstream
﻿using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BTL_NET.form
{
    public partial class FrmMuchocphi : Form
    {
        string cheDo = "";      // "them" hoặc "sua"
        bool daNap = false;
        string trangThaiDangChon = "";

        public FrmMuchocphi()
        {
            InitializeComponent();
        }

        private void FrmMuchocphi_Load(object sender, EventArgs e)
        {
            Function.Connect();

            nudSotien.Minimum = 0;
            nudSotien.Maximum = 1000000000;
            nudSotien.Increment = 100000;
            nudSotien.ThousandsSeparator = true;

            MaiHuong.FillCombo("select MaKhoa, TenKhoaHoc from Khoa_Hoc order by TenKhoaHoc",
                               cboKhoahoc, "MaKhoa", "TenKhoaHoc");
            cboKhoahoc.SelectedIndex = -1;

            txtMahocphi.ReadOnly = true;
            txtMahocphi.Enabled = false;
            txtMahocphi.TabStop = false;

            daNap = true;
            Loaddanhsach();
            BatTatNhap(false);
        }

        // ================= HÀM XỬ LÝ =================

        private void Loaddanhsach(int maCanChon = 0)
        {
            string sql = "select hp.MaHocPhi, hp.MaKhoa, kh.TenKhoaHoc, hp.SoTien, hp.NgayApDung, hp.NgayHetHan, " +
                         "case " +
                         "  when hp.NgayApDung > cast(getdate() as date) then N'Sắp áp dụng' " +
                         "  when hp.NgayHetHan is not null and hp.NgayHetHan < cast(getdate() as date) then N'Hết hạn' " +
                         "  else N'Đang áp dụng' " +
                         "end as TrangThai " +
                         "from Muc_Hoc_Phi hp join Khoa_Hoc kh on hp.MaKhoa = kh.MaKhoa where 1 = 1";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");
            if (tk != "")
                sql += " and kh.TenKhoaHoc like N'%" + tk + "%'";

            if (chkDangapdung.Checked)
                sql += " and hp.NgayApDung <= cast(getdate() as date) and (hp.NgayHetHan is null or hp.NgayHetHan >= cast(getdate() as date))";

            sql += " order by kh.TenKhoaHoc, hp.NgayApDung desc";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridMuchocphi.SelectionChanged -= dgridMuchocphi_SelectionChanged;

            dgridMuchocphi.Columns.Clear();
            dgridMuchocphi.AutoGenerateColumns = true;
            dgridMuchocphi.DataSource = tbl;
            dgridMuchocphi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgridMuchocphi.Columns["MaHocPhi"].HeaderText = "Mã HP";
            dgridMuchocphi.Columns["MaHocPhi"].FillWeight = 55;
            dgridMuchocphi.Columns["MaKhoa"].Visible = false;
            dgridMuchocphi.Columns["TenKhoaHoc"].HeaderText = "Khóa học";
            dgridMuchocphi.Columns["TenKhoaHoc"].FillWeight = 140;
            dgridMuchocphi.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgridMuchocphi.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgridMuchocphi.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgridMuchocphi.Columns["NgayApDung"].HeaderText = "Ngày áp dụng";
            dgridMuchocphi.Columns["NgayApDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridMuchocphi.Columns["NgayHetHan"].HeaderText = "Ngày hết hạn";
            dgridMuchocphi.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridMuchocphi.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgridMuchocphi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgridMuchocphi.AllowUserToAddRows = false;
            dgridMuchocphi.ReadOnly = true;

            foreach (DataGridViewRow r in dgridMuchocphi.Rows)
            {
                string tt = r.Cells["TrangThai"].Value.ToString();
                if (tt == "Hết hạn")
                    r.DefaultCellStyle.ForeColor = Color.Gray;
                else if (tt == "Sắp áp dụng")
                    r.DefaultCellStyle.ForeColor = Color.FromArgb(20, 95, 190);
            }

            grpDanhsach.Text = "Danh sách mức học phí (" + tbl.Rows.Count + ")";

            // Định vị lại đúng dòng vừa Thêm hoặc Sửa
            int dongChon = 0;
            if (maCanChon > 0)
            {
                for (int i = 0; i < dgridMuchocphi.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dgridMuchocphi.Rows[i].Cells["MaHocPhi"].Value) == maCanChon)
                    {
                        dongChon = i;
                        break;
                    }
                }
            }

            dgridMuchocphi.SelectionChanged += dgridMuchocphi_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridMuchocphi.ClearSelection();
                dgridMuchocphi.Rows[dongChon].Selected = true;
                dgridMuchocphi.CurrentCell = dgridMuchocphi.Rows[dongChon].Cells["MaHocPhi"];
                dgridMuchocphi.FirstDisplayedScrollingRowIndex = dongChon;
                HienThiChiTiet();
            }
            else
            {
                ResetValues();
            }
        }

        private void HienThiChiTiet()
        {
            if (dgridMuchocphi.CurrentRow == null || !dgridMuchocphi.Columns.Contains("TrangThai")) return;
            DataGridViewRow r = dgridMuchocphi.CurrentRow;

            txtMahocphi.Text = r.Cells["MaHocPhi"].Value.ToString();
            cboKhoahoc.SelectedValue = r.Cells["MaKhoa"].Value;

            decimal soTien = Convert.ToDecimal(r.Cells["SoTien"].Value);
            if (soTien > nudSotien.Maximum) nudSotien.Maximum = soTien;
            if (soTien < nudSotien.Minimum) nudSotien.Minimum = soTien;
            nudSotien.Value = soTien;

            mskNgayapdung.Text = Convert.ToDateTime(r.Cells["NgayApDung"].Value).ToString("dd/MM/yyyy");

            if (r.Cells["NgayHetHan"].Value == DBNull.Value)
                mskNgayhethan.Text = "";
            else
                mskNgayhethan.Text = Convert.ToDateTime(r.Cells["NgayHetHan"].Value).ToString("dd/MM/yyyy");

            trangThaiDangChon = r.Cells["TrangThai"].Value.ToString();
        }

        private void ResetValues()
        {
            txtMahocphi.Text = "";
            cboKhoahoc.SelectedIndex = -1;
            nudSotien.Value = 1000000;
            mskNgayapdung.Text = DateTime.Today.ToString("dd/MM/yyyy");
            mskNgayhethan.Text = "";
            trangThaiDangChon = "";
        }

        private void BatTatNhap(bool dangNhap)
        {
            if (!dangNhap)
            {
                cboKhoahoc.Enabled = false;
                nudSotien.Enabled = false;
                mskNgayapdung.Enabled = false;
                mskNgayhethan.Enabled = false;
            }
            else if (cheDo == "them")
            {
                cboKhoahoc.Enabled = true;
                nudSotien.Enabled = true;
                mskNgayapdung.Enabled = true;
                mskNgayhethan.Enabled = true;
            }
            else if (cheDo == "sua")
            {
                bool sapApDung = (trangThaiDangChon == "Sắp áp dụng");
                cboKhoahoc.Enabled = false;
                nudSotien.Enabled = sapApDung;
                mskNgayapdung.Enabled = sapApDung;
                mskNgayhethan.Enabled = true;
            }

            btnThem.Enabled = !dangNhap;
            btnSua.Enabled = !dangNhap && dgridMuchocphi.Rows.Count > 0;
            btnXoa.Enabled = !dangNhap && dgridMuchocphi.Rows.Count > 0;
            btnLuu.Enabled = dangNhap;
            btnBoqua.Enabled = dangNhap;

            dgridMuchocphi.Enabled = !dangNhap;
            txtTimkiem.Enabled = !dangNhap;
            chkDangapdung.Enabled = !dangNhap;
            btnLammoi.Enabled = !dangNhap;
        }

        private bool CoNhapNgayHetHan()
        {
            return mskNgayhethan.Text.Replace("/", "").Trim() != "";
        }

        private string KiemTraDuLieu(out DateTime ngayAD, out DateTime ngayHH)
        {
            ngayAD = DateTime.Today;
            ngayHH = DateTime.MaxValue;

            if (cboKhoahoc.SelectedValue == null)
                return "Vui lòng chọn khóa học!";

            if (nudSotien.Value <= 0)
                return "Số tiền học phí phải lớn hơn 0!";

            if (!DateTime.TryParseExact(mskNgayapdung.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayAD))
                return "Ngày áp dụng không hợp lệ (định dạng dd/MM/yyyy)!";

            if (cheDo == "them" && ngayAD.Date < DateTime.Today)
                return "Ngày áp dụng không được nhỏ hơn ngày hiện tại!";

            if (CoNhapNgayHetHan())
            {
                if (!DateTime.TryParseExact(mskNgayhethan.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayHH))
                    return "Ngày hết hạn không hợp lệ (định dạng dd/MM/yyyy)!";

                if (ngayHH.Date < ngayAD.Date)
                    return "Ngày hết hạn phải lớn hơn hoặc bằng ngày áp dụng!";
            }

            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            string denNgaySQL = CoNhapNgayHetHan() ? MaiHuong.NgaySQL(ngayHH) : "'9999-12-31'";

            // 1. Chặn nếu trùng với mức ĐÃ CÓ NGÀY HẾT HẠN CỤ THỂ
            string sqlTrungCoDinh = "select count(*) from Muc_Hoc_Phi where MaKhoa = " + maKhoa +
                                    " and NgayHetHan is not null" +
                                    " and NgayApDung <= " + denNgaySQL +
                                    " and NgayHetHan >= " + MaiHuong.NgaySQL(ngayAD);
            if (cheDo == "sua")
                sqlTrungCoDinh += " and MaHocPhi <> " + txtMahocphi.Text;

            if (Convert.ToInt32(MaiHuong.GetDataToTable(sqlTrungCoDinh).Rows[0][0]) > 0)
                return "Khoảng thời gian này trùng với một mức học phí đã có ngày hết hạn cố định!";

            // 2. Chặn nếu ngày bắt đầu mới <= ngày bắt đầu của mức đang mở vô thời hạn
            string sqlVoHan = "select count(*) from Muc_Hoc_Phi where MaKhoa = " + maKhoa +
                              " and NgayHetHan is null" +
                              " and NgayApDung >= " + MaiHuong.NgaySQL(ngayAD);
            if (cheDo == "sua")
                sqlVoHan += " and MaHocPhi <> " + txtMahocphi.Text;

            if (Convert.ToInt32(MaiHuong.GetDataToTable(sqlVoHan).Rows[0][0]) > 0)
                return "Khóa học đã có mức học phí áp dụng từ ngày này trở đi (hãy chọn ngày áp dụng sau mức hiện tại)!";

            return "";
        }

        // ================= SỰ KIỆN =================

        private void dgridMuchocphi_SelectionChanged(object sender, EventArgs e)
        {
            if (cheDo != "") return;
            HienThiChiTiet();
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            if (!daNap) return;
            Loaddanhsach();
        }

        private void chkDangapdung_CheckedChanged(object sender, EventArgs e)
        {
            if (!daNap) return;
            Loaddanhsach();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            daNap = false;
            txtTimkiem.Text = "";
            chkDangapdung.Checked = false;
            daNap = true;
            Loaddanhsach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDo = "them";
            ResetValues();
            BatTatNhap(true);
            cboKhoahoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMahocphi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn mức học phí nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show("Mức học phí đã hết hạn, không thể chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cheDo = "sua";
            BatTatNhap(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {       
            if (txtMahocphi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn mức học phí nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Cập nhật lại trạng thái trực tiếp từ dòng đang chọn trên lưới cho chắc chắn
            if (dgridMuchocphi.CurrentRow != null)
                trangThaiDangChon = dgridMuchocphi.CurrentRow.Cells["TrangThai"].Value.ToString();

            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show("Mức học phí đã hết hạn, không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa mức học phí " + txtMahocphi.Text + " không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            string maHP = txtMahocphi.Text;
            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            DateTime ngayAD = DateTime.ParseExact(mskNgayapdung.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            string sql = "delete from Muc_Hoc_Phi where MaHocPhi = " + maHP;
            if (MaiHuong.Runsql(sql))
            {
                // Mở lại mức cũ liền kề (nếu mức cũ bị đóng vào đúng ngày ngayAD - 1 khi thêm mức này)
                string sqlMoLaiMucCu = "update Muc_Hoc_Phi set NgayHetHan = NULL " +
                                       "where MaKhoa = " + maKhoa +
                                       " and NgayHetHan = dateadd(day, -1, " + MaiHuong.NgaySQL(ngayAD) + ")";
                MaiHuong.Runsql(sqlMoLaiMucCu);

                MessageBox.Show("Xóa mức học phí thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Loaddanhsach();
                BatTatNhap(false);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            DateTime ngayAD, ngayHH;
            string loi = KiemTraDuLieu(out ngayAD, out ngayHH);
            if (loi != "")
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            string soTien = nudSotien.Value.ToString("0");
            string strNgayAD = MaiHuong.NgaySQL(ngayAD);
            string strNgayHH = CoNhapNgayHetHan() ? MaiHuong.NgaySQL(ngayHH) : "NULL";

            int maVuaLuu = 0;

            if (cheDo == "them")
            {
                // Kiểm tra xem khóa này có mức vô thời hạn cũ (NgayApDung < ngày mới) không
                string sqlCheckCu = "select count(*) from Muc_Hoc_Phi where MaKhoa = " + maKhoa +
                                    " and NgayHetHan is null and NgayApDung < " + strNgayAD;
                if (Convert.ToInt32(MaiHuong.GetDataToTable(sqlCheckCu).Rows[0][0]) > 0)
                {
                    DateTime ngayChotCu = ngayAD.AddDays(-1);
                    if (MessageBox.Show("Khóa học đang có mức học phí hiệu lực vô thời hạn.\n" +
                                        "Hệ thống sẽ tự động kết thúc mức cũ vào ngày " + ngayChotCu.ToString("dd/MM/yyyy") +
                                        " để áp dụng mức mới. Bạn có đồng ý không?",
                                        "Xác nhận điều chỉnh học phí", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        return;

                    string sqlDongCu = "update Muc_Hoc_Phi set NgayHetHan = dateadd(day, -1, " + strNgayAD + ") " +
                                       "where MaKhoa = " + maKhoa + " and NgayHetHan is null and NgayApDung < " + strNgayAD;
                    MaiHuong.Runsql(sqlDongCu);
                }

                // Thêm mới và lấy ngay ID vừa sinh ra
                string sqlInsert = "insert into Muc_Hoc_Phi(MaKhoa, SoTien, NgayApDung, NgayHetHan) values(" +
                                   maKhoa + ", " + soTien + ", " + strNgayAD + ", " + strNgayHH + "); " +
                                   "select cast(scope_identity() as int);";
                DataTable tblId = MaiHuong.GetDataToTable(sqlInsert);
                if (tblId.Rows.Count > 0 && tblId.Rows[0][0] != DBNull.Value)
                    maVuaLuu = Convert.ToInt32(tblId.Rows[0][0]);
            }
            else
            {
                maVuaLuu = int.Parse(txtMahocphi.Text);
                string sqlUpdate = "update Muc_Hoc_Phi set SoTien = " + soTien +
                                   ", NgayApDung = " + strNgayAD +
                                   ", NgayHetHan = " + strNgayHH +
                                   " where MaHocPhi = " + maVuaLuu;
                if (!MaiHuong.Runsql(sqlUpdate)) return;
            }

            MessageBox.Show("Lưu mức học phí thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cheDo = "";

            // Reset bộ lọc để đảm bảo dòng vừa thêm/sửa chắc chắn hiển thị trên bảng
            daNap = false;
            txtTimkiem.Text = "";
            chkDangapdung.Checked = false;
            daNap = true;

            Loaddanhsach(maVuaLuu);
            BatTatNhap(false);
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            cheDo = "";
            HienThiChiTiet();
            BatTatNhap(false);
        }

        private void FrmMuchocphi_Load(object sender, EventArgs e)
        {

        }
    }
=======
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmMuchocphi : Form
    {
        string cheDo = "";
        string trangThaiDangChon = "";

        public FrmMuchocphi()
        {
            InitializeComponent();
        }

        private void FrmMuchocphi_Load(object sender, EventArgs e)
        {
            Function.Connect();
            nudSotien.Minimum = 0;                          // [Cài đặt Design: Minimum = 0]
            nudSotien.Maximum = 1000000000;                 // [Cài đặt Design: Maximum = 1000000000]
            nudSotien.Increment = 100000;                   // [Cài đặt Design: Increment = 100000]
            nudSotien.ThousandsSeparator = true;            // [Cài đặt Design: ThousandsSeparator = True]

            MaiHuong.FillCombo("select MaKhoa, TenKhoaHoc from Khoa_Hoc order by TenKhoaHoc",
                               cboKhoahoc, "MaKhoa", "TenKhoaHoc");
            cboKhoahoc.SelectedIndex = -1;
            txtMahocphi.Enabled = false;                    // [Cài đặt Design: Enabled = False]

            Loaddanhsach();
            BatTatNhap(false);
        }

        private void Loaddanhsach()
        {
            string sql = "select hp.MaHocPhi, hp.MaKhoa, kh.TenKhoaHoc, hp.SoTien, hp.NgayApDung, hp.NgayHetHan, " +
                         "case " +
                         "  when hp.NgayApDung > cast(getdate() as date) then N'Sắp áp dụng' " +
                         "  when hp.NgayHetHan is not null and hp.NgayHetHan < cast(getdate() as date) then N'Hết hạn' " +
                         "  else N'Đang áp dụng' " +
                         "end as TrangThai " +
                         "from Muc_Hoc_Phi hp join Khoa_Hoc kh on hp.MaKhoa = kh.MaKhoa where 1 = 1";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");
            if (tk != "")
                sql += " and kh.TenKhoaHoc like N'%" + tk + "%'";

            if (chkDangapdung.Checked)
                sql += " and hp.NgayApDung <= cast(getdate() as date) and (hp.NgayHetHan is null or hp.NgayHetHan >= cast(getdate() as date))";

            sql += " order by kh.TenKhoaHoc, hp.NgayApDung desc";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridMuchocphi.SelectionChanged -= dgridMuchocphi_SelectionChanged;
            dgridMuchocphi.DataSource = tbl;

            // Định dạng cột (cần giữ trong code vì cột sinh tự động từ DataSource)
            dgridMuchocphi.Columns["MaHocPhi"].HeaderText = "Mã HP";
            dgridMuchocphi.Columns["MaKhoa"].Visible = false;
            dgridMuchocphi.Columns["TenKhoaHoc"].HeaderText = "Khóa học";
            dgridMuchocphi.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgridMuchocphi.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgridMuchocphi.Columns["NgayApDung"].HeaderText = "Ngày áp dụng";
            dgridMuchocphi.Columns["NgayApDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridMuchocphi.Columns["NgayHetHan"].HeaderText = "Ngày hết hạn";
            dgridMuchocphi.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridMuchocphi.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgridMuchocphi.Columns["MaHocPhi"].Width = 65;
            dgridMuchocphi.Columns["TenKhoaHoc"].Width = 180;
            dgridMuchocphi.Columns["SoTien"].Width = 110;
            dgridMuchocphi.Columns["NgayApDung"].Width = 100;
            dgridMuchocphi.Columns["NgayHetHan"].Width = 100;
            dgridMuchocphi.Columns["TrangThai"].Width = 115;

            dgridMuchocphi.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // [Cài đặt Design: SelectionMode = FullRowSelect]
            dgridMuchocphi.AllowUserToAddRows = false;                              // [Cài đặt Design: AllowUserToAddRows = False]
            dgridMuchocphi.AllowUserToResizeRows = false;                           // [Cài đặt Design: AllowUserToResizeRows = False]
            dgridMuchocphi.AllowUserToResizeColumns = false;                        // [Cài đặt Design: AllowUserToResizeColumns = False]
            dgridMuchocphi.EditMode = DataGridViewEditMode.EditProgrammatically;    // [Cài đặt Design: EditMode = EditProgrammatically]

            grpDanhsach.Text = "Danh sách mức học phí (" + tbl.Rows.Count + ")";

            dgridMuchocphi.SelectionChanged += dgridMuchocphi_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridMuchocphi.ClearSelection();
                dgridMuchocphi.Rows[0].Selected = true;
                dgridMuchocphi.CurrentCell = dgridMuchocphi.Rows[0].Cells["MaHocPhi"];
                HienThiChiTiet();
            }
            else
            {
                ResetValues();
            }
        }

        private void HienThiChiTiet()
        {
            if (dgridMuchocphi.CurrentRow == null || !dgridMuchocphi.Columns.Contains("TrangThai")) return;
            DataGridViewRow r = dgridMuchocphi.CurrentRow;

            txtMahocphi.Text = r.Cells["MaHocPhi"].Value.ToString();
            cboKhoahoc.SelectedValue = r.Cells["MaKhoa"].Value;

            decimal soTien = Convert.ToDecimal(r.Cells["SoTien"].Value);
            if (soTien > nudSotien.Maximum) nudSotien.Maximum = soTien;
            nudSotien.Value = soTien;

            mskNgayapdung.Text = Convert.ToDateTime(r.Cells["NgayApDung"].Value).ToString("dd/MM/yyyy");
            mskNgayhethan.Text = r.Cells["NgayHetHan"].Value == DBNull.Value
                ? ""
                : Convert.ToDateTime(r.Cells["NgayHetHan"].Value).ToString("dd/MM/yyyy");
            trangThaiDangChon = r.Cells["TrangThai"].Value.ToString();
        }

        private void ResetValues()
        {
            txtMahocphi.Text = "";
            cboKhoahoc.SelectedIndex = -1;
            nudSotien.Value = 1000000;
            mskNgayapdung.Text = DateTime.Today.ToString("dd/MM/yyyy");
            mskNgayhethan.Text = "";
            trangThaiDangChon = "";
        }

        private void BatTatNhap(bool dangNhap)
        {
            cboKhoahoc.Enabled = dangNhap && cheDo == "them";
            nudSotien.Enabled = dangNhap && (cheDo == "them" || trangThaiDangChon == "Sắp áp dụng");
            mskNgayapdung.Enabled = dangNhap && (cheDo == "them" || trangThaiDangChon == "Sắp áp dụng");
            mskNgayhethan.Enabled = dangNhap;

            btnThem.Enabled = !dangNhap;
            btnSua.Enabled = !dangNhap && dgridMuchocphi.Rows.Count > 0;
            btnXoa.Enabled = !dangNhap && dgridMuchocphi.Rows.Count > 0;
            btnLuu.Enabled = dangNhap;
            btnBoqua.Enabled = dangNhap;
            dgridMuchocphi.Enabled = !dangNhap;
        }

        private void dgridMuchocphi_SelectionChanged(object sender, EventArgs e)
        {
            if (cheDo == "") HienThiChiTiet();
        }     

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            Loaddanhsach();
        }

        private void chkDangapdung_CheckedChanged(object sender, EventArgs e)
        {
            Loaddanhsach();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtTimkiem.Text = "";
            chkDangapdung.Checked = false;
            Loaddanhsach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDo = "them";
            ResetValues();
            BatTatNhap(true);
            cboKhoahoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMahocphi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn mức học phí nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show("Mức học phí đã hết hạn, không thể sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cheDo = "sua";
            BatTatNhap(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMahocphi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn mức học phí nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show("Mức học phí đã hết hạn, không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa mức học phí " + txtMahocphi.Text + " không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            string maHP = txtMahocphi.Text;
            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            DateTime ngayAD = DateTime.ParseExact(mskNgayapdung.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            if (MaiHuong.Runsql("delete from Muc_Hoc_Phi where MaHocPhi = " + maHP))
            {
                MaiHuong.Runsql("update Muc_Hoc_Phi set NgayHetHan = NULL where MaKhoa = " + maKhoa +
                                " and NgayHetHan = dateadd(day, -1, " + MaiHuong.NgaySQL(ngayAD) + ")");
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Loaddanhsach();
                BatTatNhap(false);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhoahoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nudSotien.Value <= 0)
            {
                MessageBox.Show("Số tiền phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime ngayAD, ngayHH = DateTime.MaxValue;
            if (!DateTime.TryParseExact(mskNgayapdung.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayAD))
            {
                MessageBox.Show("Ngày áp dụng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cheDo == "them" && ngayAD.Date < DateTime.Today)
            {
                MessageBox.Show("Ngày áp dụng không được nhỏ hơn hôm nay!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool coHetHan = mskNgayhethan.Text.Replace("/", "").Trim() != "";
            if (coHetHan)
            {
                if (!DateTime.TryParseExact(mskNgayhethan.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayHH) || ngayHH < ngayAD)
                {
                    MessageBox.Show("Ngày hết hạn không hợp lệ hoặc nhỏ hơn ngày áp dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            string soTien = nudSotien.Value.ToString("0");
            string strAD = MaiHuong.NgaySQL(ngayAD);
            string strHH = coHetHan ? MaiHuong.NgaySQL(ngayHH) : "NULL";

            if (cheDo == "them")
            {
                // Tự động kết thúc mức học phí cũ đang mở vô thời hạn (nếu có)
                MaiHuong.Runsql("update Muc_Hoc_Phi set NgayHetHan = dateadd(day, -1, " + strAD + ") " +
                                "where MaKhoa = " + maKhoa + " and NgayHetHan is null and NgayApDung < " + strAD);

                MaiHuong.Runsql("insert into Muc_Hoc_Phi(MaKhoa, SoTien, NgayApDung, NgayHetHan) values(" +
                                maKhoa + ", " + soTien + ", " + strAD + ", " + strHH + ")");
            }
            else
            {
                MaiHuong.Runsql("update Muc_Hoc_Phi set SoTien = " + soTien +
                                ", NgayApDung = " + strAD +
                                ", NgayHetHan = " + strHH +
                                " where MaHocPhi = " + txtMahocphi.Text);
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cheDo = "";
            Loaddanhsach();
            BatTatNhap(false);
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            cheDo = "";
            HienThiChiTiet();
            BatTatNhap(false);
        }

        private void dgridMuchocphi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && cheDo == "") HienThiChiTiet();
        }
    }
>>>>>>> Stashed changes
}