using BTL_NET.form;
using BTL_NET.form.Danh_muc;
using BTL_NET.form.Giang_vien;
using BTL_NET.form.Tuyen_sinh;
using System;
using System.Data;
using System.Windows.Forms;

namespace BTL_Net
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD
            Application.Run(new FrmDangnhap());
=======
            Application.Run(new FrmMain());
>>>>>>> origin/Hoàn
=======
            Application.Run(new FrmTracuulichsudiemdanh());
>>>>>>> origin/KimThiLan
=======

            // Giả lập đăng nhập (đổi VT_ADMIN sang VT_KETOAN hoặc VT_GIANGVIEN để test chặn quyền)
            Class.Session.DangNhap(1, "admin", "Nguyễn Văn Quản", Class.Session.VT_ADMIN);

            Class.Functions.Ketnoi();
            if (Class.Functions.Conn == null || Class.Functions.Conn.State != ConnectionState.Open)
                return;

            Application.Run(new FrmLopHoc());

            Class.Functions.Khongketnoi();
            Application.Run(new FrmHocvien());
>>>>>>> origin/Tú
        }
    }
}
