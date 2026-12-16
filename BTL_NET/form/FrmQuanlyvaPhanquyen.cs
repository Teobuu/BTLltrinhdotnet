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

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmQuanlyvaPhanquyen_Load(object sender, EventArgs e)
        {
            Function.Connect();
            Load_DataGridView();
            Function.FillCombo("select MaVaiTro, TenVaiTro FROM VAI_TRO",cboVaitro1, "MaVaiTro", "TenVaiTro");
            ResetValues();

        }
        private void ResetValues()
        {
            txtMaNV.Enabled = true;
            txtMaNV.Text = "";
            txtTendangnhap.Text = "";
            txtTennhanvien.Text = "";
            txtMatkhau.Text = "";
            cboVaitro1.SelectedIndex = -1;
            rdoHoatdong.Checked = false;
            rdoKhonghoatdong.Checked = false;
            rdoBikhoa.Checked = false;
            cboVaitro1.SelectedIndex = -1;
            txtTennhanvien.Enabled = false;
            txtMaNV.Enabled = false;
            btnXoa.Enabled = false;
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
            DataGridView.Columns["MaTK"].FillWeight = 50;
            DataGridView.Columns["TenDangNhap"].FillWeight = 90;
            DataGridView.Columns["HoTen"].FillWeight = 130;
            DataGridView.Columns["TenVaiTro"].FillWeight = 110;
            DataGridView.Columns["NgayTao"].FillWeight = 80;
            DataGridView.Columns["TrangThai"].FillWeight = 90;
            // Không cho phép thêm mới dữ liệu trực tiếp trên lưới
            DataGridView.AllowUserToAddRows = false;
            // Không cho phép sửa dữ liệu trực tiếp trên lưới
            DataGridView.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void grpUserForm_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void lblNewPass_Click(object sender, EventArgs e)
        {

        }

        private void lblNewUser_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            string sql;
            if(QLTaiKhoan.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if(txtTendangnhap.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if(txtMaNV.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }
            if(txtMatkhau.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            if(cboVaitro1.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn vai trò", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboVaitro1.Focus();
                return;
            }
            if(rdoHoatdong.Checked == false && rdoKhonghoatdong.Checked == false && rdoBikhoa.Checked == false)
            {
                MessageBox.Show("Bạn phải chọn trạng thái", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maTK = DataGridView.CurrentRow.Cells["MaTK"].Value.ToString();

            sql = "UPDATE TAI_KHOAN SET " +
                  "Matkhau = N'" + txtMatkhau.Text.Trim() + "', " +
                  "MaVaiTro = N'" + cboVaitro1.SelectedValue.ToString() + "', " +
                  "TrangThai = N'" + (rdoHoatdong.Checked ? "Hoạt động" :
                  rdoKhonghoatdong.Checked ? "Không hoạt động" : "Bị khóa") + "', " +
                  "TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "' " +
                  "WHERE MaTK = " + maTK;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            ResetValues();
            txtMaNV.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnBoqua.Enabled = true;
        }

        private void cboNewRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblNewRole_Click(object sender, EventArgs e)
        {

        }

        private void txtNewFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNewFullName_Click(object sender, EventArgs e)
        {

        }

        private void txtNewPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNewUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnThem.Enabled = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void DataGridView_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if (QLTaiKhoan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK,MessageBoxIcon.Information);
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
            btnLuu.Enabled = false;
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtMatkhau_Click(object sender, EventArgs e)
        {
            txtMatkhau.Text = "";
            txtMatkhau.Enabled = true;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            btnThem.Enabled = true;           
            btnCapnhat.Enabled = true;
            btnXoa.Enabled = true;
            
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
            sql = "INSERT INTO TAI_KHOAN(TenDangNhap, Matkhau, MaVaiTro, NgayTao, TrangThai) " +
              "VALUES(N'" + txtTendangnhap.Text.Trim() + "', N'" +
              txtMatkhau.Text.Trim() + "', N'" +
              cboVaitro1.SelectedValue.ToString() + "', '" +
              DateTime.Now.ToString("yyyy-MM-dd") + "', N'" +
              (rdoHoatdong.Checked ? "Hoạt động" :
               rdoKhonghoatdong.Checked ? "Không hoạt động" : "Bị khóa") + "'); " +
              "SELECT SCOPE_IDENTITY();";
            Function.Runsql(sql);
            Load_DataGridView();
            ResetValues();
            btnLuu.Enabled = false;
            btnXoa.Enabled = true;
            btnCapnhat.Enabled = true;
            btnThem.Enabled = true;
            btnBoqua.Enabled = false;
        }
        private void HienThiTenNhanVien()
        {
            string maNV = txtMaNV.Text.Trim();

            if (string.IsNullOrWhiteSpace(maNV))
            {
                txtTennhanvien.Clear();
                return;
            }

            string sql = "SELECT HoTen, MaTK FROM NHAN_VIEN WHERE MaNV = N'" + maNV + "'";
            SqlCommand cmd = new SqlCommand(sql, Function.Conn);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (!reader.Read())
                {
                    txtTennhanvien.Clear();
                    MessageBox.Show("Mã nhân viên không tồn tại!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNV.Focus();
                    return;
                }

                string hoTen = reader["HoTen"].ToString();
                bool daCoTaiKhoan = reader["MaTK"] != DBNull.Value;

                if (daCoTaiKhoan)
                {
                    txtTennhanvien.Clear();
                    txtMaNV.Clear();

                    MessageBox.Show("Nhân viên này đã có tài khoản!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtMaNV.Focus();
                    return;
                }

                txtTennhanvien.Text = hoTen;
            }
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {
        
        }

        private void txtMaNV_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                HienThiTenNhanVien();
                e.SuppressKeyPress = true;
            }
        }
        

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            btnBoqua.Enabled = false;
        }

        private void txtMaNV_Leave(object sender, EventArgs e)
        {
            HienThiTenNhanVien();
        }
    }
}
