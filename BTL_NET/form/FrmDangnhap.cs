<<<<<<< HEAD
﻿using BTL_NET.Functions;
using System;
=======
﻿using System;
>>>>>>> origin/Hoàn
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
<<<<<<< HEAD
using BTL_NET.Models;
=======
>>>>>>> origin/Hoàn

namespace BTL_NET.form
{
    public partial class FrmDangnhap : Form
    {
        public FrmDangnhap()
        {
            InitializeComponent();
<<<<<<< HEAD

        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBrandTitle_Click(object sender, EventArgs e)
        {

        }

        private void FrmDangnhap_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            Function.Connect();
            txtMatkhau.UseSystemPasswordChar = true;  // Thiết lập chế độ ẩn mật khẩu ban đầu
            chkGhinho.Checked = false;

            // Hiển thị tên đăng nhập đã lưu
            txtTendangnhap.Text = Properties.Settings.Default.TenDangNhap;

         
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTendangnhap.Text.Trim();
            string password = txtMatkhau.Text.Trim();

            // Kiểm tra thông tin nhập vào
            if (username=="")
            {
                MessageBox.Show( "Vui lòng nhập tên đăng nhập!", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTendangnhap.Focus();
                return;
            }
            if (password == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatkhau.Focus();
                return;
            }
            FuncDangnhap func = new FuncDangnhap();  // Khởi tạo đối tượng xử lý đăng nhập
            string message;
            Users user = func.Login(username, password, out message); // Thực hiện xác thực tài khoản

            // Kiểm tra kết quả đăng nhập
            if (user == null)
            {
                MessageBox.Show(message, "Đăng nhập thất bại",MessageBoxButtons.OK,MessageBoxIcon.Error);
                
                return;
            }

            if (chkGhinho.Checked == true)
            {
                // Lưu tên đăng nhập
                Properties.Settings.Default.TenDangNhap = username;
                
            }
            else
            {
                // Xóa tên đăng nhập đã lưu nếu không chọn ghi nhớ
                Properties.Settings.Default.TenDangNhap = "";
                
            }
            Properties.Settings.Default.Save();

            // Thông báo đăng nhập thành công
            MessageBox.Show( "Đăng nhập thành công!\nXin chào " + user.TenDangNhap, "Thông báo", MessageBoxButtons.OK,MessageBoxIcon.Information);
            FrmMain frm = new FrmMain(user);
            // Ẩn Form đăng nhập
            this.Hide();
            // Đóng ứng dụng khi Form chính đóng
            frm.Show();
        }

        private void txtTendangnhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMatkhau_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtTendangnhap_Click(object sender, EventArgs e)
        {
        }

        private void txtMatkhau_Click(object sender, EventArgs e)
        {
        }

        private void btnHienmatkhau_Click(object sender, EventArgs e)
        {
            if(txtMatkhau.UseSystemPasswordChar)
            {
                // Hiển thị mật khẩu
                txtMatkhau.UseSystemPasswordChar = false;
                btnHienmatkhau.Text = "🙈";
            }
            else
            {
                // Ẩn mật khẩu
                txtMatkhau.UseSystemPasswordChar = true;
                btnHienmatkhau.Text = "👁";
            }
        }

        private void lblIconUser_Click(object sender, EventArgs e)
        {

        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

=======
>>>>>>> origin/Hoàn
        }
    }
}
