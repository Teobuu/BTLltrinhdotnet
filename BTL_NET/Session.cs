using System;

namespace BTL_NET
{
    internal static class Session
    {
        public const string VT_ADMIN = "Admin";
        public const string VT_TUYENSINH = "Nhân viên tuyển sinh";
        public const string VT_KETOAN = "Kế toán";
        public const string VT_GIANGVIEN = "Giảng viên";

        public static int MaNV = 0;
        public static string TenDangNhap = "";
        public static string HoTen = "";
        public static string VaiTro = "";

        public static void DangNhap(int maNV, string tenDangNhap, string hoTen, string vaiTro)
        {
            MaNV = maNV;
            TenDangNhap = tenDangNhap;
            HoTen = hoTen;
            VaiTro = vaiTro;
        }

        public static void DangXuat()
        {
            MaNV = 0;
            TenDangNhap = "";
            HoTen = "";
            VaiTro = "";
        }

        public static bool CoVaiTro(params string[] cacVaiTro)
        {
            foreach (string vt in cacVaiTro)
            {
                if (string.Equals(VaiTro, vt, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}