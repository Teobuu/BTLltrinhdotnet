using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET.Functions
{
    internal class FuncKhoahoc
    {
        // Sự kiện đồng bộ dữ liệu khi danh mục Khóa học thay đổi (để FrmLophoc tự làm mới ComboBox)
        public static event Action DuLieuKhoaHocThayDoi;

        public static void ThongBaoKhoaHocThayDoi()
        {
            Action handler = DuLieuKhoaHocThayDoi;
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

        private static void BatBuocQuyenXem()
        {
            if (!CoQuyenXem())
                throw new UnauthorizedAccessException("Vai trò \"" + LayVaiTroHienTai() + "\" không có quyền truy cập Quản lý khóa học!");
        }

        private static void BatBuocQuyenChinhSua()
        {
            if (!CoQuyenChinhSua())
                throw new UnauthorizedAccessException("Chỉ Admin mới có quyền thêm, sửa hoặc xóa khóa học!");
        }

        // Mở kết nối qua Function.cs chung của nhóm nếu chưa mở
        public static void DamBaoKetNoi()
        {
            if (BTL_NET.Function.Conn == null || BTL_NET.Function.Conn.State != ConnectionState.Open)
            {
                BTL_NET.Function.Connect();
            }
        }

        private static SqlCommand TaoLenh(string sql, params object[] thamSo)
        {
            DamBaoKetNoi();
            SqlCommand cmd = new SqlCommand(sql, BTL_NET.Function.Conn);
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
            using (SqlCommand cmd = TaoLenh(sql, thamSo))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static object LayMotGiaTri(string sql, params object[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, thamSo))
            {
                return cmd.ExecuteScalar();
            }
        }

        public static int ChayLenh(string sql, params object[] thamSo)
        {
            using (SqlCommand cmd = TaoLenh(sql, thamSo))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        // Lấy danh sách khóa học kèm số lớp và mức học phí đang áp dụng (chỉ đọc để hiển thị)
        public static DataTable LayDanhSachKhoaHoc(string tuKhoa)
        {
            BatBuocQuyenXem();

            string kw = (tuKhoa ?? "").Trim();
            string phanSo = kw.StartsWith("KH", StringComparison.OrdinalIgnoreCase) ? kw.Substring(2) : kw;
            object maSo = DBNull.Value;
            int so;
            if (int.TryParse(phanSo, out so)) maSo = so;

            string sql =
                "SELECT 'KH' + FORMAT(k.MaKhoa, '00') AS MaKhoaHT, k.TenKhoaHoc, k.SoBuoiHoc, " +
                "       (SELECT COUNT(*) FROM LOP_HOC l WHERE l.MaKhoa = k.MaKhoa) AS SoLop, " +
                "       (SELECT TOP 1 hp.SoTien FROM MUC_HOC_PHI hp " +
                "        WHERE hp.MaKhoa = k.MaKhoa " +
                "          AND hp.NgayApDung <= CAST(GETDATE() AS DATE) " +
                "          AND (hp.NgayHetHan IS NULL OR hp.NgayHetHan >= CAST(GETDATE() AS DATE)) " +
                "        ORDER BY hp.NgayApDung DESC) AS HocPhiHienHanh, " +
                "       k.MaKhoa, k.MoTa " +
                "FROM KHOA_HOC k " +
                "WHERE (@TuKhoa = N'' OR k.TenKhoaHoc LIKE N'%' + @TuKhoa + N'%' OR k.MaKhoa = @MaSo) " +
                "ORDER BY k.MaKhoa";

            return LayBang(sql, "@TuKhoa", kw, "@MaSo", maSo);
        }

        public static bool KiemTraTrungTen(string tenKhoaHoc, int maKhoaBoQua)
        {
            object trung = LayMotGiaTri(
                "SELECT TOP 1 MaKhoa FROM KHOA_HOC WHERE TenKhoaHoc = @TenKhoaHoc AND MaKhoa <> @MaKhoa",
                "@TenKhoaHoc", tenKhoaHoc, "@MaKhoa", maKhoaBoQua);
            return trung != null && trung != DBNull.Value;
        }

        // Lấy số buổi lớn nhất đã xếp lịch trong LICH_HOC thuộc khóa này để chặn giảm SoBuoiHoc bất hợp lệ
        public static int LayBuoiHocLonNhatDaXep(int maKhoa)
        {
            object val = LayMotGiaTri(
                "SELECT ISNULL(MAX(lh.BuoiSo), 0) " +
                "FROM LICH_HOC lh " +
                "JOIN LOP_HOC l ON l.MaLop = lh.MaLop " +
                "WHERE l.MaKhoa = @MaKhoa",
                "@MaKhoa", maKhoa);
            return (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        }

        // Đếm dữ liệu phụ thuộc trước khi cho phép xóa (trả về [soLop, soMucHocPhi])
        public static int[] DemDuLieuLienQuan(int maKhoa)
        {
            int soLop = Convert.ToInt32(LayMotGiaTri("SELECT COUNT(*) FROM LOP_HOC WHERE MaKhoa = @MaKhoa", "@MaKhoa", maKhoa));
            int soMucHP = Convert.ToInt32(LayMotGiaTri("SELECT COUNT(*) FROM MUC_HOC_PHI WHERE MaKhoa = @MaKhoa", "@MaKhoa", maKhoa));
            return new int[] { soLop, soMucHP };
        }

        public static int ThemKhoaHoc(string tenKhoaHoc, int soBuoiHoc, string moTa)
        {
            BatBuocQuyenChinhSua();

            object moi = LayMotGiaTri(
                "INSERT INTO KHOA_HOC (TenKhoaHoc, MoTa, SoBuoiHoc) " +
                "VALUES (@TenKhoaHoc, @MoTa, @SoBuoiHoc); " +
                "SELECT CAST(SCOPE_IDENTITY() AS int);",
                "@TenKhoaHoc", tenKhoaHoc,
                "@MoTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim(),
                "@SoBuoiHoc", soBuoiHoc);

            return Convert.ToInt32(moi);
        }

        public static int CapNhatKhoaHoc(int maKhoa, string tenKhoaHoc, int soBuoiHoc, string moTa)
        {
            BatBuocQuyenChinhSua();

            // Chỉ cập nhật TenKhoaHoc, MoTa, SoBuoiHoc; tuyệt đối không sửa MaKhoa (PK tự tăng)
            return ChayLenh(
                "UPDATE KHOA_HOC SET TenKhoaHoc = @TenKhoaHoc, MoTa = @MoTa, SoBuoiHoc = @SoBuoiHoc " +
                "WHERE MaKhoa = @MaKhoa",
                "@TenKhoaHoc", tenKhoaHoc,
                "@MoTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim(),
                "@SoBuoiHoc", soBuoiHoc,
                "@MaKhoa", maKhoa);
        }

        public static int XoaKhoaHoc(int maKhoa)
        {
            BatBuocQuyenChinhSua();

            int[] dem = DemDuLieuLienQuan(maKhoa);
            if (dem[0] > 0 || dem[1] > 0)
            {
                throw new InvalidOperationException(
                    "Khóa học này đã phát sinh " + dem[0] + " lớp học và " + dem[1] + " mức học phí liên quan nên không thể xóa!");
            }

            return ChayLenh("DELETE FROM KHOA_HOC WHERE MaKhoa = @MaKhoa", "@MaKhoa", maKhoa);
        }
    }
}


