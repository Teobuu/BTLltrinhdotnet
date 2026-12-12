using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_Net.Class
{
    internal class Functions
    {
        public static SqlConnection Conn;
        public static string connString;

        // Sự kiện đồng bộ dữ liệu giữa FrmLopHoc <-> Form Đăng ký/Duyệt <-> Form Chuyển lớp/Hủy
        public static event Action DuLieuLopHocThayDoi;

        public static void ThongBaoLopHocThayDoi()
        {
            Action handler = DuLieuLopHocThayDoi;
            if (handler != null) handler();
            //Thiết lập giá trị cho chuỗi kết nối

            connString = "Data Source=MYSELF\\KIMTHILAN;Initial Catalog=Quan_ly_Khoa_Hoc;Integrated Security=True;Encrypt=False";
            Conn = new SqlConnection();        //Cấp phát đối tượng
            Conn.ConnectionString = connString; 		//Kết nối
            Conn.Open();
            //MessageBox.Show("Kết nối thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Ketnoi()
        {
            try
            {
                connString = @"Data Source=.;Initial Catalog=QuanLyTrungTam;Integrated Security=True;Encrypt=False";
                Conn = new SqlConnection();
                Conn.ConnectionString = connString;
                Conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được cơ sở dữ liệu!\n" + ex.Message,
                                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Khongketnoi()
        {
            if (Conn != null && Conn.State == ConnectionState.Open)
            {
                Conn.Close();
                Conn.Dispose();
                Conn = null;
            }
        }

        // ===== BỘ HÀM TRUY VẤN SQL THAM SỐ HÓA DÙNG CHUNG CHO TOÀN NHÓM =====
        private static void DamBaoKetNoi()
        {
            if (Conn == null || Conn.State != ConnectionState.Open)
            {
                Ketnoi();
            }
        }

        public static DbCommand TaoLenh(string sql, DbTransaction tran, params object[] thamSo)
        {
            DamBaoKetNoi();
            DbCommand cmd = Conn.CreateCommand();
            cmd.Transaction = tran;
            cmd.CommandText = sql;
            for (int i = 0; i + 1 < thamSo.Length; i += 2)
            {
                DbParameter p = cmd.CreateParameter();
                p.ParameterName = Convert.ToString(thamSo[i]);
                p.Value = thamSo[i + 1] ?? DBNull.Value;
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        public static DataTable LayBang(string sql, params object[] thamSo)
        {
            return LayBangTran(null, sql, thamSo);
        }

        public static DataTable LayBangTran(DbTransaction tran, string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, tran, thamSo))
            using (DbDataReader dr = cmd.ExecuteReader())
            {
                DataTable bang = new DataTable();
                bang.Load(dr);
                return bang;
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
