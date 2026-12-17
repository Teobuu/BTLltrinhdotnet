using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_NET.form.Giang_vien
{
    public partial class FrmDiemdanhvabaocao : Form
    {
        public FrmDiemdanhvabaocao()
        {
            InitializeComponent();
        }
        private void tbcDiemdanh_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage tab = tbcDiemdanh.TabPages[e.Index];
            Rectangle rect = tbcDiemdanh.GetTabRect(e.Index);
            bool selected = (e.Index == tbcDiemdanh.SelectedIndex);

            Color backColor = selected ? Color.FromArgb(220, 238, 255) : Color.FromArgb(240, 240, 240);
            Color textColor = selected ? Color.Black : Color.Gray;

            using (SolidBrush brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
            TextRenderer.DrawText(e.Graphics, tab.Text, this.Font, rect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        private void resetDiemdanh()
        {
            mskNgayhoc.Text = "";
            txtCahoc.Text = "";
            txtPhonghoc.Text = "";
            txtSiso.Text = "";
            txtComat.Text = "";
            txtVangmat.Text = "";
            dgriPhieudiemdanh.DataSource = null;
            dgriPhieudiemdanh.Columns.Clear();
            cboBuoihoc.DataSource = null;
            cboBuoihoc.Enabled = false;
            btnLuuphieu.Enabled = false;
        }
        private void LoadDiemdanh()
        {
            KimThiLan.FillCombo("select MaLop, cast(MaLop as nvarchar) + ' - ' + TenLop as HienThi from Lop_Hoc order by MaLop", cboLophoc, "MaLop", "HienThi");
            cboLophoc.SelectedIndex = -1;
            mskNgayhoc.Enabled = false;
            txtCahoc.Enabled = false;
            txtPhonghoc.Enabled = false;
            txtSiso.Enabled = false;
            txtComat.Enabled = false;
            txtVangmat.Enabled = false;
            txtGiangvien.Enabled = false;
            cboBuoihoc.Enabled = false;
            btnLuuphieu.Enabled = false;
        }
        private void resetTracuu()
        {
            txtTongsobuoihoc.Text = "";
            txtComatLS.Text = "";
            txtVangmatLS.Text = "";
            txtDiemchuyencan.Text = "";
            dgridLichsudiemdanh.DataSource = null;
            dgridLichsudiemdanh.Columns.Clear();
            cboKhoahoc.DataSource = null;
            cboKhoahoc.Enabled = false;
        }
        private void LoadTracuu()
        {
            KimThiLan.FillCombo("select MaHV, cast(MaHV as nvarchar) + ' - ' + HoTen as HienThi from Hoc_Vien order by MaHV", cboHocvien, "MaHV", "HienThi");
            resetTracuu();
            cboHocvien.SelectedIndex = -1;
            txtMaHV.Enabled = false;
            txtHoten.Enabled = false;
            rdoKhac.Enabled = false;
            rdoNam.Enabled = false;
            rdoNu.Enabled = false;
            mskNgaysinh.Enabled = false;
            mskSDT.Enabled = false;
            picAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picAnh.Image = KimThiLan.LayAnhHocVien("");
            txtEmail.Enabled = false;
            txtComatLS.Enabled = false;
            txtVangmatLS.Enabled = false;
            txtTongsobuoihoc.Enabled = false;
            txtDiemchuyencan.Enabled = false;
        }

        private void FrmDiemdanhvabaocao_Load(object sender, EventArgs e)
        {
            Function.Connect();
            tbcDiemdanh.DrawItem += tbcDiemdanh_DrawItem;
            LoadDiemdanh();
            LoadTracuu();
        }

        //Tab phiếu điểm danh lớp học
        /* 0 = chưa đến giờ mở (trước giờ học 30 phút)
           1 = được điểm danh
           2 = qúa ngày */
        private int TrangThaiDiemDanh(string maLich)
        {
            string sql =
                "select case " +
                " when bd is null then 2 " +
                " when cast(getdate() as date) > NgayHoc then 2 " +
                " when getdate() < dateadd(minute, -30, bd) then 0 " +
                " else 1 end " +
                "from (select NgayHoc, cast(NgayHoc as datetime) + cast(" +
                "        case when CaHoc like N'Ca sáng%'  then '08:00' " +
                "             when CaHoc like N'Ca chiều%' then '15:00' " +
                "             when CaHoc like N'Ca tối%'   then '19:00' end as datetime) as bd " +
                "      from Lich_Hoc where MaLichHoc = " + maLich + ") t";
            string kq = KimThiLan.GetFielValues(sql);
            if (kq == "") return 2;
            else return Convert.ToInt32(kq);
        }
        private void cboLophoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cboLophoc.Focused || cboLophoc.SelectedValue == null)
            {
                return;
            }
            string MaLop = cboLophoc.SelectedValue.ToString();
            txtGiangvien.Text = KimThiLan.GetFielValues("select NV.HoTen from Nhan_Vien NV join Lop_Hoc LH on NV.MaNV = LH.MaNV where LH.MaLop = " + MaLop + "");

            // Xóa thông tin buổi học và danh sách của lớp trước
            resetDiemdanh();

            // Đếm học viên đã đóng học phí của lớp
            string SoHV = KimThiLan.GetFielValues("select count(*) from Phieu_Dang_Ky where MaTrangThai = 2 and MaLop = " + MaLop + "");
            if (SoHV == "0")
            {
                MessageBox.Show("Lớp này chưa có học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            KimThiLan.FillCombo("select MaLichHoc, N'Buổi ' + cast(BuoiSo as nvarchar) as TenBuoi from Lich_Hoc where MaLop = " + MaLop + " and NgayHoc <= cast(getdate() as date) order by BuoiSo", cboBuoihoc, "MaLichHoc", "TenBuoi");
            cboBuoihoc.SelectedIndex = -1;
            cboBuoihoc.Enabled = true;
        }

        private void Capnhatthongkesoluong()
        {
            if (!dgriPhieudiemdanh.Columns.Contains("CoMat")) return;
            int Comat = 0;
            foreach (DataGridViewRow i in dgriPhieudiemdanh.Rows)
            {
                if (i.Cells["CoMat"].Value != null && Convert.ToBoolean(i.Cells["CoMat"].Value))
                {
                    Comat++;
                }
            }
            txtComat.Text = Comat.ToString();
            txtVangmat.Text = (dgriPhieudiemdanh.Rows.Count - Comat).ToString();
        }

        private void Loaddanhsach()
        {
            string lop = cboLophoc.SelectedValue.ToString();
            string lich = cboBuoihoc.SelectedValue.ToString();
            string buoi = "(select BuoiSo from Lich_Hoc where MaLichHoc = " + lich + ")";
            // Học viên đang thuộc lớp này (sau buổi cuối cùng của lần chuyển vào)
            string dangHoc =
                "select DK.MaDK, DK.MaHV, 0 as DaChuyen from Phieu_Dang_Ky DK " +
                "where DK.MaTrangThai = 2 and DK.MaLop = " + lop + " " +
                "and " + buoi + " > isnull((select max(BuoiCuoiCung) from LICH_SU_CHUYEN_LOP " +
                "                           where MaDK = DK.MaDK and MaLopMoi = DK.MaLop), 0)";
            // Học viên đã chuyển đi lớp khác nhưng buổi này vẫn còn học ở lớp này
            string daChuyen =
                "select DK.MaDK, DK.MaHV, 1 from Phieu_Dang_Ky DK " +
                "where DK.MaTrangThai = 2 and DK.MaLop <> " + lop + " " +
                "and " + buoi + " <= isnull((select max(BuoiCuoiCung) from LICH_SU_CHUYEN_LOP " +
                "                            where MaDK = DK.MaDK and MaLopCu = " + lop + "), 0) " +
                "and " + buoi + " > isnull((select max(BuoiCuoiCung) from LICH_SU_CHUYEN_LOP " +
    "                                        where MaDK = DK.MaDK and MaLopMoi = " + lop + "), 0)";
            string sql =
                "select X.MaDK, HV.MaHV, HV.HoTen, " +
                "cast(case when DD.TrangThaiDiemDanh = N'Có' then 1 else 0 end as bit) as CoMat, " +
                "DD.LyDoVang, X.DaChuyen " +
                "from (" + dangHoc + " union all " + daChuyen + ") X " +
                "inner join Hoc_Vien HV on X.MaHV = HV.MaHV " +
                "left join Phieu_Diem_Danh DD on DD.MaDK = X.MaDK and DD.MaLichHoc = " + lich + " " +
                "order by HV.MaHV";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            dgriPhieudiemdanh.Columns.Clear();
            dgriPhieudiemdanh.DataSource = tbl;
            dgriPhieudiemdanh.Columns["MaDK"].Visible = false;
            dgriPhieudiemdanh.Columns["DaChuyen"].Visible = false;
            dgriPhieudiemdanh.Columns["MaHV"].HeaderText = "Mã học viên";
            dgriPhieudiemdanh.Columns["HoTen"].HeaderText = "Họ và tên";
            dgriPhieudiemdanh.Columns["CoMat"].HeaderText = "Có mặt";
            dgriPhieudiemdanh.Columns["LyDoVang"].HeaderText = "Lý do vắng";
            dgriPhieudiemdanh.Columns["MaHV"].Width = 150;
            dgriPhieudiemdanh.Columns["HoTen"].Width = 200;
            dgriPhieudiemdanh.Columns["CoMat"].Width = 80;
            dgriPhieudiemdanh.Columns["LyDoVang"].Width = 250;
            dgriPhieudiemdanh.Columns["MaHV"].ReadOnly = true;
            dgriPhieudiemdanh.Columns["HoTen"].ReadOnly = true;
            dgriPhieudiemdanh.AllowUserToAddRows = false;
            dgriPhieudiemdanh.AllowUserToResizeRows = false;
            dgriPhieudiemdanh.AllowUserToResizeColumns = false;
            txtSiso.Text = tbl.Rows.Count.ToString();

            foreach (DataGridViewRow r in dgriPhieudiemdanh.Rows)
            {
                if (Convert.ToInt32(r.Cells["DaChuyen"].Value) == 1)
                {
                    r.ReadOnly = true;
                    r.DefaultCellStyle.ForeColor = Color.Red;
                }
            }

            //Quy tắc thời gian điểm danh
            int trangThai = TrangThaiDiemDanh(lich);
            bool duocDiemDanh = (trangThai == 1);
            dgriPhieudiemdanh.Columns["CoMat"].ReadOnly = !duocDiemDanh;
            dgriPhieudiemdanh.Columns["LyDoVang"].ReadOnly = !duocDiemDanh;
            btnLuuphieu.Enabled = duocDiemDanh;
            Capnhatthongkesoluong();

            if (trangThai == 0)
                MessageBox.Show("Chưa đến giờ mở điểm danh (chỉ mở trước giờ học 30 phút)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (trangThai == 2)
                MessageBox.Show("Đã qua ngày học, chỉ được xem, không được chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cboBuoihoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cboBuoihoc.Focused || cboBuoihoc.SelectedValue == null)
            {
                return;
            }
            string MaLich = cboBuoihoc.SelectedValue.ToString();
            mskNgayhoc.Text = Convert.ToDateTime(KimThiLan.GetFielValues("select NgayHoc from Lich_Hoc where MaLichHoc=" + MaLich + "")).ToString("dd/MM/yyyy");
            txtCahoc.Text = KimThiLan.GetFielValues("select CaHoc from Lich_Hoc where MaLichHoc=" + MaLich + "");
            txtPhonghoc.Text = KimThiLan.GetFielValues("select PhongHoc from Lich_Hoc where MaLichHoc=" + MaLich + "");
            Loaddanhsach();
        }

        private void dgriPhieudiemdanh_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Capnhatthongkesoluong();
        }

        private void dgriPhieudiemdanh_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgriPhieudiemdanh.IsCurrentCellDirty)
            {
                dgriPhieudiemdanh.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnLuuphieu_Click(object sender, EventArgs e)
        {
            if (cboLophoc.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn lớp học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboBuoihoc.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn buổi học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgriPhieudiemdanh.Rows.Count == 0)
            {
                MessageBox.Show("Buổi học này chưa có học viên để điểm danh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string MaLich = cboBuoihoc.SelectedValue.ToString();

            int MaNV = Convert.ToInt32(KimThiLan.GetFielValues("select MaNV from Lop_Hoc where MaLop = " + cboLophoc.SelectedValue + ""));

            foreach (DataGridViewRow i in dgriPhieudiemdanh.Rows)
            {
                if (Convert.ToInt32(i.Cells["DaChuyen"].Value) == 1) continue;
                string MaDK = i.Cells["MaDK"].Value.ToString();
                bool Comat = false;

                if (i.Cells["CoMat"].Value != null)
                    Comat = Convert.ToBoolean(i.Cells["CoMat"].Value);

                string trangThai;
                if (Comat == true) trangThai = "Có";
                else trangThai = "Không";

                string Lydo = "NULL";
                if (!Comat && i.Cells["LyDoVang"].Value != null && i.Cells["LyDoVang"].Value.ToString().Trim() != "")
                {
                    Lydo = "N'" + i.Cells["LyDoVang"].Value.ToString().Trim().Replace("'", "''") + "'";
                }

                // Kiểm tra học viên này đã có phiếu điểm danh ở buổi này chưa
                string kt = KimThiLan.GetFielValues("select MaDD from Phieu_Diem_Danh where MaDK = " + MaDK + " and MaLichHoc = " + MaLich);
                string sql;
                if (kt == "")
                {
                    sql = "insert into Phieu_Diem_Danh(MaDK, MaLichHoc, MaNV, TrangThaiDiemDanh, ThoiGianGhiNhan, LyDoVang) values(" + MaDK + "," + MaLich + "," + MaNV + ",N'" + trangThai + "',GETDATE()," + Lydo + ")";
                }
                else
                {
                    sql = "update Phieu_Diem_Danh set TrangThaiDiemDanh = N'" + trangThai + "', LyDoVang = " + Lydo + ", MaNV = " + MaNV + ", ThoiGianGhiNhan = GETDATE() where MaDD = " + kt;
                }
                KimThiLan.Runsql(sql);
            }
            MessageBox.Show("Lưu thông tin điểm danh thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cboLophoc.SelectedIndex = -1;
            txtGiangvien.Text = "";
            resetDiemdanh();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            cboLophoc.SelectedIndex = -1;
            txtGiangvien.Text = "";
            resetDiemdanh();
        }

        //Tab tra cứu lịch sử điểm danh của học viên
        private void cboHocvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cboHocvien.Focused || cboHocvien.SelectedValue == null) return;
            string MaHV = cboHocvien.SelectedValue.ToString();
            resetTracuu();

            txtMaHV.Text = MaHV;
            txtHoten.Text = KimThiLan.GetFielValues("select HoTen from Hoc_Vien where MaHV = " + MaHV + "");
            string gt = KimThiLan.GetFielValues("select GioiTinh from Hoc_Vien where MaHV = " + MaHV + "");
            if (gt == "Nam") rdoNam.Checked = true;
            else if (gt == "Nữ") rdoNu.Checked = true;
            else rdoKhac.Checked = true;
            mskNgaysinh.Text = Convert.ToDateTime(KimThiLan.GetFielValues("select NgaySinh from Hoc_Vien where MaHV = " + MaHV + "")).ToString("dd/MM/yyyy");
            mskSDT.Text = KimThiLan.GetFielValues("select SDT from Hoc_Vien where MaHV = " + MaHV + "");
            txtEmail.Text = KimThiLan.GetFielValues("select Email from Hoc_Vien where MaHV = " + MaHV + "");
            string anh = KimThiLan.GetFielValues("select AnhCaNhan from Hoc_Vien where MaHV = " + MaHV + "");
            picAnh.Image = KimThiLan.LayAnhHocVien(anh);

            string sql = "select distinct KH.MaKhoa, KH.TenKhoaHoc from Khoa_Hoc KH join Lop_Hoc LH on KH.MaKhoa = LH.MaKhoa join Phieu_Dang_Ky DK on LH.MaLop = DK.MaLop where DK.MaHV = " + MaHV + " and DK.MaTrangThai = 2";
            KimThiLan.FillCombo(sql, cboKhoahoc, "MaKhoa", "TenKhoaHoc");
            if (cboKhoahoc.Items.Count == 0)
            {
                MessageBox.Show("Học viên này chưa có lớp học hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboKhoahoc.DataSource = null;
                return;
            }
            cboKhoahoc.Enabled = true;
            cboKhoahoc.SelectedIndex = -1;
        }

        private void Loadlichsudiemdanh()
        {
            string MaHV = cboHocvien.SelectedValue.ToString();
            string MaKhoa = cboKhoahoc.SelectedValue.ToString();

            // 1. Các lớp học viên từng học trong khóa: lớp hiện tại + các lớp cũ đã chuyển đi
            string lopHienTai =
                "select DK.MaDK, DK.MaLop from Phieu_Dang_Ky DK " +
                "join Lop_Hoc L on L.MaLop = DK.MaLop " +
                "where DK.MaHV = " + MaHV + " and L.MaKhoa = " + MaKhoa + " and DK.MaTrangThai = 2";
            string lopCu =
                "select CL.MaDK, CL.MaLopCu from LICH_SU_CHUYEN_LOP CL " +
                "join Phieu_Dang_Ky DK on DK.MaDK = CL.MaDK " +
                "join Lop_Hoc L on L.MaLop = CL.MaLopCu " +
                "where DK.MaHV = " + MaHV + " and L.MaKhoa = " + MaKhoa + " and DK.MaTrangThai = 2";
            // 2. Khoảng buổi học viên thực sự học ở lớp đó
            string buoiBatDau =
                "isnull((select max(BuoiCuoiCung) from LICH_SU_CHUYEN_LOP " +
                "        where MaDK = LK.MaDK and MaLopMoi = LK.MaLop), 0)";

            string buoiKetThuc =
                "isnull((select max(BuoiCuoiCung) from LICH_SU_CHUYEN_LOP " +
                "        where MaDK = LK.MaDK and MaLopCu = LK.MaLop), 2147483647)";
            // 3. Ghép lại, chỉ xét theo ngày học <= hôm nay
            string sql =
                "select LH.BuoiSo, LH.NgayHoc, L.TenLop, " +
                "case when DD.TrangThaiDiemDanh = N'Có' then N'Có' else N'Vắng' end as TrangThaiDiemDanh, " +
                "DD.LyDoVang " +
                "from (" + lopHienTai + " union " + lopCu + ") LK " +
                "join Lop_Hoc L on L.MaLop = LK.MaLop " +
                "join Lich_Hoc LH on LH.MaLop = LK.MaLop " +
                "left join Phieu_Diem_Danh DD on DD.MaLichHoc = LH.MaLichHoc and DD.MaDK = LK.MaDK " +
                "where LH.BuoiSo > " + buoiBatDau + " " +
                "  and LH.BuoiSo <= " + buoiKetThuc + " " +
                "  and LH.NgayHoc <= cast(getdate() as date) " +
                "order by LH.BuoiSo";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            dgridLichsudiemdanh.DataSource = tbl;
            dgridLichsudiemdanh.Columns["BuoiSo"].HeaderText = "Buổi học";
            dgridLichsudiemdanh.Columns["NgayHoc"].HeaderText = "Ngày học";
            dgridLichsudiemdanh.Columns["NgayHoc"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridLichsudiemdanh.Columns["TenLop"].HeaderText = "Lớp học";
            dgridLichsudiemdanh.Columns["TrangThaiDiemDanh"].HeaderText = "Trạng thái";
            dgridLichsudiemdanh.Columns["LyDoVang"].HeaderText = "Lý do vắng";
            dgridLichsudiemdanh.Columns["BuoiSo"].Width = 90;
            dgridLichsudiemdanh.Columns["NgayHoc"].Width = 120;
            dgridLichsudiemdanh.Columns["TenLop"].Width = 150;
            dgridLichsudiemdanh.Columns["TrangThaiDiemDanh"].Width = 110;
            dgridLichsudiemdanh.Columns["LyDoVang"].Width = 250;
            dgridLichsudiemdanh.AllowUserToAddRows = false;
            dgridLichsudiemdanh.AllowUserToResizeColumns = false;
            dgridLichsudiemdanh.AllowUserToResizeRows = false;
            dgridLichsudiemdanh.EditMode = DataGridViewEditMode.EditProgrammatically;

            int Tongsobuoi = tbl.Rows.Count;
            int Comat = tbl.Select("TrangThaiDiemDanh = 'Có'").Length;
            double Tyle = 0;
            if (Tongsobuoi > 0) Tyle = Math.Round((double)Comat * 100 / Tongsobuoi, 2);
            txtTongsobuoihoc.Text = Tongsobuoi.ToString();
            txtComatLS.Text = Comat.ToString();
            txtVangmatLS.Text = (Tongsobuoi - Comat).ToString();
            txtDiemchuyencan.Text = Tyle + " %";
        }

        private void cboKhoahoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cboKhoahoc.Focused || cboKhoahoc.SelectedValue == null)
            {
                return;
            }
            Loadlichsudiemdanh();
        }

        private void btnLammoiLS_Click(object sender, EventArgs e)
        {
            resetTracuu();
            txtMaHV.Text = "";
            txtHoten.Text = "";
            rdoKhac.Checked = false;
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            picAnh.Image = KimThiLan.LayAnhHocVien("");
            mskNgaysinh.Text = "";
            mskSDT.Text = "";
            txtEmail.Text = "";
            cboHocvien.SelectedIndex = -1;
        }

        private void tabPagPhieudiemdanh_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void grboThongtinDD_Enter(object sender, EventArgs e)
        {

        }
    }
}
