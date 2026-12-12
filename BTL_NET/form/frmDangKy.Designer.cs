namespace BTL_Net.Forms

{
    partial class frmDangKy
    {
        /// <summary>Biến cần thiết cho Designer.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Giải phóng tài nguyên đang dùng.</summary>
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
        /// Dựng giao diện frmDangKy theo mockup của nhóm.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlKhung = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();

            // Bộ lọc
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

            // Lưới danh sách đăng ký
            this.dgvDangKy = new System.Windows.Forms.DataGridView();

            // Khung chi tiết dòng đang chọn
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

            // Hàng nút nghiệp vụ
            this.btnDangKyMoi = new System.Windows.Forms.Button();
            this.btnDuyet = new System.Windows.Forms.Button();
            this.btnTuChoi = new System.Windows.Forms.Button();
            this.btnChuyenLop = new System.Windows.Forms.Button();
            this.btnHuyDangKy = new System.Windows.Forms.Button();
            this.lblGhiChu = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).BeginInit();
            this.SuspendLayout();

            //
            // pnlKhung
            //
            this.pnlKhung.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.pnlKhung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhung.Location = new System.Drawing.Point(16, 16);
            this.pnlKhung.Name = "pnlKhung";
            this.pnlKhung.Size = new System.Drawing.Size(1120, 620);
            this.pnlKhung.TabIndex = 0;

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(43, 87, 154);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1118, 44);
            this.pnlHeader.TabIndex = 0;

            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblTieuDe.Text = "frmDangKy - Quản lý đăng ký";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // Hàng bộ lọc (y = 58 .. 115)
            //
            this.lblLocLop.AutoSize = true;
            this.lblLocLop.Location = new System.Drawing.Point(18, 58);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.Text = "Lớp";

            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.FormattingEnabled = true;
            this.cboLocLop.Location = new System.Drawing.Point(18, 82);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(180, 28);
            this.cboLocLop.TabIndex = 1;

            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Location = new System.Drawing.Point(212, 58);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Text = "Trạng thái";

            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Location = new System.Drawing.Point(212, 82);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(175, 28);
            this.cboLocTrangThai.TabIndex = 2;

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(401, 58);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Text = "Từ ngày";

            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(401, 82);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.ShowCheckBox = true;
            this.dtpTuNgay.Checked = false;
            this.dtpTuNgay.Size = new System.Drawing.Size(155, 27);
            this.dtpTuNgay.TabIndex = 3;

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(570, 58);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày";

            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(570, 82);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.ShowCheckBox = true;
            this.dtpDenNgay.Checked = false;
            this.dtpDenNgay.Size = new System.Drawing.Size(155, 27);
            this.dtpDenNgay.TabIndex = 4;

            this.lblTim.AutoSize = true;
            this.lblTim.Location = new System.Drawing.Point(739, 58);
            this.lblTim.Name = "lblTim";
            this.lblTim.Text = "Tìm (Mã ĐK / Học viên / SĐT)";

            this.txtTim.Location = new System.Drawing.Point(739, 82);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(255, 27);
            this.txtTim.TabIndex = 5;

            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Location = new System.Drawing.Point(1008, 78);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(92, 34);
            this.btnLoc.TabIndex = 6;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = false;

            //
            // dgvDangKy
            //
            this.dgvDangKy.AllowUserToAddRows = false;
            this.dgvDangKy.AllowUserToDeleteRows = false;
            this.dgvDangKy.AllowUserToResizeRows = false;
            this.dgvDangKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDangKy.BackgroundColor = System.Drawing.Color.White;
            this.dgvDangKy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDangKy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvDangKy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvDangKy.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            this.dgvDangKy.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvDangKy.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.dgvDangKy.ColumnHeadersHeight = 34;
            this.dgvDangKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDangKy.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.dgvDangKy.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 228, 247);
            this.dgvDangKy.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(27, 27, 27);
            this.dgvDangKy.EnableHeadersVisualStyles = false;
            this.dgvDangKy.GridColor = System.Drawing.Color.FromArgb(180, 185, 192);
            this.dgvDangKy.Location = new System.Drawing.Point(18, 126);
            this.dgvDangKy.MultiSelect = false;
            this.dgvDangKy.Name = "dgvDangKy";
            this.dgvDangKy.RowHeadersVisible = false;
            this.dgvDangKy.RowTemplate.Height = 30;
            this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDangKy.Size = new System.Drawing.Size(1082, 260);
            this.dgvDangKy.TabIndex = 7;

            //
            // grpChiTiet
            //
            this.grpChiTiet.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.grpChiTiet.Location = new System.Drawing.Point(18, 400);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(1082, 108);
            this.grpChiTiet.TabIndex = 8;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết dòng đang chọn";

            this.lblNhanHocVien.AutoSize = true;
            this.lblNhanHocVien.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanHocVien.Location = new System.Drawing.Point(16, 28);
            this.lblNhanHocVien.Name = "lblNhanHocVien";
            this.lblNhanHocVien.Text = "Học viên";

            this.lblHocVien.AutoSize = true;
            this.lblHocVien.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHocVien.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblHocVien.Location = new System.Drawing.Point(16, 54);
            this.lblHocVien.Name = "lblHocVien";
            this.lblHocVien.Text = "---";

            this.lblNhanLop.AutoSize = true;
            this.lblNhanLop.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanLop.Location = new System.Drawing.Point(215, 28);
            this.lblNhanLop.Name = "lblNhanLop";
            this.lblNhanLop.Text = "Lớp";

            this.lblLop.AutoSize = true;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLop.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblLop.Location = new System.Drawing.Point(215, 54);
            this.lblLop.Name = "lblLop";
            this.lblLop.Text = "---";

            this.lblNhanSiSo.AutoSize = true;
            this.lblNhanSiSo.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanSiSo.Location = new System.Drawing.Point(415, 28);
            this.lblNhanSiSo.Name = "lblNhanSiSo";
            this.lblNhanSiSo.Text = "Sĩ số";

            this.lblSiSo.AutoSize = true;
            this.lblSiSo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSiSo.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSiSo.Location = new System.Drawing.Point(415, 54);
            this.lblSiSo.Name = "lblSiSo";
            this.lblSiSo.Text = "0/0";

            this.prgSiSo.Location = new System.Drawing.Point(490, 56);
            this.prgSiSo.Name = "prgSiSo";
            this.prgSiSo.Size = new System.Drawing.Size(150, 18);
            this.prgSiSo.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            this.lblNhanHocPhi.AutoSize = true;
            this.lblNhanHocPhi.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanHocPhi.Location = new System.Drawing.Point(668, 28);
            this.lblNhanHocPhi.Name = "lblNhanHocPhi";
            this.lblNhanHocPhi.Text = "Học phí";

            this.lblHocPhi.AutoSize = true;
            this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHocPhi.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblHocPhi.Location = new System.Drawing.Point(668, 54);
            this.lblHocPhi.Name = "lblHocPhi";
            this.lblHocPhi.Text = "0";

            this.lblNhanLyDo.AutoSize = true;
            this.lblNhanLyDo.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblNhanLyDo.Location = new System.Drawing.Point(820, 28);
            this.lblNhanLyDo.Name = "lblNhanLyDo";
            this.lblNhanLyDo.Text = "Lý do từ chối";

            this.txtLyDoTuChoi.Location = new System.Drawing.Point(820, 52);
            this.txtLyDoTuChoi.MaxLength = 255;
            this.txtLyDoTuChoi.Name = "txtLyDoTuChoi";
            this.txtLyDoTuChoi.Size = new System.Drawing.Size(244, 27);
            this.txtLyDoTuChoi.TabIndex = 9;

            //
            // Hàng nút nghiệp vụ (y = 522)
            //
            this.btnDangKyMoi.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnDangKyMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangKyMoi.FlatAppearance.BorderSize = 0;
            this.btnDangKyMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangKyMoi.ForeColor = System.Drawing.Color.White;
            this.btnDangKyMoi.Location = new System.Drawing.Point(18, 522);
            this.btnDangKyMoi.Name = "btnDangKyMoi";
            this.btnDangKyMoi.Size = new System.Drawing.Size(128, 40);
            this.btnDangKyMoi.TabIndex = 10;
            this.btnDangKyMoi.Text = "Đăng ký mới";
            this.btnDangKyMoi.UseVisualStyleBackColor = false;

            this.btnDuyet.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuyet.FlatAppearance.BorderSize = 0;
            this.btnDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuyet.ForeColor = System.Drawing.Color.White;
            this.btnDuyet.Location = new System.Drawing.Point(156, 522);
            this.btnDuyet.Name = "btnDuyet";
            this.btnDuyet.Size = new System.Drawing.Size(96, 40);
            this.btnDuyet.TabIndex = 11;
            this.btnDuyet.Text = "Duyệt";
            this.btnDuyet.UseVisualStyleBackColor = false;

            this.btnTuChoi.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.btnTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTuChoi.FlatAppearance.BorderSize = 0;
            this.btnTuChoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTuChoi.ForeColor = System.Drawing.Color.White;
            this.btnTuChoi.Location = new System.Drawing.Point(262, 522);
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Size = new System.Drawing.Size(96, 40);
            this.btnTuChoi.TabIndex = 12;
            this.btnTuChoi.Text = "Từ chối";
            this.btnTuChoi.UseVisualStyleBackColor = false;

            this.btnChuyenLop.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnChuyenLop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenLop.FlatAppearance.BorderSize = 0;
            this.btnChuyenLop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenLop.ForeColor = System.Drawing.Color.White;
            this.btnChuyenLop.Location = new System.Drawing.Point(368, 522);
            this.btnChuyenLop.Name = "btnChuyenLop";
            this.btnChuyenLop.Size = new System.Drawing.Size(116, 40);
            this.btnChuyenLop.TabIndex = 13;
            this.btnChuyenLop.Text = "Chuyển lớp";
            this.btnChuyenLop.UseVisualStyleBackColor = false;

            this.btnHuyDangKy.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnHuyDangKy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDangKy.FlatAppearance.BorderSize = 0;
            this.btnHuyDangKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDangKy.ForeColor = System.Drawing.Color.White;
            this.btnHuyDangKy.Location = new System.Drawing.Point(494, 522);
            this.btnHuyDangKy.Name = "btnHuyDangKy";
            this.btnHuyDangKy.Size = new System.Drawing.Size(124, 40);
            this.btnHuyDangKy.TabIndex = 14;
            this.btnHuyDangKy.Text = "Hủy đăng ký";
            this.btnHuyDangKy.UseVisualStyleBackColor = false;

            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGhiChu.Location = new System.Drawing.Point(18, 576);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Text = "Nút bật/tắt theo trạng thái: Duyệt/Từ chối chỉ khi Chờ duyệt; Chuyển lớp/Hủy chỉ khi Đã duyệt hoặc Đã đóng học phí. Đăng ký mới, Chuyển lớp, Hủy mở hộp thoại nhỏ.";

            //
            // frmDangKy
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1745, 627);
            this.BackColor = System.Drawing.Color.FromArgb(223, 229, 236);
            this.ClientSize = new System.Drawing.Size(1745, 627);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmDangKy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý đăng ký - Duyệt - Chuyển lớp - Hủy";

            // Add controls
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlKhung.Controls.Add(this.pnlHeader);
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
            this.pnlKhung.Controls.Add(this.dgvDangKy);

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
            this.pnlKhung.Controls.Add(this.grpChiTiet);

            this.pnlKhung.Controls.Add(this.btnDangKyMoi);
            this.pnlKhung.Controls.Add(this.btnDuyet);
            this.pnlKhung.Controls.Add(this.btnTuChoi);
            this.pnlKhung.Controls.Add(this.btnChuyenLop);
            this.pnlKhung.Controls.Add(this.btnHuyDangKy);
            this.pnlKhung.Controls.Add(this.lblGhiChu);

            this.Controls.Add(this.pnlKhung);

            // Sự kiện
            this.Load += new System.EventHandler(this.frmDangKy_Load);
            this.Resize += new System.EventHandler(this.frmDangKy_Resize);
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            this.txtTim.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTim_KeyDown);
            this.cboLocLop.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);
            this.dgvDangKy.SelectionChanged += new System.EventHandler(this.dgvDangKy_SelectionChanged);
            this.dgvDangKy.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDangKy_CurrentCellDirtyStateChanged);
            this.btnDangKyMoi.Click += new System.EventHandler(this.btnDangKyMoi_Click);
            this.btnDuyet.Click += new System.EventHandler(this.btnDuyet_Click);
            this.btnTuChoi.Click += new System.EventHandler(this.btnTuChoi_Click);
            this.btnChuyenLop.Click += new System.EventHandler(this.btnChuyenLop_Click);
            this.btnHuyDangKy.Click += new System.EventHandler(this.btnHuyDangKy_Click);

            ((System.ComponentModel.ISupportInitialize)(this.dgvDangKy)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKhung;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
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
        private System.Windows.Forms.Label lblGhiChu;
    }
}
