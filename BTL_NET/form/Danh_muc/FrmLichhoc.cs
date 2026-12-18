using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BTL_NET.Functions;
using BTL_NET.Models;
using static BTL_NET.Models.Phanquyen;

namespace BTL_NET.form
{
    public partial class FrmLichhoc : Form
    {
        private Users Nguoidung;
        public FrmLichhoc(Users user) : this()
        {
            Nguoidung = user;
        }

        private void ApDungPhanQuyen()
        {
            bool dangNhap = cheDo != "";

            bool duocThem = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LichHoc, ThaoTac.Them);

            bool duocSua = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LichHoc, ThaoTac.Sua);

            bool duocXoa = FuncPhanquyen.CoQuyen(
                Nguoidung, DoiTuong.LichHoc, ThaoTac.Xoa);

            bool coDong = dgridLichhoc.CurrentRow != null
                          && !string.IsNullOrWhiteSpace(txtMalichhoc.Text);

            btnThem.Enabled = !dangNhap && duocThem;
            btnSua.Enabled = !dangNhap && coDong && duocSua;
            btnXoa.Enabled = !dangNhap && coDong && duocXoa;

            btnLuu.Enabled = dangNhap &&
                ((cheDo == "them" && duocThem) ||
                 (cheDo == "sua" && duocSua));

            btnBoqua.Enabled = dangNhap;

            dgridLichhoc.Enabled = !dangNhap;
            txtTimkiem.Enabled = !dangNhap;
            cboLoclop.Enabled = !dangNhap;
            cboLocca.Enabled = !dangNhap;
            btnLammoi.Enabled = !dangNhap;

            cboLophoc.Enabled = dangNhap && cheDo == "them";
            dtpNgayhoc.Enabled = dangNhap;
            nudBuoiso.Enabled = dangNhap;
            rdoCasang.Enabled = dangNhap;
            rdoCachieu.Enabled = dangNhap;
            rdoCatoi.Enabled = dangNhap;
            cboPhonghoc.Enabled = dangNhap;
        }

        string cheDo = "";      // "them" hoặc "sua"
        bool daNap = false;     // tránh lọc khi form chưa nạp xong

        // Giá trị ca học phải giống hệt ràng buộc CHECK trong bảng LICH_HOC
        const string CA_SANG = "Ca sáng (8:00–10:00)";
        const string CA_CHIEU = "Ca chiều (15:00–17:00)";
        const string CA_TOI = "Ca tối (19:00–21:00)";

        public FrmLichhoc()
        {
            InitializeComponent();
        }

        private void FrmLichhoc_Load(object sender, EventArgs e)
        {
            if (!FuncPhanquyen.KiemTraQuyen(Nguoidung, DoiTuong.LichHoc, ThaoTac.Xem))
            {
                Close();
                return;
            }
            Function.Connect();

            // 1. Nạp danh sách lớp cho ô lọc Lớp học (cboLoclop)
            DataTable tblLopLoc = MaiHuong.GetDataToTable("select MaLop, TenLop from Lop_Hoc order by TenLop");
            DataRow rowAll = tblLopLoc.NewRow();
            rowAll["MaLop"] = 0;
            rowAll["TenLop"] = "Tất cả lớp";
            tblLopLoc.Rows.InsertAt(rowAll, 0);

            cboLoclop.DataSource = tblLopLoc;
            cboLoclop.DisplayMember = "TenLop";
            cboLoclop.ValueMember = "MaLop";
            cboLoclop.SelectedIndex = 0;

            // 2. Nạp danh sách ca cho ô lọc Ca học (cboLocca)
            cboLocca.Items.Clear();
            cboLocca.Items.AddRange(new object[] { "Tất cả", "Sáng", "Chiều", "Tối" });
            cboLocca.SelectedIndex = 0;

            // 3. Nạp danh sách lớp cho khung nhập Thông tin (cboLophoc)
            MaiHuong.FillCombo("select MaLop, TenLop from Lop_Hoc order by TenLop",
                               cboLophoc, "MaLop", "TenLop");
            cboLophoc.SelectedIndex = -1;

            cboPhonghoc.DropDownStyle = ComboBoxStyle.DropDown;
            LoadPhongHoc();

            txtMalichhoc.ReadOnly = true;
            txtMalichhoc.Enabled = false;
            txtMalichhoc.TabStop = false;

            txtGiangvien.ReadOnly = true;
            txtGiangvien.Enabled = false;
            txtGiangvien.TabStop = false;

            txtThoigian.ReadOnly = true;
            txtThoigian.Enabled = false;
            txtThoigian.TabStop = false;

            daNap = true;
            Loaddanhsach();
            BatTatNhap(false);
            ApDungPhanQuyen();
        }

        // ================= HÀM CỦA FORM =================

        private void HienThiChiTiet()
        {
            if (dgridLichhoc.CurrentRow == null || !dgridLichhoc.Columns.Contains("DiemDanh")) return;
            DataGridViewRow r = dgridLichhoc.CurrentRow;
            txtMalichhoc.Text = r.Cells["MaLichHoc"].Value.ToString();
            cboLophoc.SelectedValue = r.Cells["MaLop"].Value;
            dtpNgayhoc.Value = Convert.ToDateTime(r.Cells["NgayHoc"].Value);
            nudBuoiso.Value = Convert.ToInt32(r.Cells["BuoiSo"].Value);
            string ca = r.Cells["CaHoc"].Value.ToString();
            rdoCasang.Checked = ca == "Sáng";
            rdoCachieu.Checked = ca == "Chiều";
            rdoCatoi.Checked = ca == "Tối";
            cboPhonghoc.Text = r.Cells["PhongHoc"].Value.ToString();
        }

        private void ResetValues()
        {
            txtMalichhoc.Text = "";
            cboLophoc.SelectedIndex = -1;
            txtGiangvien.Text = "";
            txtThoigian.Text = "";
            dtpNgayhoc.Value = DateTime.Today;
            nudBuoiso.Value = 1;
            rdoCasang.Checked = false;
            rdoCachieu.Checked = false;
            rdoCatoi.Checked = false;
            cboPhonghoc.Text = "";
        }

        private void BatTatNhap(bool dangNhap)
        {
            ApDungPhanQuyen();
        }

        private string LayCaHoc()
        {
            if (rdoCasang.Checked) return CA_SANG;
            if (rdoCachieu.Checked) return CA_CHIEU;
            if (rdoCatoi.Checked) return CA_TOI;
            return "";
        }

        private void Loaddanhsach()
        {
            string sql = "select lh.MaLichHoc, lh.MaLop, l.TenLop, lh.BuoiSo, lh.NgayHoc, " +
                         "case when lh.CaHoc like N'Ca sáng%' then N'Sáng' when lh.CaHoc like N'Ca chiều%' then N'Chiều' else N'Tối' end as CaHoc, " +
                         "lh.PhongHoc, " +
                         "case when exists (select 1 from Phieu_Diem_Danh dd where dd.MaLichHoc = lh.MaLichHoc) " +
                         "then N'Đã điểm danh' else N'Chưa' end as DiemDanh " +
                         "from Lich_Hoc lh join Lop_Hoc l on lh.MaLop = l.MaLop " +
                         "where (@LaGiangVien = 0 or exists (" +
                         "select 1 from NHAN_VIEN nv where nv.MaNV = l.MaNV and nv.MaTK = @MaTK))";

            string tk = txtTimkiem.Text.Trim().Replace("'", "''");
            if (tk != "")
                sql += " and (l.TenLop like N'%" + tk + "%' or lh.PhongHoc like N'%" + tk + "%')";

            if (cboLoclop.SelectedValue != null && !(cboLoclop.SelectedValue is DataRowView))
            {
                int maLopLoc = Convert.ToInt32(cboLoclop.SelectedValue);
                if (maLopLoc > 0)
                    sql += " and lh.MaLop = " + maLopLoc;
            }

            if (cboLocca.SelectedIndex > 0)
                sql += " and lh.CaHoc like N'Ca " + cboLocca.Text.ToLower() + "%'";

            sql += " order by l.TenLop, lh.BuoiSo";

            bool laGiangVien = PermissionManager.IsGiangvien(Nguoidung);
            int maTK = Nguoidung == null ? 0 : Nguoidung.MaTK;
            DataTable tbl = MaiHuong.GetDataToTable(sql,
                "@LaGiangVien", laGiangVien ? 1 : 0,
                "@MaTK", maTK);

            dgridLichhoc.SelectionChanged -= dgridLichhoc_SelectionChanged;

            dgridLichhoc.Columns.Clear();
            dgridLichhoc.AutoGenerateColumns = true;
            dgridLichhoc.DataSource = tbl;
            dgridLichhoc.Columns["MaLichHoc"].HeaderText = "Mã lịch";
            dgridLichhoc.Columns["MaLop"].Visible = false;
            dgridLichhoc.Columns["TenLop"].HeaderText = "Lớp học";
            dgridLichhoc.Columns["BuoiSo"].HeaderText = "Buổi";
            dgridLichhoc.Columns["NgayHoc"].HeaderText = "Ngày học";
            dgridLichhoc.Columns["CaHoc"].HeaderText = "Ca học";
            dgridLichhoc.Columns["PhongHoc"].HeaderText = "Phòng";
            dgridLichhoc.Columns["DiemDanh"].HeaderText = "Điểm danh";
            dgridLichhoc.Columns["NgayHoc"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgridLichhoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgridLichhoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgridLichhoc.AllowUserToAddRows = false;
            dgridLichhoc.ReadOnly = true;

            foreach (DataGridViewRow r in dgridLichhoc.Rows)
                if (r.Cells["DiemDanh"].Value.ToString() == "Đã điểm danh")
                    r.DefaultCellStyle.ForeColor = Color.Gray;

            dgridLichhoc.SelectionChanged += dgridLichhoc_SelectionChanged;

            if (tbl.Rows.Count > 0)
            {
                dgridLichhoc.Rows[0].Selected = true;
                HienThiChiTiet();
                if (tbl.Rows.Count > 0)
                {
                    // Nếu đang thêm mới, tự nhảy xuống dòng có MaLichHoc lớn nhất (vừa thêm)
                    int viTri = 0;
                    int maxId = 0;
                    for (int i = 0; i < dgridLichhoc.Rows.Count; i++)
                    {
                        int id = Convert.ToInt32(dgridLichhoc.Rows[i].Cells["MaLichHoc"].Value);
                        if (id > maxId)
                        {