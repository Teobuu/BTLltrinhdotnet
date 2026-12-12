using System;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace BTL_Net
{
    /// <summary>
    /// FrmLopHoc – Quản lý lớp học (map trực tiếp với giao diện nhóm đã thiết kế + chuẩn nhận diện Brand.cs).
    /// Ánh xạ control:
    ///   - 4 thẻ thống kê: panel1 (Tổng), panel3 (Đang tuyển sinh), panel2 (Đang diễn ra), panel4 (Đã kết thúc)
    ///   - Tìm kiếm & lọc: textBox1 (Mã/Tên lớp), iconButton1 (Tìm kiếm), comboBox1 (Khóa học), iconButton2 (Lọc)
    ///   - Danh sách: dataGridView1, label3 (Có x lớp học), iconButton3 (In thời khóa biểu)
    ///   - Thông tin lớp: textBox3 (Mã lớp), textBox2 (Tên lớp), comboBox2 (Khóa học), cboGiangVien (Giảng viên),
    ///                    textBox6 (Mức học phí), maskedTextBox1 (Ngày bắt đầu), maskedTextBox2 (Ngày kết thúc),
    ///                    numericUpDown1 (Sĩ số tối đa), textBox4 (Sĩ số hiện tại), textBox5 (Ghi chú),
    ///                    radioButton1 (Đang tuyển sinh), radioButton2 (Đang diễn ra), radioButton3 (Đã kết thúc)
    ///   - Nút chức năng: iconButton4 (Thêm), iconButton5 (Sửa), iconButton6 (Ngừng sử dụng), iconButton7 (Lưu), iconButton8 (Bỏ qua)
    /// </summary>
    public partial class FrmLopHoc : Form
    {
        const string TT_TUYEN_SINH = "Đang tuyển sinh";
        const string TT_DIEN_RA = "Đang diễn ra";
        const string TT_KET_THUC = "Đã kết thúc";
        const string TT_NGUNG = "Ngừng sử dụng";

        enum CheDo { Xem, Them, Sua }
        CheDo cheDo = CheDo.Xem;

        bool dangNap = false;
        int maLopDangChon = 0;
        DataTable bangLop;

        public FrmLopHoc()
        {
            InitializeComponent();
            Class.Brand.Apply(this);

            // Gắn bổ sung các sự kiện nút bấm và chọn dòng
            this.iconButton1.Click += new EventHandler(this.iconButton1_Click);
            this.iconButton2.Click += new EventHandler(this.iconButton2_Click);
            this.iconButton4.Click += new EventHandler(this.iconButton4_Click);
            this.iconButton5.Click += new EventHandler(this.iconButton5_Click);
            this.iconButton6.Click += new EventHandler(this.iconButton6_Click);
            this.iconButton7.Click += new EventHandler(this.iconButton7_Click);
            this.iconButton8.Click += new EventHandler(this.iconButton8_Click);
            this.textBox1.KeyDown += new KeyEventHandler(this.textBox1_KeyDown);
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox2.SelectedIndexChanged += new EventHandler(this.comboBox2_SelectedIndexChanged);
            this.dataGridView1.SelectionChanged += new EventHandler(this.dataGridView1_SelectionChanged);
        }

        // =====================================================================
        // 1. MỞ FORM & KIỂM TRA PHÂN QUYỀN
        // =====================================================================
        private void FrmLopHoc_Load(object sender, EventArgs e)
        {
            if (!CoQuyen())
            {
                MessageBox.Show("Vai trò \"" + Class.Session.VaiTro + "\" không có quyền truy cập Quản lý lớp học!",
                                "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            if (this.TopLevel)
            {
                Rectangle vung = Screen.FromControl(this).WorkingArea;
                if (this.Width > vung.Width || this.Height > vung.Height)
                {
                    this.Size = new Size(Math.Min(this.Width, vung.Width), Math.Min(this.Height, vung.Height));
                    this.CenterToScreen();
                }
            }

            try
            {
                dangNap = true;
                NapComboBox();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
            finally
            {
                dangNap = false;
            }

            LoadDanhSach(0);
        }

        private bool CoQuyen()
        {
            return Class.Session.CoVaiTro(Class.Session.VT_ADMIN, Class.Session.VT_TUYENSINH);
        }

        private void ThongBaoKhongQuyen()
        {
            MessageBox.Show("Bạn không có quyền thực hiện thao tác này!\nChỉ Admin và Nhân viên tuyển sinh được quản lý lớp học.",
                            "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        private void NapComboBox()
        {
            // comboBox1: Lọc theo Khóa học
            DataTable dtLocKhoa = LayBang("SELECT 0 AS MaKhoa, N'Tất cả khóa học' AS TenKhoaHoc UNION ALL SELECT MaKhoa, TenKhoaHoc FROM KHOA_HOC ORDER BY MaKhoa");
            comboBox1.DataSource = dtLocKhoa;
            comboBox1.DisplayMember = "TenKhoaHoc";
            comboBox1.ValueMember = "MaKhoa";
            comboBox1.SelectedIndex = 0;

            // comboBox2: Chọn Khóa học khi thêm/sửa lớp
            DataTable dtKhoa = LayBang("SELECT MaKhoa, TenKhoaHoc FROM KHOA_HOC ORDER BY TenKhoaHoc");
            comboBox2.DataSource = dtKhoa;
            comboBox2.DisplayMember = "TenKhoaHoc";
            comboBox2.ValueMember = "MaKhoa";
            comboBox2.SelectedIndex = -1;

            // cboGiangVien: Chọn Giảng viên phụ trách
            DataTable dtGV = LayBang(
                "SELECT nv.MaNV, nv.HoTen FROM NHAN_VIEN nv " +
                "JOIN CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu " +
                "WHERE cv.TenChucVu = N'Giảng viên' ORDER BY nv.HoTen");
            cboGiangVien.DataSource = dtGV;
            cboGiangVien.DisplayMember = "HoTen";
            cboGiangVien.ValueMember = "MaNV";
            cboGiangVien.SelectedIndex = -1;
        }

        // Tự động hiển thị mức học phí hiện hành của khóa học được chọn vào textBox6
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || comboBox2.SelectedValue == null) return;
            int maKhoa;
            if (!int.TryParse(comboBox2.SelectedValue.ToString(), out maKhoa)) return;
            CapNhatHocPhiTheoKhoa(maKhoa);
        }

        private void CapNhatHocPhiTheoKhoa(int maKhoa)
        {
            object hp = LayMotGiaTri(
                "SELECT TOP 1 SoTien FROM MUC_HOC_PHI " +
                "WHERE MaKhoa = @MaKhoa AND NgayApDung <= CAST(GETDATE() AS DATE) " +
                "  AND (NgayHetHan IS NULL OR NgayHetHan >= CAST(GETDATE() AS DATE)) " +
                "ORDER BY NgayApDung DESC",
                "@MaKhoa", maKhoa);
            if (hp != null && hp != DBNull.Value)
                textBox6.Text = Convert.ToDecimal(hp).ToString("#,##0");
            else
                textBox6.Text = "Chưa thiết lập";
        }

        // =====================================================================
        // 2. NẠP DANH SÁCH LỚP, TÌM KIẾM, LỌC & 4 THẺ THỐNG KÊ
        // =====================================================================
        private void LoadDanhSach(int maLopCanChon)
        {
            try
            {
                dangNap = true;

                string tuKhoa = textBox1.Text.Trim();
                string phanSo = tuKhoa.StartsWith("L", StringComparison.OrdinalIgnoreCase) ? tuKhoa.Substring(1) : tuKhoa;
                object maSo = DBNull.Value;
                int so;
                if (int.TryParse(phanSo, out so)) maSo = so;

                int maKhoaLoc = (comboBox1.SelectedValue != null) ? Convert.ToInt32(comboBox1.SelectedValue) : 0;

                string sql =
                    "SELECT 'L' + FORMAT(l.MaLop, '00') AS MaLopHT, l.TenLop, k.TenKhoaHoc, nv.HoTen AS GiangVien, " +
                    "       CAST(l.SiSoHienTai AS varchar(10)) + '/' + CAST(l.SiSoToiDa AS varchar(10)) AS SiSo, " +
                    "       l.NgayBatDau, l.TinhTrang, " +
                    "       l.MaLop, l.MaKhoa, l.MaNV, l.SiSoHienTai, l.SiSoToiDa, l.NgayKetThuc " +
                    "FROM LOP_HOC l " +
                    "JOIN KHOA_HOC k ON k.MaKhoa = l.MaKhoa " +
                    "JOIN NHAN_VIEN nv ON nv.MaNV = l.MaNV " +
                    "WHERE (@TuKhoa = N'' OR l.TenLop LIKE N'%' + @TuKhoa + N'%' OR l.MaLop = @MaSo) " +
                    "  AND (@MaKhoa = 0 OR l.MaKhoa = @MaKhoa) " +
                    "ORDER BY l.MaLop";

                bangLop = LayBang(sql, "@TuKhoa", tuKhoa, "@MaSo", maSo, "@MaKhoa", maKhoaLoc);
                dataGridView1.DataSource = bangLop;
                CauHinhLuoi();

                label3.Text = "Có (" + bangLop.Rows.Count + ") lớp học";

                ChonDong(maLopCanChon > 0 ? maLopCanChon : maLopDangChon);
                CapNhatTheThongKe();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
            finally
            {
                dangNap = false;
            }

            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private void CauHinhLuoi()
        {
            if (dataGridView1.Columns.Count == 0) return;

            Class.Brand.StyleGrid(dataGridView1);

            dataGridView1.Columns["MaLopHT"].HeaderText = "Mã lớp";
            dataGridView1.Columns["TenLop"].HeaderText = "Tên lớp";
            dataGridView1.Columns["TenKhoaHoc"].HeaderText = "Khóa học";
            dataGridView1.Columns["GiangVien"].HeaderText = "Giảng viên";
            dataGridView1.Columns["SiSo"].HeaderText = "Sĩ số";
            dataGridView1.Columns["NgayBatDau"].HeaderText = "Khai giảng";
            dataGridView1.Columns["TinhTrang"].HeaderText = "Trạng thái";

            dataGridView1.Columns["NgayBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["SiSo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["NgayBatDau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["MaLopHT"].FillWeight = 60;
            dataGridView1.Columns["TenLop"].FillWeight = 145;
            dataGridView1.Columns["TenKhoaHoc"].FillWeight = 150;
            dataGridView1.Columns["GiangVien"].FillWeight = 120;
            dataGridView1.Columns["SiSo"].FillWeight = 60;
            dataGridView1.Columns["NgayBatDau"].FillWeight = 90;
            dataGridView1.Columns["TinhTrang"].FillWeight = 115;

            foreach (string ten in new string[] { "MaLop", "MaKhoa", "MaNV", "SiSoHienTai", "SiSoToiDa", "NgayKetThuc" })
            {
                if (dataGridView1.Columns.Contains(ten)) dataGridView1.Columns[ten].Visible = false;
            }

            foreach (DataGridViewRow dong in dataGridView1.Rows)
            {
                if (Convert.ToString(dong.Cells["TinhTrang"].Value) == TT_NGUNG)
                {
                    dong.DefaultCellStyle.ForeColor = Class.Brand.TextSecondary;
                }
            }
        }

        private void ChonDong(int maLop)
        {
            if (maLop <= 0) return;
            foreach (DataGridViewRow dong in dataGridView1.Rows)
            {
                if (Convert.ToInt32(dong.Cells["MaLop"].Value) == maLop)
                {
                    dataGridView1.CurrentCell = dong.Cells["MaLopHT"];
                    dong.Selected = true;
                    return;
                }
            }
        }

        private void CapNhatTheThongKe()
        {
            DataTable bang = LayBang(
                "SELECT COUNT(*) AS Tong, " +
                "ISNULL(SUM(CASE WHEN TinhTrang = N'" + TT_TUYEN_SINH + "' THEN 1 ELSE 0 END), 0) AS TuyenSinh, " +
                "ISNULL(SUM(CASE WHEN TinhTrang = N'" + TT_DIEN_RA + "' THEN 1 ELSE 0 END), 0) AS DienRa, " +
                "ISNULL(SUM(CASE WHEN TinhTrang = N'" + TT_KET_THUC + "' THEN 1 ELSE 0 END), 0) AS KetThuc " +
                "FROM LOP_HOC WHERE TinhTrang <> N'" + TT_NGUNG + "'");
            DataRow r = bang.Rows[0];
            lblStatTong.Text = "Tổng số lớp: " + r["Tong"];
            lblStatTuyenSinh.Text = "Đang tuyển sinh: " + r["TuyenSinh"];
            lblStatDienRa.Text = "Đang diễn ra: " + r["DienRa"];
            lblStatKetThuc.Text = "Đã kết thúc: " + r["KetThuc"];
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            LoadDanhSach(0);
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            LoadDanhSach(0);
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadDanhSach(0);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            LoadDanhSach(0);
        }

        // =====================================================================
        // 3. CHI TIẾT DÒNG ĐANG CHỌN & BẬT/TẮT CONTROL
        // =====================================================================
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNap || cheDo != CheDo.Xem) return;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private DataRowView DongDangChon()
        {
            if (dataGridView1.CurrentRow == null) return null;
            return dataGridView1.CurrentRow.DataBoundItem as DataRowView;
        }

        private void HienThiChiTiet()
        {
            DataRowView dong = DongDangChon();
            if (dong == null)
            {
                maLopDangChon = 0;
                XoaTrangChiTiet();
                return;
            }

            maLopDangChon = Convert.ToInt32(dong["MaLop"]);
            textBox3.Text = Convert.ToString(dong["MaLopHT"]);
            textBox2.Text = Convert.ToString(dong["TenLop"]);

            int maKhoa = Convert.ToInt32(dong["MaKhoa"]);
            comboBox2.SelectedValue = maKhoa;
            CapNhatHocPhiTheoKhoa(maKhoa);

            cboGiangVien.SelectedValue = dong["MaNV"];
            maskedTextBox1.Text = Convert.ToDateTime(dong["NgayBatDau"]).ToString("dd/MM/yyyy");
            maskedTextBox2.Text = Convert.ToDateTime(dong["NgayKetThuc"]).ToString("dd/MM/yyyy");
            numericUpDown1.Value = Convert.ToDecimal(dong["SiSoToiDa"]);
            textBox4.Text = Convert.ToString(dong["SiSoHienTai"]);

            string tt = Convert.ToString(dong["TinhTrang"]);
            radioButton1.Checked = (tt == TT_TUYEN_SINH);
            radioButton2.Checked = (tt == TT_DIEN_RA);
            radioButton3.Checked = (tt == TT_KET_THUC);
            textBox5.Text = (tt == TT_NGUNG) ? "Lớp đã chuyển sang trạng thái Ngừng sử dụng." : "";
        }

        private void XoaTrangChiTiet()
        {
            textBox3.Text = "";
            textBox2.Text = "";
            comboBox2.SelectedIndex = -1;
            cboGiangVien.SelectedIndex = -1;
            textBox6.Text = "";
            maskedTextBox1.Text = "";
            maskedTextBox2.Text = "";
            numericUpDown1.Value = 20;
            textBox4.Text = "0";
            textBox5.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void CapNhatGiaoDien()
        {
            bool dangNhap = (cheDo != CheDo.Xem);
            Color nenO = dangNhap ? Class.Brand.White : Class.Brand.Background;

            // Mã lớp (textBox3), Học phí (textBox6), Sĩ số hiện tại (textBox4) luôn chỉ đọc
            textBox3.ReadOnly = true;
            textBox3.BackColor = Class.Brand.Background;
            textBox6.ReadOnly = true;
            textBox6.BackColor = Class.Brand.Background;
            textBox4.ReadOnly = true;
            textBox4.BackColor = Class.Brand.Background;

            textBox2.ReadOnly = !dangNhap;
            textBox2.BackColor = nenO;
            comboBox2.Enabled = dangNhap;
            cboGiangVien.Enabled = dangNhap;
            maskedTextBox1.ReadOnly = !dangNhap;
            maskedTextBox1.BackColor = nenO;
            maskedTextBox2.ReadOnly = !dangNhap;
            maskedTextBox2.BackColor = nenO;
            numericUpDown1.Enabled = dangNhap;
            textBox5.ReadOnly = !dangNhap;
            textBox5.BackColor = nenO;
            groupBox4.Enabled = dangNhap;

            // Khu vực tìm kiếm & danh sách khóa khi đang nhập liệu
            textBox1.Enabled = !dangNhap;
            comboBox1.Enabled = !dangNhap;
            dataGridView1.Enabled = !dangNhap;
            Class.Brand.SetButtonState(iconButton1, !dangNhap);
            Class.Brand.SetButtonState(iconButton2, !dangNhap);

            bool coDong = (maLopDangChon > 0);
            bool daNgung = false;
            DataRowView dong = DongDangChon();
            if (dong != null) daNgung = (Convert.ToString(dong["TinhTrang"]) == TT_NGUNG);

            Class.Brand.SetButtonState(iconButton3, !dangNhap && coDong);
            Class.Brand.SetButtonState(iconButton4, !dangNhap);
            Class.Brand.SetButtonState(iconButton5, !dangNhap && coDong);
            Class.Brand.SetButtonState(iconButton6, !dangNhap && coDong && !daNgung);
            Class.Brand.SetButtonState(iconButton7, dangNhap);
            Class.Brand.SetButtonState(iconButton8, dangNhap);
        }

        // =====================================================================
        // 4. CÁC NÚT: THÊM – SỬA – LƯU – BỎ QUA – NGỪNG SỬ DỤNG – IN TKB
        // =====================================================================
        private void iconButton4_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

            cheDo = CheDo.Them;
            XoaTrangChiTiet();
            textBox3.Text = "(tự động)";
            numericUpDown1.Value = 20;
            textBox4.Text = "0";
            maskedTextBox1.Text = DateTime.Today.ToString("dd/MM/yyyy");
            maskedTextBox2.Text = DateTime.Today.AddMonths(2).ToString("dd/MM/yyyy");
            radioButton1.Checked = true;
            CapNhatGiaoDien();
            textBox2.Focus();
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }
            if (maLopDangChon == 0)
            {
                MessageBox.Show("Bạn chưa chọn lớp học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            cheDo = CheDo.Sua;
            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked)
                radioButton1.Checked = true;
            CapNhatGiaoDien();
            textBox2.Focus();
        }

        private void iconButton8_Click(object sender, EventArgs e)
        {
            cheDo = CheDo.Xem;
            HienThiChiTiet();
            CapNhatGiaoDien();
        }

        private void iconButton7_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }

            string tenLop = textBox2.Text.Trim();
            int soToiDa = (int)numericUpDown1.Value;

            if (tenLop == "") { Canh("Bạn phải nhập tên lớp học!", textBox2); return; }
            if (comboBox2.SelectedValue == null) { Canh("Bạn phải chọn khóa học!", comboBox2); return; }
            if (cboGiangVien.SelectedValue == null) { Canh("Bạn phải chọn giảng viên phụ trách!", cboGiangVien); return; }

            DateTime khaiGiang, ketThuc;
            if (!DateTime.TryParseExact(maskedTextBox1.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out khaiGiang))
            {
                Canh("Ngày bắt đầu không hợp lệ (định dạng dd/MM/yyyy)!", maskedTextBox1);
                return;
            }
            if (!DateTime.TryParseExact(maskedTextBox2.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out ketThuc))
            {
                Canh("Ngày kết thúc không hợp lệ (định dạng dd/MM/yyyy)!", maskedTextBox2);
                return;
            }
            if (ketThuc < khaiGiang)
            {
                Canh("Ngày kết thúc không được trước ngày bắt đầu!", maskedTextBox2);
                return;
            }
            if (soToiDa <= 0)
            {
                Canh("Sĩ số tối đa phải lớn hơn 0!", numericUpDown1);
                return;
            }

            string tinhTrang = radioButton2.Checked ? TT_DIEN_RA : (radioButton3.Checked ? TT_KET_THUC : TT_TUYEN_SINH);
            int maKhoa = Convert.ToInt32(comboBox2.SelectedValue);
            int maGV = Convert.ToInt32(cboGiangVien.SelectedValue);
            int maLop = (cheDo == CheDo.Sua) ? maLopDangChon : 0;

            try
            {
                object trung = LayMotGiaTri("SELECT TOP 1 MaLop FROM LOP_HOC WHERE TenLop = @TenLop AND MaLop <> @MaLop",
                                            "@TenLop", tenLop, "@MaLop", maLop);
                if (trung != null) { Canh("Tên lớp này đã có, bạn phải nhập tên khác!", textBox2); return; }

                if (cheDo == CheDo.Sua)
                {
                    int hienTai = Convert.ToInt32(LayMotGiaTri("SELECT SiSoHienTai FROM LOP_HOC WHERE MaLop = @MaLop", "@MaLop", maLop));
                    if (soToiDa < hienTai)
                    {
                        Canh("Sĩ số tối đa (" + soToiDa + ") không được nhỏ hơn sĩ số hiện tại (" + hienTai + ")!", numericUpDown1);
                        return;
                    }

                    int lichLech = Convert.ToInt32(LayMotGiaTri(
                        "SELECT COUNT(*) FROM LICH_HOC WHERE MaLop = @MaLop AND (NgayHoc < @KhaiGiang OR NgayHoc > @KetThuc)",
                        "@MaLop", maLop, "@KhaiGiang", khaiGiang, "@KetThuc", ketThuc));
                    if (lichLech > 0)
                    {
                        Canh("Có " + lichLech + " buổi học đã xếp nằm ngoài khoảng ngày mới. Hãy chỉnh lịch học trước!", maskedTextBox1);
                        return;
                    }

                    DataRowView dong = DongDangChon();
                    if (dong != null && maKhoa != Convert.ToInt32(dong["MaKhoa"]))
                    {
                        int[] dem = DemDuLieuLienQuan(maLop);
                        if (dem[0] + dem[1] + dem[2] > 0)
                        {
                            Canh("Lớp đã có phiếu đăng ký hoặc lịch học nên không được đổi khóa học!", comboBox2);
                            return;
                        }
                    }
                }

                if (cheDo == CheDo.Them)
                {
                    object moi = LayMotGiaTri(
                        "INSERT INTO LOP_HOC (TenLop, SiSoToiDa, SiSoHienTai, NgayBatDau, NgayKetThuc, TinhTrang, MaKhoa, MaNV) " +
                        "VALUES (@TenLop, @SiSoToiDa, 0, @NgayBatDau, @NgayKetThuc, @TinhTrang, @MaKhoa, @MaNV); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS int);",
                        "@TenLop", tenLop, "@SiSoToiDa", soToiDa, "@NgayBatDau", khaiGiang, "@NgayKetThuc", ketThuc,
                        "@TinhTrang", tinhTrang, "@MaKhoa", maKhoa, "@MaNV", maGV);
                    int maMoi = Convert.ToInt32(moi);

                    dangNap = true;
                    comboBox1.SelectedIndex = 0;
                    textBox1.Clear();
                    dangNap = false;

                    cheDo = CheDo.Xem;
                    LoadDanhSach(maMoi);
                    MessageBox.Show("Đã thêm lớp học mới (mã L" + maMoi.ToString("00") + ")!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int soDong = ChayLenh(
                        "UPDATE LOP_HOC SET TenLop = @TenLop, SiSoToiDa = @SiSoToiDa, NgayBatDau = @NgayBatDau, " +
                        "NgayKetThuc = @NgayKetThuc, TinhTrang = @TinhTrang, MaKhoa = @MaKhoa, MaNV = @MaNV WHERE MaLop = @MaLop",
                        "@TenLop", tenLop, "@SiSoToiDa", soToiDa, "@NgayBatDau", khaiGiang, "@NgayKetThuc", ketThuc,
                        "@TinhTrang", tinhTrang, "@MaKhoa", maKhoa, "@MaNV", maGV, "@MaLop", maLop);
                    if (soDong == 0)
                    {
                        MessageBox.Show("Không tìm thấy lớp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    cheDo = CheDo.Xem;
                    LoadDanhSach(maLop);
                    MessageBox.Show("Cập nhật lớp học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Quy tắc 4: Lớp đã phát sinh dữ liệu không DELETE vật lý mà chuyển sang Ngừng sử dụng
        private void iconButton6_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) { ThongBaoKhongQuyen(); return; }
            if (maLopDangChon == 0)
            {
                MessageBox.Show("Bạn chưa chọn lớp học nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenLop = textBox2.Text.Trim();
            try
            {
                int[] dem = DemDuLieuLienQuan(maLopDangChon);
                bool daPhatSinh = (dem[0] + dem[1] + dem[2] > 0);

                if (daPhatSinh)
                {
                    DialogResult hoi = MessageBox.Show(
                        "Lớp \"" + tenLop + "\" đã có " + dem[0] + " phiếu đăng ký, " + dem[1] + " buổi học và " + dem[2] +
                        " lần chuyển lớp nên KHÔNG thể xóa.\nChuyển lớp sang trạng thái \"" + TT_NGUNG + "\"?",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (hoi != DialogResult.Yes) return;

                    NgungSuDung(maLopDangChon);
                    MessageBox.Show("Đã chuyển lớp sang \"" + TT_NGUNG + "\".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DialogResult hoi = MessageBox.Show(
                        "Lớp \"" + tenLop + "\" chưa phát sinh dữ liệu nào.\n\n" +
                        "Yes: xóa hẳn khỏi CSDL\nNo: chỉ chuyển sang \"" + TT_NGUNG + "\"\nCancel: không làm gì",
                        "Xác nhận", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (hoi == DialogResult.Cancel) return;

                    if (hoi == DialogResult.Yes)
                    {
                        ChayLenh("DELETE FROM LOP_HOC WHERE MaLop = @MaLop", "@MaLop", maLopDangChon);
                        MessageBox.Show("Đã xóa lớp học.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        NgungSuDung(maLopDangChon);
                        MessageBox.Show("Đã chuyển lớp sang \"" + TT_NGUNG + "\".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                maLopDangChon = 0;
                LoadDanhSach(0);
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // Nút In thời khóa biểu (iconButton3): xuất lịch học của lớp đang chọn ra file CSV mở được bằng Excel
        private void iconButton3_Click(object sender, EventArgs e)
        {
            if (maLopDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một lớp học để in thời khóa biểu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable dtLich = LayBang(
                    "SELECT BuoiSo, NgayHoc, CaHoc, PhongHoc FROM LICH_HOC WHERE MaLop = @MaLop ORDER BY BuoiSo",
                    "@MaLop", maLopDangChon);

                if (dtLich.Rows.Count == 0)
                {
                    MessageBox.Show("Lớp " + textBox2.Text + " chưa được xếp lịch học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel CSV (*.csv)|*.csv";
                    sfd.FileName = "ThoiKhoaBieu_" + textBox3.Text + ".csv";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("THỜI KHÓA BIỂU LỚP " + textBox2.Text + " (" + textBox3.Text + ")");
                    sb.AppendLine("Giảng viên:," + cboGiangVien.Text);
                    sb.AppendLine("Buổi số,Ngày học,Ca học,Phòng học");
                    foreach (DataRow r in dtLich.Rows)
                    {
                        sb.AppendLine(
                            r["BuoiSo"] + "," +
                            Convert.ToDateTime(r["NgayHoc"]).ToString("dd/MM/yyyy") + "," +
                            "\"" + r["CaHoc"] + "\"," +
                            "\"" + r["PhongHoc"] + "\"");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất thời khóa biểu thành công!\n" + sfd.FileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void NgungSuDung(int maLop)
        {
            ChayLenh("UPDATE LOP_HOC SET TinhTrang = @TinhTrang WHERE MaLop = @MaLop", "@TinhTrang", TT_NGUNG, "@MaLop", maLop);
        }

        private int[] DemDuLieuLienQuan(int maLop)
        {
            int soDangKy = Convert.ToInt32(LayMotGiaTri("SELECT COUNT(*) FROM PHIEU_DANG_KY WHERE MaLop = @MaLop", "@MaLop", maLop));
            int soLich = Convert.ToInt32(LayMotGiaTri("SELECT COUNT(*) FROM LICH_HOC WHERE MaLop = @MaLop", "@MaLop", maLop));
            int soChuyen = Convert.ToInt32(LayMotGiaTri("SELECT COUNT(*) FROM LICH_SU_CHUYEN_LOP WHERE MaLopCu = @MaLop OR MaLopMoi = @MaLop", "@MaLop", maLop));
            return new int[] { soDangKy, soLich, soChuyen };
        }

        // Các event stub có sẵn trong Designer.cs của nhóm để tránh lỗi biên dịch
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }

        // =====================================================================
        // 5. HÀM HỖ TRỢ TRUY CẬP CSDL
        // =====================================================================
        private void Canh(string noiDung, Control oCanChinh)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oCanChinh.Focus();
        }

        private void BaoLoi(Exception ex)
        {
            MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private DbCommand TaoLenh(string sql, params object[] thamSo)
        {
            DbCommand cmd = Class.Functions.Conn.CreateCommand();
            cmd.CommandText = sql;
            for (int i = 0; i + 1 < thamSo.Length; i += 2)
            {
                DbParameter p = cmd.CreateParameter();
                p.ParameterName = Convert.ToString(thamSo[i]);
                p.Value = thamSo[i + 1] ?? DBNull.Value;
                cmd.Parameters.Add(p);
            }
            return cmd;
        }

        private DataTable LayBang(string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, thamSo))
            using (DbDataReader dr = cmd.ExecuteReader())
            {
                DataTable bang = new DataTable();
                bang.Load(dr);
                return bang;
            }
        }

        private object LayMotGiaTri(string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, thamSo))
            {
                return cmd.ExecuteScalar();
            }
        }

        private int ChayLenh(string sql, params object[] thamSo)
        {
            using (DbCommand cmd = TaoLenh(sql, thamSo))
            {
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
