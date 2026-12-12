<<<<<<< HEAD
﻿using BTL_NET.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
=======
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
>>>>>>> origin/Hoàn
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< HEAD
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
   
    public partial class FrmMain : Form
    {
        private Users Nguoidung;
        private FrmDangnhap frmDangnhap;
        private Form currentForm;
        private void OpenChildForm(Form childForm)
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
            }

            currentForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);

            childForm.Show();
        }
        public FrmMain()
        {
            InitializeComponent();
            
        }
        public FrmMain(Users user, FrmDangnhap loginForm) : this()
        {
            Nguoidung = user;
            frmDangnhap=loginForm;
=======
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET.form
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
>>>>>>> origin/Hoàn
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
<<<<<<< HEAD
            this.WindowState = FormWindowState.Maximized;
            if (Nguoidung == null)
                return;
            
            lblTennguoidung.Text = Nguoidung.HoTen + "!";
            lblTenvaitro.Text = Nguoidung.TenVaiTro;
            ApplyPermissions();
            OpenChildForm(new FrmTrangchu(Nguoidung));  // Mở mặc định trang chủ sau khi đăng nhập
        }
        
        private void ApplyPermissions()    // Phân quyền hiển thị Menu theo vai trò
        {
            if (Nguoidung == null)
                return;
           
            btnMain.Visible = true;
            // Phân quyền cấp 1 theo chức năng
            btnQuanlyTK.Visible =PermissionManager.IsAdmin(Nguoidung);
            btnNhanvien.Visible = PermissionManager.IsAdmin(Nguoidung);
            btnHocvien.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnKhoahoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnLophoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnDangkyDuyet.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnChuyenlopHuy.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnHocphi.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnThuhocphi.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnLichHoc.Visible = PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnDiemdanh.Visible =  PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnThongBao.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsKeToan(Nguoidung);

            lblBaocao.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblKetoan.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblTuyensinh.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblDanhmuc.Visible = PermissionManager.IsAdmin(Nguoidung);
            lblGiangvien.Visible = PermissionManager.IsAdmin(Nguoidung);

=======
            Function.Connect();
>>>>>>> origin/Hoàn
        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDangKyDuyet_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void lblGroupNghiepVu_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            OpenChildForm(new BTL_NET.form.FrmHocvien());
=======

>>>>>>> origin/Hoàn
        }

        private void btnLopHocLichHoc_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            OpenChildForm(new BTL_NET.form.FrmLophoc());
=======

>>>>>>> origin/Hoàn
        }

        private void btnThuHocPhi_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
=======

>>>>>>> origin/Hoàn
        }

        private void button1_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            if(MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?","Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Hiển thị lại Form đăng nhập
                frmDangnhap.Show();
                frmDangnhap.Activate();

                // Đóng Form chính
                this.Close();
            }
    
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
            OpenChildForm(new BTL_NET.form.FrmKhoahoc());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //OpenChildForm(new BTL_NET.form.FrmNhanvien());
        
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmTrangchu(Nguoidung));
        }

        private void btnQuanlyTK_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanlyvaPhanquyen());
        }

        private void btnDiemdanh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BTL_NET.form.FrmLichhoc());
=======

>>>>>>> origin/Hoàn
        }
    }
}
