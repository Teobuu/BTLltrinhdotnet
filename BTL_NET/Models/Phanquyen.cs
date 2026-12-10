using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_NET.Models
{
    internal class Phanquyen
    {
        public static class PermissionManager
        {
            // Kiểm tra tài khoản 
            public static bool IsAdmin(Users user)
            {
                return user != null && user.TenVaiTro == "Admin";
            }
            public static bool IsKeToan(Users user)
            {
                return user != null && user.TenVaiTro == "Kế toán";
            }
            public static bool IsNhanvienTS(Users user)
            {
                return user != null && user.TenVaiTro == "Nhân viên tuyển sinh";
            }
            public static bool IsGiangvien(Users user)
            {
                return user != null && user.TenVaiTro == "Giảng viên";
            }


        }
    }
}
