using BTL_NET.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
    public partial class FrmTrangchu : Form
    {

        // Lưu thông tin người dùng hiện tại
        private Users Nguoidung;

        public FrmTrangchu()
        {
            InitializeComponent();
    
        }
        public FrmTrangchu(Users user) : this()
        {
            Nguoidung = user;
        }


        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void FrmTrangchu_Load(object sender, EventArgs e)
        {
            ApplyPermissions();  // Áp dụng phân quyền khi tải form
        }
        private void ApplyPermissions()    // Phân quyền hiển thị Menu theo vai trò
        {
            if (Nguoidung == null)
                return;

            btnMain.Visible = true;
            // Phân quyền cấp 1 theo chức năng
            btnQLTK.Visible = PermissionManager.IsAdmin(Nguoidung);
            btnNV.Visible = PermissionManager.IsAdmin(Nguoidung);
            btnHV.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnKH.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnLH.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnQLTS.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnHP.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnTHP.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnMHP.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnDD.Visible = PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            

        }

        private void grpNavigation_Enter(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
