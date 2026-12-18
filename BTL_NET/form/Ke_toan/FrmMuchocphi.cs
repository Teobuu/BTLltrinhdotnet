
using BTL_NET.Functions;
using BTL_NET.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmMuchocphi : Form
    {
        private Users Nguoidung;

        string cheDo = "";      // "them" hoặc "sua"
        bool daNap = false;
        string trangThaiDangChon = "";

        public FrmMuchocphi()
        {
            InitializeComponent();
        }

        public FrmMuchocphi(Users user) : this()
        {
            Nguoidung = user;
        }

        // ================= PHÂN QUYỀN =================

        private void ApDungPhanQuyen()
        {
            bool duocXem = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem);

            if (!duocXem)
            {
                cboKhoahoc.Enabled = false;
                nudSotien.Enabled = false;
                mskNgayapdung.Enabled = false;
                mskNgayhethan.Enabled = false;

                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = false;
                btnBoqua.Enabled = false;
                btnLammoi.Enabled = false;

                txtTimkiem.Enabled = false;
                chkDangapdung.Enabled = false;
                dgridMuchocphi.Enabled = false;

                return;
            }

            // Đồng bộ trạng thái các điều khiển theo chế độ hiện tại.
            BatTatNhap(cheDo != "");
        }
        private void BatTatNhap(bool dangNhap)
        {
            bool them = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Them);

            bool sua = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Sua);

            bool xem = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem);

            if (!dangNhap)
            {
                cboKhoahoc.Enabled = false;
                nudSotien.Enabled = false;
                mskNgayapdung.Enabled = false;
                mskNgayhethan.Enabled = false;
            }
            else if (cheDo == "them")
            {
                cboKhoahoc.Enabled = them;
                nudSotien.Enabled = them;
                mskNgayapdung.Enabled = them;
                mskNgayhethan.Enabled = them;
            }
            else if (cheDo == "sua")
            {
                bool sapApDung = trangThaiDangChon == "Sắp áp dụng";

                cboKhoahoc.Enabled = false;

                nudSotien.Enabled = sua && sapApDung;
                mskNgayapdung.Enabled = sua && sapApDung;
                mskNgayhethan.Enabled = sua && sapApDung;
            }

            // Khi ở chế độ xem: luôn cho phép nhấn các nút CRUD.
            // Quyền sẽ được kiểm tra trong sự kiện Click.
            btnThem.Enabled = !dangNhap;

            btnSua.Enabled = !dangNhap
                && dgridMuchocphi.Rows.Count > 0;

            btnXoa.Enabled = !dangNhap
                && dgridMuchocphi.Rows.Count > 0;

            // Các nút phục vụ chế độ nhập liệu.
            btnLuu.Enabled = dangNhap &&
                ((cheDo == "them" && them) ||
                 (cheDo == "sua" && sua));

            btnBoqua.Enabled = dangNhap;

            dgridMuchocphi.Enabled = !dangNhap && xem;
            txtTimkiem.Enabled = !dangNhap && xem;
            chkDangapdung.Enabled = !dangNhap && xem;
            btnLammoi.Enabled = !dangNhap && xem;
        }



        private void FrmMuchocphi_Load(object sender, EventArgs e)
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

            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem))
            {
                Close();
                return;
            }

            Function.Connect();

            nudSotien.Minimum = 0;
            nudSotien.Maximum = 1000000000;
            nudSotien.Increment = 100000;
            nudSotien.ThousandsSeparator = true;

            MaiHuong.FillCombo(
                "select MaKhoa, TenKhoaHoc from Khoa_Hoc order by TenKhoaHoc",
                cboKhoahoc, "MaKhoa", "TenKhoaHoc");

            cboKhoahoc.SelectedIndex = -1;

            txtMahocphi.ReadOnly = true;
            txtMahocphi.Enabled = false;
            txtMahocphi.TabStop = false;

            daNap = true;
            StyleDataGridView(dgridMuchocphi);
            Loaddanhsach();

            ApDungPhanQuyen();
        }

        // ================= HÀM XỬ LÝ =================

        private void Loaddanhsach(int maCanChon = 0)
        {
            if (!FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem))
                return;

            string sql =
                "select hp.MaHocPhi, hp.MaKhoa, kh.TenKhoaHoc, hp.SoTien, " +
                "hp.NgayApDung, hp.NgayHetHan, " +
                "case " +
                "  when hp.NgayApDung > cast(getdate() as date) then N'Sắp áp dụng' " +
                "  when hp.NgayHetHan is not null and hp.NgayHetHan < cast(getdate() as date) then N'Hết hạn' " +
                "  else N'Đang áp dụng' " +
                "end as TrangThai " +
                "from Muc_Hoc_Phi hp " +
                "join Khoa_Hoc kh on hp.MaKhoa = kh.MaKhoa " +
                "where 1 = 1";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");

            if (tk != "")
                sql += " and kh.TenKhoaHoc like N'%" + tk + "%'";

            if (chkDangapdung.Checked)
            {
                sql +=
                    " and hp.NgayApDung <= cast(getdate() as date) " +
                    "and (hp.NgayHetHan is null " +
                    "or hp.NgayHetHan >= cast(getdate() as date))";
            }

            sql += " order by kh.TenKhoaHoc, hp.NgayApDung desc";

            DataTable tbl = MaiHuong.GetDataToTable(sql);

            dgridMuchocphi.SelectionChanged -=
                dgridMuchocphi_SelectionChanged;

            dgridMuchocphi.Columns.Clear();
            dgridMuchocphi.AutoGenerateColumns = true;
            dgridMuchocphi.DataSource = tbl;
            dgridMuchocphi.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgridMuchocphi.Columns["MaHocPhi"].HeaderText = "Mã HP";
            dgridMuchocphi.Columns["MaHocPhi"].FillWeight = 55;
            dgridMuchocphi.Columns["MaKhoa"].Visible = false;

            dgridMuchocphi.Columns["TenKhoaHoc"].HeaderText = "Khóa học";
            dgridMuchocphi.Columns["TenKhoaHoc"].FillWeight = 140;

            dgridMuchocphi.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgridMuchocphi.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgridMuchocphi.Columns["SoTien"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgridMuchocphi.Columns["NgayApDung"].HeaderText = "Ngày áp dụng";
            dgridMuchocphi.Columns["NgayApDung"].DefaultCellStyle.Format =
                "dd/MM/yyyy";

            dgridMuchocphi.Columns["NgayHetHan"].HeaderText = "Ngày hết hạn";
            dgridMuchocphi.Columns["NgayHetHan"].DefaultCellStyle.Format =
                "dd/MM/yyyy";

            dgridMuchocphi.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgridMuchocphi.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgridMuchocphi.AllowUserToAddRows = false;
            dgridMuchocphi.ReadOnly = true;

            foreach (DataGridViewRow r in dgridMuchocphi.Rows)
            {
                string tt = r.Cells["TrangThai"].Value.ToString();

                if (tt == "Hết hạn")
                    r.DefaultCellStyle.ForeColor = Color.Gray;
                else if (tt == "Sắp áp dụng")
                    r.DefaultCellStyle.ForeColor =
                        Color.FromArgb(20, 95, 190);
            }

            grpDanhsach.Text =
                "Danh sách mức học phí (" + tbl.Rows.Count + ")";

            // Định vị lại đúng dòng vừa Thêm hoặc Sửa.
            int dongChon = 0;

            if (maCanChon > 0)
            {
                for (int i = 0; i < dgridMuchocphi.Rows.Count; i++)
                {
                    if (Convert.ToInt32(
                        dgridMuchocphi.Rows[i].Cells["MaHocPhi"].Value)
                        == maCanChon)
                    {
                        dongChon = i;
                        break;
                    }
                }
            }

            dgridMuchocphi.SelectionChanged +=
                dgridMuchocphi_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridMuchocphi.ClearSelection();

                dgridMuchocphi.Rows[dongChon].Selected = true;

                dgridMuchocphi.CurrentCell =
                    dgridMuchocphi.Rows[dongChon].Cells["MaHocPhi"];

                dgridMuchocphi.FirstDisplayedScrollingRowIndex =
                    dongChon;

                HienThiChiTiet();
            }
            else
            {
                ResetValues();
            }

            ApDungPhanQuyen();
        }

        private void HienThiChiTiet()
        {
            if (dgridMuchocphi.CurrentRow == null ||
                !dgridMuchocphi.Columns.Contains("TrangThai"))
                return;

            DataGridViewRow r = dgridMuchocphi.CurrentRow;

            txtMahocphi.Text =
                r.Cells["MaHocPhi"].Value.ToString();

            cboKhoahoc.SelectedValue =
                r.Cells["MaKhoa"].Value;

            decimal soTien =
                Convert.ToDecimal(r.Cells["SoTien"].Value);

            if (soTien > nudSotien.Maximum)
                nudSotien.Maximum = soTien;

            if (soTien < nudSotien.Minimum)
                nudSotien.Minimum = soTien;

            nudSotien.Value = soTien;

            mskNgayapdung.Text = Convert.ToDateTime(
                r.Cells["NgayApDung"].Value).ToString("dd/MM/yyyy");

            if (r.Cells["NgayHetHan"].Value == DBNull.Value)
                mskNgayhethan.Text = "";
            else
                mskNgayhethan.Text = Convert.ToDateTime(
                    r.Cells["NgayHetHan"].Value).ToString("dd/MM/yyyy");

            trangThaiDangChon =
                r.Cells["TrangThai"].Value.ToString();
        }

        private void ResetValues()
        {
            txtMahocphi.Text = "";
            cboKhoahoc.SelectedIndex = -1;
            nudSotien.Value = 1000000;
            mskNgayapdung.Text =
                DateTime.Today.ToString("dd/MM/yyyy");
            mskNgayhethan.Text = "";
            trangThaiDangChon = "";
        }

        private bool CoNhapNgayHetHan()
        {
            return mskNgayhethan.Text.Replace("/", "").Trim() != "";
        }

        private string KiemTraDuLieu(
            out DateTime ngayAD, out DateTime ngayHH)
        {
            ngayAD = DateTime.Today;
            ngayHH = DateTime.MaxValue;

            if (cboKhoahoc.SelectedValue == null)
                return "Vui lòng chọn khóa học!";

            if (nudSotien.Value <= 0)
                return "Số tiền học phí phải lớn hơn 0!";

            if (!DateTime.TryParseExact(
                mskNgayapdung.Text,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngayAD))
                return "Ngày áp dụng không hợp lệ (định dạng dd/MM/yyyy)!";

            if (cheDo == "them" && ngayAD.Date < DateTime.Today)
                return "Ngày áp dụng không được nhỏ hơn ngày hiện tại!";

            if (CoNhapNgayHetHan())
            {
                if (!DateTime.TryParseExact(
                    mskNgayhethan.Text,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out ngayHH))
                    return "Ngày hết hạn không hợp lệ (định dạng dd/MM/yyyy)!";

                if (ngayHH.Date < ngayAD.Date)
                    return "Ngày hết hạn phải lớn hơn hoặc bằng ngày áp dụng!";
            }

            string maKhoa = cboKhoahoc.SelectedValue.ToString();

            string denNgaySQL = CoNhapNgayHetHan()
                ? MaiHuong.NgaySQL(ngayHH)
                : "'9999-12-31'";

            // 1. Chặn nếu trùng với mức đã có ngày hết hạn cụ thể.
            string sqlTrungCoDinh =
                "select count(*) from Muc_Hoc_Phi where MaKhoa = " +
                maKhoa +
                " and NgayHetHan is not null" +
                " and NgayApDung <= " + denNgaySQL +
                " and NgayHetHan >= " + MaiHuong.NgaySQL(ngayAD);

            if (cheDo == "sua")
                sqlTrungCoDinh +=
                    " and MaHocPhi <> " + txtMahocphi.Text;

            if (Convert.ToInt32(
                MaiHuong.GetDataToTable(sqlTrungCoDinh).Rows[0][0]) > 0)
                return "Khoảng thời gian này trùng với một mức học phí đã có ngày hết hạn cố định!";

            // 2. Chặn nếu ngày bắt đầu mới trùng hoặc trước ngày bắt đầu
            // của mức vô thời hạn.
            string sqlVoHan =
                "select count(*) from Muc_Hoc_Phi where MaKhoa = " +
                maKhoa +
                " and NgayHetHan is null" +
                " and NgayApDung >= " + MaiHuong.NgaySQL(ngayAD);

            if (cheDo == "sua")
                sqlVoHan +=
                    " and MaHocPhi <> " + txtMahocphi.Text;

            if (Convert.ToInt32(
                MaiHuong.GetDataToTable(sqlVoHan).Rows[0][0]) > 0)
                return "Khóa học đã có mức học phí áp dụng từ ngày này trở đi (hãy chọn ngày áp dụng sau mức hiện tại)!";

            return "";
        }

        // ================= SỰ KIỆN =================

        private void dgridMuchocphi_SelectionChanged(
            object sender, EventArgs e)
        {
            if (cheDo != "")
                return;

            HienThiChiTiet();
            ApDungPhanQuyen();
        }

        private void txtTimkiem_TextChanged(
            object sender, EventArgs e)
        {
            if (!daNap)
                return;

            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem))
                return;

            Loaddanhsach();
        }

        private void chkDangapdung_CheckedChanged(
            object sender, EventArgs e)
        {
            if (!daNap)
                return;

            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem))
                return;

            Loaddanhsach();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xem))
                return;

            daNap = false;
            txtTimkiem.Text = "";
            chkDangapdung.Checked = false;
            daNap = true;

            Loaddanhsach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Them))
                return;

            cheDo = "them";

            ResetValues();
            ApDungPhanQuyen();

            cboKhoahoc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Sua))
                return;

            if (txtMahocphi.Text == "")
            {
                MessageBox.Show(
                    "Bạn chưa chọn mức học phí nào!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show(
                    "Mức học phí đã hết hạn, không thể chỉnh sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            cheDo = "sua";
            ApDungPhanQuyen();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(
                Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Xoa))
                return;

            if (txtMahocphi.Text == "")
            {
                MessageBox.Show(
                    "Bạn chưa chọn mức học phí nào!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Cập nhật trạng thái trực tiếp từ dòng đang chọn.
            if (dgridMuchocphi.CurrentRow != null)
            {
                trangThaiDangChon =
                    dgridMuchocphi.CurrentRow.Cells["TrangThai"].Value.ToString();
            }

            if (trangThaiDangChon == "Hết hạn")
            {
                MessageBox.Show(
                    "Mức học phí đã hết hạn, không thể xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa mức học phí " +
                txtMahocphi.Text + " không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            string maHP = txtMahocphi.Text;
            string maKhoa = cboKhoahoc.SelectedValue.ToString();

            DateTime ngayAD = DateTime.ParseExact(
                mskNgayapdung.Text,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture);

            string sql =
                "delete from Muc_Hoc_Phi where MaHocPhi = " + maHP;

            if (MaiHuong.Runsql(sql))
            {
                // Mở lại mức cũ liền kề nếu mức cũ đã bị đóng.
                string sqlMoLaiMucCu =
                    "update Muc_Hoc_Phi set NgayHetHan = NULL " +
                    "where MaKhoa = " + maKhoa +
                    " and NgayHetHan = dateadd(day, -1, " +
                    MaiHuong.NgaySQL(ngayAD) + ")";

                MaiHuong.Runsql(sqlMoLaiMucCu);

                MessageBox.Show(
                    "Xóa mức học phí thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Loaddanhsach();
                ApDungPhanQuyen();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền theo đúng thao tác đang thực hiện.
            if (cheDo == "them")
            {
                if (!FuncPhanquyen.KiemTraQuyen(
                    Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Them))
                    return;
            }
            else if (cheDo == "sua")
            {
                if (!FuncPhanquyen.KiemTraQuyen(
                    Nguoidung, DoiTuong.MucHocPhi, ThaoTac.Sua))
                    return;
            }
            else
            {
                return;
            }

            DateTime ngayAD, ngayHH;

            string loi = KiemTraDuLieu(out ngayAD, out ngayHH);

            if (loi != "")
            {
                MessageBox.Show(
                    loi,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string maKhoa = cboKhoahoc.SelectedValue.ToString();
            string soTien = nudSotien.Value.ToString("0");
            string strNgayAD = MaiHuong.NgaySQL(ngayAD);

            string strNgayHH = CoNhapNgayHetHan()
                ? MaiHuong.NgaySQL(ngayHH)
                : "NULL";

            int maVuaLuu = 0;

            if (cheDo == "them")
            {
                // Kiểm tra xem khóa học có mức vô thời hạn cũ hay không.
                string sqlCheckCu =
                    "select count(*) from Muc_Hoc_Phi where MaKhoa = " +
                    maKhoa +
                    " and NgayHetHan is null and NgayApDung < " +
                    strNgayAD;

                if (Convert.ToInt32(
                    MaiHuong.GetDataToTable(sqlCheckCu).Rows[0][0]) > 0)
                {
                    DateTime ngayChotCu = ngayAD.AddDays(-1);

                    if (MessageBox.Show(
                        "Khóa học đang có mức học phí hiệu lực vô thời hạn.\n" +
                        "Hệ thống sẽ tự động kết thúc mức cũ vào ngày " +
                        ngayChotCu.ToString("dd/MM/yyyy") +
                        " để áp dụng mức mới. Bạn có đồng ý không?",
                        "Xác nhận điều chỉnh học phí",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) == DialogResult.No)
                        return;

                    string sqlDongCu =
                        "update Muc_Hoc_Phi set NgayHetHan = dateadd(day, -1, " +
                        strNgayAD + ") " +
                        "where MaKhoa = " + maKhoa +
                        " and NgayHetHan is null and NgayApDung < " +
                        strNgayAD;

                    MaiHuong.Runsql(sqlDongCu);
                }

                // Thêm mới và lấy mã học phí vừa sinh ra.
                string sqlInsert =
                    "insert into Muc_Hoc_Phi" +
                    "(MaKhoa, SoTien, NgayApDung, NgayHetHan) values(" +
                    maKhoa + ", " + soTien + ", " + strNgayAD +
                    ", " + strNgayHH + "); " +
                    "select cast(scope_identity() as int);";

                DataTable tblId =
                    MaiHuong.GetDataToTable(sqlInsert);

                if (tblId.Rows.Count > 0 &&
                    tblId.Rows[0][0] != DBNull.Value)
                {
                    maVuaLuu = Convert.ToInt32(tblId.Rows[0][0]);
                }
            }
            else if (cheDo == "sua")
            {
                maVuaLuu = int.Parse(txtMahocphi.Text);

                string sqlUpdate =
                    "update Muc_Hoc_Phi set SoTien = " + soTien +
                    ", NgayApDung = " + strNgayAD +
                    ", NgayHetHan = " + strNgayHH +
                    " where MaHocPhi = " + maVuaLuu;

                if (!MaiHuong.Runsql(sqlUpdate))
                    return;
            }

            if (maVuaLuu <= 0)
            {
                MessageBox.Show(
                    "Không thể lưu mức học phí. Vui lòng kiểm tra lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                "Lưu mức học phí thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            cheDo = "";

            // Reset bộ lọc để dòng vừa thêm/sửa hiển thị trên bảng.
            daNap = false;
            txtTimkiem.Text = "";
            chkDangapdung.Checked = false;
            daNap = true;

            Loaddanhsach(maVuaLuu);
            ApDungPhanQuyen();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            cheDo = "";

            if (dgridMuchocphi.CurrentRow != null)
                HienThiChiTiet();
            else
                ResetValues();

            ApDungPhanQuyen();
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
            dgv.ColumnHeadersHeight = 36;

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

        private void dgridMuchocphi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && cheDo == "") HienThiChiTiet();
        }
    }
}
