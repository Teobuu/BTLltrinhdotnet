using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET
{
    internal class MaiHuong
    {
        // ================= HÀM CHUNG =================

        // Lấy dữ liệu đổ vào bảng
        public static DataTable GetDataToTable(string sql)
        {
            return GetDataToTable(sql, null);
        }

        public static DataTable GetDataToTable(string sql, params object[] thamSo)
        {
            using (SqlCommand cmd = new SqlCommand(sql, Function.Conn))
            {
                if (thamSo != null)
                {
                    for (int i = 0; i < thamSo.Length; i += 2)
                    {
                        if (i + 1 >= thamSo.Length)
                            throw new ArgumentException("Tham số truy vấn phải gồm cặp tên và giá trị.");

                        cmd.Parameters.AddWithValue(
                            thamSo[i].ToString(),
                            thamSo[i + 1] ?? DBNull.Value);
                    }
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        // Kiểm tra có dữ liệu hay không
        public static bool CheckKey(string sql)
        {
            DataTable table = GetDataToTable(sql);
            return table.Rows.Count > 0;
        }

        // Chạy insert/update/delete. Thành công trả về true, lỗi thì báo và trả về false
        public static bool Runsql(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, Function.Conn);
            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                cmd.Dispose();
            }
        }

        // Đổ dữ liệu vào ComboBox
        public static void FillCombo(string sql, ComboBox cbo, string ma, string ten)
        {
            cbo.ValueMember = ma;
            cbo.DisplayMember = ten;
            cbo.DataSource = GetDataToTable(sql);
        }

        // Lấy 1 giá trị, không có thì trả về ""
        public static string GetFieldValues(string sql)
        {
            string ma = "";
            SqlCommand cmd = new SqlCommand(sql, Function.Conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ma = reader.GetValue(0).ToString();
            }
            reader.Close();
            return ma;
        }

        // Đổi ngày sang dạng SQL: 'yyyy-MM-dd'
        public static string NgaySQL(DateTime ngay)
        {
            return "'" + ngay.ToString("yyyy-MM-dd") + "'";
        }

        // ================= HÀM CHO FORM LỊCH HỌC =================

        // Buổi học đã có phiếu điểm danh chưa
        public static bool DaDiemDanh(string maLichHoc)
        {
            return CheckKey("select MaDD from Phieu_Diem_Danh where MaLichHoc = " + maLichHoc);
        }

        // Kiểm tra lịch học trước khi lưu. Trả về "" nếu hợp lệ, ngược lại trả về nội dung lỗi
        public static string KiemTraLichHoc(string cheDo, string maLichHoc, string maLop, DateTime ngayHoc, string ca, string phong, int buoiSo)
        {
            if (maLop == "") return "Bạn chưa chọn lớp học!";
            if (ca == "") return "Bạn chưa chọn ca học!";
            if (phong.Trim() == "") return "Bạn chưa nhập phòng học!";
            if (buoiSo < 1) return "Buổi số phải lớn hơn hoặc bằng 1!";

            string ngay = NgaySQL(ngayHoc);
            string p = phong.Trim().Replace("'", "''");

            // Khi sửa thì bỏ qua chính bản ghi đang sửa
            string boQua = "";
            string boQuaLh = "";
            if (cheDo == "sua" && maLichHoc != "")
            {
                boQua = " and MaLichHoc <> " + maLichHoc;
                boQuaLh = " and lh.MaLichHoc <> " + maLichHoc;
            }

            // 1. Ngày học nằm trong thời gian của lớp, buổi số không vượt số buổi của khóa
            DataTable lop = GetDataToTable("select l.NgayBatDau, l.NgayKetThuc, k.SoBuoiHoc " +
                "from Lop_Hoc l join Khoa_Hoc k on l.MaKhoa = k.MaKhoa where l.MaLop = " + maLop);
            if (lop.Rows.Count == 0) return "Không tìm thấy thông tin lớp học!";

            DateTime batDau = Convert.ToDateTime(lop.Rows[0]["NgayBatDau"]).Date;
            DateTime ketThuc = Convert.ToDateTime(lop.Rows[0]["NgayKetThuc"]).Date;
            int soBuoi = Convert.ToInt32(lop.Rows[0]["SoBuoiHoc"]);
            if (ngayHoc.Date < batDau || ngayHoc.Date > ketThuc)
                return "Ngày học phải nằm trong thời gian lớp: " + batDau.ToString("dd/MM/yyyy") + " - " + ketThuc.ToString("dd/MM/yyyy") + "!";
            if (buoiSo > soBuoi)
                return "Khóa học chỉ có " + soBuoi + " buổi, buổi số không được lớn hơn!";

            // 2. Không trùng buổi số trong cùng lớp
            if (CheckKey("select MaLichHoc from Lich_Hoc where MaLop = " + maLop + " and BuoiSo = " + buoiSo + boQua))
                return "Lớp này đã có buổi số " + buoiSo + "!";

            // Lớp không có hai lịch trùng ngày và trùng ca
            if (CheckKey("select MaLichHoc from Lich_Hoc where MaLop = " + maLop + " and NgayHoc = " + ngay + " and CaHoc = N'" + ca + "'" + boQua))
                return "Lớp này đã có lịch học vào ngày và ca này!";

            // 3. Phòng không xếp cho hai lớp trong cùng ngày và ca
            string lopTrung = GetFieldValues("select l.TenLop from Lich_Hoc lh join Lop_Hoc l on lh.MaLop = l.MaLop " +
                "where lh.PhongHoc = N'" + p + "' and lh.NgayHoc = " + ngay + " and lh.CaHoc = N'" + ca + "'" + boQuaLh);
            if (lopTrung != "")
                return "Phòng " + phong.Trim() + " đã được lớp " + lopTrung + " dùng vào ngày và ca này!";

            // 4. Giảng viên không dạy hai lớp cùng ngày và ca
            string lopGV = GetFieldValues("select l2.TenLop from Lich_Hoc lh join Lop_Hoc l2 on lh.MaLop = l2.MaLop " +
                "where l2.MaNV = (select MaNV from Lop_Hoc where MaLop = " + maLop + ") and lh.MaLop <> " + maLop +
                " and lh.NgayHoc = " + ngay + " and lh.CaHoc = N'" + ca + "'" + boQuaLh);
            if (lopGV != "")
                return "Giảng viên đã dạy lớp " + lopGV + " vào ngày và ca này!";

            return "";
        }
    }
}