using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_NET.Models
{
    public class Users
    {
        public int MaTK { get; set; }

        public string TenDangNhap { get; set; }

        public string MatKhau { get; set; }

        public string HoTen { get; set; }

        public DateTime NgayTao { get; set; }

        public string TrangThai { get; set; }

        public int MaVaiTro { get; set; }

        public string TenVaiTro { get; set; }

        public int? MaNV { get; set; }

        // Thông tin kiểm soát đăng nhập
        public int SoLanSai { get; set; }

        public int GiayKhoaConLai { get; set; }
    }
}
