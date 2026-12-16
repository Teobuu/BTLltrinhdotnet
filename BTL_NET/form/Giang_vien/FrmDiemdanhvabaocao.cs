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
        private void reset()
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
        private void FrmDiemdanhvabaocao_Load(object sender, EventArgs e)
        {
            Function.Connect();
            KimThiLan.FillCombo("select MaLop, cast(MaLop as nvarchar) + ' - ' + TenLop as HienThi from Lop_Hoc order by MaLop",cboLophoc,"MaLop","HienThi");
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

        private void cboLophoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!cboLophoc.Focused || cboLophoc.SelectedValue == null)
            {
                return;
            }
            string MaLop = cboLophoc.SelectedValue.ToString();
            txtGiangvien.Text = KimThiLan.GetFielValues("select NV.HoTen from Nhan_Vien NV join Lop_Hoc LH on NV.MaNV = LH.MaNV where LH.MaLop = " + MaLop + "");

            // Xóa thông tin buổi học và danh sách của lớp trước
            reset();

            // Đếm học viên đã đóng học phí của lớp
            string SoHV = KimThiLan.GetFielValues("select count(*) from Phieu_Dang_Ky where MaTrangThai = 2 and MaLop = " + MaLop +"");
            if (SoHV == "0")
            {
                cboBuoihoc.DataSource = null;
                MessageBox.Show("Lớp này chưa có học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                MessageBox.Show("Lớp có " + SoHV + " học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KimThiLan.FillCombo("select MaLichHoc, N'Buổi ' + cast(BuoiSo as nvarchar) as TenBuoi from Lich_Hoc where MaLop = " + MaLop + " order by BuoiSo",cboBuoihoc, "MaLichHoc", "TenBuoi");
                cboBuoihoc.SelectedIndex = -1;
                cboBuoihoc.Enabled = true;
            }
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
            //load thông tin lên lưới
            dgriPhieudiemdanh.Columns.Clear();
            dgriPhieudiemdanh.DataSource = tbl;
            dgriPhieudiemdanh.Columns["MaDK"].Visible = false;
            dgriPhieudiemdanh.Columns["MaHV"].HeaderText = "Mã học viên";
            dgriPhieudiemdanh.Columns["HoTen"].HeaderText = "Họ và tên";
            dgriPhieudiemdanh.Columns["CoMat"].HeaderText = "Có mặt";
            dgriPhieudiemdanh.Columns["LyDoVang"].HeaderText = "Lý do vắng";
            dgriPhieudiemdanh.Columns["MaHV"].Width = 100;
            dgriPhieudiemdanh.Columns["HoTen"].Width = 200;
            dgriPhieudiemdanh.Columns["CoMat"].Width = 80;
            dgriPhieudiemdanh.Columns["LyDoVang"].Width = 250;
            dgriPhieudiemdanh.Columns["MaHV"].ReadOnly = true;
            dgriPhieudiemdanh.Columns["HoTen"].ReadOnly = true;
            dgriPhieudiemdanh.AllowUserToAddRows = false;

            //Cập nhật số liệu
            txtSiso.Text = tbl.Rows.Count.ToString();
            Capnhatthongkesoluong();
        }

        private void cboBuoihoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Lớp học chưa có lịch thì không hiện
            if (!cboBuoihoc.Focused || cboBuoihoc.SelectedValue == null)
            {
                return;
            }
            string MaLich = cboBuoihoc.SelectedValue.ToString();
            mskNgayhoc.Text = Convert.ToDateTime(KimThiLan.GetFielValues("select NgayHoc from Lich_Hoc where MaLichHoc=" + MaLich+ "")).ToString("dd/MM/yyyy");
            txtCahoc.Text = KimThiLan.GetFielValues("select CaHoc from Lich_Hoc where MaLichHoc=" + MaLich + "");
            txtPhonghoc.Text = KimThiLan.GetFielValues("select PhongHoc from Lich_Hoc where MaLichHoc=" + MaLich+ "");
            Loaddanhsach();
        }

        private void dgriPhieudiemdanh_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            Capnhatthongkesoluong();
        }

        private void btnLuuphieu_Click(object sender, EventArgs e)
        {
            if (dgriPhieudiemdanh.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu điểm danh để lưu hay Bạn chua chọn lớp nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    // Chưa có: thêm mới
                    sql = "insert into Phieu_Diem_Danh(MaDK, MaLichHoc, MaNV, TrangThaiDiemDanh, ThoiGianGhiNhan, LyDoVang) values(" + MaDK + "," + MaLich + "," + MaNV + ",N'" + trangThai + "',GETDATE()," + Lydo + ")";
                }
                else
                {
                    // Đã có: cập nhật theo MaDD
                    sql = "update Phieu_Diem_Danh set TrangThaiDiemDanh = N'" + trangThai + "', LyDoVang = " + Lydo + ", MaNV = " + MaNV + ", ThoiGianGhiNhan = GETDATE() where MaDD = " + kt;
                }
                KimThiLan.Runsql(sql);
            }
            MessageBox.Show("Lưu thông tin điểm danh thành công!","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            cboLophoc.SelectedIndex = -1;
            txtGiangvien.Text = "";
            reset();
        }

        private void dgriPhieudiemdanh_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //Tự động cập nhật sang ô bên phải
            if (dgriPhieudiemdanh.IsCurrentCellDirty)
            {
                dgriPhieudiemdanh.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void grboThongtinDD_Enter(object sender, EventArgs e)
        {

        }
    }
}
