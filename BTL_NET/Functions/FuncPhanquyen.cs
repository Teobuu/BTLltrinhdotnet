
using System.Windows.Forms;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.Functions
{
    internal static class FuncPhanquyen
    {
        // Kiểm tra quyền và hiển thị thông báo nếu không có quyền
        public static bool KiemTraQuyen(
            Users user,
            DoiTuong doiTuong,
            ThaoTac thaoTac)
        {
            if (user == null)
            {
                MessageBox.Show("Không xác định được người dùng đăng nhập!", "Thông báo", MessageBoxButtons.OK,  MessageBoxIcon.Warning);
                return false;
            }

            if (!PermissionManager.HasPermission(user, doiTuong, thaoTac))
            {
                MessageBox.Show( "Bạn không có quyền thực hiện thao tác này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        //  Kiểm tra quyền không hiển thị thông báo
        public static bool CoQuyen( Users user, DoiTuong doiTuong, ThaoTac thaoTac)
        {
            return user != null && PermissionManager.HasPermission( user, doiTuong, thaoTac);
        }

        // Áp dụng quyền CRUD cho các nút trên Form
        public static void ApDungQuyenCRUD(
            Users user,
            DoiTuong doiTuong,
            Button btnThem,
            Button btnSua,
            Button btnXoa)
        {
            if (btnThem != null)
                btnThem.Enabled = CoQuyen(user, doiTuong, ThaoTac.Them);

            if (btnSua != null)
                btnSua.Enabled = CoQuyen(user, doiTuong, ThaoTac.Sua);

            if (btnXoa != null)
                btnXoa.Enabled = CoQuyen(user, doiTuong, ThaoTac.Xoa);
        }
    }
}
