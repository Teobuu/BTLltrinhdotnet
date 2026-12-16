namespace BTL_NET.form
{
    partial class FrmLophoc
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
        /// Giao diện chuẩn hóa tên control đồng bộ toàn nhóm, kích thước 1745 x 627,
        /// lọc kết hợp Từ khóa + Khóa học (FK MaKhoa) + Giảng viên (FK MaNV),
        /// khóa cứng nhóm Trạng thái lớp (tự động tính theo Ngày bắt đầu và Ngày kết thúc).
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTaTieuDe = new System.Windows.Forms.Label();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new FontAwesome.Sharp.IconButton();
            this.lblLocKhoa = new System.Windows.Forms.Label();
            this.cboLocKhoa = new System.Windows.Forms.ComboBox();
            this.lblLocGiangVien = new System.Windows.Forms.Label();
            this.cboLocGiangVien = new System.Windows.Forms.ComboBox();
            this.btnLoc = new FontAwesome.Sharp.IconButton();
            this.btnLamMoi = new FontAwesome.Sharp.IconButton();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.btnInTKB = new FontAwesome.Sharp.IconButton();
            this.dgvLopHoc = new System.Windows.Forms.DataGridView();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaLop = new System.Windows.Forms.Label();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.lblTenLop = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.lblKhoaHoc = new System.Windows.Forms.Label();
            this.cboKhoaHoc = new System.Windows.Forms.ComboBox();
            this.lblGiangVien = new System.Windows.Forms.Label();
            this.cboGiangVien = new System.Windows.Forms.ComboBox();
            this.lblHocPhi = new System.Windows.Forms.Label();
            this.txtHocPhi = new System.Windows.Forms.TextBox();
            this.lblDonViHP = new System.Windows.Forms.Label();
            this.grpTrangThai = new System.Windows.Forms.GroupBox();
            this.rdoDangTuyenSinh = new System.Windows.Forms.RadioButton();
            this.rdoDangDienRa = new System.Windows.Forms.RadioButton();
            this.rdoDaKetThuc = new System.Windows.Forms.RadioButton();
            this.lblNgayBatDau = new System.Windows.Forms.Label();
            this.mskNgayBatDau = new System.Windows.Forms.MaskedTextBox();
            this.lblNgayKetThuc = new System.Windows.Forms.Label();
            this.mskNgayKetThuc = new System.Windows.Forms.MaskedTextBox();
            this.lblSiSoToiDa = new System.Windows.Forms.Label();
            this.numSiSoToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblSiSoHienTai = new System.Windows.Forms.Label();
            this.txtSiSoHienTai = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnThem = new FontAwesome.Sharp.IconButton();
            this.btnSua = new FontAwesome.Sharp.IconButton();
            this.btnLuu = new FontAwesome.Sharp.IconButton();
            this.btnBoQua = new FontAwesome.Sharp.IconButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).BeginInit();
            this.grpThongTin.SuspendLayout();
            this.grpTrangThai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSiSoToiDa)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblTieuDe.Location = new System.Drawing.Point(20, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(242, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Tag = "title";
            this.lblTieuDe.Text = "QUẢN LÝ LỚP HỌC";
            // 
            // lblMoTaTieuDe
            // 
            this.lblMoTaTieuDe.AutoSize = true;
            this.lblMoTaTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMoTaTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblMoTaTieuDe.Location = new System.Drawing.Point(22, 46);
            this.lblMoTaTieuDe.Name = "lblMoTaTieuDe";
            this.lblMoTaTieuDe.Size = new System.Drawing.Size(520, 17);
            this.lblMoTaTieuDe.TabIndex = 1;
            this.lblMoTaTieuDe.Tag = "muted";
            this.lblMoTaTieuDe.Text = "Quản lý danh sách lớp học, giảng viên phụ trách, thời gian đào tạo và trạng thái tuyển sinh";
            // 
            // lblTim
            // 
            this.lblTim.AutoSize = true;
            this.lblTim.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTim.Location = new System.Drawing.Point(20, 84);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(88, 17);
            this.lblTim.TabIndex = 2;
            this.lblTim.Text = "Mã / Tên lớp:";
            // 
            // txtTim
            // 
            this.txtTim.BackColor = System.Drawing.Color.White;
            this.txtTim.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtTim.Location = new System.Drawing.Point(132, 80);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(210, 24);
            this.txtTim.TabIndex = 3;
            this.toolTip1.SetToolTip(this.txtTim, "Nhập mã lớp (VD: L01) hoặc tên lớp rồi nhấn Enter");
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnTim.IconColor = System.Drawing.Color.White;
            this.btnTim.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTim.IconSize = 18;
            this.btnTim.Location = new System.Drawing.Point(352, 76);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(112, 34);
            this.btnTim.TabIndex = 4;
            this.btnTim.Tag = "accent";
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTim.UseVisualStyleBackColor = false;
            // 
            // lblLocKhoa
            // 
            this.lblLocKhoa.AutoSize = true;
            this.lblLocKhoa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocKhoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblLocKhoa.Location = new System.Drawing.Point(484, 84);
            this.lblLocKhoa.Name = "lblLocKhoa";
            this.lblLocKhoa.Size = new System.Drawing.Size(68, 17);
            this.lblLocKhoa.TabIndex = 5;
            this.lblLocKhoa.Text = "Khóa học:";
            // 
            // cboLocKhoa (Lọc Khóa học - FK MaKhoa)
            // 
            this.cboLocKhoa.BackColor = System.Drawing.Color.White;
            this.cboLocKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocKhoa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocKhoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cboLocKhoa.FormattingEnabled = true;
            this.cboLocKhoa.Location = new System.Drawing.Point(568, 80);
            this.cboLocKhoa.Name = "cboLocKhoa";
            this.cboLocKhoa.Size = new System.Drawing.Size(225, 24);
            this.cboLocKhoa.TabIndex = 6;
            // 
            // lblLocGiangVien
            // 
            this.lblLocGiangVien.AutoSize = true;
            this.lblLocGiangVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLocGiangVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblLocGiangVien.Location = new System.Drawing.Point(812, 84);
            this.lblLocGiangVien.Name = "lblLocGiangVien";
            this.lblLocGiangVien.Size = new System.Drawing.Size(76, 17);
            this.lblLocGiangVien.TabIndex = 7;
            this.lblLocGiangVien.Text = "Giảng viên:";
            // 
            // cboLocGiangVien (Lọc Giảng viên - FK MaNV)
            // 
            this.cboLocGiangVien.BackColor = System.Drawing.Color.White;
            this.cboLocGiangVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocGiangVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLocGiangVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cboLocGiangVien.FormattingEnabled = true;
            this.cboLocGiangVien.Location = new System.Drawing.Point(904, 80);
            this.cboLocGiangVien.Name = "cboLocGiangVien";
            this.cboLocGiangVien.Size = new System.Drawing.Size(215, 24);
            this.cboLocGiangVien.TabIndex = 8;
            // 
            // btnLoc
            // 
            this.btnLoc.BackColor = System.Drawing.Color.White;
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnLoc.FlatAppearance.BorderSize = 1;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLoc.IconChar = FontAwesome.Sharp.IconChar.Filter;
            this.btnLoc.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLoc.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLoc.IconSize = 18;
            this.btnLoc.Location = new System.Drawing.Point(1130, 76);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(90, 34);
            this.btnLoc.TabIndex = 9;
            this.btnLoc.Tag = "outline";
            this.btnLoc.Text = "Lọc";
            this.btnLoc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLoc.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLamMoi.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate;
            this.btnLamMoi.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLamMoi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLamMoi.IconSize = 18;
            this.btnLamMoi.Location = new System.Drawing.Point(1230, 76);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(115, 34);
            this.btnLamMoi.TabIndex = 10;
            this.btnLamMoi.Tag = "outline";
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDanhSach.BackColor = System.Drawing.Color.White;
            this.grpDanhSach.Controls.Add(this.lblTongSo);
            this.grpDanhSach.Controls.Add(this.btnInTKB);
            this.grpDanhSach.Controls.Add(this.dgvLopHoc);
            this.grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.grpDanhSach.Location = new System.Drawing.Point(20, 122);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(930, 487);
            this.grpDanhSach.TabIndex = 11;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "DANH SÁCH LỚP HỌC";
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTongSo.Location = new System.Drawing.Point(16, 30);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(92, 17);
            this.lblTongSo.TabIndex = 0;
            this.lblTongSo.Tag = "muted";
            this.lblTongSo.Text = "Có (0) lớp học";
            // 
            // btnInTKB
            // 
            this.btnInTKB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInTKB.BackColor = System.Drawing.Color.White;
            this.btnInTKB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInTKB.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnInTKB.FlatAppearance.BorderSize = 1;
            this.btnInTKB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInTKB.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInTKB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnInTKB.IconChar = FontAwesome.Sharp.IconChar.FileExport;
            this.btnInTKB.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnInTKB.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnInTKB.IconSize = 18;
            this.btnInTKB.Location = new System.Drawing.Point(734, 22);
            this.btnInTKB.Name = "btnInTKB";
            this.btnInTKB.Size = new System.Drawing.Size(180, 34);
            this.btnInTKB.TabIndex = 1;
            this.btnInTKB.Tag = "outline";
            this.btnInTKB.Text = "In thời khóa biểu";
            this.btnInTKB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInTKB.UseVisualStyleBackColor = false;
            // 
            // dgvLopHoc
            // 
            this.dgvLopHoc.AllowUserToAddRows = false;
            this.dgvLopHoc.AllowUserToDeleteRows = false;
            this.dgvLopHoc.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvLopHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLopHoc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLopHoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvLopHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvLopHoc.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLopHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLopHoc.ColumnHeadersHeight = 40;
            this.dgvLopHoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLopHoc.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLopHoc.EnableHeadersVisualStyles = false;
            this.dgvLopHoc.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.dgvLopHoc.Location = new System.Drawing.Point(16, 64);
            this.dgvLopHoc.MultiSelect = false;
            this.dgvLopHoc.Name = "dgvLopHoc";
            this.dgvLopHoc.ReadOnly = true;
            this.dgvLopHoc.RowHeadersVisible = false;
            this.dgvLopHoc.RowTemplate.Height = 36;
            this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLopHoc.Size = new System.Drawing.Size(898, 407);
            this.dgvLopHoc.TabIndex = 2;
            // 
            // grpThongTin
            // 
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            this.grpThongTin.Controls.Add(this.lblMaLop);
            this.grpThongTin.Controls.Add(this.txtMaLop);
            this.grpThongTin.Controls.Add(this.lblTenLop);
            this.grpThongTin.Controls.Add(this.txtTenLop);
            this.grpThongTin.Controls.Add(this.lblKhoaHoc);
            this.grpThongTin.Controls.Add(this.cboKhoaHoc);
            this.grpThongTin.Controls.Add(this.lblGiangVien);
            this.grpThongTin.Controls.Add(this.cboGiangVien);
            this.grpThongTin.Controls.Add(this.lblHocPhi);
            this.grpThongTin.Controls.Add(this.txtHocPhi);
            this.grpThongTin.Controls.Add(this.lblDonViHP);
            this.grpThongTin.Controls.Add(this.grpTrangThai);
            this.grpThongTin.Controls.Add(this.lblNgayBatDau);
            this.grpThongTin.Controls.Add(this.mskNgayBatDau);
            this.grpThongTin.Controls.Add(this.lblNgayKetThuc);
            this.grpThongTin.Controls.Add(this.mskNgayKetThuc);
            this.grpThongTin.Controls.Add(this.lblSiSoToiDa);
            this.grpThongTin.Controls.Add(this.numSiSoToiDa);
            this.grpThongTin.Controls.Add(this.lblSiSoHienTai);
            this.grpThongTin.Controls.Add(this.txtSiSoHienTai);
            this.grpThongTin.Controls.Add(this.lblGhiChu);
            this.grpThongTin.Controls.Add(this.txtGhiChu);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnLuu);
            this.grpThongTin.Controls.Add(this.btnBoQua);
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.grpThongTin.Location = new System.Drawing.Point(966, 122);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(759, 487);
            this.grpThongTin.TabIndex = 12;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "THÔNG TIN LỚP HỌC";
            // 
            // lblMaLop
            // 
            this.lblMaLop.AutoSize = true;
            this.lblMaLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblMaLop.Location = new System.Drawing.Point(18, 40);
            this.lblMaLop.Name = "lblMaLop";
            this.lblMaLop.Size = new System.Drawing.Size(79, 17);
            this.lblMaLop.TabIndex = 20;
            this.lblMaLop.Text = "Mã lớp học:";
            // 
            // txtMaLop (Chỉ đọc - sinh tự động)
            // 
            this.txtMaLop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.txtMaLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtMaLop.Location = new System.Drawing.Point(135, 36);
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.ReadOnly = true;
            this.txtMaLop.Size = new System.Drawing.Size(225, 24);
            this.txtMaLop.TabIndex = 0;
            this.txtMaLop.TabStop = false;
            // 
            // lblTenLop
            // 
            this.lblTenLop.AutoSize = true;
            this.lblTenLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTenLop.Location = new System.Drawing.Point(18, 82);
            this.lblTenLop.Name = "lblTenLop";
            this.lblTenLop.Size = new System.Drawing.Size(83, 17);
            this.lblTenLop.TabIndex = 21;
            this.lblTenLop.Text = "Tên lớp học:";
            // 
            // txtTenLop
            // 
            this.txtTenLop.BackColor = System.Drawing.Color.White;
            this.txtTenLop.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenLop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtTenLop.Location = new System.Drawing.Point(135, 78);
            this.txtTenLop.MaxLength = 100;
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(225, 24);
            this.txtTenLop.TabIndex = 1;
            // 
            // lblKhoaHoc
            // 
            this.lblKhoaHoc.AutoSize = true;
            this.lblKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhoaHoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblKhoaHoc.Location = new System.Drawing.Point(18, 124);
            this.lblKhoaHoc.Name = "lblKhoaHoc";
            this.lblKhoaHoc.Size = new System.Drawing.Size(68, 17);
            this.lblKhoaHoc.TabIndex = 22;
            this.lblKhoaHoc.Text = "Khóa học:";
            // 
            // cboKhoaHoc
            // 
            this.cboKhoaHoc.BackColor = System.Drawing.Color.White;
            this.cboKhoaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboKhoaHoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cboKhoaHoc.FormattingEnabled = true;
            this.cboKhoaHoc.Location = new System.Drawing.Point(135, 120);
            this.cboKhoaHoc.Name = "cboKhoaHoc";
            this.cboKhoaHoc.Size = new System.Drawing.Size(225, 24);
            this.cboKhoaHoc.TabIndex = 2;
            // 
            // lblGiangVien
            // 
            this.lblGiangVien.AutoSize = true;
            this.lblGiangVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiangVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGiangVien.Location = new System.Drawing.Point(18, 166);
            this.lblGiangVien.Name = "lblGiangVien";
            this.lblGiangVien.Size = new System.Drawing.Size(76, 17);
            this.lblGiangVien.TabIndex = 23;
            this.lblGiangVien.Text = "Giảng viên:";
            // 
            // cboGiangVien
            // 
            this.cboGiangVien.BackColor = System.Drawing.Color.White;
            this.cboGiangVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGiangVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboGiangVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cboGiangVien.FormattingEnabled = true;
            this.cboGiangVien.Location = new System.Drawing.Point(135, 162);
            this.cboGiangVien.Name = "cboGiangVien";
            this.cboGiangVien.Size = new System.Drawing.Size(225, 24);
            this.cboGiangVien.TabIndex = 3;
            // 
            // lblHocPhi
            // 
            this.lblHocPhi.AutoSize = true;
            this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblHocPhi.Location = new System.Drawing.Point(18, 208);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Size = new System.Drawing.Size(84, 17);
            this.lblHocPhi.TabIndex = 24;
            this.lblHocPhi.Text = "Mức học phí:";
            // 
            // txtHocPhi (Chỉ đọc - lấy từ MUC_HOC_PHI)
            // 
            this.txtHocPhi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.txtHocPhi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHocPhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtHocPhi.Location = new System.Drawing.Point(135, 204);
            this.txtHocPhi.Name = "txtHocPhi";
            this.txtHocPhi.ReadOnly = true;
            this.txtHocPhi.Size = new System.Drawing.Size(168, 24);
            this.txtHocPhi.TabIndex = 4;
            this.txtHocPhi.TabStop = false;
            // 
            // lblDonViHP
            // 
            this.lblDonViHP.AutoSize = true;
            this.lblDonViHP.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDonViHP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDonViHP.Location = new System.Drawing.Point(310, 208);
            this.lblDonViHP.Name = "lblDonViHP";
            this.lblDonViHP.Size = new System.Drawing.Size(44, 17);
            this.lblDonViHP.TabIndex = 25;
            this.lblDonViHP.Tag = "muted";
            this.lblDonViHP.Text = "(VNĐ)";
            // 
            // grpTrangThai (Khóa cứng - tự động theo Ngày bắt đầu & Ngày kết thúc)
            // 
            this.grpTrangThai.BackColor = System.Drawing.Color.White;
            this.grpTrangThai.Controls.Add(this.rdoDangTuyenSinh);
            this.grpTrangThai.Controls.Add(this.rdoDangDienRa);
            this.grpTrangThai.Controls.Add(this.rdoDaKetThuc);
            this.grpTrangThai.Enabled = false;
            this.grpTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.grpTrangThai.Location = new System.Drawing.Point(18, 250);
            this.grpTrangThai.Name = "grpTrangThai";
            this.grpTrangThai.Size = new System.Drawing.Size(342, 146);
            this.grpTrangThai.TabIndex = 5;
            this.grpTrangThai.TabStop = false;
            this.grpTrangThai.Tag = "sub";
            this.grpTrangThai.Text = "Trạng thái lớp (tự động theo ngày)";
            // 
            // rdoDangTuyenSinh
            // 
            this.rdoDangTuyenSinh.AutoSize = true;
            this.rdoDangTuyenSinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoDangTuyenSinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdoDangTuyenSinh.Location = new System.Drawing.Point(18, 30);
            this.rdoDangTuyenSinh.Name = "rdoDangTuyenSinh";
            this.rdoDangTuyenSinh.Size = new System.Drawing.Size(124, 21);
            this.rdoDangTuyenSinh.TabIndex = 0;
            this.rdoDangTuyenSinh.TabStop = true;
            this.rdoDangTuyenSinh.Text = "Đang tuyển sinh";
            this.rdoDangTuyenSinh.UseVisualStyleBackColor = true;
            // 
            // rdoDangDienRa
            // 
            this.rdoDangDienRa.AutoSize = true;
            this.rdoDangDienRa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoDangDienRa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdoDangDienRa.Location = new System.Drawing.Point(18, 66);
            this.rdoDangDienRa.Name = "rdoDangDienRa";
            this.rdoDangDienRa.Size = new System.Drawing.Size(106, 21);
            this.rdoDangDienRa.TabIndex = 1;
            this.rdoDangDienRa.TabStop = true;
            this.rdoDangDienRa.Text = "Đang diễn ra";
            this.rdoDangDienRa.UseVisualStyleBackColor = true;
            // 
            // rdoDaKetThuc
            // 
            this.rdoDaKetThuc.AutoSize = true;
            this.rdoDaKetThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoDaKetThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.rdoDaKetThuc.Location = new System.Drawing.Point(18, 102);
            this.rdoDaKetThuc.Name = "rdoDaKetThuc";
            this.rdoDaKetThuc.Size = new System.Drawing.Size(95, 21);
            this.rdoDaKetThuc.TabIndex = 2;
            this.rdoDaKetThuc.TabStop = true;
            this.rdoDaKetThuc.Text = "Đã kết thúc";
            this.rdoDaKetThuc.UseVisualStyleBackColor = true;
            // 
            // lblNgayBatDau
            // 
            this.lblNgayBatDau.AutoSize = true;
            this.lblNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayBatDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNgayBatDau.Location = new System.Drawing.Point(384, 40);
            this.lblNgayBatDau.Name = "lblNgayBatDau";
            this.lblNgayBatDau.Size = new System.Drawing.Size(93, 17);
            this.lblNgayBatDau.TabIndex = 26;
            this.lblNgayBatDau.Text = "Ngày bắt đầu:";
            // 
            // mskNgayBatDau
            // 
            this.mskNgayBatDau.BackColor = System.Drawing.Color.White;
            this.mskNgayBatDau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.mskNgayBatDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.mskNgayBatDau.Location = new System.Drawing.Point(516, 36);
            this.mskNgayBatDau.Mask = "00/00/0000";
            this.mskNgayBatDau.Name = "mskNgayBatDau";
            this.mskNgayBatDau.Size = new System.Drawing.Size(222, 24);
            this.mskNgayBatDau.TabIndex = 6;
            this.mskNgayBatDau.ValidatingType = typeof(System.DateTime);
            // 
            // lblNgayKetThuc
            // 
            this.lblNgayKetThuc.AutoSize = true;
            this.lblNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNgayKetThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNgayKetThuc.Location = new System.Drawing.Point(384, 82);
            this.lblNgayKetThuc.Name = "lblNgayKetThuc";
            this.lblNgayKetThuc.Size = new System.Drawing.Size(93, 17);
            this.lblNgayKetThuc.TabIndex = 27;
            this.lblNgayKetThuc.Text = "Ngày kết thúc:";
            // 
            // mskNgayKetThuc
            // 
            this.mskNgayKetThuc.BackColor = System.Drawing.Color.White;
            this.mskNgayKetThuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.mskNgayKetThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.mskNgayKetThuc.Location = new System.Drawing.Point(516, 78);
            this.mskNgayKetThuc.Mask = "00/00/0000";
            this.mskNgayKetThuc.Name = "mskNgayKetThuc";
            this.mskNgayKetThuc.Size = new System.Drawing.Size(222, 24);
            this.mskNgayKetThuc.TabIndex = 7;
            this.mskNgayKetThuc.ValidatingType = typeof(System.DateTime);
            // 
            // lblSiSoToiDa
            // 
            this.lblSiSoToiDa.AutoSize = true;
            this.lblSiSoToiDa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSiSoToiDa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSiSoToiDa.Location = new System.Drawing.Point(384, 124);
            this.lblSiSoToiDa.Name = "lblSiSoToiDa";
            this.lblSiSoToiDa.Size = new System.Drawing.Size(80, 17);
            this.lblSiSoToiDa.TabIndex = 28;
            this.lblSiSoToiDa.Text = "Sĩ số tối đa:";
            // 
            // numSiSoToiDa
            // 
            this.numSiSoToiDa.BackColor = System.Drawing.Color.White;
            this.numSiSoToiDa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSiSoToiDa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numSiSoToiDa.Location = new System.Drawing.Point(516, 120);
            this.numSiSoToiDa.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numSiSoToiDa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSiSoToiDa.Name = "numSiSoToiDa";
            this.numSiSoToiDa.Size = new System.Drawing.Size(222, 24);
            this.numSiSoToiDa.TabIndex = 8;
            this.numSiSoToiDa.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblSiSoHienTai
            // 
            this.lblSiSoHienTai.AutoSize = true;
            this.lblSiSoHienTai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSiSoHienTai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSiSoHienTai.Location = new System.Drawing.Point(384, 166);
            this.lblSiSoHienTai.Name = "lblSiSoHienTai";
            this.lblSiSoHienTai.Size = new System.Drawing.Size(89, 17);
            this.lblSiSoHienTai.TabIndex = 29;
            this.lblSiSoHienTai.Text = "Sĩ số hiện tại:";
            // 
            // txtSiSoHienTai (Chỉ đọc - không được sửa tay)
            // 
            this.txtSiSoHienTai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.txtSiSoHienTai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSiSoHienTai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSiSoHienTai.Location = new System.Drawing.Point(516, 162);
            this.txtSiSoHienTai.Name = "txtSiSoHienTai";
            this.txtSiSoHienTai.ReadOnly = true;
            this.txtSiSoHienTai.Size = new System.Drawing.Size(222, 24);
            this.txtSiSoHienTai.TabIndex = 9;
            this.txtSiSoHienTai.TabStop = false;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblGhiChu.Location = new System.Drawing.Point(384, 208);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(56, 17);
            this.lblGhiChu.TabIndex = 30;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.BackColor = System.Drawing.Color.White;
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtGhiChu.Location = new System.Drawing.Point(516, 204);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(222, 192);
            this.txtGhiChu.TabIndex = 10;
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.btnThem.IconColor = System.Drawing.Color.White;
            this.btnThem.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnThem.IconSize = 18;
            this.btnThem.Location = new System.Drawing.Point(18, 425);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(130, 42);
            this.btnThem.TabIndex = 11;
            this.btnThem.Tag = "primary";
            this.btnThem.Text = "Thêm";
            this.btnThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.IconChar = FontAwesome.Sharp.IconChar.Edit;
            this.btnSua.IconColor = System.Drawing.Color.White;
            this.btnSua.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSua.IconSize = 18;
            this.btnSua.Location = new System.Drawing.Point(160, 425);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(130, 42);
            this.btnSua.TabIndex = 12;
            this.btnSua.Tag = "accent";
            this.btnSua.Text = "Sửa";
            this.btnSua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnLuu.IconColor = System.Drawing.Color.White;
            this.btnLuu.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLuu.IconSize = 18;
            this.btnLuu.Location = new System.Drawing.Point(466, 425);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 42);
            this.btnLuu.TabIndex = 13;
            this.btnLuu.Tag = "primary";
            this.btnLuu.Text = "Lưu";
            this.btnLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnBoQua
            // 
            this.btnBoQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBoQua.BackColor = System.Drawing.Color.White;
            this.btnBoQua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoQua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnBoQua.FlatAppearance.BorderSize = 1;
            this.btnBoQua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoQua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBoQua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnBoQua.IconChar = FontAwesome.Sharp.IconChar.X;
            this.btnBoQua.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnBoQua.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBoQua.IconSize = 18;
            this.btnBoQua.Location = new System.Drawing.Point(608, 425);
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Size = new System.Drawing.Size(130, 42);
            this.btnBoQua.TabIndex = 14;
            this.btnBoQua.Tag = "outline";
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBoQua.UseVisualStyleBackColor = false;
            // 
            // FrmLophoc
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1200, 600);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1745, 627);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnLoc);
            this.Controls.Add(this.cboLocGiangVien);
            this.Controls.Add(this.lblLocGiangVien);
            this.Controls.Add(this.cboLocKhoa);
            this.Controls.Add(this.lblLocKhoa);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.lblMoTaTieuDe);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.grpThongTin);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.Name = "FrmLophoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý lớp học";
            this.Load += new System.EventHandler(this.FrmLophoc_Load);
            this.grpDanhSach.ResumeLayout(false);
            this.grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHoc)).EndInit();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpTrangThai.ResumeLayout(false);
            this.grpTrangThai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSiSoToiDa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTaTieuDe;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private FontAwesome.Sharp.IconButton btnTim;
        private System.Windows.Forms.Label lblLocKhoa;
        private System.Windows.Forms.ComboBox cboLocKhoa;
        private System.Windows.Forms.Label lblLocGiangVien;
        private System.Windows.Forms.ComboBox cboLocGiangVien;
        private FontAwesome.Sharp.IconButton btnLoc;
        private FontAwesome.Sharp.IconButton btnLamMoi;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.Label lblTongSo;
        private FontAwesome.Sharp.IconButton btnInTKB;
        private System.Windows.Forms.DataGridView dgvLopHoc;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaLop;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.Label lblTenLop;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label lblKhoaHoc;
        private System.Windows.Forms.ComboBox cboKhoaHoc;
        private System.Windows.Forms.Label lblGiangVien;
        private System.Windows.Forms.ComboBox cboGiangVien;
        private System.Windows.Forms.Label lblHocPhi;
        private System.Windows.Forms.TextBox txtHocPhi;
        private System.Windows.Forms.Label lblDonViHP;
        private System.Windows.Forms.GroupBox grpTrangThai;
        private System.Windows.Forms.RadioButton rdoDangTuyenSinh;
        private System.Windows.Forms.RadioButton rdoDangDienRa;
        private System.Windows.Forms.RadioButton rdoDaKetThuc;
        private System.Windows.Forms.Label lblNgayBatDau;
        private System.Windows.Forms.MaskedTextBox mskNgayBatDau;
        private System.Windows.Forms.Label lblNgayKetThuc;
        private System.Windows.Forms.MaskedTextBox mskNgayKetThuc;
        private System.Windows.Forms.Label lblSiSoToiDa;
        private System.Windows.Forms.NumericUpDown numSiSoToiDa;
        private System.Windows.Forms.Label lblSiSoHienTai;
        private System.Windows.Forms.TextBox txtSiSoHienTai;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private FontAwesome.Sharp.IconButton btnThem;
        private FontAwesome.Sharp.IconButton btnSua;
        private FontAwesome.Sharp.IconButton btnLuu;
        private FontAwesome.Sharp.IconButton btnBoQua;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
