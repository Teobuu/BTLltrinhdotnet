using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET.Functions
{
    internal class FuncLophoc
    {
        public const string TT_TUYEN_SINH = "Đang tuyển sinh";
        public const string TT_DIEN_RA = "Đang diễn ra";
        public const string TT_KET_THUC = "Đã kết thúc";

        // Sự kiện đồng bộ dữ liệu giữa FrmLophoc <-> FrmKhoahoc <-> Form Đăng ký/Duyệt <-> Form Chuyển lớp/Hủy
        public static event Action DuLieuLopHocThayDoi;

        public static void ThongBaoLopHocThayDoi()
        {
            Action handler = DuLieuLopHocThayDoi;
            if (handler != null) handler();
        }

        // Tự động lấy thông tin tài khoản hiện đang đăng nhập từ FrmMain
        private static BTL_NET.Models.Users TaiKhoanHienTai
        {
            get
            {
                BTL_NET.form.FrmMain main = Application.OpenForms["FrmMain"] as BTL_NET.form.FrmMain;
                if (main != null) return main.TaiKhoanHienTai;
                foreach (Form f in Application.OpenForms)
                {
                    main = f as BTL_NET.form.FrmMain;
                    if (main != null) return main.TaiKhoanHienTai;
                }
                return null;
            }
        }

        public static string LayVaiTroHienTai()
        {
            return TaiKhoanHienTai?.TenVaiTro ?? "";
        }

        private static bool LaAdmin()
        {
            return BTL_NET.Models.Phanquyen.PermissionManager.IsAdmin(TaiKhoanHienTai);
        }

        public static bool CoQuyenXem()
        {
            var user = TaiKhoanHienTai;
            return BTL_NET.Models.Phanquyen.PermissionManager.IsAdmin(user)
                || BTL_NET.Models.Phanquyen.PermissionManager.IsNhanvienTS(user)
                || BTL_NET.Models.Phanquyen.PermissionManager.IsGiangvien(user);
        }
        public static bool CoQuyenChinhSua()
        {
            return LaAdmin();
        }

        public static void BatBuocQuyenXem()
        {
            if (!CoQuyenXem())
                throw new UnauthorizedAccessException("Vai trò \"" + LayVaiTroHienTai() + "\" không có quyền truy cập Quản lý lớp học!");
        }

        public static void BatBuocQuyenChinhSua()
        {
            if (!CoQuyenChinhSua())
                throw new UnauthorizedAccessException("Chỉ Admin mới có quyền thêm hoặc sửa lớp học!");
        }

        // Tính tự động trạng thái lớp học phụ thuộc hoàn toàn vào NgayBatDau và NgayKetThuc
        public static string TinhTrangThaiLop(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            DateTime homNay = DateTime.Today;
            if (homNay < ngayBatDau.Date) return TT_TUYEN_SINH;
            if (homNay > ngayKetThuc.Date) return TT_KET_THUC;
            return TT_DIEN_RA;
        }


        // Đếm bản ghi bảng cha (khóa ngoại bắt buộc trước khi mở lớp)
        public static int DemKhoaHoc()
        {
            object val = LayMotGiaTri("SELECT COUNT(*) FROM KHOA_HOC");
            return (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        }

        public static int DemGiangVien()
        {
            object val = LayMotGiaTri(
                "SELECT COUNT(*) FROM NHAN_VIEN nv " +
                "JOIN CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu " +
                "WHERE cv.TenChucVu = N'Giảng viên'");
            return (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        }

        // Mở kết nối qua Function.cs chung của nhóm nếu chưa mở
        public static void DamBaoKetNoi()
        {
            if (BTL_NET.Function.Conn == null || BTL_NET.Function.Conn.State != ConnectionState.Open)
            {
                BTL_NET.Function.Connect();
            }
        }

        public static DbCommand TaoLenh(string sql, DbTransaction tran, params object[] thamSo)
        {
            DamBaoKetNoi();
            SqlCommand cmd = new SqlCommand(sql, BTL_NET.Function.Conn);
            if (tran != null) cmd.Transaction = (SqlTransaction)tran;

            if (thamSo != null)
            {
                for (int i = 0; i < thamSo.Length; i += 2)
                {
                    cmd.Parameters.AddWithValue(
                        thamSo[i].ToString(),
                        thamSo[i + 1] ?? DBNull.Value
                    );
                }
            }
            return cmd;
        }

        public static DataTable LayBang(string sql, params object[] thamSo)
        {
            return LayBangTran(null, sql, thamSo);
        }

        public static DataTable LayBangTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (SqlCommand cmd = (SqlCommand)TaoLenh(sql, tran, thamSo))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static object LayMotGiaTri(string sql, params object[] thamSo)
        {
            return LayMotGiaTriTran(null, sql, thamSo);
        }

        public static object LayMotGiaTriTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            {
                return cmd.ExecuteScalar();
            }
        }

        public static int ChayLenh(string sql, params object[] thamSo)
        {
            return ChayLenhTran(null, sql, thamSo);
        }

        public static int ChayLenhTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            {
                return cmd.ExecuteNonQuery();
            }
        }
    }
}


