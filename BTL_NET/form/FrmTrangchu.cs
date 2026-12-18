using BTL_NET.form.Giang_vien;
using BTL_NET.form.NVTS;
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
        // Nhận phương thức mở Form từ FrmMain
        public Action<Form> OpenForm { get; set; }
        public FrmTrangchu(Users user, Action<Form> openForm) : this()
        {
            Nguoidung = user;
            OpenForm = openForm;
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

            // Phân quyền cấp 1 theo chức năng
            btnQLTaiKhoan.Visible = PermissionManager.IsAdmin(Nguoidung);
            btnNhanVien.Visible = PermissionManager.IsAdmin(Nguoidung);

            btnHocVien.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnKhoaHoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnLichHoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);
            btnQLTuyenSinh.Visible = PermissionManager.IsNhanvienTS(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnMucHocPhi.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnThuHocPhi.Visible = PermissionManager.IsKeToan(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnDiemDanh.Visible = PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsAdmin(Nguoidung);
            btnLopHoc.Visible = PermissionManager.IsAdmin(Nguoidung) || PermissionManager.IsGiangvien(Nguoidung) || PermissionManager.IsNhanvienTS(Nguoidung);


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
            OpenForm?.Invoke(new BTL_NET.form.Giang_vien.FrmDiemdanhvabaocao(Nguoidung));
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.Danh_muc.FrmNhanvien(Nguoidung));
        }

        private void btnLH_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new FrmLophoc(Nguoidung));
        }

        private void btnHocVien_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new FrmHocvien(Nguoidung));
        }

        private void btnThuHocPhi_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.Ke_toan.FrmThuhocphi(Nguoidung));
        }

        private void btnQLTuyenSinh_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.NVTS.FrmQuanlytuyensinh(Nguoidung));
        }

        private void btnKhoaHoc_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.FrmKhoahoc(Nguoidung));
        }

        private void btnMucHocPhi_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.Ke_toan.FrmMuchocphi(Nguoidung));
        }

        private void btnQLTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.FrmQuanlyvaPhanquyen(Nguoidung));
        }

        private void btnLichHoc_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new BTL_NET.form.FrmLichhoc(Nguoidung));
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenForm?.Invoke(new FrmThongkebaocao(Nguoidung));
        }
    }
}
    
    
