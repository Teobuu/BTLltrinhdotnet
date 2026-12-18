using BTL_NET.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace BTL_NET.form.Ke_toan
{
    public partial class FrmMuchocphi : Form
    {
        private Users Nguoidung;   // người dùng đang đăng nhập, dùng để kiểm tra quyền

        string cheDo = "";
        string trangThaiDangChon = "";

        public FrmMuchocphi()
        {
            InitializeComponent();
        }
        public FrmMuchocphi(Users user) : this()
        {
            Nguoidung = user;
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

            StyleDataGridView(dgridMuchocphi);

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

            grpDanhsach.Text = "DANH SÁCH MỨC HỌC PHÍ(" + tbl.Rows.Count + ")";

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
}