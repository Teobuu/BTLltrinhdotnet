namespace BTL_NET.form.NVTS
{
    partial class FrmQuanlytuyensinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlKhung = new System.Windows.Forms.Panel();
            this.dgvDangKy = new System.Windows.Forms.DataGridView();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblNhanHocVien = new System.Windows.Forms.Label();
            this.lblHocVien = new System.Windows.Forms.Label();
            this.lblNhanLop = new System.Windows.Forms.Label();
            this.lblLop = new System.Windows.Forms.Label();
            this.lblNhanSiSo = new System.Windows.Forms.Label();
            this.lblSiSo = new System.Windows.Forms.Label();
            this.prgSiSo = new System.Windows.Forms.ProgressBar();
            this.lblNhanHocPhi = new System.Windows.Forms.Label();
            this.lblHocPhi = new System.Windows.Forms.Label();
            this.lblNhanLyDo = new System.Windows.Forms.Label();
            this.txtLyDoTuChoi = new System.Windows.Forms.TextBox();
            this.btnDangKyMoi = new System.Windows.Forms.Button();
            this.btnDuyet = new System.Windows.Forms.Button();
            this.btnTuChoi = new System.Windows.Forms.Button();
            this.btnChuyenLop = new System.Windows.Forms.Button();
            this.btnHuyDangKy = new System.Windows.Forms.Button();
            this.pnlBoLocNen = new System.Windows.Forms.Panel();
            this.lbltuyensinh = new System.Windows.Forms.Label();
            this.lblLocLop = new System.Windows.Forms.Label();
            this.cboLocLop = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnLoc = new System.Windows.Forms.Button();
            this.pnlKhung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            this.pnlBoLocNen.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKhung
            // 
            this.pnlKhung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlKhung.Controls.Add(this.dgvDangKy);
            this.pnlKhung.Controls.Add(this.grpChiTiet);
            this.pnlKhung.Controls.Add(this.btnDangKyMoi);
            this.pnlKhung.Controls.Add(this.btnDuyet);
            this.pnlKhung.Controls.Add(this.btnTuChoi);
            this.pnlKhung.Controls.Add(this.btnChuyenLop);
            this.pnlKhung.Controls.Add(this.btnHuyDangKy);
            this.pnlKhung.Controls.Add(this.pnlBoLocNen);
            this.pnlKhung.Location = new System.Drawing.Point(0, 0);
            this.pnlKhung.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlKhung.Name = "pnlKhung";
            this.pnlKhung.Size = new System.Drawing.Size(1240, 640);
            this.pnlKhung.TabIndex = 1;
            // 
            // dgvDangKy
            // 
            this.dgvDangKy.AllowUserToAddRows = false;
            this.dgvDangKy.AllowUserToDeleteRows = false;
            this.dgvDangKy.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.dgvDangKy.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDangKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDangKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvDangKy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDangKy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDangKy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDangKy.ColumnHeadersHeight = 34;
            this.dgvDangKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDangKy.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDangKy.EnableHeadersVisualStyles = false;
            this.dgvDangKy.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.dgvDangKy.Location = new System.Drawing.Point(24, 150);
            this.dgvDangKy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDangKy.MultiSelect = false;
            this.dgvDangKy.Name = "dgvDangKy";
            this.dgvDangKy.RowHeadersVisible = false;
            this.dgvDangKy.RowHeadersWidth = 62;
            this.dgvDangKy.RowTemplate.Height = 32;
            this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDangKy.Size = new System.Drawing.Size(1192, 268);
            this.dgvDangKy.TabIndex = 7;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.BackColor = System.Drawing.Color.White;
            this.grpChiTiet.Controls.Add(this.lblNhanHocVien);
            this.grpChiTiet.Controls.Add(this.lblHocVien);
            this.grpChiTiet.Controls.Add(this.lblNhanLop);
            this.grpChiTiet.Controls.Add(this.lblLop);
            this.grpChiTiet.Controls.Add(this.lblNhanSiSo);
            this.grpChiTiet.Controls.Add(this.lblSiSo);
            this.grpChiTiet.Controls.Add(this.prgSiSo);
            this.grpChiTiet.Controls.Add(this.lblNhanHocPhi);
            this.grpChiTiet.Controls.Add(this.lblHocPhi);
            this.grpChiTiet.Controls.Add(this.lblNhanLyDo);
            this.grpChiTiet.Controls.Add(this.txtLyDoTuChoi);
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.grpChiTiet.Location = new System.Drawing.Point(24, 428);
            this.grpChiTiet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpChiTiet.Size = new System.Drawing.Size(1192, 138);
            this.grpChiTiet.TabIndex = 8;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "CHI TIẾT PHIẾU ĐĂNG KÝ";
            // 
            // lblNhanHocVien
            // 
            this.lblNhanHocVien.AutoSize = true;
            this.lblNhanHocVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanHocVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanHocVien.Location = new System.Drawing.Point(16, 26);
            this.lblNhanHocVien.Name = "lblNhanHocVien";
            this.lblNhanHocVien.Size = new System.Drawing.Size(85, 25);
            this.lblNhanHocVien.TabIndex = 0;
            this.lblNhanHocVien.Text = "Học viên";
            // 
            // lblHocVien
            // 
            this.lblHocVien.AutoSize = true;
            this.lblHocVien.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHocVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblHocVien.Location = new System.Drawing.Point(16, 51);
            this.lblHocVien.Name = "lblHocVien";
            this.lblHocVien.Size = new System.Drawing.Size(40, 30);
            this.lblHocVien.TabIndex = 1;
            this.lblHocVien.Text = "---";
            // 
            // lblNhanLop
            // 
            this.lblNhanLop.AutoSize = true;
            this.lblNhanLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanLop.Location = new System.Drawing.Point(292, 26);
            this.lblNhanLop.Name = "lblNhanLop";
            this.lblNhanLop.Size = new System.Drawing.Size(43, 25);
            this.lblNhanLop.TabIndex = 2;
            this.lblNhanLop.Text = "Lớp";
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblLop.Location = new System.Drawing.Point(292, 51);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(40, 30);
            this.lblLop.TabIndex = 3;
            this.lblLop.Text = "---";
            // 
            // lblNhanSiSo
            // 
            this.lblNhanSiSo.AutoSize = true;
            this.lblNhanSiSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanSiSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanSiSo.Location = new System.Drawing.Point(588, 26);
            this.lblNhanSiSo.Name = "lblNhanSiSo";
            this.lblNhanSiSo.Size = new System.Drawing.Size(51, 25);
            this.lblNhanSiSo.TabIndex = 4;
            this.lblNhanSiSo.Text = "Sĩ số";
            // 
            // lblSiSo
            // 
            this.lblSiSo.AutoSize = true;
            this.lblSiSo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSiSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblSiSo.Location = new System.Drawing.Point(588, 51);
            this.lblSiSo.Name = "lblSiSo";
            this.lblSiSo.Size = new System.Drawing.Size(49, 30);
            this.lblSiSo.TabIndex = 5;
            this.lblSiSo.Text = "0/0";
            // 
            // prgSiSo
            // 
            this.prgSiSo.Location = new System.Drawing.Point(664, 56);
            this.prgSiSo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.prgSiSo.Name = "prgSiSo";
            this.prgSiSo.Size = new System.Drawing.Size(209, 18);
            this.prgSiSo.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgSiSo.TabIndex = 6;
            // 
            // lblNhanHocPhi
            // 
            this.lblNhanHocPhi.AutoSize = true;
            this.lblNhanHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanHocPhi.Location = new System.Drawing.Point(885, 26);
            this.lblNhanHocPhi.Name = "lblNhanHocPhi";
            this.lblNhanHocPhi.Size = new System.Drawing.Size(105, 25);
            this.lblNhanHocPhi.TabIndex = 7;
            this.lblNhanHocPhi.Text = "Học phí (đ)";
            // 
            // lblHocPhi
            // 
            this.lblHocPhi.AutoSize = true;
            this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblHocPhi.Location = new System.Drawing.Point(885, 51);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Size = new System.Drawing.Size(26, 30);
            this.lblHocPhi.TabIndex = 8;
            this.lblHocPhi.Text = "0";
            // 
            // lblNhanLyDo
            // 
            this.lblNhanLyDo.AutoSize = true;
            this.lblNhanLyDo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNhanLyDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanLyDo.Location = new System.Drawing.Point(16, 91);
            this.lblNhanLyDo.Name = "lblNhanLyDo";
            this.lblNhanLyDo.Size = new System.Drawing.Size(119, 25);
            this.lblNhanLyDo.TabIndex = 9;
            this.lblNhanLyDo.Text = "Lý do từ chối";
            // 
            // txtLyDoTuChoi
            // 
            this.txtLyDoTuChoi.BackColor = System.Drawing.Color.White;
            this.txtLyDoTuChoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLyDoTuChoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.txtLyDoTuChoi.Location = new System.Drawing.Point(120, 86);
            this.txtLyDoTuChoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLyDoTuChoi.MaxLength = 255;
            this.txtLyDoTuChoi.Name = "txtLyDoTuChoi";
            this.txtLyDoTuChoi.Size = new System.Drawing.Size(1044, 34);
            this.txtLyDoTuChoi.TabIndex = 9;
            // 
            // btnDangKyMoi
            // 
            this.btnDangKyMoi.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnDangKyMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangKyMoi.FlatAppearance.BorderSize = 0;
            this.btnDangKyMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangKyMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangKyMoi.ForeColor = System.Drawing.Color.White;
            this.btnDangKyMoi.Location = new System.Drawing.Point(292, 576);
            this.btnDangKyMoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDangKyMoi.Name = "btnDangKyMoi";
            this.btnDangKyMoi.Size = new System.Drawing.Size(128, 40);
            this.btnDangKyMoi.TabIndex = 10;
            this.btnDangKyMoi.Text = "Đăng ký mới";
            this.btnDangKyMoi.UseVisualStyleBackColor = false;
            // 
            // btnDuyet
            // 
            this.btnDuyet.BackColor = System.Drawing.Color.DarkOrange;
            this.btnDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuyet.FlatAppearance.BorderSize = 0;
            this.btnDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuyet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDuyet.ForeColor = System.Drawing.Color.White;
            this.btnDuyet.Location = new System.Drawing.Point(432, 576);
            this.btnDuyet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDuyet.Name = "btnDuyet";
            this.btnDuyet.Size = new System.Drawing.Size(116, 40);
            this.btnDuyet.TabIndex = 11;
            this.btnDuyet.Text = "Duyệt";
            this.btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnTuChoi
            // 
            this.btnTuChoi.BackColor = System.Drawing.Color.MistyRose;
            this.btnTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTuChoi.FlatAppearance.BorderSize = 0;
            this.btnTuChoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTuChoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTuChoi.ForeColor = System.Drawing.Color.Black;
            this.btnTuChoi.Location = new System.Drawing.Point(560, 576);
            this.btnTuChoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Size = new System.Drawing.Size(123, 40);
            this.btnTuChoi.TabIndex = 12;
            this.btnTuChoi.Text = "Từ chối";
            this.btnTuChoi.UseVisualStyleBackColor = false;
            // 
            // btnChuyenLop
            // 
            this.btnChuyenLop.BackColor = System.Drawing.Color.DarkOrange;
            this.btnChuyenLop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenLop.FlatAppearance.BorderSize = 0;
            this.btnChuyenLop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenLop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChuyenLop.ForeColor = System.Drawing.Color.White;
            this.btnChuyenLop.Location = new System.Drawing.Point(695, 576);
            this.btnChuyenLop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChuyenLop.Name = "btnChuyenLop";
            this.btnChuyenLop.Size = new System.Drawing.Size(116, 40);
            this.btnChuyenLop.TabIndex = 13;
            this.btnChuyenLop.Text = "Chuyển lớp";
            this.btnChuyenLop.UseVisualStyleBackColor = false;
            // 
            // btnHuyDangKy
            // 
            this.btnHuyDangKy.BackColor = System.Drawing.Color.MistyRose;
            this.btnHuyDangKy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDangKy.FlatAppearance.BorderSize = 0;
            this.btnHuyDangKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDangKy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHuyDangKy.ForeColor = System.Drawing.Color.Black;
            this.btnHuyDangKy.Location = new System.Drawing.Point(823, 576);
            this.btnHuyDangKy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHuyDangKy.Name = "btnHuyDangKy";
            this.btnHuyDangKy.Size = new System.Drawing.Size(124, 40);
            this.btnHuyDangKy.TabIndex = 14;
            this.btnHuyDangKy.Text = "Hủy đăng ký";
            this.btnHuyDangKy.UseVisualStyleBackColor = false;
            // 
            // pnlBoLocNen
            // 
            this.pnlBoLocNen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBoLocNen.BackColor = System.Drawing.Color.White;
            this.pnlBoLocNen.Controls.Add(this.lbltuyensinh);
            this.pnlBoLocNen.Controls.Add(this.lblLocLop);
            this.pnlBoLocNen.Controls.Add(this.cboLocLop);
            this.pnlBoLocNen.Controls.Add(this.lblLocTrangThai);
            this.pnlBoLocNen.Controls.Add(this.cboLocTrangThai);
            this.pnlBoLocNen.Controls.Add(this.lblTuNgay);
            this.pnlBoLocNen.Controls.Add(this.dtpTuNgay);
            this.pnlBoLocNen.Controls.Add(this.lblDenNgay);
            this.pnlBoLocNen.Controls.Add(this.dtpDenNgay);
            this.pnlBoLocNen.Controls.Add(this.lblTim);
            this.pnlBoLocNen.Controls.Add(this.txtTim);
            this.pnlBoLocNen.Controls.Add(this.btnLoc);
            this.pnlBoLocNen.Location = new System.Drawing.Point(0, 0);
            this.pnlBoLocNen.Name = "pnlBoLocNen";
            this.pnlBoLocNen.Size = new System.Drawing.Size(1240, 140);
            this.pnlBoLocNen.TabIndex = 15;
            // 
            // lbltuyensinh
            // 
            this.lbltuyensinh.AutoSize = true;
            this.lbltuyensinh.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lbltuyensinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(77)))));
            this.lbltuyensinh.Location = new System.Drawing.Point(24, 20);
            this.lbltuyensinh.Name = "lbltuyensinh";
            this.lbltuyensinh.Size = new System.Drawing.Size(310, 51);
            this.lbltuyensinh.TabIndex = 22;
            this.lbltuyensinh.Text = "Quản lý đăng ký";
            // 
            // lblLocLop
            // 
            this.lblLocLop.AutoSize = true;
            this.lblLocLop.BackColor = System.Drawing.Color.White;
            this.lblLocLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblLocLop.Location = new System.Drawing.Point(24, 74);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.Size = new System.Drawing.Size(43, 25);
            this.lblLocLop.TabIndex = 1;
            this.lblLocLop.Text = "Lớp";
            // 
            // cboLocLop
            // 
            this.cboLocLop.BackColor = System.Drawing.Color.White;
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLocLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.cboLocLop.FormattingEnabled = true;
            this.cboLocLop.Location = new System.Drawing.Point(24, 100);
            this.cboLocLop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(150, 36);
            this.cboLocLop.TabIndex = 1;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.BackColor = System.Drawing.Color.White;
            this.lblLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblLocTrangThai.Location = new System.Drawing.Point(184, 74);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Size = new System.Drawing.Size(96, 25);
            this.lblLocTrangThai.TabIndex = 2;
            this.lblLocTrangThai.Text = "Trạng thái";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.BackColor = System.Drawing.Color.White;
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Location = new System.Drawing.Point(184, 100);
            this.cboLocTrangThai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(160, 36);
            this.cboLocTrangThai.TabIndex = 2;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.BackColor = System.Drawing.Color.White;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTuNgay.Location = new System.Drawing.Point(354, 74);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(79, 25);
            this.lblTuNgay.TabIndex = 3;
            this.lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.BackColor = System.Drawing.Color.White;
            this.dtpTuNgay.Checked = false;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(354, 100);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.ShowCheckBox = true;
            this.dtpTuNgay.Size = new System.Drawing.Size(140, 34);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.BackColor = System.Drawing.Color.White;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDenNgay.Location = new System.Drawing.Point(504, 74);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(92, 25);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.BackColor = System.Drawing.Color.White;
            this.dtpDenNgay.Checked = false;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(504, 100);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.ShowCheckBox = true;
            this.dtpDenNgay.Size = new System.Drawing.Size(140, 34);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // lblTim
            // 
            this.lblTim.AutoSize = true;
            this.lblTim.BackColor = System.Drawing.Color.White;
            this.lblTim.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTim.Location = new System.Drawing.Point(654, 74);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(241, 25);
            this.lblTim.TabIndex = 5;
            this.lblTim.Text = "Tìm mã ĐK / học viên / SĐT";
            // 
            // txtTim
            // 
            this.txtTim.BackColor = System.Drawing.Color.White;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.txtTim.Location = new System.Drawing.Point(654, 100);
            this.txtTim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(466, 34);
            this.txtTim.TabIndex = 5;
            // 
            // btnLoc
            // 
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.btnLoc.FlatAppearance.BorderSize = 0;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(1130, 99);
            this.btnLoc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(86, 34);
            this.btnLoc.TabIndex = 6;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = false;
            // 
            // FrmQuanlytuyensinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1240, 640);
            this.Controls.Add(this.pnlKhung);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(54)))), ((int)(((byte)(74)))));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmQuanlytuyensinh";
            this.Text = "FrmTuyensinh";
            this.Load += new System.EventHandler(this.FrmQuanlytuyensinh_Load);
            this.pnlKhung.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.pnlBoLocNen.ResumeLayout(false);
            this.pnlBoLocNen.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlKhung;
        private System.Windows.Forms.Panel pnlBoLocNen;
        private System.Windows.Forms.Label lblLocLop;
        private System.Windows.Forms.ComboBox cboLocLop;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DataGridView dgvDangKy;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.Label lblNhanHocVien;
        private System.Windows.Forms.Label lblHocVien;
        private System.Windows.Forms.Label lblNhanLop;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.Label lblNhanSiSo;
        private System.Windows.Forms.Label lblSiSo;
        private System.Windows.Forms.ProgressBar prgSiSo;
        private System.Windows.Forms.Label lblNhanHocPhi;
        private System.Windows.Forms.Label lblHocPhi;
        private System.Windows.Forms.Label lblNhanLyDo;
        private System.Windows.Forms.TextBox txtLyDoTuChoi;
        private System.Windows.Forms.Button btnDangKyMoi;
        private System.Windows.Forms.Button btnDuyet;
        private System.Windows.Forms.Button btnTuChoi;
        private System.Windows.Forms.Button btnChuyenLop;
        private System.Windows.Forms.Button btnHuyDangKy;
        private System.Windows.Forms.Label lbltuyensinh;
    }
}