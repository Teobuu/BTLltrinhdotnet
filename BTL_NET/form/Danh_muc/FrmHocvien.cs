using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTL_NET.Functions;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
    public partial class FrmHocvien : Form
    {
        private Users Nguoidung;

        public FrmHocvien(Users user)
        {
            InitializeComponent();
            Nguoidung = user;
        }
        private void ApDungPhanQuyen()
        {
            FuncPhanquyen.ApDungQuyenCRUD(Nguoidung, DoiTuong.HocVien,btnThem,btnSua,btnXoa);
        }

        DataTable tblHocvien;
        private void load_data()
        {
            string sql = "select MaHV, HoTen, GioiTinh, NgaySinh, SDT, Email from Hoc_Vien";
            tblHocvien = KimThiLan.GetDataToTable(sql);
            dgridHocvien.DataSource = tblHocvien;
            dgridHocvien.Columns[0].HeaderText = "Mã học viên";
            dgridHocvien.Columns[1].HeaderText = "Họ và tên";
            dgridHocvien.Columns[2].HeaderText = "Giới tính";
            dgridHocvien.Columns[3].HeaderText = "Ngày sinh";
            dgridHocvien.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridHocvien.Columns[4].HeaderText = "Số điện thoại";
            dgridHocvien.Columns[5].HeaderText = "Email";
            dgridHocvien.Columns[0].Width = 150;
            dgridHocvien.Columns[1].Width = 200;
            dgridHocvien.Columns[2].Width = 100;
            dgridHocvien.Columns[3].Width = 100;
            dgridHocvien.Columns[4].Width = 150;
            dgridHocvien.Columns[5].Width = 100;
            txtTongsoHV.Text = tblHocvien.Rows.Count.ToString();
            dgridHocvien.AllowUserToOrderColumns = false;
            dgridHocvien.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgridHocvien.AllowUserToResizeColumns = false;
            dgridHocvien.AllowUserToResizeRows = false;
            KimThiLan.FillCombo("select MaLop, TenLop from Lop_Hoc", cboLoc, "MaLop", "TenLop");
            cboLoc.SelectedIndex = -1;
        }
        private void reset()
        {
            txtMaHV.Text = "";
            txtHoten.Text = "";
            mskNgaysinh.Text = "";
            mskSDT.Text = "";
            rdoKhac.Checked = false;
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            picAnh.Image = KimThiLan.LayAnhHocVien("");
            anh = "";
            txtEmail.Text = "";
        }

        private void FrmHocvien_Load(object sender, EventArgs e)
        {
            Function.Connect();
            //Phân quyền CRUD cho các nút trên Form
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Xem))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng quản lý học viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtMaHV.Enabled = false;
            txtTongsoHV.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            load_data();
            picAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picAnh.Image = KimThiLan.LayAnhHocVien("");
            ApDungPhanQuyen();
        }

        private void dgridHocvien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgridHocvien_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }
            if (dgridHocvien.Rows.Count == 0 || dgridHocvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaHV.Text = dgridHocvien.CurrentRow.Cells["MaHV"].Value.ToString();
            txtHoten.Text = dgridHocvien.CurrentRow.Cells["HoTen"].Value.ToString();
            string gt = dgridHocvien.CurrentRow.Cells["GioiTinh"].Value.ToString();
            if (gt == "Nam") rdoNam.Checked = true;
            else if (gt == "Khác") rdoKhac.Checked = true;
            else rdoNu.Checked = true;

            mskNgaysinh.Text = Convert.ToDateTime(dgridHocvien.CurrentRow.Cells["NgaySinh"].Value).ToString("dd/MM/yyyy");
            mskSDT.Text = dgridHocvien.CurrentRow.Cells["SDT"].Value.ToString();
            txtEmail.Text = dgridHocvien.CurrentRow.Cells["Email"].Value.ToString();
            anh = KimThiLan.GetFielValues("select AnhCaNhan from Hoc_Vien where MaHV=N'" + txtMaHV.Text + "'");
            picAnh.Image = KimThiLan.LayAnhHocVien(anh);
            btnBoqua.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Sua))
                return;
            if (dgridHocvien.Rows.Count == 0 || dgridHocvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtMaHV.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Không được để trống họ tên học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }

            string gt;
            if (rdoNam.Checked) gt = "Nam";
            else if (rdoNu.Checked) gt = "Nữ";
            else if (rdoKhac.Checked) gt = "Khác";
            else
            {
                MessageBox.Show("Bạn phải chọn giới tính cho học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rdoNam.Focus();
                return;
            }

            if (!mskNgaysinh.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày sinh học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgaysinh.Text))
            {
                MessageBox.Show("Ngày sinh không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày sinh học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            DateTime ns = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgaysinh.Text));
            if (ns.Date >= DateTime.Today)
            {
                MessageBox.Show("Ngày sinh phải nhỏ hơn ngày hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }

            if (!mskSDT.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ số điện thoại của học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Focus();
                return;
            }
            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Không được để trống email học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            string sql = "update Hoc_Vien set HoTen=N'" + txtHoten.Text + "',GioiTinh=N'" + gt + "',NgaySinh='" + KimThiLan.ConvertDateTime(mskNgaysinh.Text) +"',SDT='" + mskSDT.Text + "',Email=N'" + txtEmail.Text + "',AnhCaNhan=N'" + anh + "' where MaHV=" + txtMaHV.Text+"";
            KimThiLan.Runsql(sql);
            load_data();
            reset();
            btnBoqua.Enabled = false;
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            reset();
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            txtMaHV.Enabled = false;
            ApDungPhanQuyen();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Them))
                return;
            if (txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Bạn không được để trống họ tên học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }
            string gt;
            if (rdoNam.Checked) gt = "Nam";
            else if (rdoNu.Checked) gt = "Nữ";
            else if (rdoKhac.Checked) gt = "Khác";
            else
            {
                MessageBox.Show("Bạn phải chọn giới tính", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rdoNam.Focus();
                return;
            }

            if (!mskNgaysinh.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày sinh học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgaysinh.Text))
            {
                MessageBox.Show("Ngày sinh không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày sinh học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            DateTime ns = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgaysinh.Text));
            if (ns.Date >= DateTime.Today)
            {
                MessageBox.Show("Ngày sinh phải nhỏ hơn ngày hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }

            if (!mskSDT.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ số điện thoại của học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Focus();
                return;
            }
            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Không được để trống email học viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            string sql = "insert into Hoc_Vien(HoTen, GioiTinh, NgaySinh, SDT, Email, AnhCaNhan) values(N'" + txtHoten.Text + "', N'" + gt + "', '" + KimThiLan.ConvertDateTime(mskNgaysinh.Text) + "', '" + mskSDT.Text + "', N'" + txtEmail.Text + "', N'" + anh + "')";
            KimThiLan.Runsql(sql);
            load_data();
            reset();
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            // Khôi phục quyền theo vai trò
            ApDungPhanQuyen();
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra quyền xóa
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Xoa))
                return;

            // 2. Kiểm tra dữ liệu
            if (dgridHocvien.Rows.Count == 0 || dgridHocvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtMaHV.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. Kiểm tra học viên đã có phiếu đăng ký chưa
            string maHV = txtMaHV.Text.Trim();
            string sqlKiemTra = "select count(*) from Phieu_Dang_Ky where MaHV = " + maHV;

            DataTable dt = KimThiLan.GetDataToTable(sqlKiemTra);

            if (Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                MessageBox.Show("Không thể xóa học viên này vì đã phát sinh phiếu đăng ký" + "\n Hệ thống cần bảo toàn dữ liệu đăng ký", "Không thể xóa",  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Xác nhận xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa học viên này không?","Xác nhận xóa", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string sqlXoa = "delete from Hoc_Vien where MaHV = " + maHV;

                KimThiLan.RunsqlDev(sqlXoa);

                MessageBox.Show("Xóa học viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                load_data();
                reset();
            }
        }

        private void TimKiemvaLocDuLieu()
        {
            string tukhoa = txtTimkiem.Text.Trim();
            if (tukhoa == "" && cboLoc.SelectedValue == null)
            {
                MessageBox.Show("Nhập tên/mã học viên hoặc chọn lớp cần lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sql = "select MaHV, HoTen, GioiTinh, NgaySinh, SDT, Email from Hoc_Vien HV where 1=1 ";
            if (tukhoa != "")
                sql += " and (HV.HoTen like N'%" + tukhoa + "%' or cast(HV.MaHV as nvarchar) like N'%" + tukhoa + "%')";
            if (cboLoc.SelectedValue != null)
                sql += " and exists (select 1 from Phieu_Dang_Ky DK where DK.MaHV = HV.MaHV " +
                       " and DK.MaTrangThai in (1,2) and DK.MaLop = " + cboLoc.SelectedValue + ") ";
            sql += " order by HV.MaHV";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            if (tbl.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy học viên phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Có " + tbl.Rows.Count + " bản ghi thỏa mãn điều kiện", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgridHocvien.DataSource = tbl;
            txtTongsoHV.Text = tbl.Rows.Count.ToString();
        }
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Xem))
                return;
            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Xem))
                return;
            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Xem))
                return;
            txtTimkiem.Text = "";
            cboLoc.SelectedIndex = -1;
            load_data();
            reset();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.HocVien, ThaoTac.Them))
                return;
            reset();
            btnBoqua.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtHoten.Focus();
        }

        string anh="";
        private void btnAnh_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog dlgOpen = new OpenFileDialog();
            dlgOpen.Filter = "bitmap(*.bmp)|*.bmp|Gif(*.gif)|*.bmp;*.gif;*.jpg;*.png|All files(*.*)|*.*";
            dlgOpen.InitialDirectory = "C:\\";
            dlgOpen.FilterIndex = 2;
            dlgOpen.Title = "Chọn ảnh học viên hiển thị";
            if (dlgOpen.ShowDialog() == DialogResult.OK)
            {
                picAnh.Image = Image.FromFile(dlgOpen.FileName);
                anh = dlgOpen.FileName;
            }
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
