using BTL_NET.Functions;
using BTL_NET.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;


namespace BTL_NET.form
{
    public partial class FrmQuanlyvaPhanquyen : Form
    {
        DataTable QLTaiKhoan;
        private Users Nguoidung;   // người dùng đang đăng nhập, dùng để kiểm tra quyền

        public FrmQuanlyvaPhanquyen()
        {
            InitializeComponent();
        }

        public FrmQuanlyvaPhanquyen(Users user) : this()
        {
            Nguoidung = user;
        }

        private void FrmQuanlyvaPhanquyen_Load(object sender, EventArgs e)
        {
            // Chỉ Admin được xem và quản lý tài khoản; người khác bị khóa toàn bộ form, không nạp dữ liệu
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.TaiKhoan, ThaoTac.Xem))
            {
                foreach (Control c in this.Controls)
                    c.Enabled = false;
                return;
            }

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
            sql = "select tk.MaTK, TenDangNhap, Matkhau, HoTen, vt.MaVaiTro, TenVaiTro, NgayTao, TrangThai, MaNV from TAI_KHOAN tk inner join VAI_TRO vt on tk.MaVaiTro = vt.MaVaiTro left join NHAN_VIEN nv on tk.MaTK = nv.MaTK; ";
            QLTaiKhoan = Function.GetDataToTable(sql);
            DataGridView.DataSource = QLTaiKhoan;

            // Đổ dữ liệu từ bảng vào DataGridView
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

        // Lấy trạng thái tài khoản đang chọn trên giao diện
        private string LayTrangThai()
        {
            if (rdoHoatdong.Checked) return "Hoạt động";
            if (rdoKhonghoatdong.Checked) return "Không hoạt động";
            return "Bị khóa";
        }

        // Kiểm tra độ mạnh mật khẩu: tối thiểu 8 ký tự, có chữ hoa, chữ thường và chữ số
        private bool MatKhauDuManh(string mk)
        {
            if (mk.Length < 8)
                return false;
            bool hoa = false, thuong = false, so = false;
            foreach (char c in mk)
            {
                if (char.IsUpper(c)) hoa = true;
                else if (char.IsLower(c)) thuong = true;
                else if (char.IsDigit(c)) so = true;
            }
            return hoa && thuong && so;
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
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.TaiKhoan, ThaoTac.Them))
                return;

            ResetValues();
            txtMaNV.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            btnBoqua.Enabled = true;
            txtMaNV.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.TaiKhoan, ThaoTac.Them))
                return;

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
            if (!MatKhauDuManh(txtMatkhau.Text.Trim()))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 8 ký tự, gồm chữ hoa, chữ thường và chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            int maNV;
            if (!int.TryParse(txtMaNV.Text.Trim(), out maNV))
            {
                MessageBox.Show("Mã nhân viên phải là số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }

            string tenDN = txtTendangnhap.Text.Trim();
            string matKhauHash = new FuncDangnhap().HashPassword(txtMatkhau.Text.Trim()); // băm SHA-256 như lúc đăng nhập
            string trangThai = LayTrangThai();

            using (SqlTransaction tran = Function.Conn.BeginTransaction())
            {
                try
                {
                    // Kiểm tra trùng tên đăng nhập
                    using (SqlCommand cmd = new SqlCommand("select count(*) from TAI_KHOAN where TenDangNhap = @u", Function.Conn, tran))
                    {
                        cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = tenDN;
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtTendangnhap.Focus();
                            return;
                        }
                    }

                    // Kiểm tra nhân viên tồn tại và chưa có tài khoản
                    using (SqlCommand cmd = new SqlCommand("select count(*) from NHAN_VIEN where MaNV = @nv and MaTK is null", Function.Conn, tran))
                    {
                        cmd.Parameters.Add("@nv", SqlDbType.Int).Value = maNV;
                        if ((int)cmd.ExecuteScalar() == 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Mã nhân viên không tồn tại hoặc đã có tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtMaNV.Focus();
                            return;
                        }
                    }

                    // Thêm tài khoản và lấy luôn mã vừa tạo (không cần truy vấn lại)
                    int maTK;
                    using (SqlCommand cmd = new SqlCommand(
                        "insert into TAI_KHOAN(TenDangNhap, MatKhau, MaVaiTro, NgayTao, TrangThai) " +
                        "values (@u, @mk, @vt, @nt, @tt); select cast(scope_identity() as int);", Function.Conn, tran))
                    {
                        cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = tenDN;
                        cmd.Parameters.Add("@mk", SqlDbType.NVarChar, 255).Value = matKhauHash;
                        cmd.Parameters.Add("@vt", SqlDbType.Int).Value = Convert.ToInt32(cboVaitro1.SelectedValue);
                        cmd.Parameters.Add("@nt", SqlDbType.Date).Value = DateTime.Now.Date;
                        cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 20).Value = trangThai;
                        maTK = (int)cmd.ExecuteScalar();
                    }

                    // Gắn tài khoản cho nhân viên
                    using (SqlCommand cmd = new SqlCommand("update NHAN_VIEN set MaTK = @tk where MaNV = @nv", Function.Conn, tran))
                    {
                        cmd.Parameters.Add("@tk", SqlDbType.Int).Value = maTK;
                        cmd.Parameters.Add("@nv", SqlDbType.Int).Value = maNV;
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit(); // cả hai bước thành công mới ghi vào CSDL
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Không lưu được tài khoản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            Load_DataGridView();
            ResetValues();
            btnThem.Enabled = true;
            MessageBox.Show("Lưu tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.TaiKhoan, ThaoTac.Sua))
                return;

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
            string trangThai = LayTrangThai();

            // Không cho đổi vai trò hoặc khóa chính tài khoản đang đăng nhập (tránh tự mất quyền quản trị)
            if (Nguoidung != null && Convert.ToInt32(maTK) == Nguoidung.MaTK
                && (Convert.ToInt32(cboVaitro1.SelectedValue) != Nguoidung.MaVaiTro || trangThai != "Hoạt động"))
            {
                MessageBox.Show("Bạn không thể đổi vai trò hoặc khóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra trùng tên đăng nhập với tài khoản khác
            string sql = "select TenDangNhap from TAI_KHOAN where TenDangNhap = N'" + txtTendangnhap.Text.Trim().Replace("'", "''") + "' and MaTK <> " + maTK;
            if (Function.checkey(sql))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }

            // Cập nhật (dùng tham số, mật khẩu được băm SHA-256)
            bool doiMatKhau = txtMatkhau.Text != "**********";
            if (doiMatKhau && !MatKhauDuManh(txtMatkhau.Text.Trim()))
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 8 ký tự, gồm chữ hoa, chữ thường và chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            // Cập nhật cũng đặt lại bộ đếm đăng nhập sai (Admin dùng để mở khóa tài khoản)
            sql = "update TAI_KHOAN set TenDangNhap = @u, MaVaiTro = @vt, TrangThai = @tt, SoLanSai = 0, ThoiGianKhoa = NULL"
                + (doiMatKhau ? ", MatKhau = @mk" : "")
                + " where MaTK = @tk";

            using (SqlCommand cmd = new SqlCommand(sql, Function.Conn))
            {
                cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = txtTendangnhap.Text.Trim();
                cmd.Parameters.Add("@vt", SqlDbType.Int).Value = Convert.ToInt32(cboVaitro1.SelectedValue);
                cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 20).Value = trangThai;
                if (doiMatKhau)
                    cmd.Parameters.Add("@mk", SqlDbType.NVarChar, 255).Value =
                        new FuncDangnhap().HashPassword(txtMatkhau.Text.Trim());
                cmd.Parameters.Add("@tk", SqlDbType.Int).Value = Convert.ToInt32(maTK);
                cmd.ExecuteNonQuery();
            }

            Load_DataGridView();
            ResetValues();
            btnThem.Enabled = true;
            MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.TaiKhoan, ThaoTac.Xoa))
                return;

            if (QLTaiKhoan.Rows.Count == 0 || DataGridView.CurrentRow == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string maTK = DataGridView.CurrentRow.Cells["MaTK"].Value.ToString();
            string maNV = DataGridView.CurrentRow.Cells["MaNV"].Value.ToString();

            // Không cho xóa chính tài khoản đang đăng nhập
            if (Nguoidung != null && Convert.ToInt32(maTK) == Nguoidung.MaTK)
            {
                MessageBox.Show("Bạn không thể xóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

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

            // Mã nhân viên phải là số
            int soNV;
            if (!int.TryParse(maNV, out soNV))
            {
                txtTennhanvien.Clear();
                MessageBox.Show("Mã nhân viên phải là số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = Function.GetDataToTable("select HoTen, MaTK from NHAN_VIEN where MaNV = " + soNV);

            if (dt.Rows.Count == 0)
            {
                txtTennhanvien.Text = "";
                MessageBox.Show("Mã nhân viên không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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