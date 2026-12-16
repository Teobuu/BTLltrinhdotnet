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
                cboBuoihoc.DataSource = null;
                MessageBox.Show("Lớp này chưa có học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            KimThiLan.FillCombo("select MaLichHoc, N'Buổi ' + cast(BuoiSo as nvarchar) as TenBuoi from Lich_Hoc where MaLop = " + MaLop + " order by BuoiSo", cboBuoihoc, "MaLichHoc", "TenBuoi");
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
            string sql =
                "select DK.MaDK, HV.MaHV, HV.HoTen, cast(case when DD.TrangThaiDiemDanh = N'Có' then 1 else 0 end as bit) as CoMat, DD.LyDoVang as LyDoVang " +
                "from Phieu_Dang_Ky DK " +
                "inner join Hoc_Vien HV on DK.MaHV = HV.MaHV " +
                "left join Phieu_Diem_Danh DD on DD.MaDK = DK.MaDK and DD.MaLichHoc = " + cboBuoihoc.SelectedValue +
                " where DK.MaTrangThai = 2 and DK.MaLop = " + cboLophoc.SelectedValue +
                " order by HV.MaHV";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            dgriPhieudiemdanh.Columns.Clear();
            dgriPhieudiemdanh.DataSource = tbl;
            dgriPhieudiemdanh.Columns["MaDK"].Visible = false;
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
            Capnhatthongkesoluong();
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
            if (dgriPhieudiemdanh.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu điểm danh để lưu hay Bạn chưa chọn lớp nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboBuoihoc.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn buổi học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string MaLich = cboBuoihoc.SelectedValue.ToString();
            int MaNV = Convert.ToInt32(KimThiLan.GetFielValues("select MaNV from Lop_Hoc where MaLop = " + cboLophoc.SelectedValue + ""));

            foreach (DataGridViewRow i in dgriPhieudiemdanh.Rows)
            {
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
            if (anh != "" && System.IO.File.Exists(anh))
                picAnh.Image = Image.FromFile(anh);
            else
                picAnh.Image = null;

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
            string sql = "select LH.BuoiSo, LH.NgayHoc,  case when DD.TrangThaiDiemDanh = N'Có' then N'Có' else N'Vắng' end as TrangThaiDiemDanh,DD.LyDoVang " +
            "from Lich_Hoc LH " +
            "join Lop_Hoc L on L.MaLop = LH.MaLop " +
            "join Phieu_Dang_Ky DK on DK.MaLop = L.MaLop " +
            "left join Phieu_Diem_Danh DD on DD.MaLichHoc = LH.MaLichHoc and DD.MaDK = DK.MaDK " +
            "where DK.MaHV = " + cboHocvien.SelectedValue +
            " and L.MaKhoa = " + cboKhoahoc.SelectedValue +
            " and DK.MaTrangThai = 2 " +
            " and LH.NgayHoc <= cast(getdate() as date) " +
            "order by LH.BuoiSo";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            dgridLichsudiemdanh.DataSource = tbl;
            dgridLichsudiemdanh.Columns[0].HeaderText = "Buổi học";
            dgridLichsudiemdanh.Columns[1].HeaderText = "Ngày học";
            dgridLichsudiemdanh.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridLichsudiemdanh.Columns[2].HeaderText = "Trạng thái";
            dgridLichsudiemdanh.Columns[3].HeaderText = "Lý do vắng";
            dgridLichsudiemdanh.Columns[0].Width = 100;
            dgridLichsudiemdanh.Columns[1].Width = 150;
            dgridLichsudiemdanh.Columns[2].Width = 150;
            dgridLichsudiemdanh.Columns[3].Width = 300;
            dgridLichsudiemdanh.AllowUserToAddRows = false;
            dgridLichsudiemdanh.AllowUserToResizeColumns = false;
            dgridLichsudiemdanh.AllowUserToResizeRows = false;
            dgridLichsudiemdanh.EditMode = DataGridViewEditMode.EditProgrammatically;

            // Đếm thẳng từ bảng đã hiển thị để đảm bảo khớp với lưới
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
            picAnh.Image = null;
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
