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

    public partial class FrmMain : Form
    {
        private Users Nguoidung;
        internal Users TaiKhoanHienTai => Nguoidung;
        private FrmDangnhap frmDangnhap;
        private Form currentForm;
        private void OpenChildForm(Form childForm)
        {
            if (childForm == null || childForm.IsDisposed)
                return;

            if (currentForm != null)
            {
                pnlContent.Controls.Remove(currentForm);

                if (!currentForm.IsDisposed)
                {
                    currentForm.Close();
                    currentForm.Dispose();
                }

                currentForm = null;
            }

            currentForm = childForm;

            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.StartPosition = FormStartPosition.Manual;

            pnlContent.Controls.Add(childForm);

            if (childForm.IsDisposed)
            {
                currentForm = null;
                return;
            }

            try
            {
                childForm.Show();
            }
            catch (ObjectDisposedException)
            {
                pnlContent.Controls.Remove(childForm);
                currentForm = null;
                return;
            }

            if (childForm.IsDisposed)
            {
                pnlContent.Controls.Remove(childForm);
                currentForm = null;
                return;
            }

            childForm.BringToFront();
        }
        public FrmMain()
        {
            InitializeComponent();

        }
        public FrmMain(Users user, FrmDangnhap loginForm) : this()
        {
            Nguoidung = user;
            frmDangnhap = loginForm;
        }

 

        private void ApplyPermissions()    // Phân quyền hiển thị Menu theo vai trò
        {
            if (Nguoidung == null)
                return;

            btnMain.Visible = true;
            // Phân quyền cấp 1 theo chức năng
            btnQuanlyTK.Visible = PermissionManager.IsAdmin(Nguoidung);
            btnNhanvien.Visible = PermissionManager.IsAdmin(Nguoidung);

            btnHocvien.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnKhoahoc.Visible =PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung)|| PermissionManager.IsNhanvienTS(Nguoidung);
            btnLichhoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnDangkyDuyet.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnHocphi.Visible =  PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnThuhocphi.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnDiemdanh.Visible =PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnLophoc.Visible = PermissionManager.IsAdmin(Nguoidung)|| PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);

            lblBaocao.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblKetoan.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblTuyensinh.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblDanhmuc.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblGiangvien.Visible = PermissionManager.IsAdmin(Nguoidung);

        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (Nguoidung == null)
                return;

            lblTennguoidung.Text = Nguoidung.HoTen + "!";
            lblTenvaitro.Text = Nguoidung.TenVaiTro;
            ApplyPermissions();
            FrmTrangchu frm = new FrmTrangchu(Nguoidung, OpenChildForm);
            OpenChildForm(frm);  // Mở mặc định trang chủ sau khi đăng nhập
            ActiveMenu(btnMain);
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDangKyDuyet_Click(object sender, EventArgs e)
        {
            if (Nguoidung == null || !(PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung)))
                return;

            OpenChildForm(new BTL_NET.form.NVTS.FrmQuanlytuyensinh(Nguoidung));
            ActiveMenu(btnDangkyDuyet);
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void lblGroupNghiepVu_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.FrmThongkebaocao(Nguoidung));
            ActiveMenu(btnThongke);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FrmTrangchu frm = new FrmTrangchu(Nguoidung, OpenChildForm);
            OpenChildForm(frm);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.FrmHocvien(Nguoidung));
            ActiveMenu(btnHocvien);
        }

        private void btnLopHocLichHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmLichhoc(Nguoidung));
            ActiveMenu(btnLichhoc);
        }

        private void btnThuHocPhi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.Ke_toan.FrmThuhocphi(Nguoidung));
            ActiveMenu(btnThuhocphi);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (frmDangnhap != null && !frmDangnhap.IsDisposed)
                {
                    // Hiển thị lại Form đăng nhập
                    frmDangnhap.Show();
                    frmDangnhap.Activate();

                    // Đóng Form chính
                    this.Close();
                }
            }
            

        }
        private void ActiveMenu(Button btnSelected)
        {
            // Reset tất cả button về trạng thái mặc định
            foreach (Control ctrl in flpMenu.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.FromArgb(15, 41, 77);
                    btn.ForeColor = Color.White;
                }
            }

            // Đổi màu button đang được chọn
            btnSelected.BackColor = Color.FromArgb(1, 146, 198);
            btnSelected.ForeColor = Color.White;
        }
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {

        }

        private void btnKhoaHocHocPhi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmKhoahoc(Nguoidung));
            ActiveMenu(btnKhoahoc);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.Ke_toan.FrmMuchocphi(Nguoidung));
            ActiveMenu(btnHocphi);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.Danh_muc.FrmNhanvien(Nguoidung));
            ActiveMenu(btnNhanvien);

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            FrmTrangchu frm = new FrmTrangchu(Nguoidung, OpenChildForm);
            OpenChildForm(frm);
            ActiveMenu(btnMain);
        }

        private void btnQuanlyTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanlyvaPhanquyen(Nguoidung));
            ActiveMenu(btnQuanlyTK);
        }

        private void btnDiemdanh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.Giang_vien.FrmDiemdanhvabaocao(Nguoidung));
            ActiveMenu(btnDiemdanh);

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.Giang_vien.FrmDiemdanhvabaocao(Nguoidung));
            ActiveMenu(btnDiemdanh);
        }

        private void flpMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLophoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmLophoc(Nguoidung));
            ActiveMenu(btnLophoc);
        }

        private void lblTenvaitro_Click(object sender, EventArgs e)
        {

        }

        private void picAnh_Click(object sender, EventArgs e)
        {

        }
    }
}
