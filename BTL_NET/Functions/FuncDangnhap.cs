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
        // Thông báo chung khi sai tên đăng nhập hoặc mật khẩu (không cho biết tên đăng nhập có tồn tại hay không)
        public const string LOI_SAI_THONG_TIN = "Tên đăng nhập hoặc mật khẩu không chính xác!";
        public const string LOI_TK_KHONG_HOAT_DONG = "Tài khoản hiện không hoạt động!";

        // Cơ chế khóa tạm thời: sai quá số lần cho phép thì khóa trong một khoảng thời gian
        public const int SO_LAN_SAI_TOI_DA = 5;
        public const int PHUT_KHOA = 15;
        public const string TIEN_TO_KHOA_TAM = "Tài khoản đã bị khóa tạm thời";

        // Tạo thông báo khóa, làm tròn lên số phút còn lại
        private string ThongBaoKhoa(int giayConLai)
        {
            int phut = (giayConLai + 59) / 60;
            if (phut < 1) phut = 1;
            return TIEN_TO_KHOA_TAM + " do nhập sai mật khẩu quá " + SO_LAN_SAI_TOI_DA
                 + " lần. Vui lòng thử lại sau " + phut + " phút!";
        }

        // Lấy thông tin tài khoản theo tên đăng nhập từ cơ sở dữ liệu
        public Users GetUserByUsername(string username)
        {
            Users user = null;
            try
            {
                Function.Connect();
                string query = @"
                    select tk.MaTK, TenDangNhap, MatKhau, NgayTao, TrangThai, tk.MaVaiTro, vt.TenVaiTro, HoTen,
                           tk.SoLanSai,
                           case when tk.ThoiGianKhoa > GETDATE() then DATEDIFF(SECOND, GETDATE(), tk.ThoiGianKhoa) else 0 end as GiayKhoaConLai
                    from TAI_KHOAN tk join VAI_TRO vt on tk.MaVaiTro = vt.MaVaiTro 
                    left join NHAN_VIEN nv on tk.MaTK=nv.MaTK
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
                                HoTen = reader["HoTen"].ToString(),
                                SoLanSai = Convert.ToInt32(reader["SoLanSai"]),
                                GiayKhoaConLai = Convert.ToInt32(reader["GiayKhoaConLai"])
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


        // ===== Mã hóa mật khẩu bằng PBKDF2 (thuật toán băm mật khẩu chuyên dụng, có salt) =====
        // Chuỗi lưu trong CSDL: PBKDF2$số vòng lặp$salt$hash
        private const string PBKDF2_TIEN_TO = "PBKDF2";
        private const int PBKDF2_VONG_LAP = 100000;   // cố ý làm chậm để việc dò mật khẩu tốn kém
        private const int PBKDF2_DO_DAI_SALT = 16;    // byte
        private const int PBKDF2_DO_DAI_HASH = 32;    // byte

        // Băm SHA-256 một chuỗi, trả về dạng Hexadecimal (chỉ dùng để xác thực tài khoản cũ)
        private string BamSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.Unicode.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }
                return sb.ToString();
            }
        }

        // Băm mật khẩu bằng PBKDF2 (HMAC-SHA256) với salt và số vòng lặp cho trước
        private string BamPBKDF2(string password, byte[] salt, int vongLap)
        {
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, vongLap, HashAlgorithmName.SHA256))
            {
                return BitConverter.ToString(kdf.GetBytes(PBKDF2_DO_DAI_HASH)).Replace("-", "");
            }
        }

        // Đổi chuỗi hex thành mảng byte
        private byte[] HexSangByte(string hex)
        {
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }

        // So sánh hai chuỗi với thời gian không phụ thuộc vị trí ký tự khác nhau (chống tấn công đo thời gian)
        private bool SoSanhAnToan(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }
            int khac = 0;
            for (int i = 0; i < a.Length; i++)
            {
                khac |= a[i] ^ b[i];
            }
            return khac == 0;
        }

        // Tạo chuỗi lưu vào CSDL: sinh salt ngẫu nhiên rồi băm bằng PBKDF2.
        // Mỗi lần gọi sinh salt mới nên cùng một mật khẩu cho ra các chuỗi khác nhau
        public string HashPassword(string password)
        {
            byte[] salt = new byte[PBKDF2_DO_DAI_SALT];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            string saltHex = BitConverter.ToString(salt).Replace("-", "");
            return PBKDF2_TIEN_TO + "$" + PBKDF2_VONG_LAP + "$" + saltHex + "$" + BamPBKDF2(password, salt, PBKDF2_VONG_LAP);
        }


        // Kiểm tra mật khẩu nhập vào có khớp với chuỗi đã lưu trong CSDL không
        public bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored))
            {
                return false;
            }

            // Định dạng hiện tại: PBKDF2$số vòng lặp$salt$hash
            if (stored.StartsWith(PBKDF2_TIEN_TO + "$"))
            {
                string[] parts = stored.Split('$');
                int vongLap;
                if (parts.Length != 4 || !int.TryParse(parts[1], out vongLap) || vongLap <= 0 || parts[2].Length % 2 != 0)
                {
                    return false;
                }
                try
                {
                    return SoSanhAnToan(BamPBKDF2(password, HexSangByte(parts[2]), vongLap), parts[3]);
                }
                catch (FormatException)
                {
                    return false;   // chuỗi lưu bị hỏng
                }
            }

            // Định dạng cũ "salt:hash" (SHA-256 có salt)
            int i = stored.IndexOf(':');
            if (i >= 0)
            {
                return SoSanhAnToan(BamSHA256(stored.Substring(0, i) + password), stored.Substring(i + 1));
            }

            // Định dạng cũ nhất: SHA-256 không salt (tài khoản mẫu ban đầu)
            return SoSanhAnToan(BamSHA256(password), stored);
        }


        // Nâng cấp mật khẩu định dạng cũ sang PBKDF2 sau khi đăng nhập thành công
        private void NangCapMatKhau(int maTK, string password)
        {
            try
            {
                Function.Connect();
                using (SqlCommand cmd = new SqlCommand("update TAI_KHOAN set MatKhau = @mk where MaTK = @tk", Function.Conn))
                {
                    cmd.Parameters.Add("@mk", SqlDbType.NVarChar, 255).Value = HashPassword(password);
                    cmd.Parameters.Add("@tk", SqlDbType.Int).Value = maTK;
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Nâng cấp thất bại không được làm hỏng việc đăng nhập, lần sau sẽ thử lại
            }
            finally
            {
                Function.Disconnect();
            }
        }


        // Ghi nhận một lần nhập sai mật khẩu. Đủ số lần cho phép thì khóa tạm thời và xóa bộ đếm.
        // Trả về số giây còn bị khóa (0 nếu chưa bị khóa)
        private int GhiNhanDangNhapSai(int maTK)
        {
            try
            {
                Function.Connect();
                string sql = @"
                    update TAI_KHOAN set SoLanSai = SoLanSai + 1 where MaTK = @tk;
                    update TAI_KHOAN set ThoiGianKhoa = DATEADD(MINUTE, @phut, GETDATE()), SoLanSai = 0
                        where MaTK = @tk and SoLanSai >= @toida;
                    select case when ThoiGianKhoa > GETDATE() then DATEDIFF(SECOND, GETDATE(), ThoiGianKhoa) else 0 end
                        from TAI_KHOAN where MaTK = @tk;";
                using (SqlCommand cmd = new SqlCommand(sql, Function.Conn))
                {
                    cmd.Parameters.Add("@tk", SqlDbType.Int).Value = maTK;
                    cmd.Parameters.Add("@phut", SqlDbType.Int).Value = PHUT_KHOA;
                    cmd.Parameters.Add("@toida", SqlDbType.Int).Value = SO_LAN_SAI_TOI_DA;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;   // lỗi ghi nhận không được làm hỏng luồng đăng nhập
            }
            finally
            {
                Function.Disconnect();
            }
        }

        // Đăng nhập thành công: xóa bộ đếm số lần sai
        private void XoaSoLanSai(int maTK)
        {
            try
            {
                Function.Connect();
                using (SqlCommand cmd = new SqlCommand("update TAI_KHOAN set SoLanSai = 0, ThoiGianKhoa = NULL where MaTK = @tk", Function.Conn))
                {
                    cmd.Parameters.Add("@tk", SqlDbType.Int).Value = maTK;
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
            }
            finally
            {
                Function.Disconnect();
            }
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
        public Users Login(string username, string password, out string kq)
        {

            Users user = GetUserByUsername(username); // Lấy thông tin tài khoản theo tên đăng nhập

            // Tài khoản không tồn tại: vẫn băm một lần để thời gian xử lý gần giống trường hợp sai mật khẩu,
            // và trả về thông báo chung, không tiết lộ tên đăng nhập có tồn tại hay không
            if (user == null)
            {
                BamPBKDF2(password, new byte[PBKDF2_DO_DAI_SALT], PBKDF2_VONG_LAP);
                kq = LOI_SAI_THONG_TIN;
                return null;
            }

            // Tài khoản đang trong thời gian bị khóa tạm thời thì từ chối, không xét mật khẩu
            if (user.GiayKhoaConLai > 0)
            {
                kq = ThongBaoKhoa(user.GiayKhoaConLai);
                return null;
            }

            // Kiểm tra mật khẩu người dùng nhập vào
            if (!VerifyPassword(password, user.MatKhau))
            {
                // Ghi nhận lần sai; nếu vừa đủ số lần thì khóa tạm thời
                int giayKhoa = GhiNhanDangNhapSai(user.MaTK);
                kq = giayKhoa > 0 ? ThongBaoKhoa(giayKhoa) : LOI_SAI_THONG_TIN;
                return null;
            }

            // Nhập đúng mật khẩu: xóa số lần sai đã tích lũy
            if (user.SoLanSai > 0)
            {
                XoaSoLanSai(user.MaTK);
            }

            // Kiểm tra trạng thái hoạt động của tài khoản (chỉ báo khi đã nhập đúng mật khẩu)
            if (!CheckUserStatus(user))
            {
                kq = LOI_TK_KHONG_HOAT_DONG;
                return null;
            }

            // Tài khoản còn dùng định dạng cũ (SHA-256) thì nâng cấp lên PBKDF2 ngay khi đăng nhập thành công
            if (!user.MatKhau.StartsWith(PBKDF2_TIEN_TO + "$"))
            {
                NangCapMatKhau(user.MaTK, password);
            }

            // Trả về thông tin tài khoản nếu đăng nhập thành công
            kq = "Đăng nhập thành công!";
            return user;
        }

    }
}