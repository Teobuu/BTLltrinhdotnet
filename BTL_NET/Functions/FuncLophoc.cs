using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace BTL_NET.Functions
{
    internal class FuncLophoc
    {
        // Sự kiện đồng bộ dữ liệu giữa FrmLophoc <-> Form Đăng ký/Duyệt <-> Form Chuyển lớp/Hủy
        public static event Action DuLieuLopHocThayDoi;

        public static void ThongBaoLopHocThayDoi()
        {
            Action handler = DuLieuLopHocThayDoi;
            if (handler != null) handler();
        }

        // Mở kết nối qua Function.cs chung của nhóm nếu chưa mở
        public static void DamBaoKetNoi()
        {
            if (Function.Conn == null || Function.Conn.State != ConnectionState.Open)
            {
                Function.Connect();
            }
        }

        public static DbCommand TaoLenh(string sql, DbTransaction tran, params object[] thamSo)
        {
            DamBaoKetNoi();
            SqlCommand cmd = new SqlCommand(sql, Function.Conn);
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