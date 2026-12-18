namespace BTL_NET.form
{
    partial class FrmDangnhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDangnhap));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.btnDangnhap = new System.Windows.Forms.Button();
            this.chkGhinho = new System.Windows.Forms.CheckBox();
            this.pnlPasswordBox = new System.Windows.Forms.Panel();
            this.btnHienmatkhau = new System.Windows.Forms.Button();
            this.txtMatkhau = new System.Windows.Forms.TextBox();
            this.lblIconPass = new System.Windows.Forms.Label();
            this.pnlUserBox = new System.Windows.Forms.Panel();
            this.txtTendangnhap = new System.Windows.Forms.TextBox();
            this.lblIconUser = new System.Windows.Forms.Label();
            this.pnlTitleUnderline = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblXoathongtin = new System.Windows.Forms.Label();
            this.pnlRight.SuspendLayout();
            this.pnlPasswordBox.SuspendLayout();
            this.pnlUserBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLeft.AutoSize = true;
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(253)))));
            this.pnlLeft.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlLeft.BackgroundImage")));
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(1318, 652);
            this.pnlLeft.TabIndex = 1;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            // 
            // pnlRight
            // 
            this.pnlRight.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlRight.AutoSize = true;
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRight.Controls.Add(this.lblXoathongtin);
            this.pnlRight.Controls.Add(this.btnDangnhap);
            this.pnlRight.Controls.Add(this.chkGhinho);
            this.pnlRight.Controls.Add(this.pnlPasswordBox);
            this.pnlRight.Controls.Add(this.pnlUserBox);
            this.pnlRight.Controls.Add(this.pnlTitleUnderline);
            this.pnlRight.Controls.Add(this.lblFormTitle);
            this.pnlRight.Location = new System.Drawing.Point(765, 0);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(716, 653);
            this.pnlRight.TabIndex = 2;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            // 
            // btnDangnhap
            // 
            this.btnDangnhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDangnhap.AutoSize = true;
            this.btnDangnhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnDangnhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangnhap.FlatAppearance.BorderSize = 0;
            this.btnDangnhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDangnhap.ForeColor = System.Drawing.Color.White;
            this.btnDangnhap.Location = new System.Drawing.Point(108, 440);
            this.btnDangnhap.Margin = new System.Windows.Forms.Padding(4);
            this.btnDangnhap.Name = "btnDangnhap";
            this.btnDangnhap.Size = new System.Drawing.Size(496, 59);
            this.btnDangnhap.TabIndex = 5;
            this.btnDangnhap.Text = "Đăng nhập";
            this.btnDangnhap.UseVisualStyleBackColor = false;
            this.btnDangnhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // chkGhinho
            // 
            this.chkGhinho.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkGhinho.AutoSize = true;
            this.chkGhinho.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkGhinho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.chkGhinho.Location = new System.Drawing.Point(108, 391);
            this.chkGhinho.Margin = new System.Windows.Forms.Padding(4);
            this.chkGhinho.Name = "chkGhinho";
            this.chkGhinho.Size = new System.Drawing.Size(181, 27);
            this.chkGhinho.TabIndex = 4;
            this.chkGhinho.Text = "Ghi nhớ đăng nhập";
            this.chkGhinho.UseVisualStyleBackColor = true;
            // 
            // pnlPasswordBox
            // 
            this.pnlPasswordBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPasswordBox.AutoSize = true;
            this.pnlPasswordBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlPasswordBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPasswordBox.Controls.Add(this.btnHienmatkhau);
            this.pnlPasswordBox.Controls.Add(this.txtMatkhau);
            this.pnlPasswordBox.Controls.Add(this.lblIconPass);
            this.pnlPasswordBox.Location = new System.Drawing.Point(108, 315);
            this.pnlPasswordBox.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPasswordBox.Name = "pnlPasswordBox";
            this.pnlPasswordBox.Size = new System.Drawing.Size(495, 56);
            this.pnlPasswordBox.TabIndex = 3;
            // 
            // btnHienmatkhau
            // 
            this.btnHienmatkhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHienmatkhau.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnHienmatkhau.FlatAppearance.BorderSize = 0;
            this.btnHienmatkhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHienmatkhau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnHienmatkhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnHienmatkhau.Location = new System.Drawing.Point(413, 0);
            this.btnHienmatkhau.Margin = new System.Windows.Forms.Padding(4);
            this.btnHienmatkhau.Name = "btnHienmatkhau";
            this.btnHienmatkhau.Size = new System.Drawing.Size(80, 54);
            this.btnHienmatkhau.TabIndex = 2;
            this.btnHienmatkhau.TabStop = false;
            this.btnHienmatkhau.Text = "👁";
            this.btnHienmatkhau.UseVisualStyleBackColor = true;
            this.btnHienmatkhau.Click += new System.EventHandler(this.btnHienmatkhau_Click);
            // 
            // txtMatkhau
            // 
            this.txtMatkhau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtMatkhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatkhau.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMatkhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.txtMatkhau.Location = new System.Drawing.Point(59, 15);
            this.txtMatkhau.Margin = new System.Windows.Forms.Padding(4);
            this.txtMatkhau.Name = "txtMatkhau";
            this.txtMatkhau.Size = new System.Drawing.Size(373, 24);
            this.txtMatkhau.TabIndex = 1;
            this.txtMatkhau.Click += new System.EventHandler(this.txtMatkhau_Click);
            this.txtMatkhau.TextChanged += new System.EventHandler(this.txtMatkhau_TextChanged);
            // 
            // lblIconPass
            // 
            this.lblIconPass.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblIconPass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblIconPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.lblIconPass.Location = new System.Drawing.Point(0, 0);
            this.lblIconPass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIconPass.Name = "lblIconPass";
            this.lblIconPass.Size = new System.Drawing.Size(80, 54);
            this.lblIconPass.TabIndex = 0;
            this.lblIconPass.Text = "🔒";
            this.lblIconPass.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUserBox
            // 
            this.pnlUserBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUserBox.AutoSize = true;
            this.pnlUserBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlUserBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUserBox.Controls.Add(this.txtTendangnhap);
            this.pnlUserBox.Controls.Add(this.lblIconUser);
            this.pnlUserBox.Location = new System.Drawing.Point(108, 236);
            this.pnlUserBox.Margin = new System.Windows.Forms.Padding(4);
            this.pnlUserBox.Name = "pnlUserBox";
            this.pnlUserBox.Size = new System.Drawing.Size(495, 56);
            this.pnlUserBox.TabIndex = 2;
            this.pnlUserBox.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlUserBox_Paint);
            // 
            // txtTendangnhap
            // 
            this.txtTendangnhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtTendangnhap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTendangnhap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTendangnhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.txtTendangnhap.Location = new System.Drawing.Point(59, 15);
            this.txtTendangnhap.Margin = new System.Windows.Forms.Padding(4);
            this.txtTendangnhap.Name = "txtTendangnhap";
            this.txtTendangnhap.Size = new System.Drawing.Size(421, 24);
            this.txtTendangnhap.TabIndex = 1;
            this.txtTendangnhap.Click += new System.EventHandler(this.txtTendangnhap_Click);
            this.txtTendangnhap.TextChanged += new System.EventHandler(this.txtTendangnhap_TextChanged);
            // 
            // lblIconUser
            // 
            this.lblIconUser.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblIconUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblIconUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.lblIconUser.Location = new System.Drawing.Point(0, 0);
            this.lblIconUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIconUser.Name = "lblIconUser";
            this.lblIconUser.Size = new System.Drawing.Size(80, 54);
            this.lblIconUser.TabIndex = 0;
            this.lblIconUser.Text = "👤";
            this.lblIconUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIconUser.Click += new System.EventHandler(this.lblIconUser_Click);
            // 
            // pnlTitleUnderline
            // 
            this.pnlTitleUnderline.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTitleUnderline.AutoSize = true;
            this.pnlTitleUnderline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.pnlTitleUnderline.Location = new System.Drawing.Point(322, 194);
            this.pnlTitleUnderline.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTitleUnderline.Name = "pnlTitleUnderline";
            this.pnlTitleUnderline.Size = new System.Drawing.Size(67, 4);
            this.pnlTitleUnderline.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblFormTitle.Location = new System.Drawing.Point(173, 125);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(377, 50);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Đăng nhập hệ thống";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblXoathongtin
            // 
            this.lblXoathongtin.AutoSize = true;
            this.lblXoathongtin.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXoathongtin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(44)))), ((int)(((byte)(74)))));
            this.lblXoathongtin.Location = new System.Drawing.Point(88, 529);
            this.lblXoathongtin.Name = "lblXoathongtin";
            this.lblXoathongtin.Size = new System.Drawing.Size(482, 17);
            this.lblXoathongtin.TabIndex = 6;
            this.lblXoathongtin.Text = "⚠ Lưu ý: Tài khoản sẽ bị khóa tạm thời nếu nhập sai mật khẩu 5 lần liên tiếp.";
            this.lblXoathongtin.Click += new System.EventHandler(this.lblXoathongtin_Click);
            // 
            // FrmDangnhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1318, 652);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Name = "FrmDangnhap";
            this.Text = "FrmDangnhap";
            this.Load += new System.EventHandler(this.FrmDangnhap_Load);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlPasswordBox.ResumeLayout(false);
            this.pnlPasswordBox.PerformLayout();
            this.pnlUserBox.ResumeLayout(false);
            this.pnlUserBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Button btnDangnhap;
        private System.Windows.Forms.CheckBox chkGhinho;
        private System.Windows.Forms.Panel pnlPasswordBox;
        private System.Windows.Forms.Button btnHienmatkhau;
        private System.Windows.Forms.TextBox txtMatkhau;
        private System.Windows.Forms.Label lblIconPass;
        private System.Windows.Forms.Panel pnlUserBox;
        private System.Windows.Forms.TextBox txtTendangnhap;
        private System.Windows.Forms.Label lblIconUser;
        private System.Windows.Forms.Panel pnlTitleUnderline;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblXoathongtin;
    }
}