
using System;

namespace BTL_NET.Models
{
    internal class Phanquyen
    {
        // Các đối tượng dữ liệu trong hệ thống
        public enum DoiTuong
        {
            TaiKhoan,
            NhanVien,
            HocVien,
            KhoaHoc,
            LopHoc,
            LichHoc,
            DangKy,
            MucHocPhi,
            PhieuThu,
            DiemDanh
        }

        // Các thao tác CRUD
        public enum ThaoTac
        {
            Them,Xem,Sua,Xoa
        }

        public static class PermissionManager
        {
            // 1. Kiểm tra vai trò người dùng
            public static bool IsAdmin(Users user)
            {
                return user != null &&
                       string.Equals(
                           user.TenVaiTro,
                           "Admin",
                           StringComparison.OrdinalIgnoreCase);
            }

            public static bool IsKeToan(Users user)
            {
                return user != null &&
                       string.Equals(
                           user.TenVaiTro,
                           "Kế toán",
                           StringComparison.OrdinalIgnoreCase);
            }

            public static bool IsNhanvienTS(Users user)
            {
                return user != null &&
                       string.Equals(
                           user.TenVaiTro,
                           "Nhân viên tuyển sinh",
                           StringComparison.OrdinalIgnoreCase);
            }

            public static bool IsGiangvien(Users user)
            {
                return user != null &&
                       string.Equals(
                           user.TenVaiTro,
                           "Giảng viên",
                           StringComparison.OrdinalIgnoreCase);
            }

            // 2. Kiểm tra quyền CRUD
            public static bool HasPermission(
                Users user,
                DoiTuong doiTuong,
                ThaoTac thaoTac)
            {
                // Người dùng không hợp lệ thì không có quyền
                if (user == null)
                    return false;

                // Admin có toàn quyền CRUD
                if (IsAdmin(user))
                    return true;

                bool tuyenSinh = IsNhanvienTS(user);
                bool giangVien = IsGiangvien(user);
                bool keToan = IsKeToan(user);

                switch (doiTuong)
                {
                    // Chỉ Admin được quản lý tài khoản và nhân viên
                    case DoiTuong.TaiKhoan:
                    case DoiTuong.NhanVien:
                        return false;

                    // Nhân viên tuyển sinh: Thêm, Xem, Sửa học viên
                    case DoiTuong.HocVien:
                        return tuyenSinh &&
                               (thaoTac == ThaoTac.Them ||
                                thaoTac == ThaoTac.Xem ||
                                thaoTac == ThaoTac.Sua);

                    // Quản lý khóa học và lớp học
                    case DoiTuong.KhoaHoc:
                    case DoiTuong.LopHoc:
                        if (tuyenSinh)
                            return thaoTac == ThaoTac.Them ||
                                   thaoTac == ThaoTac.Xem ||
                                   thaoTac == ThaoTac.Sua;

                        if (giangVien)
                            return thaoTac == ThaoTac.Xem;

                        return false;

                    // Quản lý lịch học
                    case DoiTuong.LichHoc:
                        if (tuyenSinh)
                            return thaoTac == ThaoTac.Them ||
                                   thaoTac == ThaoTac.Xem;

                        if (giangVien)
                            return thaoTac == ThaoTac.Xem;

                        return false;

                    // Nhân viên tuyển sinh quản lý đăng ký
                    case DoiTuong.DangKy:
                        return tuyenSinh &&
                               (thaoTac == ThaoTac.Them ||
                                thaoTac == ThaoTac.Xem ||
                                thaoTac == ThaoTac.Sua ||
                                thaoTac == ThaoTac.Xoa);

                    // Kế toán quản lý mức học phí và phiếu thu
                    case DoiTuong.MucHocPhi:
                    case DoiTuong.PhieuThu:
                        return keToan &&
                               (thaoTac == ThaoTac.Them ||
                                thaoTac == ThaoTac.Xem ||
                                thaoTac == ThaoTac.Sua);

                    // Giảng viên quản lý điểm danh
                    case DoiTuong.DiemDanh:
                        return giangVien &&
                               (thaoTac == ThaoTac.Them ||
                                thaoTac == ThaoTac.Xem ||
                                thaoTac == ThaoTac.Sua);

                    // Các đối tượng không được khai báo quyền
                    // mặc định không có quyền truy cập
                    default:
                        return false;
                }
            }
        }
    }
}
