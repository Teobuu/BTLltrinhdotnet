namespace BTL_NET.form.Ke_toan
{
    partial class FrmMuchocphi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.Windows.Forms.Label label7;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTimkiem = new System.Windows.Forms.TextBox();
            this.chkDangapdung = new System.Windows.Forms.CheckBox();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.grpDanhsach = new System.Windows.Forms.GroupBox();
            this.dgridMuchocphi = new System.Windows.Forms.DataGridView();
            this.cboThongtinHP = new System.Windows.Forms.GroupBox();
            this.cboKhoahoc = new System.Windows.Forms.ComboBox();
            this.mskNgayhethan = new System.Windows.Forms.MaskedTextBox();
            this.nudSotien = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnBoqua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.mskNgayapdung = new System.Windows.Forms.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMahocphi = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            //this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.grpDanhsach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridMuchocphi)).BeginInit();
            this.cboThongtinHP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSotien)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txtTimkiem);
            this.panel1.Controls.Add(this.chkDangapdung);
            this.panel1.Controls.Add(this.btnLammoi);
            this.panel1.Controls.Add(this.label11);
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(12, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1891, 59);
            this.panel1.TabIndex = 53;
            // 
            // txtTimkiem
            // 
            this.txtTimkiem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimkiem.Location = new System.Drawing.Point(139, 18);
            this.txtTimkiem.Name = "txtTimkiem";
            this.txtTimkiem.Size = new System.Drawing.Size(218, 31);
            this.txtTimkiem.TabIndex = 68;
            this.txtTimkiem.TextChanged += new System.EventHandler(this.txtTimkiem_TextChanged);
            // 
            // chkDangapdung
            // 
            this.chkDangapdung.AutoSize = true;
            this.chkDangapdung.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDangapdung.Location = new System.Drawing.Point(584, 22);
            this.chkDangapdung.Name = "chkDangapdung";
            this.chkDangapdung.Size = new System.Drawing.Size(255, 29);
            this.chkDangapdung.TabIndex = 23;
            this.chkDangapdung.Text = "Chỉ hiện mức đang áp dụng";
            this.chkDangapdung.UseVisualStyleBackColor = true;
            this.chkDangapdung.CheckedChanged += new System.EventHandler(this.chkDangapdung_CheckedChanged);
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.Color.DarkOrange;
            this.btnLammoi.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.ForeColor = System.Drawing.Color.White;
            this.btnLammoi.Location = new System.Drawing.Point(1052, 11);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(101, 42);
            this.btnLammoi.TabIndex = 50;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(22, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(83, 23);
            this.label11.TabIndex = 43;
            this.label11.Text = "Tìm kiếm:";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(6, 9);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(394, 45);
            this.lblHeaderTitle.TabIndex = 52;
            this.lblHeaderTitle.Text = "QUẢN LÝ MỨC HỌC PHÍ";
            // 
            // grpDanhsach
            // 
            this.grpDanhsach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDanhsach.BackColor = System.Drawing.Color.White;
            this.grpDanhsach.Controls.Add(this.dgridMuchocphi);
            this.grpDanhsach.Font = new System.Drawing.Font("Segoe UI Semibold", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhsach.Location = new System.Drawing.Point(12, 123);
            this.grpDanhsach.Name = "grpDanhsach";
            this.grpDanhsach.Size = new System.Drawing.Size(865, 445);
            this.grpDanhsach.TabIndex = 54;
            this.grpDanhsach.TabStop = false;
            this.grpDanhsach.Text = "Danh sách mức học phí";
            // 
            // dgridMuchocphi
            // 
            this.dgridMuchocphi.AllowUserToAddRows = false;
            this.dgridMuchocphi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Semibold", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgridMuchocphi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgridMuchocphi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgridMuchocphi.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgridMuchocphi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgridMuchocphi.Location = new System.Drawing.Point(3, 33);
            this.dgridMuchocphi.Name = "dgridMuchocphi";
            this.dgridMuchocphi.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI Semibold", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgridMuchocphi.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgridMuchocphi.RowHeadersVisible = false;
            this.dgridMuchocphi.RowHeadersWidth = 51;
            this.dgridMuchocphi.RowTemplate.Height = 24;
            this.dgridMuchocphi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgridMuchocphi.Size = new System.Drawing.Size(859, 409);
            this.dgridMuchocphi.TabIndex = 0;
            this.dgridMuchocphi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgridMuchocphi_CellClick);
            // 
            // cboThongtinHP
            // 
            this.cboThongtinHP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboThongtinHP.BackColor = System.Drawing.Color.White;
            this.cboThongtinHP.Controls.Add(this.cboKhoahoc);
            this.cboThongtinHP.Controls.Add(this.mskNgayhethan);
            this.cboThongtinHP.Controls.Add(this.nudSotien);
            this.cboThongtinHP.Controls.Add(this.label9);
            this.cboThongtinHP.Controls.Add(this.btnLuu);
            this.cboThongtinHP.Controls.Add(this.btnSua);
            this.cboThongtinHP.Controls.Add(this.btnXoa);
            this.cboThongtinHP.Controls.Add(this.btnBoqua);
            this.cboThongtinHP.Controls.Add(this.btnThem);
            this.cboThongtinHP.Controls.Add(this.label6);
            this.cboThongtinHP.Controls.Add(this.mskNgayapdung);
            this.cboThongtinHP.Controls.Add(this.label5);
            this.cboThongtinHP.Controls.Add(this.label2);
            this.cboThongtinHP.Controls.Add(this.txtMahocphi);
            this.cboThongtinHP.Controls.Add(this.label10);
            this.cboThongtinHP.Font = new System.Drawing.Font("Segoe UI Semibold", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboThongtinHP.Location = new System.Drawing.Point(883, 123);
            this.cboThongtinHP.Name = "cboThongtinHP";
            this.cboThongtinHP.Size = new System.Drawing.Size(815, 445);
            this.cboThongtinHP.TabIndex = 56;
            this.cboThongtinHP.TabStop = false;
            this.cboThongtinHP.Text = "Thông tin mức học phí";
            // 
            // cboKhoahoc
            // 
            this.cboKhoahoc.BackColor = System.Drawing.Color.White;
            this.cboKhoahoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoahoc.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboKhoahoc.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cboKhoahoc.FormattingEnabled = true;
            this.cboKhoahoc.Location = new System.Drawing.Point(216, 117);
            this.cboKhoahoc.Name = "cboKhoahoc";
            this.cboKhoahoc.Size = new System.Drawing.Size(243, 33);
            this.cboKhoahoc.TabIndex = 66;
            // 
            // mskNgayhethan
            // 
            this.mskNgayhethan.BackColor = System.Drawing.Color.White;
            this.mskNgayhethan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskNgayhethan.Location = new System.Drawing.Point(216, 281);
            this.mskNgayhethan.Mask = "00/00/0000";
            this.mskNgayhethan.Name = "mskNgayhethan";
            this.mskNgayhethan.Size = new System.Drawing.Size(243, 31);
            this.mskNgayhethan.TabIndex = 64;
            this.mskNgayhethan.ValidatingType = typeof(System.DateTime);
            // 
            // nudSotien
            // 
            this.nudSotien.BackColor = System.Drawing.Color.White;
            this.nudSotien.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSotien.Location = new System.Drawing.Point(216, 164);
            this.nudSotien.Name = "nudSotien";
            this.nudSotien.Size = new System.Drawing.Size(243, 31);
            this.nudSotien.TabIndex = 63;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(78, 281);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 25);
            this.label9.TabIndex = 53;
            this.label9.Text = "Ngày hết hạn:";
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.DarkOrange;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(513, 393);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(101, 43);
            this.btnLuu.TabIndex = 46;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnSua.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(190, 393);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(101, 43);
            this.btnSua.TabIndex = 45;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.MistyRose;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(297, 393);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(101, 43);
            this.btnXoa.TabIndex = 44;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnBoqua
            // 
            this.btnBoqua.BackColor = System.Drawing.Color.DarkOrange;
            this.btnBoqua.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoqua.ForeColor = System.Drawing.Color.White;
            this.btnBoqua.Location = new System.Drawing.Point(404, 393);
            this.btnBoqua.Name = "btnBoqua";
            this.btnBoqua.Size = new System.Drawing.Size(101, 43);
            this.btnBoqua.TabIndex = 43;
            this.btnBoqua.Text = "Bỏ qua";
            this.btnBoqua.UseVisualStyleBackColor = false;
            this.btnBoqua.Click += new System.EventHandler(this.btnBoqua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(83, 393);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(101, 43);
            this.btnThem.TabIndex = 39;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(78, 117);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 25);
            this.label6.TabIndex = 40;
            this.label6.Text = "Khóa học:";
            // 
            // mskNgayapdung
            // 
            this.mskNgayapdung.BackColor = System.Drawing.Color.White;
            this.mskNgayapdung.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskNgayapdung.Location = new System.Drawing.Point(216, 219);
            this.mskNgayapdung.Mask = "00/00/0000";
            this.mskNgayapdung.Name = "mskNgayapdung";
            this.mskNgayapdung.Size = new System.Drawing.Size(243, 31);
            this.mskNgayapdung.TabIndex = 37;
            this.mskNgayapdung.ValidatingType = typeof(System.DateTime);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(78, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 25);
            this.label5.TabIndex = 36;
            this.label5.Text = "Ngày áp dụng:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(78, 171);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 25);
            this.label2.TabIndex = 35;
            this.label2.Text = "Số tiền (VNĐ):";
            // 
            // txtMahocphi
            // 
            this.txtMahocphi.BackColor = System.Drawing.Color.White;
            this.txtMahocphi.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMahocphi.Location = new System.Drawing.Point(216, 62);
            this.txtMahocphi.Name = "txtMahocphi";
            this.txtMahocphi.Size = new System.Drawing.Size(243, 31);
            this.txtMahocphi.TabIndex = 7;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(78, 65);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(105, 25);
            this.label10.TabIndex = 6;
            this.label10.Text = "Mã học phí:";
            // 
            // label7
            // 
            //this.label7.AutoSize = true;
            //this.label7.Location = new System.Drawing.Point(29, 87);
            //this.label7.Name = "label7";
            //this.label7.Size = new System.Drawing.Size(86, 23);
            //this.label7.TabIndex = 52;
            //this.label7.Text = "Khóa học:";
            // 
            // FrmMuchocphi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1727, 580);
            this.Controls.Add(this.cboThongtinHP);
            this.Controls.Add(this.grpDanhsach);
            this.Controls.Add(this.lblHeaderTitle);
            this.Controls.Add(this.panel1);
            this.Name = "FrmMuchocphi";
            this.Text = "FrmMuchocphi";
            this.Load += new System.EventHandler(this.FrmMuchocphi_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpDanhsach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgridMuchocphi)).EndInit();
            this.cboThongtinHP.ResumeLayout(false);
            this.cboThongtinHP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSotien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.GroupBox grpDanhsach;
        private System.Windows.Forms.DataGridView dgridMuchocphi;
        private System.Windows.Forms.GroupBox cboThongtinHP;
        private System.Windows.Forms.NumericUpDown nudSotien;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnBoqua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.MaskedTextBox mskNgayapdung;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMahocphi;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.MaskedTextBox mskNgayhethan;
        private System.Windows.Forms.CheckBox chkDangapdung;
        private System.Windows.Forms.ComboBox cboKhoahoc;
        private System.Windows.Forms.TextBox txtTimkiem;
    }
}

