using BTL_NET.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_NET.Functions
{
    internal class FuncDangnhap
    {
        // Lấy thông tin tài khoản theo tên đăng nhập từ cơ sở dữ liệu
        public Users GetUserByUsername(string username)
        {
            Users user = null;
            try
            {
                Function.Connect();
                string query = @"
                    select tk.MaTK, TenDangNhap, MatKhau, NgayTao, TrangThai, tk.MaVaiTro, vt.TenVaiTro, HoTen
                    from TAI_KHOAN tk join VAI_TRO vt 
                    on tk.MaVaiTro = vt.MaVaiTro 
                    left join NHAN_VIEN nv 
                    on tk.MaTK=nv.MaTK
                    where tk.TenDangNhap = @TenDangNhap";

                using (SqlCommand cmd = new SqlCommand(query, Function.Conn))
                {
                    // Truyền tên đăng nhập vào câu truy vấn
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = username;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new Users
                            {
                                MaTK = Convert.ToInt32(reader["MaTK"]),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                MatKhau = reader["MatKhau"].ToString(),
                                NgayTao = Convert.ToDateTime(reader["NgayTao"]),
                                TrangThai = reader["TrangThai"].ToString(),
                                MaVaiTro = Convert.ToInt32(reader["MaVaiTro"]),
                                TenVaiTro = reader["TenVaiTro"].ToString(),
                                HoTen = reader["HoTen"].ToString()
                            };
                        }
                    }
                }
            }
            finally
            {
                // Đóng kết nối sau khi truy vấn hoàn tất
                Function.Disconnect();
            }

            return user;
        }


        // Mã hóa mật khẩu khi nhập bằng thuật toán SHA-256 để so sánh với mk được mã hóa trong sql
        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Chuyển mật khẩu thành mảng byte theo mã hóa Unicode
                byte[] bytes = Encoding.Unicode.GetBytes(password);

                // Thực hiện mã hóa SHA-256
                byte[] hash = sha256.ComputeHash(bytes);

                // Chuyển kết quả mã hóa thành chuỗi Hexadecimal
                StringBuilder sb = new StringBuilder();

                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }


        // Kiểm tra mật khẩu nhập vào có khớp với mật khẩu đã mã hóa không
        public bool VerifyPassword(string password, string hashedPassword)
        {
            // Mã hóa mật khẩu người dùng vừa nhập
            string hashedInput = HashPassword(password);

            // So sánh kết quả mã hóa với mật khẩu trong cơ sở dữ liệu
            return string.Equals(
                hashedInput,
                hashedPassword,
                StringComparison.Ordinal
            );
        }


        // Kiểm tra trạng thái hoạt động của tài khoản
        public bool CheckUserStatus(Users user)
        {
            // Kiểm tra tài khoản có tồn tại không
            if (user == null)
            {
                return false;
            }

            // Chỉ cho phép tài khoản có trạng thái Hoạt động đăng nhập
            return user.TrangThai == "Hoạt động";
        }


        // Hàm xử lý logic đăng nhập
        public Users Login(string username, string password, out string message)
        {

            Users user = GetUserByUsername(username); // Lấy thông tin tài khoản theo tên đăng nhập

            // Kiểm tra tài khoản có tồn tại không
            if (user == null)
            {
                message = "Tài khoản không tồn tại!";
                return null;
            }

            // Kiểm tra mật khẩu người dùng nhập vào
            if (!VerifyPassword(password, user.MatKhau))
            {
                message = "Mật khẩu không chính xác!";
                return null;
            }

            // Kiểm tra trạng thái hoạt động của tài khoản
            if (!CheckUserStatus(user))
            {
                message = "Tài khoản hiện không hoạt động!";
                return null;
            }

            // Trả về thông tin tài khoản nếu đăng nhập thành công
            message = "Đăng nhập thành công!";
            return user;
        }




    }
}

