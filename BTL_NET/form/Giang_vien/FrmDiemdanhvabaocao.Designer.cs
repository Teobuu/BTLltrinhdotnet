namespace BTL_NET.form.Giang_vien
{
    partial class FrmDiemdanhvabaocao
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
            this.txtGiangvien = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.mskNgayhoc = new System.Windows.Forms.MaskedTextBox();
            this.txtPhonghoc = new System.Windows.Forms.TextBox();
            this.txtCahoc = new System.Windows.Forms.TextBox();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnLuuphieu = new System.Windows.Forms.Button();
            this.grboThongtinDD = new System.Windows.Forms.GroupBox();
            this.txtComat = new System.Windows.Forms.TextBox();
            this.txtVangmat = new System.Windows.Forms.TextBox();
            this.txtSiso = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dgriPhieudiemdanh = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboBuoihoc = new System.Windows.Forms.ComboBox();
            this.cboLophoc = new System.Windows.Forms.ComboBox();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grboThongtinDD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgriPhieudiemdanh)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtGiangvien
            // 
            this.txtGiangvien.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGiangvien.Location = new System.Drawing.Point(132, 46);
            this.txtGiangvien.Name = "txtGiangvien";
            this.txtGiangvien.Size = new System.Drawing.Size(276, 30);
            this.txtGiangvien.TabIndex = 45;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(24, 49);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 23);
            this.label12.TabIndex = 44;
            this.label12.Text = "Giảng viên:";
            // 
            // mskNgayhoc
            // 
            this.mskNgayhoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskNgayhoc.Location = new System.Drawing.Point(724, 8);
            this.mskNgayhoc.Mask = "00/00/0000";
            this.mskNgayhoc.Name = "mskNgayhoc";
            this.mskNgayhoc.Size = new System.Drawing.Size(179, 30);
            this.mskNgayhoc.TabIndex = 43;
            this.mskNgayhoc.ValidatingType = typeof(System.DateTime);
            // 
            // txtPhonghoc
            // 
            this.txtPhonghoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhonghoc.Location = new System.Drawing.Point(724, 82);
            this.txtPhonghoc.Name = "txtPhonghoc";
            this.txtPhonghoc.Size = new System.Drawing.Size(179, 30);
            this.txtPhonghoc.TabIndex = 42;
            // 
            // txtCahoc
            // 
            this.txtCahoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCahoc.Location = new System.Drawing.Point(724, 45);
            this.txtCahoc.Name = "txtCahoc";
            this.txtCahoc.Size = new System.Drawing.Size(179, 30);
            this.txtCahoc.TabIndex = 41;
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLammoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.ForeColor = System.Drawing.Color.White;
            this.btnLammoi.Location = new System.Drawing.Point(1093, 239);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(124, 43);
            this.btnLammoi.TabIndex = 40;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLammoi_Click);
            // 
            // btnLuuphieu
            // 
            this.btnLuuphieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.btnLuuphieu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuphieu.ForeColor = System.Drawing.Color.White;
            this.btnLuuphieu.Location = new System.Drawing.Point(877, 239);
            this.btnLuuphieu.Name = "btnLuuphieu";
            this.btnLuuphieu.Size = new System.Drawing.Size(199, 43);
            this.btnLuuphieu.TabIndex = 39;
            this.btnLuuphieu.Text = "Lưu phiếu điểm danh";
            this.btnLuuphieu.UseVisualStyleBackColor = false;
            this.btnLuuphieu.Click += new System.EventHandler(this.btnLuuphieu_Click);
            // 
            // grboThongtinDD
            // 
            this.grboThongtinDD.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grboThongtinDD.BackColor = System.Drawing.Color.White;
            this.grboThongtinDD.Controls.Add(this.txtComat);
            this.grboThongtinDD.Controls.Add(this.txtVangmat);
            this.grboThongtinDD.Controls.Add(this.txtSiso);
            this.grboThongtinDD.Controls.Add(this.label11);
            this.grboThongtinDD.Controls.Add(this.label10);
            this.grboThongtinDD.Controls.Add(this.btnLuuphieu);
            this.grboThongtinDD.Controls.Add(this.btnLammoi);
            this.grboThongtinDD.Controls.Add(this.label9);
            this.grboThongtinDD.Controls.Add(this.label8);
            this.grboThongtinDD.Controls.Add(this.dgriPhieudiemdanh);
            this.grboThongtinDD.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grboThongtinDD.Location = new System.Drawing.Point(12, 185);
            this.grboThongtinDD.Name = "grboThongtinDD";
            this.grboThongtinDD.Size = new System.Drawing.Size(1703, 395);
            this.grboThongtinDD.TabIndex = 38;
            this.grboThongtinDD.TabStop = false;
            this.grboThongtinDD.Text = "PHIẾU ĐIỂM DANH LỚP HỌC";
            // 
            // txtComat
            // 
            this.txtComat.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComat.Location = new System.Drawing.Point(1061, 129);
            this.txtComat.Name = "txtComat";
            this.txtComat.Size = new System.Drawing.Size(156, 30);
            this.txtComat.TabIndex = 30;
            // 
            // txtVangmat
            // 
            this.txtVangmat.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVangmat.Location = new System.Drawing.Point(1061, 174);
            this.txtVangmat.Name = "txtVangmat";
            this.txtVangmat.Size = new System.Drawing.Size(156, 30);
            this.txtVangmat.TabIndex = 29;
            // 
            // txtSiso
            // 
            this.txtSiso.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSiso.Location = new System.Drawing.Point(1061, 83);
            this.txtSiso.Name = "txtSiso";
            this.txtSiso.Size = new System.Drawing.Size(156, 30);
            this.txtSiso.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(884, 174);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(159, 23);
            this.label11.TabIndex = 8;
            this.label11.Text = "Số lượng vắng mặt:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(884, 90);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 23);
            this.label10.TabIndex = 2;
            this.label10.Text = "Sĩ số lớp:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(884, 129);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(140, 23);
            this.label9.TabIndex = 1;
            this.label9.Text = "Số lượng có mặt:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(875, 32);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(192, 23);
            this.label8.TabIndex = 0;
            this.label8.Text = "Tổng quan điểm danh:";
            // 
            // dgriPhieudiemdanh
            // 
            this.dgriPhieudiemdanh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgriPhieudiemdanh.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgriPhieudiemdanh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgriPhieudiemdanh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgriPhieudiemdanh.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgriPhieudiemdanh.EnableHeadersVisualStyles = false;
            this.dgriPhieudiemdanh.Location = new System.Drawing.Point(19, 32);
            this.dgriPhieudiemdanh.Name = "dgriPhieudiemdanh";
            this.dgriPhieudiemdanh.RowHeadersVisible = false;
            this.dgriPhieudiemdanh.RowHeadersWidth = 51;
            this.dgriPhieudiemdanh.RowTemplate.Height = 24;
            this.dgriPhieudiemdanh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgriPhieudiemdanh.Size = new System.Drawing.Size(826, 334);
            this.dgriPhieudiemdanh.TabIndex = 7;
            this.dgriPhieudiemdanh.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgriPhieudiemdanh_CellValueChanged);
            this.dgriPhieudiemdanh.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgriPhieudiemdanh_CurrentCellDirtyStateChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(604, 85);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 23);
            this.label7.TabIndex = 37;
            this.label7.Text = "Phòng học:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(604, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 23);
            this.label6.TabIndex = 36;
            this.label6.Text = "Ca học:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(604, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 23);
            this.label5.TabIndex = 35;
            this.label5.Text = "Ngày học:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 23);
            this.label2.TabIndex = 34;
            this.label2.Text = "Buổi học:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 23);
            this.label1.TabIndex = 33;
            this.label1.Text = "Lớp học:";
            // 
            // cboBuoihoc
            // 
            this.cboBuoihoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBuoihoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBuoihoc.FormattingEnabled = true;
            this.cboBuoihoc.Location = new System.Drawing.Point(132, 82);
            this.cboBuoihoc.Name = "cboBuoihoc";
            this.cboBuoihoc.Size = new System.Drawing.Size(177, 31);
            this.cboBuoihoc.TabIndex = 32;
            this.cboBuoihoc.SelectedIndexChanged += new System.EventHandler(this.cboBuoihoc_SelectedIndexChanged);
            // 
            // cboLophoc
            // 
            this.cboLophoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLophoc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLophoc.FormattingEnabled = true;
            this.cboLophoc.Location = new System.Drawing.Point(132, 9);
            this.cboLophoc.Name = "cboLophoc";
            this.cboLophoc.Size = new System.Drawing.Size(276, 31);
            this.cboLophoc.TabIndex = 31;
            this.cboLophoc.SelectedIndexChanged += new System.EventHandler(this.cboLophoc_SelectedIndexChanged);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(77)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(13, 7);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(514, 45);
            this.lblHeaderTitle.TabIndex = 46;
            this.lblHeaderTitle.Text = "QUẢN LÝ ĐIỂM DANH LỚP HỌC";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txtPhonghoc);
            this.panel1.Controls.Add(this.cboLophoc);
            this.panel1.Controls.Add(this.txtGiangvien);
            this.panel1.Controls.Add(this.cboBuoihoc);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.mskNgayhoc);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtCahoc);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(12, 56);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1703, 123);
            this.panel1.TabIndex = 47;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // FrmDiemdanhvabaocao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1727, 580);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblHeaderTitle);
            this.Controls.Add(this.grboThongtinDD);
            this.Name = "FrmDiemdanhvabaocao";
            this.Text = "FrmDiemdanhvabaocao";
            this.Load += new System.EventHandler(this.FrmDiemdanhvabaocao_Load);
            this.grboThongtinDD.ResumeLayout(false);
            this.grboThongtinDD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgriPhieudiemdanh)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtGiangvien;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.MaskedTextBox mskNgayhoc;
        private System.Windows.Forms.TextBox txtPhonghoc;
        private System.Windows.Forms.TextBox txtCahoc;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnLuuphieu;
        private System.Windows.Forms.GroupBox grboThongtinDD;
        private System.Windows.Forms.TextBox txtComat;
        private System.Windows.Forms.TextBox txtVangmat;
        private System.Windows.Forms.TextBox txtSiso;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgriPhieudiemdanh;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboBuoihoc;
        private System.Windows.Forms.ComboBox cboLophoc;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel panel1;
    }
}