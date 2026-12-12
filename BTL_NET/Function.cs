using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BTL_NET
{
    internal class Function
    {
        public static SqlConnection Conn;  //Khai báo đối tượng kết nối
        public static string connString;   //Khai báo biến chứa chuỗi kết nối

        public static void Connect()
        {
            //Thiết lập giá trị cho chuỗi kết nối
            connString = "Data Source=Sooly;Initial Catalog=Quan_ly_Khoa_Hoc;Integrated Security=True;Encrypt=False";
            Conn = new SqlConnection();        //Cấp phát đối tượng
            Conn.ConnectionString = connString; 		//Kết nối
            Conn.Open();
            //MessageBox.Show("Kết nối thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Disconnect()
        {
            if (Conn.State == ConnectionState.Open)
            {
                Conn.Close();   	
                Conn.Dispose(); 	
                Conn = null;
            }
        }

    }
}
