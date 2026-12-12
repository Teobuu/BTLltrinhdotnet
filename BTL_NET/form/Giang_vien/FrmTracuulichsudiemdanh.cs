using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_NET
{
    public partial class FrmTracuulichsudiemdanh : Form
    {
        public FrmTracuulichsudiemdanh()
        {
            InitializeComponent();
        }
        private void reset()
        {
            txtTongsobuoihoc.Text = "";
            txtComat.Text = "";
            txtVangmat.Text = "";
            txtDiemchuyencan.Text = "";
            dgridLichsudiemdanh.DataSource = null;
            dgridLichsudiemdanh.Columns.Clear();
            cboKhoahoc.DataSource = null;
            cboKhoahoc.Enabled = false;
        }
        private void Tracuulichsudiemdanh_Load(object sender, EventArgs e)
        {
            Function.Connect();
            KimThiLan.FillCombo("select MaHV, cast(MaHV as nvarchar) + ' - ' + HoTen as HienThi from Hoc_Vien order by MaHV",cboHocvien,"MaHV","HienThi");
            reset();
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
            txtComat.Enabled = false;
            txtVangmat.Enabled = false;
            txtTongsobuoihoc.Enabled = false;
            txtDiemchuyencan.Enabled = false;
        }

        private void cboHocvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Không có dữ liệu thì không hiện
            if (!cboHocvien.Focused || cboHocvien.SelectedValue == null) return;
            string MaHV = cboHocvien.SelectedValue.ToString();
            reset();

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
            if (anh != "")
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
            string sql =  "select LH.BuoiSo, LH.NgayHoc,  case when DD.TrangThaiDiemDanh = N'Có' then N'Có' else N'Vắng' end as TrangThaiDiemDanh,DD.LyDoVang " +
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
            if (Tongsobuoi > 0)  Tyle = Math.Round((double)Comat * 100 / Tongsobuoi, 2);
            txtTongsobuoihoc.Text = Tongsobuoi.ToString();
            txtComat.Text = Comat.ToString();
            txtVangmat.Text = (Tongsobuoi - Comat).ToString();
            txtDiemchuyencan.Text = Tyle + " %";
        }

        private void cboKhoahoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Chưa tham gia hay chọn khóa học không hiện
            if (!cboKhoahoc.Focused || cboKhoahoc.SelectedValue == null)
            {
                return;
            }
            Loadlichsudiemdanh();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            reset();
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void cboThongtinHV_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
