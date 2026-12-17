using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace BTL_NET.form
{
    public partial class FrmQuanlyvaPhanquyen : Form
    {
        DataTable QLTaiKhoan;
        public FrmQuanlyvaPhanquyen()
        {
            InitializeComponent();
        }

        private void FrmQuanlyvaPhanquyen_Load(object sender, EventArgs e)
        {
            Function.Connect();
            txtMatkhau.UseSystemPasswordChar = true;
            txtTennhanvien.ReadOnly = true;
            Load_DataGridView();
            Function.FillCombo("select MaVaiTro, TenVaiTro FROM VAI_TRO", cboVaitro1, "MaVaiTro", "TenVaiTro");
            // Combo lọc: dòng đầu là "Tất cả", các dòng sau lấy từ bảng VAI_TRO
            Function.FillCombo("select N'Tất cả' as TenVaiTro union all select TenVaiTro from VAI_TRO", cboVaitroloc, "TenVaiTro", "TenVaiTro");
            cboVaitroloc.SelectedIndex = 0;
            ResetValues();
            btnThem.Enabled = true;
        }

        private void ResetValues()
        {
            txtMaNV.Text = "";
            txtTendangnhap.Text = "";
            txtTennhanvien.Text = "";
            txtMatkhau.Text = "";
            cboVaitro1.SelectedIndex = -1;
            rdoHoatdong.Checked = false;
            rdoKhonghoatdong.Checked = false;
            rdoBikhoa.Checked = false;
            txtMaNV.Enabled = false;
            btnXoa.Enabled = false;
            btnCapnhat.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
        }

        private void Load_DataGridView()
        {
            string sql;
            sql = "select tk.MaTK, TenDangNhap, Matkhau, HoTen, vt.MaVaiTro, TenVaiTro, NgayTao, TrangThai, MaNV from TAI_KHOAN tk " +
                "inner join VAI_TRO vt on tk.MaVaiTro = vt.MaVaiTro " +
                "left join NHAN_VIEN nv on tk.MaTK = nv.MaTK; ";
            QLTaiKhoan = Function.GetDataToTable(sql);
            DataGridView.DataSource = QLTaiKhoan;

            //do dl tu bang vao datagridview

            DataGridView.Columns["MaTK"].HeaderText = "Mã tài khoản";
            DataGridView.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            DataGridView.Columns["HoTen"].HeaderText = "Nhân viên";
            DataGridView.Columns["TenVaiTro"].HeaderText = "Vai trò";
            DataGridView.Columns["NgayTao"].HeaderText = "Ngày tạo";
            DataGridView.Columns["TrangThai"].HeaderText = "Trạng thái";
            DataGridView.Columns["MaNV"].HeaderText = "Mã nhân viên";

            // Ẩn cột mật khẩu và mã vai trò
            DataGridView.Columns["MatKhau"].Visible = false;
            DataGridView.Columns["MaVaiTro"].Visible = false;

            DataGridView.Columns["MaTK"].FillWeight = 50;
            DataGridView.Columns["TenDangNhap"].FillWeight = 90;
            DataGridView.Columns["HoTen"].FillWeight = 130;
            DataGridView.Columns["TenVaiTro"].FillWeight = 110;
            DataGridView.Columns["NgayTao"].FillWeight = 80;
            DataGridView.Columns["TrangThai"].FillWeight = 90;
            DataGridView.Columns["MaNV"].FillWeight = 70;
            // Không cho phép thêm mới dữ liệu trực tiếp trên lưới
            DataGridView.AllowUserToAddRows = false;
            // Không cho phép sửa dữ liệu trực tiếp trên lưới
            DataGridView.EditMode = DataGridViewEditMode.EditProgrammatically;
            DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Nạp lại bảng thì giữ nguyên bộ lọc đang chọn
            DatBoLoc();
        }

        // Lọc theo vai trò (cboVaitroloc) và tìm theo tên/mã nhân viên (txtTimkiem)
        private void DatBoLoc()
        {
            string dk = "";
            if (cboVaitroloc.SelectedIndex > 0)
                dk = "TenVaiTro = '" + cboVaitroloc.Text.Replace("'", "''") + "'";
            if (txtTimkiem.Text.Trim().Length > 0)
            {
                string k = txtTimkiem.Text.Trim().Replace("'", "''").Replace("[", "[[]");
                if (dk != "")
                    dk = dk + " and ";
                dk = dk + "(HoTen like '%" + k + "%' or Convert(MaNV, 'System.String') like '%" + k + "%')";
            }
            QLTaiKhoan.DefaultView.RowFilter = dk;
        }

        private void cboVaitroloc_SelectedIndexChanged(object sender, EventArgs e)  // Lọc theo vai trò
        {
            DatBoLoc();
            if (btnThem.Enabled)
                ResetValues();
        }

        private void txtTimkiem_TextChanged(object sender, EventArgs e)  // Tìm kiếm theo tên nhân viên/ Mã nhân viên
        {
            DatBoLoc();
            if (btnThem.Enabled)
                ResetValues();
        }

        private void DataGridView_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if (QLTaiKhoan.Rows.Count == 0 || DataGridView.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtTendangnhap.Text = DataGridView.CurrentRow.Cells["Tendangnhap"].Value.ToString();
            txtTennhanvien.Text = DataGridView.CurrentRow.Cells["Hoten"].Value.ToString();
            txtMatkhau.Text = "**********";
            txtMaNV.Text = DataGridView.CurrentRow.Cells["MaNV"].Value.ToString();
            string ma = DataGridView.CurrentRow.Cells["MaVaiTro"].Value.ToString();
            cboVaitro1.Text = Function.GetFieldValues("select TenVaiTro from VAI_TRO where MaVaiTro = N'" + ma + "'");

            if (DataGridView.CurrentRow.Cells["Trangthai"].Value.ToString() == "Hoạt động")
                rdoHoatdong.Checked = true;
            else if (DataGridView.CurrentRow.Cells["Trangthai"].Value.ToString() == "Không hoạt động")
                rdoKhonghoatdong.Checked = true;
            else
                rdoBikhoa.Checked = true;
            txtMaNV.Enabled = false;
            btnLuu.Enabled = false;
            btnCapnhat.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
            btnThem.Enabled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ResetValues();
            txtMaNV.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnBoqua.Enabled = true;
            txtMaNV.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtTendangnhap.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if (txtMaNV.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }

            if (txtMatkhau.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            if (cboVaitro1.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn vai trò", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboVaitro1.Focus();
                return;
            }
            if (rdoHoatdong.Checked == false && rdoKhonghoatdong.Checked == false && rdoBikhoa.Checked == false)
            {
                MessageBox.Show("Bạn phải chọn trạng thái", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string sql;

            // Kiểm tra trùng tên đăng nhập
            sql = "select TenDangNhap from TAI_KHOAN where TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "'";
            if (Function.checkey(sql))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }

            // Kiểm tra nhân viên có tồn tại và chưa có tài khoản
            sql = "select MaNV from NHAN_VIEN where MaNV = N'" + txtMaNV.Text.Trim() + "' and MaTK is null";
            if (!Function.checkey(sql))
            {
                MessageBox.Show("Mã nhân viên không tồn tại hoặc đã có tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }

            sql = "insert into TAI_KHOAN(TenDangNhap, Matkhau, MaVaiTro, NgayTao, TrangThai) values (N'" + txtTendangnhap.Text.Trim() + "', N'" +
            txtMatkhau.Text.Trim() + "', N'" +
            cboVaitro1.SelectedValue.ToString() + "', '" +
            DateTime.Now.ToString("yyyy-MM-dd") + "', N'" +
            (rdoHoatdong.Checked ? "Hoạt động" :
            rdoKhonghoatdong.Checked ? "Không hoạt động" : "Bị khóa") + "')";
            Function.Runsql(sql);

            // Lấy mã tài khoản vừa tạo để gắn cho nhân viên
            string maTK = Function.GetFieldValues("select MaTK from TAI_KHOAN whereTenDangNhap = N'" + txtTendangnhap.Text.Trim() + "'");
            if (maTK == "")
                return;
            sql = "update NHAN_VIEN set MaTK = " + maTK + " where MaNV = N'" + txtMaNV.Text.Trim() + "'";
            Function.Runsql(sql);

            Load_DataGridView();
            ResetValues();
            btnThem.Enabled = true;
            MessageBox.Show("Lưu tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            string sql;
            if (QLTaiKhoan.Rows.Count == 0 || DataGridView.CurrentRow == null)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTendangnhap.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if (txtMatkhau.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            if (cboVaitro1.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn vai trò", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboVaitro1.Focus();
                return;
            }
            if (rdoHoatdong.Checked == false && rdoKhonghoatdong.Checked == false && rdoBikhoa.Checked == false)
            {
                MessageBox.Show("Bạn phải chọn trạng thái", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maTK = DataGridView.CurrentRow.Cells["MaTK"].Value.ToString();

            // Kiểm tra trùng tên đăng nhập với tài khoản khác
            sql = "select TenDangNhap from TAI_KHOAN where TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "' and MaTK <> " + maTK;
            if (Function.checkey(sql))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }

            string trangThai;
            if (rdoHoatdong.Checked)
                trangThai = "Hoạt động";
            else if (rdoKhonghoatdong.Checked)
                trangThai = "Không hoạt động";
            else
                trangThai = "Bị khóa";

            sql = "update TAI_KHOAN set " +
                  "MaVaiTro = N'" + cboVaitro1.SelectedValue.ToString() + "', " +
                  "TrangThai = N'" + trangThai + "', ";
            // Chỉ đổi mật khẩu khi người dùng nhập mật khẩu mới
            if (txtMatkhau.Text != "**********")
                sql = sql + "Matkhau = N'" + txtMatkhau.Text.Trim() + "', ";
            sql = sql + "TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "' " +  "where MaTK = " + maTK;
            Function.Runsql(sql);

            // Kiểm tra đã cập nhật được chưa (Runsql không báo kết quả)
            sql = "select MaTK from TAI_KHOAN where MaTK = " + maTK +
                  " and TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "'" +
                  " and TrangThai = N'" + trangThai + "'";
            if (!Function.checkey(sql))
                return;
            Load_DataGridView();
            ResetValues();
            btnThem.Enabled = true;
            MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (QLTaiKhoan.Rows.Count == 0 || DataGridView.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            string maTK = DataGridView.CurrentRow.Cells["MaTK"].Value.ToString();
            string maNV = DataGridView.CurrentRow.Cells["MaNV"].Value.ToString();

            // Gỡ liên kết nhân viên trước để không vướng khóa ngoại
            Function.Runsql("update NHAN_VIEN set MaTK = NULL where MaTK = " + maTK);
            Function.RunsqlDev("delete from TAI_KHOAN where MaTK = " + maTK);

            // Nếu tài khoản vẫn còn thì xóa thất bại -> gắn lại cho nhân viên
            if (Function.checkey("select MaTK from TAI_KHOAN where MaTK = " + maTK))
            {
                if (maNV != "")
                    Function.Runsql("update NHAN_VIEN set MaTK = " + maTK + " where MaNV = N'" + maNV + "'");
                return;
            }
            Load_DataGridView();
            ResetValues();
            btnThem.Enabled = true;
            MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnThem.Enabled = true;
        }

        private void HienThiTenNhanVien()
        {
            string maNV = txtMaNV.Text.Trim();

            if (string.IsNullOrWhiteSpace(maNV))
            {
                txtTennhanvien.Clear();
                return;
            }

            DataTable dt = Function.GetDataToTable("select HoTen, MaTK from NHAN_VIEN where MaNV = N'" + maNV + "'");

            if (dt.Rows.Count == 0)
            {
                txtTennhanvien.Text = ""; 
                MessageBox.Show("Mã nhân viên không tồn tại!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dt.Rows[0]["MaTK"] != DBNull.Value)
            {
                txtTennhanvien.Text = "";
                MessageBox.Show("Nhân viên này đã có tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTendangnhap.Focus();
                return;
            }
            txtTennhanvien.Text = dt.Rows[0]["HoTen"].ToString();
        }

        private void txtMaNV_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HienThiTenNhanVien();
                e.SuppressKeyPress = true;
            }
        }

        private void txtMaNV_Leave(object sender, EventArgs e)
        {
            // Chỉ kiểm tra khi đang thêm mới và chưa hiện tên (tránh báo 2 lần sau khi bấm Enter)
            if (btnLuu.Enabled && txtMaNV.Text.Trim().Length > 0 && txtTennhanvien.Text.Length == 0)
                HienThiTenNhanVien();
        }

        private void txtMatkhau_Click(object sender, EventArgs e)
        {
            // Chỉ xóa chuỗi mẫu, không xóa mật khẩu đang gõ
            if (txtMatkhau.Text == "**********")
                txtMatkhau.Text = "";
            txtMatkhau.Enabled = true;
        }
    }
}