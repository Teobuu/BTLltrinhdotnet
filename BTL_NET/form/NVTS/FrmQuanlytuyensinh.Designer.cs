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
            this.pnlKhung = new System.Windows.Forms.Panel();
            this.lbltuyensinh = new System.Windows.Forms.Label();
            this.dgvDangKy = new System.Windows.Forms.DataGridView();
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
            this.pnlKhung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKhung
            // 
            this.pnlKhung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKhung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.pnlKhung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhung.Controls.Add(this.lbltuyensinh);
            this.pnlKhung.Controls.Add(this.dgvDangKy);
            this.pnlKhung.Controls.Add(this.lblLocLop);
            this.pnlKhung.Controls.Add(this.cboLocLop);
            this.pnlKhung.Controls.Add(this.lblLocTrangThai);
            this.pnlKhung.Controls.Add(this.cboLocTrangThai);
            this.pnlKhung.Controls.Add(this.lblTuNgay);
            this.pnlKhung.Controls.Add(this.dtpTuNgay);
            this.pnlKhung.Controls.Add(this.lblDenNgay);
            this.pnlKhung.Controls.Add(this.dtpDenNgay);
            this.pnlKhung.Controls.Add(this.lblTim);
            this.pnlKhung.Controls.Add(this.txtTim);
            this.pnlKhung.Controls.Add(this.btnLoc);
            this.pnlKhung.Controls.Add(this.grpChiTiet);
            this.pnlKhung.Controls.Add(this.btnDangKyMoi);
            this.pnlKhung.Controls.Add(this.btnDuyet);
            this.pnlKhung.Controls.Add(this.btnTuChoi);
            this.pnlKhung.Controls.Add(this.btnChuyenLop);
            this.pnlKhung.Controls.Add(this.btnHuyDangKy);
            this.pnlKhung.Location = new System.Drawing.Point(-142, -68);
            this.pnlKhung.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlKhung.Name = "pnlKhung";
            this.pnlKhung.Size = new System.Drawing.Size(1674, 750);
            this.pnlKhung.TabIndex = 1;
            // 
            // lbltuyensinh
            // 
            this.lbltuyensinh.AutoSize = true;
            this.lbltuyensinh.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltuyensinh.Location = new System.Drawing.Point(144, 62);
            this.lbltuyensinh.Name = "lbltuyensinh";
            this.lbltuyensinh.Size = new System.Drawing.Size(602, 46);
            this.lbltuyensinh.TabIndex = 22;
            this.lbltuyensinh.Text = "Quản lý đăng kí - duyệt - chuyển lớp";
            // 
            // dgvDangKy
            // 
            this.dgvDangKy.AllowUserToAddRows = false;
            this.dgvDangKy.AllowUserToDeleteRows = false;
            this.dgvDangKy.AllowUserToResizeRows = false;
            this.dgvDangKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDangKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvDangKy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDangKy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDangKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDangKy.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDangKy.EnableHeadersVisualStyles = false;
            this.dgvDangKy.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(185)))), ((int)(((byte)(192)))));
            this.dgvDangKy.Location = new System.Drawing.Point(152, 164);
            this.dgvDangKy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDangKy.MultiSelect = false;
            this.dgvDangKy.Name = "dgvDangKy";
            this.dgvDangKy.RowHeadersVisible = false;
            this.dgvDangKy.RowHeadersWidth = 62;
            this.dgvDangKy.RowTemplate.Height = 30;
            this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDangKy.Size = new System.Drawing.Size(1510, 341);
            this.dgvDangKy.TabIndex = 7;
            // 
            // lblLocLop
            // 
            this.lblLocLop.AutoSize = true;
            this.lblLocLop.Location = new System.Drawing.Point(16, 46);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.Size = new System.Drawing.Size(30, 16);
            this.lblLocLop.TabIndex = 1;
            this.lblLocLop.Text = "Lớp";
            // 
            // cboLocLop
            // 
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.FormattingEnabled = true;
            this.cboLocLop.Location = new System.Drawing.Point(148, 135);
            this.cboLocLop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(160, 24);
            this.cboLocLop.TabIndex = 1;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Location = new System.Drawing.Point(188, 46);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Size = new System.Drawing.Size(67, 16);
            this.lblLocTrangThai.TabIndex = 2;
            this.lblLocTrangThai.Text = "Trạng thái";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Location = new System.Drawing.Point(322, 135);
            this.cboLocTrangThai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(156, 24);
            this.cboLocTrangThai.TabIndex = 2;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(356, 46);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(56, 16);
            this.lblTuNgay.TabIndex = 3;
            this.lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Checked = false;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(493, 137);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.ShowCheckBox = true;
            this.dtpTuNgay.Size = new System.Drawing.Size(138, 22);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(507, 46);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(64, 16);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Checked = false;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(642, 137);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.ShowCheckBox = true;
            this.dtpDenNgay.Size = new System.Drawing.Size(138, 22);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // lblTim
            // 
            this.lblTim.AutoSize = true;
            this.lblTim.Location = new System.Drawing.Point(657, 46);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(180, 16);
            this.lblTim.TabIndex = 5;
            this.lblTim.Text = "Tìm (Mã ĐK / Học viên / SĐT)";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(789, 138);
            this.txtTim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(227, 22);
            this.txtTim.TabIndex = 5;
            // 
            // btnLoc
            // 
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Location = new System.Drawing.Point(1060, 132);
            this.btnLoc.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(82, 27);
            this.btnLoc.TabIndex = 6;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = false;
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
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
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.grpChiTiet.Location = new System.Drawing.Point(156, 510);
            this.grpChiTiet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpChiTiet.Size = new System.Drawing.Size(1550, 86);
            this.grpChiTiet.TabIndex = 8;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết dòng đang chọn";
            // 
            // lblNhanHocVien
            // 
            this.lblNhanHocVien.AutoSize = true;
            this.lblNhanHocVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNhanHocVien.Location = new System.Drawing.Point(14, 22);
            this.lblNhanHocVien.Name = "lblNhanHocVien";
            this.lblNhanHocVien.Size = new System.Drawing.Size(60, 16);
            this.lblNhanHocVien.TabIndex = 0;
            this.lblNhanHocVien.Text = "Học viên";
            // 
            // lblHocVien
            // 
            this.lblHocVien.AutoSize = true;
            this.lblHocVien.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHocVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblHocVien.Location = new System.Drawing.Point(14, 43);
            this.lblHocVien.Name = "lblHocVien";
            this.lblHocVien.Size = new System.Drawing.Size(33, 25);
            this.lblHocVien.TabIndex = 1;
            this.lblHocVien.Text = "---";
            // 
            // lblNhanLop
            // 
            this.lblNhanLop.AutoSize = true;
            this.lblNhanLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNhanLop.Location = new System.Drawing.Point(191, 22);
            this.lblNhanLop.Name = "lblNhanLop";
            this.lblNhanLop.Size = new System.Drawing.Size(30, 16);
            this.lblNhanLop.TabIndex = 2;
            this.lblNhanLop.Text = "Lớp";
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblLop.Location = new System.Drawing.Point(191, 43);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(33, 25);
            this.lblLop.TabIndex = 3;
            this.lblLop.Text = "---";
            // 
            // lblNhanSiSo
            // 
            this.lblNhanSiSo.AutoSize = true;
            this.lblNhanSiSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNhanSiSo.Location = new System.Drawing.Point(369, 22);
            this.lblNhanSiSo.Name = "lblNhanSiSo";
            this.lblNhanSiSo.Size = new System.Drawing.Size(39, 16);
            this.lblNhanSiSo.TabIndex = 4;
            this.lblNhanSiSo.Text = "Sĩ số";
            // 
            // lblSiSo
            // 
            this.lblSiSo.AutoSize = true;
            this.lblSiSo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSiSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSiSo.Location = new System.Drawing.Point(369, 43);
            this.lblSiSo.Name = "lblSiSo";
            this.lblSiSo.Size = new System.Drawing.Size(40, 25);
            this.lblSiSo.TabIndex = 5;
            this.lblSiSo.Text = "0/0";
            // 
            // prgSiSo
            // 
            this.prgSiSo.Location = new System.Drawing.Point(436, 45);
            this.prgSiSo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.prgSiSo.Name = "prgSiSo";
            this.prgSiSo.Size = new System.Drawing.Size(133, 14);
            this.prgSiSo.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgSiSo.TabIndex = 6;
            // 
            // lblNhanHocPhi
            // 
            this.lblNhanHocPhi.AutoSize = true;
            this.lblNhanHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNhanHocPhi.Location = new System.Drawing.Point(594, 22);
            this.lblNhanHocPhi.Name = "lblNhanHocPhi";
            this.lblNhanHocPhi.Size = new System.Drawing.Size(53, 16);
            this.lblNhanHocPhi.TabIndex = 7;
            this.lblNhanHocPhi.Text = "Học phí";
            // 
            // lblHocPhi
            // 
            this.lblHocPhi.AutoSize = true;
            this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblHocPhi.Location = new System.Drawing.Point(594, 43);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Size = new System.Drawing.Size(22, 25);
            this.lblHocPhi.TabIndex = 8;
            this.lblHocPhi.Text = "0";
            // 
            // lblNhanLyDo
            // 
            this.lblNhanLyDo.AutoSize = true;
            this.lblNhanLyDo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblNhanLyDo.Location = new System.Drawing.Point(729, 22);
            this.lblNhanLyDo.Name = "lblNhanLyDo";
            this.lblNhanLyDo.Size = new System.Drawing.Size(81, 16);
            this.lblNhanLyDo.TabIndex = 9;
            this.lblNhanLyDo.Text = "Lý do từ chối";
            // 
            // txtLyDoTuChoi
            // 
            this.txtLyDoTuChoi.Location = new System.Drawing.Point(729, 42);
            this.txtLyDoTuChoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLyDoTuChoi.MaxLength = 255;
            this.txtLyDoTuChoi.Name = "txtLyDoTuChoi";
            this.txtLyDoTuChoi.Size = new System.Drawing.Size(217, 22);
            this.txtLyDoTuChoi.TabIndex = 9;
            // 
            // btnDangKyMoi
            // 
            this.btnDangKyMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnDangKyMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangKyMoi.FlatAppearance.BorderSize = 0;
            this.btnDangKyMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangKyMoi.ForeColor = System.Drawing.Color.White;
            this.btnDangKyMoi.Location = new System.Drawing.Point(16, 418);
            this.btnDangKyMoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDangKyMoi.Name = "btnDangKyMoi";
            this.btnDangKyMoi.Size = new System.Drawing.Size(114, 32);
            this.btnDangKyMoi.TabIndex = 10;
            this.btnDangKyMoi.Text = "Đăng ký mới";
            this.btnDangKyMoi.UseVisualStyleBackColor = false;
            // 
            // btnDuyet
            // 
            this.btnDuyet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuyet.FlatAppearance.BorderSize = 0;
            this.btnDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuyet.ForeColor = System.Drawing.Color.White;
            this.btnDuyet.Location = new System.Drawing.Point(322, 640);
            this.btnDuyet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDuyet.Name = "btnDuyet";
            this.btnDuyet.Size = new System.Drawing.Size(103, 32);
            this.btnDuyet.TabIndex = 11;
            this.btnDuyet.Text = "Duyệt";
            this.btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnTuChoi
            // 
            this.btnTuChoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTuChoi.FlatAppearance.BorderSize = 0;
            this.btnTuChoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTuChoi.ForeColor = System.Drawing.Color.White;
            this.btnTuChoi.Location = new System.Drawing.Point(510, 640);
            this.btnTuChoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Size = new System.Drawing.Size(109, 32);
            this.btnTuChoi.TabIndex = 12;
            this.btnTuChoi.Text = "Từ chối";
            this.btnTuChoi.UseVisualStyleBackColor = false;
            // 
            // btnChuyenLop
            // 
            this.btnChuyenLop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnChuyenLop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenLop.FlatAppearance.BorderSize = 0;
            this.btnChuyenLop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenLop.ForeColor = System.Drawing.Color.White;
            this.btnChuyenLop.Location = new System.Drawing.Point(702, 640);
            this.btnChuyenLop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChuyenLop.Name = "btnChuyenLop";
            this.btnChuyenLop.Size = new System.Drawing.Size(103, 32);
            this.btnChuyenLop.TabIndex = 13;
            this.btnChuyenLop.Text = "Chuyển lớp";
            this.btnChuyenLop.UseVisualStyleBackColor = false;
            // 
            // btnHuyDangKy
            // 
            this.btnHuyDangKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnHuyDangKy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDangKy.FlatAppearance.BorderSize = 0;
            this.btnHuyDangKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDangKy.ForeColor = System.Drawing.Color.White;
            this.btnHuyDangKy.Location = new System.Drawing.Point(865, 640);
            this.btnHuyDangKy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHuyDangKy.Name = "btnHuyDangKy";
            this.btnHuyDangKy.Size = new System.Drawing.Size(110, 32);
            this.btnHuyDangKy.TabIndex = 14;
            this.btnHuyDangKy.Text = "Hủy đăng ký";
            this.btnHuyDangKy.UseVisualStyleBackColor = false;
            // 
            // FrmQuanlytuyensinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1532, 642);
            this.Controls.Add(this.pnlKhung);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmQuanlytuyensinh";
            this.Text = "FrmTuyensinh";
            this.Load += new System.EventHandler(this.FrmQuanlytuyensinh_Load);
            this.pnlKhung.ResumeLayout(false);
            this.pnlKhung.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlKhung;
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