using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_NET.form
{
    public partial class FrmHocvien : Form
    {
        public FrmHocvien()
        {
            InitializeComponent();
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
            picAnh.Image = null;
            anh = "";
            txtEmail.Text = "";
        }

        private void FrmHocvien_Load(object sender, EventArgs e)
        {
            Function.Connect();
            txtMaHV.Enabled = false;
            txtTongsoHV.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            load_data();
            picAnh.SizeMode = PictureBoxSizeMode.StretchImage;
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
            if (tblHocvien.Rows.Count == 0)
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
            if(anh != "" && System.IO.File.Exists(anh))
            {
                picAnh.Image = Image.FromFile(anh);
            }
            else picAnh.Image = null;
            btnBoqua.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (tblHocvien.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (ns > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            txtMaHV.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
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
            if (ns > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (tblHocvien.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaHV.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa bản ghi không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string sql = "delete Hoc_Vien where MaHV = N'" + txtMaHV.Text + "'";
                KimThiLan.RunsqlDev(sql);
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
            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtTimkiem.Text = "";
            cboLoc.SelectedIndex = -1;
            load_data();
            reset();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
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
