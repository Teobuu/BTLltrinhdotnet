namespace BTL_NET.form
{
    partial class FrmQuanlyvaPhanquyen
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
            this.grpUserForm = new System.Windows.Forms.GroupBox();
            this.rdoKhonghoatdong = new System.Windows.Forms.RadioButton();
            this.rdoHoatdong = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnCapnhat = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cboVaitroloc = new System.Windows.Forms.ComboBox();
            this.lblNewRole = new System.Windows.Forms.Label();
            this.txtTennhanvien = new System.Windows.Forms.TextBox();
            this.lblNewFullName = new System.Windows.Forms.Label();
            this.txtMatkhau = new System.Windows.Forms.TextBox();
            this.lblNewPass = new System.Windows.Forms.Label();
            this.txtTendangnhap = new System.Windows.Forms.TextBox();
            this.lblNewUser = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.DataGridView = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.rdoBikhoa = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboVaitro1 = new System.Windows.Forms.ComboBox();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoqua = new System.Windows.Forms.Button();
            this.grpUserForm.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // grpUserForm
            // 
            this.grpUserForm.AutoSize = true;
            this.grpUserForm.BackColor = System.Drawing.Color.White;
            this.grpUserForm.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.grpUserForm.Controls.Add(this.btnBoqua);
            this.grpUserForm.Controls.Add(this.btnLuu);
            this.grpUserForm.Controls.Add(this.txtMaNV);
            this.grpUserForm.Controls.Add(this.label6);
            this.grpUserForm.Controls.Add(this.cboVaitro1);
            this.grpUserForm.Controls.Add(this.label5);
            this.grpUserForm.Controls.Add(this.rdoBikhoa);
            this.grpUserForm.Controls.Add(this.rdoKhonghoatdong);
            this.grpUserForm.Controls.Add(this.rdoHoatdong);
            this.grpUserForm.Controls.Add(this.label3);
            this.grpUserForm.Controls.Add(this.btnXoa);
            this.grpUserForm.Controls.Add(this.btnCapnhat);
            this.grpUserForm.Controls.Add(this.btnThem);
            this.grpUserForm.Controls.Add(this.txtTennhanvien);
            this.grpUserForm.Controls.Add(this.lblNewFullName);
            this.grpUserForm.Controls.Add(this.txtMatkhau);
            this.grpUserForm.Controls.Add(this.lblNewPass);
            this.grpUserForm.Controls.Add(this.txtTendangnhap);
            this.grpUserForm.Controls.Add(this.lblNewUser);
            this.grpUserForm.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUserForm.Location = new System.Drawing.Point(12, 70);
            this.grpUserForm.Name = "grpUserForm";
            this.grpUserForm.Size = new System.Drawing.Size(1683, 189);
            this.grpUserForm.TabIndex = 3;
            this.grpUserForm.TabStop = false;
            this.grpUserForm.Text = "THÔNG TIN TÀI KHOẢN -- PHÂN VAI TRÒ";
            this.grpUserForm.Enter += new System.EventHandler(this.grpUserForm_Enter);
            // 
            // rdoKhonghoatdong
            // 
            this.rdoKhonghoatdong.AutoSize = true;
            this.rdoKhonghoatdong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoKhonghoatdong.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.rdoKhonghoatdong.Location = new System.Drawing.Point(1025, 112);
            this.rdoKhonghoatdong.Name = "rdoKhonghoatdong";
            this.rdoKhonghoatdong.Size = new System.Drawing.Size(166, 27);
            this.rdoKhonghoatdong.TabIndex = 14;
            this.rdoKhonghoatdong.TabStop = true;
            this.rdoKhonghoatdong.Text = "Không hoạt động";
            this.rdoKhonghoatdong.UseVisualStyleBackColor = true;
            this.rdoKhonghoatdong.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // rdoHoatdong
            // 
            this.rdoHoatdong.AutoSize = true;
            this.rdoHoatdong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoHoatdong.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.rdoHoatdong.Location = new System.Drawing.Point(1025, 50);
            this.rdoHoatdong.Name = "rdoHoatdong";
            this.rdoHoatdong.Size = new System.Drawing.Size(114, 27);
            this.rdoHoatdong.TabIndex = 13;
            this.rdoHoatdong.TabStop = true;
            this.rdoHoatdong.Text = "Hoạt động";
            this.rdoHoatdong.UseVisualStyleBackColor = true;
            this.rdoHoatdong.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(915, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 23);
            this.label3.TabIndex = 12;
            this.label3.Text = "Trạng thái:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.AutoSize = true;
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(1440, 35);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(176, 35);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "🗑️ Xóa tài khoản";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnCapnhat
            // 
            this.btnCapnhat.AutoSize = true;
            this.btnCapnhat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnCapnhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapnhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapnhat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnCapnhat.ForeColor = System.Drawing.Color.White;
            this.btnCapnhat.Location = new System.Drawing.Point(1440, 83);
            this.btnCapnhat.Name = "btnCapnhat";
            this.btnCapnhat.Size = new System.Drawing.Size(157, 35);
            this.btnCapnhat.TabIndex = 9;
            this.btnCapnhat.Text = "✏️ Cập nhật";
            this.btnCapnhat.UseVisualStyleBackColor = false;
            this.btnCapnhat.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // btnThem
            // 
            this.btnThem.AutoSize = true;
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(1257, 36);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(157, 35);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "➕ Tạo tài khoản";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // cboVaitroloc
            // 
            this.cboVaitroloc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboVaitroloc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaitroloc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboVaitroloc.FormattingEnabled = true;
            this.cboVaitroloc.Items.AddRange(new object[] {
            "1 - Admin",
            "2 - Nhân viên tuyển sinh",
            "3 - Kế toán",
            "4 - Giảng viên"});
            this.cboVaitroloc.Location = new System.Drawing.Point(150, 40);
            this.cboVaitroloc.Name = "cboVaitroloc";
            this.cboVaitroloc.Size = new System.Drawing.Size(279, 28);
            this.cboVaitroloc.TabIndex = 7;
            this.cboVaitroloc.SelectedIndexChanged += new System.EventHandler(this.cboNewRole_SelectedIndexChanged);
            // 
            // lblNewRole
            // 
            this.lblNewRole.AutoSize = true;
            this.lblNewRole.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewRole.Location = new System.Drawing.Point(48, 41);
            this.lblNewRole.Name = "lblNewRole";
            this.lblNewRole.Size = new System.Drawing.Size(64, 23);
            this.lblNewRole.TabIndex = 6;
            this.lblNewRole.Text = "Vai trò:";
            this.lblNewRole.Click += new System.EventHandler(this.lblNewRole_Click);
            // 
            // txtTennhanvien
            // 
            this.txtTennhanvien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTennhanvien.Location = new System.Drawing.Point(150, 113);
            this.txtTennhanvien.Name = "txtTennhanvien";
            this.txtTennhanvien.Size = new System.Drawing.Size(245, 27);
            this.txtTennhanvien.TabIndex = 5;
            this.txtTennhanvien.TextChanged += new System.EventHandler(this.txtNewFullName_TextChanged);
            // 
            // lblNewFullName
            // 
            this.lblNewFullName.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolTip;
            this.lblNewFullName.AutoSize = true;
            this.lblNewFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewFullName.Location = new System.Drawing.Point(18, 117);
            this.lblNewFullName.Name = "lblNewFullName";
            this.lblNewFullName.Size = new System.Drawing.Size(93, 23);
            this.lblNewFullName.TabIndex = 4;
            this.lblNewFullName.Text = "Nhân viên:";
            this.lblNewFullName.Click += new System.EventHandler(this.lblNewFullName_Click);
            // 
            // txtMatkhau
            // 
            this.txtMatkhau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMatkhau.Location = new System.Drawing.Point(587, 86);
            this.txtMatkhau.Name = "txtMatkhau";
            this.txtMatkhau.Size = new System.Drawing.Size(276, 27);
            this.txtMatkhau.TabIndex = 3;
            this.txtMatkhau.Text = "***********";
            this.txtMatkhau.Click += new System.EventHandler(this.txtMatkhau_Click);
            this.txtMatkhau.TextChanged += new System.EventHandler(this.txtNewPass_TextChanged);
            // 
            // lblNewPass
            // 
            this.lblNewPass.AutoSize = true;
            this.lblNewPass.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewPass.Location = new System.Drawing.Point(453, 88);
            this.lblNewPass.Name = "lblNewPass";
            this.lblNewPass.Size = new System.Drawing.Size(88, 23);
            this.lblNewPass.TabIndex = 2;
            this.lblNewPass.Text = "Mật khẩu:";
            this.lblNewPass.Click += new System.EventHandler(this.lblNewPass_Click);
            // 
            // txtTendangnhap
            // 
            this.txtTendangnhap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTendangnhap.Location = new System.Drawing.Point(587, 41);
            this.txtTendangnhap.Name = "txtTendangnhap";
            this.txtTendangnhap.Size = new System.Drawing.Size(276, 27);
            this.txtTendangnhap.TabIndex = 1;
            this.txtTendangnhap.TextChanged += new System.EventHandler(this.txtNewUser_TextChanged);
            // 
            // lblNewUser
            // 
            this.lblNewUser.AutoSize = true;
            this.lblNewUser.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewUser.Location = new System.Drawing.Point(453, 40);
            this.lblNewUser.Name = "lblNewUser";
            this.lblNewUser.Size = new System.Drawing.Size(128, 23);
            this.lblNewUser.TabIndex = 0;
            this.lblNewUser.Text = "Tên đăng nhập:";
            this.lblNewUser.Click += new System.EventHandler(this.lblNewUser_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(350, 45);
            this.label1.TabIndex = 5;
            this.label1.Text = "QUẢN LÝ TÀI KHOẢN";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.DataGridView);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.cboVaitroloc);
            this.groupBox1.Controls.Add(this.lblNewRole);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 265);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1683, 306);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DANH SÁCH TÀI KHOẢN";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter_1);
            // 
            // DataGridView
            // 
            this.DataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView.Location = new System.Drawing.Point(82, 83);
            this.DataGridView.Name = "DataGridView";
            this.DataGridView.RowHeadersWidth = 51;
            this.DataGridView.RowTemplate.Height = 24;
            this.DataGridView.Size = new System.Drawing.Size(1534, 207);
            this.DataGridView.TabIndex = 13;
            this.DataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.DataGridView.Click += new System.EventHandler(this.DataGridView_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(1110, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 23);
            this.label2.TabIndex = 12;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBox1.Location = new System.Drawing.Point(771, 43);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(464, 27);
            this.textBox1.TabIndex = 12;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // rdoBikhoa
            // 
            this.rdoBikhoa.AutoSize = true;
            this.rdoBikhoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoBikhoa.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.rdoBikhoa.Location = new System.Drawing.Point(1025, 79);
            this.rdoBikhoa.Name = "rdoBikhoa";
            this.rdoBikhoa.Size = new System.Drawing.Size(88, 27);
            this.rdoBikhoa.TabIndex = 15;
            this.rdoBikhoa.TabStop = true;
            this.rdoBikhoa.Text = "Bị khóa";
            this.rdoBikhoa.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolTip;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(1199, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 23);
            this.label4.TabIndex = 16;
            this.label4.Text = "Lọc";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(455, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 23);
            this.label5.TabIndex = 17;
            this.label5.Text = "Vai trò:";
            // 
            // cboVaitro1
            // 
            this.cboVaitro1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboVaitro1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaitro1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboVaitro1.FormattingEnabled = true;
            this.cboVaitro1.Items.AddRange(new object[] {
            "1 - Admin",
            "2 - Nhân viên tuyển sinh",
            "3 - Kế toán",
            "4 - Giảng viên"});
            this.cboVaitro1.Location = new System.Drawing.Point(587, 129);
            this.cboVaitro1.Name = "cboVaitro1";
            this.cboVaitro1.Size = new System.Drawing.Size(276, 28);
            this.cboVaitro1.TabIndex = 17;
            this.cboVaitro1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged_1);
            // 
            // txtMaNV
            // 
            this.txtMaNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaNV.Location = new System.Drawing.Point(150, 53);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(245, 27);
            this.txtMaNV.TabIndex = 19;
            this.txtMaNV.TextChanged += new System.EventHandler(this.txtMaNV_TextChanged);
            this.txtMaNV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMaNV_KeyDown);
            this.txtMaNV.Leave += new System.EventHandler(this.txtMaNV_Leave);
            // 
            // label6
            // 
            this.label6.AccessibleRole = System.Windows.Forms.AccessibleRole.ToolTip;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(18, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 23);
            this.label6.TabIndex = 18;
            this.label6.Text = "Mã nhân viên:";
            // 
            // btnLuu
            // 
            this.btnLuu.AutoSize = true;
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(1257, 83);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(157, 35);
            this.btnLuu.TabIndex = 20;
            this.btnLuu.Text = "✏️ Lưu tài khoản";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnBoqua
            // 
            this.btnBoqua.AutoSize = true;
            this.btnBoqua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnBoqua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoqua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoqua.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBoqua.ForeColor = System.Drawing.Color.White;
            this.btnBoqua.Location = new System.Drawing.Point(1351, 124);
            this.btnBoqua.Name = "btnBoqua";
            this.btnBoqua.Size = new System.Drawing.Size(157, 35);
            this.btnBoqua.TabIndex = 21;
            this.btnBoqua.Text = "✏️ Bỏ qua";
            this.btnBoqua.UseVisualStyleBackColor = false;
            this.btnBoqua.Click += new System.EventHandler(this.btnBoqua_Click);
            // 
            // FrmQuanlyvaPhanquyen
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1712, 580);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpUserForm);
            this.Name = "FrmQuanlyvaPhanquyen";
            this.Text = "Quản lý Tài khoản";
            this.Load += new System.EventHandler(this.FrmQuanlyvaPhanquyen_Load);
            this.grpUserForm.ResumeLayout(false);
            this.grpUserForm.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grpUserForm;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnCapnhat;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cboVaitroloc;
        private System.Windows.Forms.Label lblNewRole;
        private System.Windows.Forms.TextBox txtTennhanvien;
        private System.Windows.Forms.Label lblNewFullName;
        private System.Windows.Forms.TextBox txtMatkhau;
        private System.Windows.Forms.Label lblNewPass;
        private System.Windows.Forms.TextBox txtTendangnhap;
        private System.Windows.Forms.Label lblNewUser;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView DataGridView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton rdoKhonghoatdong;
        private System.Windows.Forms.RadioButton rdoHoatdong;
        private System.Windows.Forms.RadioButton rdoBikhoa;
        private System.Windows.Forms.ComboBox cboVaitro1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoqua;
    }
}