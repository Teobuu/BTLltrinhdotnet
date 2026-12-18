using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTL_NET.Models;
using BTL_NET.Functions;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form.Danh_muc
{
    public partial class FrmNhanvien : Form
    {
        private Users Nguoidung;

        public FrmNhanvien()
        {
            InitializeComponent();
        }

        public FrmNhanvien(Users user) : this()
        {
            Nguoidung = user;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xem);
            bool coQuyenThem = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Them);
            bool coQuyenSua = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Sua);
            bool coQuyenXoa = FuncPhanquyen.CoQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xoa);

            bool dangThem = !btnThem.Enabled && btnLuu.Enabled;
            bool coBanGhi = !string.IsNullOrWhiteSpace(txtMaNV.Text);

            btnThem.Enabled = !dangThem && coQuyenThem;
            btnSua.Enabled = !dangThem && coBanGhi && coQuyenSua;
            btnXoa.Enabled = !dangThem && coBanGhi && coQuyenXoa;

            btnLuu.Enabled = dangThem && coQuyenThem;
            btnBoqua.Enabled = dangThem;

            txtTimkiem.Enabled = coQuyenXem;
            cboLoc.Enabled = coQuyenXem;
            btnTimkiem.Enabled = coQuyenXem;
            btnLoc.Enabled = coQuyenXem;
            btnLammoi.Enabled = coQuyenXem;
            dgridNhanvien.Enabled = coQuyenXem;
        }
        DataTable tblNhanVien;
        private void load_data()
        {
            string sql = "select MaNV, HoTen, GioiTinh, NgaySinh,SDT, Email, DiaChi,NgayVaoLam from Nhan_Vien";
            tblNhanVien = KimThiLan.GetDataToTable(sql);
            dgridNhanvien.DataSource = tblNhanVien;
            dgridNhanvien.Columns[0].HeaderText = "Mã nhân viên";
            dgridNhanvien.Columns[1].HeaderText = "Họ và tên";
            dgridNhanvien.Columns[2].HeaderText = "Giới tính";
            dgridNhanvien.Columns[3].HeaderText = "Ngày sinh";
            dgridNhanvien.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridNhanvien.Columns[4].HeaderText = "Số điện thoại";
            dgridNhanvien.Columns[5].HeaderText = "Email";
            dgridNhanvien.Columns[6].HeaderText = "Địa chỉ";
            dgridNhanvien.Columns[7].HeaderText = "Ngày vào làm";
            dgridNhanvien.Columns[7].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridNhanvien.Columns[0].Width = 100;
            dgridNhanvien.Columns[1].Width = 180;
            dgridNhanvien.Columns[2].Width = 100;
            dgridNhanvien.Columns[3].Width = 100;
            dgridNhanvien.Columns[4].Width = 150;
            dgridNhanvien.Columns[5].Width = 150;
            dgridNhanvien.Columns[6].Width = 100;
            dgridNhanvien.Columns[7].Width = 100;
            KimThiLan.FillCombo("select MaChucVu, TenChucVu from Chuc_Vu", cboChucvu, "MaChucVu", "TenChucVu");
            KimThiLan.FillCombo("select MaChucVu, TenChucVu from Chuc_Vu", cboLoc, "MaChucVu", "TenChucVu");
            cboChucvu.SelectedIndex = -1;
            cboLoc.SelectedIndex = -1;
            txtTongsoNV.Text = tblNhanVien.Rows.Count.ToString();
            dgridNhanvien.AllowUserToAddRows = false;
            dgridNhanvien.AllowUserToResizeColumns = false;
            dgridNhanvien.AllowUserToResizeRows = false;
            dgridNhanvien.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void reset()
        {
            txtMaNV.Text = "";
            txtHoten.Text = "";
            mskNgaysinh.Text = "";
            mskSDT.Text = "";
            txtEmail.Text = "";
            mskNgayvaolam.Text = "";
            txtDiachi.Text = "";
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            rdoKhac.Checked = false;
            cboChucvu.SelectedIndex = -1;
        }

        private void FrmNhanvien_Load(object sender, EventArgs e)
        {
            // Kiểm tra quyền xem danh sách nhân viên
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xem))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng quản lý nhân viên!",  "Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                Close();
                return;
            }

            Function.Connect();
            txtMaNV.Enabled = false;
            txtTaikhoan.Enabled = false;
            txtTongsoNV.Enabled = false;

            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;

            load_data();
            ApDungPhanQuyen();
        }

        private void dgridNhanvien_Click(object sender, EventArgs e)
        {
            if (!btnThem.Enabled && btnLuu.Enabled)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }
            if (dgridNhanvien.Rows.Count == 0 || dgridNhanvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNV.Text = dgridNhanvien.CurrentRow.Cells["MaNV"].Value.ToString();
            txtHoten.Text = dgridNhanvien.CurrentRow.Cells["HoTen"].Value.ToString();
            string gt = dgridNhanvien.CurrentRow.Cells["GioiTinh"].Value.ToString();
            if (gt == "Nam") rdoNam.Checked = true;
            else if (gt == "Khác") rdoKhac.Checked = true;
            else rdoNu.Checked = true;

            mskNgaysinh.Text = Convert.ToDateTime(dgridNhanvien.CurrentRow.Cells["NgaySinh"].Value).ToString("dd/MM/yyyy");
            mskSDT.Text = dgridNhanvien.CurrentRow.Cells["SDT"].Value.ToString();
            txtDiachi.Text = dgridNhanvien.CurrentRow.Cells["DiaChi"].Value.ToString();
            txtEmail.Text = dgridNhanvien.CurrentRow.Cells["Email"].Value.ToString();
            mskNgayvaolam.Text = Convert.ToDateTime(dgridNhanvien.CurrentRow.Cells["NgayVaoLam"].Value).ToString("dd/MM/yyyy");
            string maCV;
            txtTaikhoan.Text = KimThiLan.GetFielValues("select MaTK from Nhan_Vien where MaNV=" + txtMaNV.Text);
            maCV = KimThiLan.GetFielValues("select MaChucVu from Nhan_Vien where MaNV=" + txtMaNV.Text + "");
            cboChucvu.Text = KimThiLan.GetFielValues("select TenChucVu from Chuc_Vu where MaChucVu = " + maCV);
            ApDungPhanQuyen();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Them))
                return;
            reset();

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;

            ApDungPhanQuyen();
            txtHoten.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Sua))
                return;
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgridNhanvien.Rows.Count == 0 || dgridNhanvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }
            string gt;
            if (rdoNam.Checked) gt = "Nam";
            else if (rdoNu.Checked) gt = "Nữ";
            else if (rdoKhac.Checked) gt = "Khác";
            else
            {
                MessageBox.Show("Bạn phải chọn giới tính nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rdoNam.Focus();
                return;
            }
            if (!mskNgaysinh.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgaysinh.Text))
            {
                MessageBox.Show("Ngày sinh không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            //Kiểm tra tuổi của nhân viên
            DateTime ns = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgaysinh.Text));
            int tuoi = DateTime.Today.Year - ns.Year;
            if (ns.Date > DateTime.Today.AddYears(-tuoi)) tuoi--;
            if (tuoi < 18)
            {
                MessageBox.Show("Nhân viên phải đủ 18 tuổi! Nhập lại ngày sinh", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }

            if (!mskSDT.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ số điện thoại của nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Focus();
                return;
            }
            string sdt = KimThiLan.GetFielValues("select MaNV from Nhan_Vien where SDT = '" + mskSDT.Text + "' and MaNV <> '" + txtMaNV.Text + "'");
            if (sdt != "")
            {
                MessageBox.Show("Số điện thoại đã tồn tại! Nhập lại số điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Text = "";
                mskSDT.Focus();
                return;
            }

            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập email của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            string email = KimThiLan.GetFielValues("select MaNV from Nhan_Vien where Email = N'" + txtEmail.Text.Trim() + "' and MaNV <> '" + txtMaNV.Text + "'");
            if (email != "")
            {
                MessageBox.Show("Email đã tồn tại! Nhập lại email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Text = "";
                txtEmail.Focus();
                return;
            }

            if (!mskNgayvaolam.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày vào làm của nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgayvaolam.Text))
            {
                MessageBox.Show("Ngày vào làm không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày vào làm của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Text = "";
                mskNgayvaolam.Focus();
                return;
            }
            //Kiểm tra ngày vào làm
            DateTime nvl = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgayvaolam.Text));
            if (nvl > DateTime.Today)
            {
                MessageBox.Show("Ngày vào làm không hợp lệ! Phải nhỏ hơn hoặc bằng ngày hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Text = "";
                mskNgayvaolam.Focus();
                return;
            }

            if (txtDiachi.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập địa chỉ của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiachi.Focus();
                return;
            }

            if (cboChucvu.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn chức vụ cho nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboChucvu.Focus();
                return;
            }
    
            string sql = "update Nhan_Vien set HoTen=N'" + txtHoten.Text + "',GioiTinh=N'" + gt + "',NgaySinh='" + KimThiLan.ConvertDateTime(mskNgaysinh.Text) + "',SDT='" + mskSDT.Text + "',Email=N'" + txtEmail.Text + "',NgayVaoLam='" + KimThiLan.ConvertDateTime(mskNgayvaolam.Text) + "', DiaChi=N'" + txtDiachi.Text.Trim()+"',MaChucVu=" + cboChucvu.SelectedValue +" where MaNV=" + txtMaNV.Text+"";
            KimThiLan.Runsql(sql);
            load_data();
            reset();
            ApDungPhanQuyen();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xoa))
                return;
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgridNhanvien.Rows.Count == 0 || dgridNhanvien.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa bản ghi không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string sql = "delete Nhan_Vien where MaNV=" + txtMaNV.Text;
                KimThiLan.RunsqlDev(sql);
                load_data();
                reset();
                ApDungPhanQuyen();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Them))
                return;
            if (txtHoten.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoten.Focus();
                return;
            }
            string gt;
            if (rdoNam.Checked) gt = "Nam";
            else if (rdoNu.Checked) gt = "Nữ";
            else if (rdoKhac.Checked) gt = "Khác";
            else
            {
                MessageBox.Show("Bạn phải chọn giới tính nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                rdoNam.Focus();
                return;
            }
            if (!mskNgaysinh.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgaysinh.Text))
            {
                MessageBox.Show("Ngày sinh không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            //Kiểm tra tuổi của nhân viên
            DateTime ns = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgaysinh.Text));
            int tuoi = DateTime.Today.Year - ns.Year;
            if (ns.Date > DateTime.Today.AddYears(-tuoi)) tuoi--;
            if (tuoi < 18)
            {
                MessageBox.Show("Nhân viên phải đủ 18 tuổi! Nhập lại ngày sinh", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            if (!mskSDT.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ số điện thoại của nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Focus();
                return;
            }
            string sdt = KimThiLan.GetFielValues("select MaNV from Nhan_Vien where SDT = '" + mskSDT.Text + "' and MaNV <> '" + txtMaNV.Text + "'");
            if (sdt != "")
            {
                MessageBox.Show("Số điện thoại đã tồn tại! Nhập lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskSDT.Text = "";
                mskSDT.Focus();
                return;
            }

            if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập email của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Focus();
                return;
            }
            string email = KimThiLan.GetFielValues("select MaNV from Nhan_Vien where Email = N'" + txtEmail.Text.Trim() + "' and MaNV <> '" + txtMaNV.Text + "'");
            if (email != "")
            {
                MessageBox.Show("Email đã tồn tại! Nhập lại email", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtEmail.Text = "";
                txtEmail.Focus();
                return;
            }

            if (!mskNgayvaolam.MaskCompleted)
            {
                MessageBox.Show("Bạn phải nhập đầy đủ ngày vào làm của nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Focus();
                return;
            }
            if (!KimThiLan.IsDate(mskNgayvaolam.Text))
            {
                MessageBox.Show("Ngày vào làm không đúng định dạng ngày/tháng/năm. Bạn phải nhập lại ngày vào làm của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Text = "";
                mskNgayvaolam.Focus();
                return;
            }
            //Kiểm tra ngày vào làm
            DateTime nvl = Convert.ToDateTime(KimThiLan.ConvertDateTime(mskNgayvaolam.Text));
            if (nvl > DateTime.Today)
            {
                MessageBox.Show("Ngày vào làm không hợp lệ! Phải nhỏ hơn hoặc bằng ngày hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskNgayvaolam.Text = "";
                mskNgayvaolam.Focus();
                return;
            }

            if (cboChucvu.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn chức vụ cho nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboChucvu.Focus();
                return;
            }

            if (txtDiachi.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập địa chỉ của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiachi.Focus();
                return;
            }

            string sql = "insert into Nhan_Vien(HoTen,GioiTinh,NgaySinh,SDT,Email,NgayVaoLam,DiaChi, MaChucVu) values(N'" + txtHoten.Text + "',N'" + gt + "','" + KimThiLan.ConvertDateTime(mskNgaysinh.Text) + "','" + mskSDT.Text + "',N'" + txtEmail.Text + "','" + KimThiLan.ConvertDateTime(mskNgayvaolam.Text) + "', N'"+txtDiachi.Text+"'," + cboChucvu.SelectedValue + ")";
            KimThiLan.Runsql(sql);
            load_data();
            reset();
            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            ApDungPhanQuyen();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Them))
                return;

            reset();
            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;

            ApDungPhanQuyen();
        }
        private void TimKiemvaLocDuLieu()
        {
            string tukhoa = txtTimkiem.Text.Trim();
            if (tukhoa == "" && cboLoc.SelectedValue == null)
            {
                MessageBox.Show("Nhập tên nhân viên hoặc chọn chức vụ cần lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sql = "select MaNV, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, NgayVaoLam from Nhan_Vien where 1=1";
            if (cboLoc.SelectedValue != null)
                sql += " and MaChucVu = " + cboLoc.SelectedValue;
            if (tukhoa != "")
                sql += " and (HoTen like N'%" + tukhoa + "%' or cast(MaNV as nvarchar) like '%" + tukhoa + "%')";
            sql += " order by MaNV";

            DataTable tbl = KimThiLan.GetDataToTable(sql);
            if (tbl.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy nhân viên phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Có "+ tbl.Rows.Count + " bản ghi thỏa mãn điều kiện", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgridNhanvien.DataSource = tbl;
            txtTongsoNV.Text = tbl.Rows.Count.ToString();
        }
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xem))
                return;

            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xem))
                return;

            TimKiemvaLocDuLieu();
            reset();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.NhanVien, ThaoTac.Xem))
                return;

            txtTimkiem.Text = "";
            load_data();
            reset();
            ApDungPhanQuyen();
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void cboThongtinNV_Enter(object sender, EventArgs e)
        {

        }

        private void dgridNhanvien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
