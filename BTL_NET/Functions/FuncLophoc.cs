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

        // Biến dùng khi chạy test lẻ từ Program.cs (khi ghép vào FrmMain thì tự đọc từ lblTenvaitro)
        public static string VaiTroTest = "";

        // Sự kiện đồng bộ dữ liệu giữa FrmLophoc <-> FrmKhoahoc <-> Form Đăng ký/Duyệt <-> Form Chuyển lớp/Hủy
        public static event Action DuLieuLopHocThayDoi;

        public static void ThongBaoLopHocThayDoi()
        {
            Action handler = DuLieuLopHocThayDoi;
            if (handler != null) handler();
        }

        // Tự động lấy vai trò: ưu tiên VaiTroTest (lúc test lẻ), nếu trống thì đọc từ FrmMain đang mở
        public static string LayVaiTroHienTai()
        {
            if (!string.IsNullOrWhiteSpace(VaiTroTest))
                return VaiTroTest.Trim();
            if (!string.IsNullOrWhiteSpace(FuncKhoahoc.VaiTroTest))
                return FuncKhoahoc.VaiTroTest.Trim();

            Form mainForm = Application.OpenForms["FrmMain"];
            if (mainForm != null)
            {
                Control[] found = mainForm.Controls.Find("lblTenvaitro", true);
                if (found.Length > 0 && !string.IsNullOrWhiteSpace(found[0].Text))
                    return found[0].Text.Trim();
            }
            return "";
        }

        private static bool LaAdmin()
        {
            string vt = LayVaiTroHienTai();
            return vt.IndexOf("admin", StringComparison.OrdinalIgnoreCase) >= 0
                || vt.IndexOf("quản trị", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool LaTuyenSinh()
        {
            string vt = LayVaiTroHienTai();
            return vt.IndexOf("tuyển sinh", StringComparison.OrdinalIgnoreCase) >= 0
                || vt.IndexOf("nvts", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Kiểm tra phân quyền trực tiếp ở tầng xử lý
        public static bool CoQuyenXem()
        {
            return LaAdmin() || LaTuyenSinh();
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

        // Đồng bộ trạng thái các lớp trong CSDL khớp với ngày hiện tại (GETDATE)
        public static void DongBoTinhTrangLopTheoNgay()
        {
            string sql =
                "UPDATE LOP_HOC " +
                "SET TinhTrang = CASE " +
                "    WHEN CAST(GETDATE() AS DATE) < NgayBatDau THEN N'Đang tuyển sinh' " +
                "    WHEN CAST(GETDATE() AS DATE) > NgayKetThuc THEN N'Đã kết thúc' " +
                "    ELSE N'Đang diễn ra' " +
                "END " +
                "WHERE TinhTrang <> CASE " +
                "    WHEN CAST(GETDATE() AS DATE) < NgayBatDau THEN N'Đang tuyển sinh' " +
                "    WHEN CAST(GETDATE() AS DATE) > NgayKetThuc THEN N'Đã kết thúc' " +
                "    ELSE N'Đang diễn ra' " +
                "END";
            ChayLenh(sql);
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
