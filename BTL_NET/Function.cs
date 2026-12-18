
﻿using System;
using System.Data;
using System.Configuration;
using System.Data.Common;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET
{

    public class Function
   
    {
        public static SqlConnection Conn;  //Khai báo đối tượng kết nối
        public static string connString;   //Khai báo biến chứa chuỗi kết nối

        public static void Connect()
        {

            if (Conn != null && Conn.State == ConnectionState.Open)
            {
                return;
            }

            //Thiết lập giá trị cho chuỗi kết nối
            connString = "Data Source=Sooly;Initial Catalog=Quan_ly_trung_tam_ngan_han;Integrated Security=True;Trust Server Certificate=True";
            //connString = "Data Source=OIDOIOI\\SQLEXPRESS;Initial Catalog=Quan_ly_Khoa_Hoc;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            connString = "Data Source=MYSELF\\KIMTHILAN;Initial Catalog=Quan_ly_trung_tam_ngan_han;Integrated Security=True;Encrypt=False";

            if (Conn != null)
            {
                Conn.Dispose();
            }

            Conn = new SqlConnection(connString);
            Conn.Open();

        }

        public static void Disconnect()
        {

            if (Conn == null)
            {
                return;
            }

            if (Conn.State == ConnectionState.Open)
            {
                Conn.Close();
            }

            Conn.Dispose();
            Conn = null;
        }

        
        //public static SqlConnection Conn;
        public static DataTable GetDataToTable(string sql)
        {
            SqlDataAdapter MyData = new SqlDataAdapter();
            MyData.SelectCommand = new SqlCommand();
            MyData.SelectCommand.Connection = Function.Conn;
            MyData.SelectCommand.CommandText = sql;
            DataTable table = new DataTable();
            MyData.Fill(table);
            return table;
        }

        //Kiểm tra khóa chính trùng
        public static bool checkey(string sql)
        {
            SqlDataAdapter MyData = new SqlDataAdapter(sql, Function.Conn);
            DataTable table = new DataTable();
            MyData.Fill(table);
            if (table.Rows.Count > 0)
            {
                return true;
            }
            else return false;
        }

        //dùng cho thủ tục insert/update
        public static void Runsql(string sql)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Function.Conn;
            cmd.CommandText = sql;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            cmd.Dispose();
            cmd = null;
        }
        //Dùng cho thủ tục xóa do liên quán đến kháo ngoại
        public static void RunsqlDev(string sql)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Function.Conn;
            cmd.CommandText = sql;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (System.Exception)
            {
                MessageBox.Show("Dữ liệu đang được dùng, không thể xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            cmd.Dispose();
            cmd = null;
        }
        public static bool IsDate(string d)
        {
            string[] parts = d.Split('/');
            if (parts.Length != 3) return false;
            int ngay, thang, nam;
            if (!int.TryParse(parts[0], out ngay) || !int.TryParse(parts[1], out thang) || !int.TryParse(parts[2], out nam))
                return false;
            if (nam < 1900 || thang < 1 || thang > 12 || ngay < 1) return false;
            return ngay <= DateTime.DaysInMonth(nam, thang);   // chặn 31/02, 30/02...
        }
        public static string ConvertDateTime(string d)
        {
            string[] parts = d.Split('/');
            string dt = string.Format("{0}/{1}/{2}", parts[1], parts[0], parts[2]);
            return dt;
        }
        public static void FillCombo(string sql, ComboBox cbo, string ma, string ten)
        {
            SqlDataAdapter mydata = new SqlDataAdapter(sql, Function.Conn);
            DataTable table = new DataTable();
            mydata.Fill(table);
            cbo.DataSource = table;
            cbo.ValueMember = ma; //truong gia tri - cô hỏi: giá trị để lấy nguồn/gán
            cbo.DisplayMember = ten; //Truong hien thi: hiển thị ra màn hình
        }
        public static string GetFieldValues(string sql)
        //Lấy dữ liệu thông qua trường khóa chính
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

    }
}
