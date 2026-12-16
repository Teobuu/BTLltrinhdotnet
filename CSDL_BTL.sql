
-- 2. BẢNG VAI_TRO
CREATE TABLE dbo.VAI_TRO (
    MaVaiTro   INT           IDENTITY(1,1) NOT NULL,
    TenVaiTro  NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_VAI_TRO PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VAI_TRO_TenVaiTro UNIQUE (TenVaiTro)
);
GO

-- 3.BẢNG TAI_KHOAN
CREATE TABLE dbo.TAI_KHOAN (
    MaTK         INT            IDENTITY(1,1) NOT NULL,
    TenDangNhap  VARCHAR(50)    NOT NULL,
    MatKhau      NVARCHAR(255)  NOT NULL,
    NgayTao      DATE           NOT NULL CONSTRAINT DF_TAI_KHOAN_NgayTao DEFAULT (GETDATE()),
    TrangThai    NVARCHAR(20)   NOT NULL CONSTRAINT DF_TAI_KHOAN_TrangThai DEFAULT (N'Hoạt động'),
    MaVaiTro     INT            NOT NULL,
    CONSTRAINT PK_TAI_KHOAN PRIMARY KEY (MaTK),
    CONSTRAINT UQ_TAI_KHOAN_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_TAI_KHOAN_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Không hoạt động')),
    CONSTRAINT FK_TAI_KHOAN_VAI_TRO FOREIGN KEY (MaVaiTro) REFERENCES dbo.VAI_TRO(MaVaiTro)
);
GO
-- 4. BẢNG CHUC_VU
CREATE TABLE dbo.CHUC_VU (
    MaChucVu   INT            IDENTITY(1,1) NOT NULL,
    TenChucVu  NVARCHAR(100)  NOT NULL,
    CONSTRAINT PK_CHUC_VU PRIMARY KEY (MaChucVu),
    CONSTRAINT UQ_CHUC_VU_TenChucVu UNIQUE (TenChucVu)
);
GO
-- 5. BẢNG NHAN_VIEN
CREATE TABLE dbo.NHAN_VIEN (
    MaNV        INT            IDENTITY(1,1) NOT NULL,
    HoTen       NVARCHAR(100)  NOT NULL,
    GioiTinh    NVARCHAR(10)   NOT NULL,
    NgaySinh    DATE           NOT NULL,
    SDT         VARCHAR(15)    NOT NULL,
    Email       VARCHAR(100)   NOT NULL,
    DiaChi      NVARCHAR(255)  NULL,
    NgayVaoLam  DATE           NULL,
    MaTK        INT            ,
    MaChucVu    INT            ,
    CONSTRAINT PK_NHAN_VIEN PRIMARY KEY (MaNV),
    CONSTRAINT UQ_NHAN_VIEN_SDT   UNIQUE (SDT),
    CONSTRAINT UQ_NHAN_VIEN_Email UNIQUE (Email),
    CONSTRAINT UQ_NHAN_VIEN_MaTK  UNIQUE (MaTK),
    CONSTRAINT CK_NHAN_VIEN_GioiTinh   CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác')),
    CONSTRAINT CK_NHAN_VIEN_NgaySinh   CHECK (NgaySinh <= GETDATE()),
    CONSTRAINT CK_NHAN_VIEN_NgayVaoLam CHECK (NgayVaoLam <= GETDATE()),
    CONSTRAINT FK_NHAN_VIEN_TAI_KHOAN FOREIGN KEY (MaTK)     REFERENCES dbo.TAI_KHOAN(MaTK),
    CONSTRAINT FK_NHAN_VIEN_CHUC_VU   FOREIGN KEY (MaChucVu) REFERENCES dbo.CHUC_VU(MaChucVu)
);
GO
-- 6. BẢNG KHOA_HOC
CREATE TABLE dbo.KHOA_HOC (
    MaKhoa      INT            IDENTITY(1,1) NOT NULL,
    TenKhoaHoc  NVARCHAR(150)  NOT NULL,
    MoTa        NVARCHAR(MAX)  NULL,
    SoBuoiHoc   INT            NOT NULL,
    CONSTRAINT PK_KHOA_HOC PRIMARY KEY (MaKhoa),
    CONSTRAINT CK_KHOA_HOC_SoBuoiHoc CHECK (SoBuoiHoc > 0)
);
GO
-- 7. BẢNG MUC_HOC_PHI
CREATE TABLE dbo.MUC_HOC_PHI (
    MaHocPhi    INT            IDENTITY(1,1) NOT NULL,
    MaKhoa      INT            NOT NULL,
    SoTien      DECIMAL(12,0)  NOT NULL,
    NgayApDung  DATE           NOT NULL,
    NgayHetHan  DATE           NULL,
    CONSTRAINT PK_MUC_HOC_PHI PRIMARY KEY (MaHocPhi),
    CONSTRAINT CK_MUC_HOC_PHI_SoTien     CHECK (SoTien > 0),
    CONSTRAINT CK_MUC_HOC_PHI_NgayHetHan CHECK (NgayHetHan >= NgayApDung),
    CONSTRAINT FK_MUC_HOC_PHI_KHOA_HOC FOREIGN KEY (MaKhoa) REFERENCES dbo.KHOA_HOC(MaKhoa)
);
GO
-- 8. BẢNG LOP_HOC
CREATE TABLE dbo.LOP_HOC (
    MaLop        INT            IDENTITY(1,1) NOT NULL,
    TenLop       NVARCHAR(100)  NOT NULL,
    SiSoToiDa    INT            NOT NULL,
    SiSoHienTai  INT            NOT NULL CONSTRAINT DF_LOP_HOC_SiSoHienTai DEFAULT (0),
    NgayBatDau   DATE           NOT NULL,
    NgayKetThuc  DATE           NOT NULL,
    TinhTrang    NVARCHAR(30)   NOT NULL CONSTRAINT DF_LOP_HOC_TinhTrang DEFAULT (N'Đang tuyển sinh'),
    MaKhoa       INT            NOT NULL,
    MaNV         INT            NOT NULL,
    CONSTRAINT PK_LOP_HOC PRIMARY KEY (MaLop),
    CONSTRAINT CK_LOP_HOC_SiSoToiDa   CHECK (SiSoToiDa >= 0),
    CONSTRAINT CK_LOP_HOC_SiSoHienTai CHECK (SiSoHienTai >= 0 AND SiSoHienTai <= SiSoToiDa),
    CONSTRAINT CK_LOP_HOC_NgayKetThuc CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CK_LOP_HOC_TinhTrang   CHECK (TinhTrang IN (N'Đang tuyển sinh', N'Đang diễn ra', N'Đã kết thúc')),
    CONSTRAINT FK_LOP_HOC_KHOA_HOC  FOREIGN KEY (MaKhoa) REFERENCES dbo.KHOA_HOC(MaKhoa),
    CONSTRAINT FK_LOP_HOC_NHAN_VIEN FOREIGN KEY (MaNV)   REFERENCES dbo.NHAN_VIEN(MaNV)
);
GO
-- 9. BẢNG LICH_HOC
CREATE TABLE dbo.LICH_HOC (
    MaLichHoc  INT            IDENTITY(1,1) NOT NULL,
    MaLop      INT            NOT NULL,
    NgayHoc    DATE           NOT NULL,
    CaHoc      NVARCHAR(30)   NOT NULL,
    PhongHoc   NVARCHAR(50)   NOT NULL,
    BuoiSo     INT            NOT NULL,
    CONSTRAINT PK_LICH_HOC PRIMARY KEY (MaLichHoc),
    CONSTRAINT CK_LICH_HOC_CaHoc  CHECK (CaHoc IN (N'Ca sáng (8:00–10:00)', N'Ca chiều (15:00–17:00)', N'Ca tối (19:00–21:00)')),
    CONSTRAINT CK_LICH_HOC_BuoiSo CHECK (BuoiSo > 0),
    CONSTRAINT UQ_LICH_HOC_Lop_Ngay_Ca   UNIQUE (MaLop, NgayHoc, CaHoc),
    CONSTRAINT UQ_LICH_HOC_Phong_Ngay_Ca UNIQUE (PhongHoc, NgayHoc, CaHoc),
    CONSTRAINT FK_LICH_HOC_LOP_HOC FOREIGN KEY (MaLop) REFERENCES dbo.LOP_HOC(MaLop)
);
GO
-- 10. BẢNG HOC_VIEN
CREATE TABLE dbo.HOC_VIEN (
    MaHV       INT            IDENTITY(1,1) NOT NULL,
    HoTen      NVARCHAR(100)  NOT NULL,
    NgaySinh   DATE           NOT NULL,
    GioiTinh   NVARCHAR(10)   NOT NULL,
    SDT        VARCHAR(15)    NOT NULL,
    Email      VARCHAR(100)   NOT NULL,
    AnhCaNhan  NVARCHAR(255)  NULL,
    CONSTRAINT PK_HOC_VIEN PRIMARY KEY (MaHV),
    CONSTRAINT CK_HOC_VIEN_NgaySinh CHECK (NgaySinh <= GETDATE()),
    CONSTRAINT CK_HOC_VIEN_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ', N'Khác'))
);
GO
-- 11. BẢNG TRANG_THAI_DANG_KY (0: Chờ duyệt, 1: Đã duyệt, 2: Đã đóng học phí, 3: Đã hủy đăng ký)
CREATE TABLE dbo.TRANG_THAI_DANG_KY (
    MaTrangThai   INT           IDENTITY(0,1) NOT NULL,
    TenTrangThai  NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_TRANG_THAI_DANG_KY PRIMARY KEY (MaTrangThai),
    CONSTRAINT UQ_TRANG_THAI_DANG_KY_Ten UNIQUE (TenTrangThai)
);
GO

-- 12. BẢNG PHIEU_DANG_KY
CREATE TABLE dbo.PHIEU_DANG_KY (
    MaDK            INT            IDENTITY(1,1) NOT NULL,
    MaHV            INT            NOT NULL,
    MaLop           INT            NOT NULL,
    MaNV            INT            NULL,
    MaTrangThai     INT            NOT NULL CONSTRAINT DF_PHIEU_DANG_KY_TrangThai DEFAULT (0),
    NgayDangKy      DATE           NOT NULL CONSTRAINT DF_PHIEU_DANG_KY_NgayDK DEFAULT (GETDATE()),
    NgayDuyet       DATE           NULL,
    HocPhiPhaiDong  DECIMAL(12,0)  NOT NULL,
    LyDoHuy         NVARCHAR(255)  NULL,
    NgayHuy         DATE           NULL,
    CONSTRAINT PK_PHIEU_DANG_KY PRIMARY KEY (MaDK),
    CONSTRAINT CK_PHIEU_DANG_KY_HocPhi CHECK (HocPhiPhaiDong > 0),
    CONSTRAINT CK_PHIEU_DANG_KY_Huy CHECK (
        (MaTrangThai = 3 AND NgayHuy IS NOT NULL)
        OR (MaTrangThai <> 3 AND NgayHuy IS NULL)
    ),
    CONSTRAINT FK_PHIEU_DANG_KY_HOC_VIEN   FOREIGN KEY (MaHV)        REFERENCES dbo.HOC_VIEN(MaHV),
    CONSTRAINT FK_PHIEU_DANG_KY_LOP_HOC    FOREIGN KEY (MaLop)       REFERENCES dbo.LOP_HOC(MaLop),
    CONSTRAINT FK_PHIEU_DANG_KY_NHAN_VIEN  FOREIGN KEY (MaNV)        REFERENCES dbo.NHAN_VIEN(MaNV),
    CONSTRAINT FK_PHIEU_DANG_KY_TRANG_THAI FOREIGN KEY (MaTrangThai) REFERENCES dbo.TRANG_THAI_DANG_KY(MaTrangThai)
);
GO
-- 13. BẢNG PHIEU_THANH_TOAN
CREATE TABLE dbo.PHIEU_THANH_TOAN (
    MaTT               INT            IDENTITY(1,1) NOT NULL,
    MaDK               INT            NOT NULL,
    MaNV               INT            NOT NULL,
    LoaiPhieu          NVARCHAR(10)   NOT NULL,
    SoTien             DECIMAL(12,0)  NOT NULL,
    NgayThanhToan      DATE           NOT NULL CONSTRAINT DF_PHIEU_THANH_TOAN_Ngay DEFAULT (GETDATE()),
    HinhThucThanhToan  NVARCHAR(20)   NOT NULL,
    CONSTRAINT PK_PHIEU_THANH_TOAN PRIMARY KEY (MaTT),
    CONSTRAINT CK_PHIEU_THANH_TOAN_Loai CHECK (LoaiPhieu IN (N'Thu', N'Hoàn')),
    CONSTRAINT CK_PHIEU_THANH_TOAN_SoTien CHECK (
        (LoaiPhieu = N'Thu'  AND SoTien > 0) OR
        (LoaiPhieu = N'Hoàn' AND SoTien < 0)
    ),
    CONSTRAINT UQ_PHIEU_THANH_TOAN_DK_Loai UNIQUE (MaDK, LoaiPhieu),
    CONSTRAINT FK_PHIEU_THANH_TOAN_PHIEU_DK  FOREIGN KEY (MaDK) REFERENCES dbo.PHIEU_DANG_KY(MaDK),
    CONSTRAINT FK_PHIEU_THANH_TOAN_NHAN_VIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHAN_VIEN(MaNV)
);
GO
-- 14. BẢNG PHIEU_DIEM_DANH
CREATE TABLE dbo.PHIEU_DIEM_DANH (
    MaDD               INT            IDENTITY(1,1) NOT NULL,
    MaDK               INT            NOT NULL,
    MaLichHoc          INT            NOT NULL,
    TrangThaiDiemDanh  NVARCHAR(20)   NOT NULL,
    ThoiGianGhiNhan    DATE           NOT NULL CONSTRAINT DF_PHIEU_DIEM_DANH_TG DEFAULT (GETDATE()),
    MaNV               INT            NOT NULL,
    LyDoVang           NVARCHAR(255)  NULL,
    CONSTRAINT PK_PHIEU_DIEM_DANH PRIMARY KEY (MaDD),
    CONSTRAINT UQ_PHIEU_DIEM_DANH_DK_Lich UNIQUE (MaDK, MaLichHoc),
    CONSTRAINT FK_PHIEU_DIEM_DANH_PHIEU_DK  FOREIGN KEY (MaDK)      REFERENCES dbo.PHIEU_DANG_KY(MaDK),
    CONSTRAINT FK_PHIEU_DIEM_DANH_LICH_HOC  FOREIGN KEY (MaLichHoc) REFERENCES dbo.LICH_HOC(MaLichHoc),
    CONSTRAINT FK_PHIEU_DIEM_DANH_NHAN_VIEN FOREIGN KEY (MaNV)      REFERENCES dbo.NHAN_VIEN(MaNV)
);
GO
-- 15. BẢNG LICH_SU_CHUYEN_LOP
CREATE TABLE dbo.LICH_SU_CHUYEN_LOP (
    MaLS          INT            IDENTITY(1,1) NOT NULL,
    MaDK          INT            NOT NULL,
    MaLopCu       INT            NOT NULL,
    MaLopMoi      INT            NOT NULL,
    BuoiCuoiCung  INT            NOT NULL,
    NgayChuyen    DATE           NOT NULL CONSTRAINT DF_LICH_SU_CHUYEN_LOP_Ngay DEFAULT (GETDATE()),
    LyDo          NVARCHAR(255)  NULL,
    CONSTRAINT PK_LICH_SU_CHUYEN_LOP PRIMARY KEY (MaLS),
    CONSTRAINT CK_LICH_SU_CHUYEN_LOP_Buoi    CHECK (BuoiCuoiCung >= 0),
    CONSTRAINT CK_LICH_SU_CHUYEN_LOP_KhacLop CHECK (MaLopCu <> MaLopMoi),
    CONSTRAINT FK_LICH_SU_CHUYEN_LOP_PHIEU_DK FOREIGN KEY (MaDK)     REFERENCES dbo.PHIEU_DANG_KY(MaDK),
    CONSTRAINT FK_LICH_SU_CHUYEN_LOP_LOP_CU   FOREIGN KEY (MaLopCu)  REFERENCES dbo.LOP_HOC(MaLop),
    CONSTRAINT FK_LICH_SU_CHUYEN_LOP_LOP_MOI  FOREIGN KEY (MaLopMoi) REFERENCES dbo.LOP_HOC(MaLop)
);
GO
-- 16. DỮ LIỆU DANH MỤC MẪU
INSERT INTO dbo.VAI_TRO (TenVaiTro)
VALUES (N'Admin'), (N'Kế toán'), (N'Giảng viên'), (N'Nhân viên tuyển sinh');

INSERT INTO dbo.CHUC_VU (TenChucVu)
VALUES (N'Admin'), (N'Kế toán'), (N'Giảng viên'), (N'Nhân viên tuyển sinh');

-- IDENTITY(0,1) => mã 0, 1, 2, 3 theo đúng thứ tự dưới đây
INSERT INTO dbo.TRANG_THAI_DANG_KY (TenTrangThai)
VALUES (N'Chờ duyệt'), (N'Đã duyệt'), (N'Đã đóng học phí'), (N'Đã hủy đăng ký');
GO
/* ===== 2. TÀI KHOẢN (14 tài khoản, mật khẩu mẫu Abc@12345 đã băm SHA-256) ===== */
INSERT INTO dbo.TAI_KHOAN (TenDangNhap, MatKhau, MaVaiTro)
SELECT v.TenDangNhap,
       CONVERT(NVARCHAR(255), CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', N'Abc@12345'), 2)),
       vt.MaVaiTro
FROM (VALUES
    ('admin',      N'Admin'),
    ('tuyensinh1', N'Nhân viên tuyển sinh'),
    ('tuyensinh2', N'Nhân viên tuyển sinh'),
    ('ketoan1',    N'Kế toán'),
    ('gv01', N'Giảng viên'), ('gv02', N'Giảng viên'), ('gv03', N'Giảng viên'),
    ('gv04', N'Giảng viên'), ('gv05', N'Giảng viên'), ('gv06', N'Giảng viên'),
    ('gv07', N'Giảng viên'), ('gv08', N'Giảng viên'), ('gv09', N'Giảng viên'),
    ('gv10', N'Giảng viên')
) AS v(TenDangNhap, TenVaiTro)
JOIN dbo.VAI_TRO vt ON vt.TenVaiTro = v.TenVaiTro;

/* ===== 3. NHÂN VIÊN: 1 admin, 2 tuyển sinh, 1 kế toán, 10 giảng viên ===== */
INSERT INTO dbo.NHAN_VIEN (HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, NgayVaoLam, MaTK, MaChucVu)
SELECT v.HoTen, v.GioiTinh, CONVERT(DATE, v.NgaySinh, 23), v.SDT, v.Email, v.DiaChi,
       CONVERT(DATE, v.NgayVaoLam, 23), tk.MaTK, cv.MaChucVu
FROM (VALUES
 (N'Nguyễn Văn Quản',   N'Nam', '1985-03-12', '0901000001', 'admin@trungtam.edu.vn',     N'12 Trần Duy Hưng, Cầu Giấy, Hà Nội',   '2020-01-02', 'admin',      N'Admin'),
 (N'Trần Thị Mai Anh',  N'Nữ',  '1996-05-20', '0901000002', 'maianh.ts@trungtam.edu.vn', N'45 Nguyễn Trãi, Thanh Xuân, Hà Nội',  '2022-03-01', 'tuyensinh1', N'Nhân viên tuyển sinh'),
 (N'Lê Hoàng Nam',      N'Nam', '1998-09-08', '0901000003', 'nam.ts@trungtam.edu.vn',    N'8 Láng Hạ, Đống Đa, Hà Nội',           '2023-06-15', 'tuyensinh2', N'Nhân viên tuyển sinh'),
 (N'Phạm Thu Hà',       N'Nữ',  '1990-11-25', '0901000004', 'ha.kt@trungtam.edu.vn',     N'27 Lê Văn Lương, Thanh Xuân, Hà Nội',  '2021-02-10', 'ketoan1',    N'Kế toán'),
 (N'Nguyễn Minh Tuấn',  N'Nam', '1988-04-17', '0901000005', 'tuan.gv@trungtam.edu.vn',   N'33 Xuân Thủy, Cầu Giấy, Hà Nội',       '2021-09-01', 'gv01',       N'Giảng viên'),
 (N'Trần Quốc Bảo',     N'Nam', '1986-08-09', '0901000006', 'bao.gv@trungtam.edu.vn',    N'90 Nguyễn Chí Thanh, Đống Đa, Hà Nội', '2021-09-01', 'gv02',       N'Giảng viên'),
 (N'Lê Thị Hương',      N'Nữ',  '1991-02-14', '0901000007', 'huong.gv@trungtam.edu.vn',  N'15 Kim Mã, Ba Đình, Hà Nội',           '2022-01-10', 'gv03',       N'Giảng viên'),
 (N'Phạm Đức Anh',      N'Nam', '1989-12-30', '0901000008', 'ducanh.gv@trungtam.edu.vn',N'21 Giải Phóng, Hai Bà Trưng, Hà Nội', '2022-05-16', 'gv04',       N'Giảng viên'),
 (N'Hoàng Thị Lan',     N'Nữ',  '1993-06-21', '0901000009', 'lan.gv@trungtam.edu.vn',    N'6 Hoàng Quốc Việt, Cầu Giấy, Hà Nội',  '2022-08-22', 'gv05',       N'Giảng viên'),
 (N'Vũ Văn Hùng',       N'Nam', '1987-10-05', '0901000010', 'hung.gv@trungtam.edu.vn',   N'102 Tây Sơn, Đống Đa, Hà Nội',         '2023-02-01', 'gv06',       N'Giảng viên'),
 (N'Đặng Thu Trang',    N'Nữ',  '1992-01-28', '0901000011', 'trang.gv@trungtam.edu.vn',  N'58 Hồ Tùng Mậu, Nam Từ Liêm, Hà Nội',  '2023-03-20', 'gv07',       N'Giảng viên'),
 (N'Bùi Quang Huy',     N'Nam', '1990-07-13', '0901000012', 'huy.gv@trungtam.edu.vn',    N'74 Nguyễn Văn Cừ, Long Biên, Hà Nội',  '2023-07-10', 'gv08',       N'Giảng viên'),
 (N'Đỗ Thị Ngọc',       N'Nữ',  '1994-03-03', '0901000013', 'ngoc.gv@trungtam.edu.vn',   N'39 Phố Huế, Hai Bà Trưng, Hà Nội',     '2024-01-08', 'gv09',       N'Giảng viên'),
 (N'Ngô Thanh Sơn',     N'Nam', '1985-09-19', '0901000014', 'son.gv@trungtam.edu.vn',    N'11 Trường Chinh, Thanh Xuân, Hà Nội',  '2024-04-15', 'gv10',       N'Giảng viên')
) AS v(HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, NgayVaoLam, TenDangNhap, TenChucVu)
JOIN dbo.TAI_KHOAN tk ON tk.TenDangNhap = v.TenDangNhap
JOIN dbo.CHUC_VU  cv ON cv.TenChucVu   = v.TenChucVu;
SELECT * FROM NHAN_VIEN
/* ===== 4. KHÓA HỌC (5 khóa) ===== */
INSERT INTO dbo.KHOA_HOC (TenKhoaHoc, MoTa, SoBuoiHoc)
VALUES
 (N'Tiếng Anh Giao tiếp Cơ bản', N'Rèn phản xạ nghe nói các tình huống giao tiếp hằng ngày cho người mới bắt đầu.', 15),
 (N'IELTS Foundation',           N'Xây nền tảng từ vựng, ngữ pháp và 4 kỹ năng cho người mới luyện thi IELTS.',  15),
 (N'Lập trình Python Cơ bản',    N'Làm quen tư duy lập trình, cú pháp Python, cấu trúc dữ liệu và bài tập thực hành.', 10),
 (N'Thiết kế Đồ họa Photoshop',  N'Sử dụng Photoshop để chỉnh sửa ảnh, thiết kế banner, poster cơ bản.',          10),
 (N'Tin học Văn phòng MOS',      N'Thành thạo Word, Excel, PowerPoint theo chuẩn chứng chỉ MOS.',10);
 SELECT * FROM KHOA_HOC
/* ===== 5. MỨC HỌC PHÍ (mỗi khóa 1 mức đang áp dụng) ===== */
INSERT INTO dbo.MUC_HOC_PHI (MaKhoa, SoTien, NgayApDung, NgayHetHan)
SELECT k.MaKhoa, v.SoTien, CONVERT(DATE, '2026-01-01', 23), NULL
FROM (VALUES
    (N'Tiếng Anh Giao tiếp Cơ bản', 2400000),
    (N'IELTS Foundation',           4500000),
    (N'Lập trình Python Cơ bản',    3200000),
    (N'Thiết kế Đồ họa Photoshop',  2800000),
    (N'Tin học Văn phòng MOS',      2000000)
) AS v(TenKhoaHoc, SoTien)
JOIN dbo.KHOA_HOC k ON k.TenKhoaHoc = v.TenKhoaHoc;
SELECT * FROM MUC_HOC_PHI

/* ===== 6. LỚP HỌC: mỗi khóa 3 lớp (đã kết thúc / đang diễn ra / đang tuyển sinh) ===== */
-- Gap = số ngày từ buổi 1 đến buổi 2 trong tuần (2 buổi/tuần)
IF OBJECT_ID('tempdb..#Cfg') IS NOT NULL DROP TABLE #Cfg;

CREATE TABLE #Cfg (
    TenLop NVARCHAR(100), TenKhoaHoc NVARCHAR(150), NgayBD DATE, Gap INT,
    CaHoc NVARCHAR(30), Phong NVARCHAR(50), TinhTrang NVARCHAR(30),
    GV VARCHAR(50), SiSoToiDa INT
);

INSERT INTO #Cfg (TenLop, TenKhoaHoc, NgayBD, Gap, CaHoc, Phong, TinhTrang, GV, SiSoToiDa)
VALUES
 -- Đã kết thúc
 (N'Giao tiếp CB - K01',     N'Tiếng Anh Giao tiếp Cơ bản', '2026-07-06', 2, N'Ca sáng',  N'P101', N'Đã kết thúc', 'gv01', 25),
 (N'IELTS Foundation - K01', N'IELTS Foundation',           '2026-07-07', 2, N'Ca chiều', N'P102', N'Đã kết thúc', 'gv02', 20),
 (N'Python CB - K01',        N'Lập trình Python Cơ bản',    '2026-07-08', 2, N'Ca tối',   N'P103', N'Đã kết thúc', 'gv03', 20),
 (N'Photoshop - K01',        N'Thiết kế Đồ họa Photoshop',  '2026-07-06', 3, N'Ca sáng',  N'P104', N'Đã kết thúc', 'gv04', 15),
 (N'Tin học MOS - K01',      N'Tin học Văn phòng MOS',      '2026-07-07', 2, N'Ca chiều', N'P105', N'Đã kết thúc', 'gv05', 25),
 -- Đang diễn ra (khóa 10 buổi khai giảng tháng 11 để hôm nay vẫn đang học)
 (N'Giao tiếp CB - K02',     N'Tiếng Anh Giao tiếp Cơ bản', '2026-10-19', 2, N'Ca sáng',  N'P101', N'Đang diễn ra', 'gv06', 25),
 (N'IELTS Foundation - K02', N'IELTS Foundation',           '2026-10-20', 2, N'Ca chiều', N'P102', N'Đang diễn ra', 'gv07', 20),
 (N'Python CB - K02',        N'Lập trình Python Cơ bản',    '2026-11-11', 2, N'Ca tối',   N'P103', N'Đang diễn ra', 'gv08', 20),
 (N'Photoshop - K02',        N'Thiết kế Đồ họa Photoshop',  '2026-11-09', 3, N'Ca sáng',  N'P104', N'Đang diễn ra', 'gv09', 15),
 (N'Tin học MOS - K02',      N'Tin học Văn phòng MOS',      '2026-11-10', 2, N'Ca chiều', N'P105', N'Đang diễn ra', 'gv10', 25),
 -- Đang tuyển sinh
 (N'Giao tiếp CB - K03',     N'Tiếng Anh Giao tiếp Cơ bản', '2027-03-01', 2, N'Ca sáng',  N'P101', N'Đang tuyển sinh', 'gv01', 25),
 (N'IELTS Foundation - K03', N'IELTS Foundation',           '2027-03-02', 2, N'Ca chiều', N'P102', N'Đang tuyển sinh', 'gv02', 20),
 (N'Python CB - K03',        N'Lập trình Python Cơ bản',    '2027-03-03', 2, N'Ca tối',   N'P103', N'Đang tuyển sinh', 'gv03', 20),
 (N'Photoshop - K03',        N'Thiết kế Đồ họa Photoshop',  '2027-03-01', 3, N'Ca sáng',  N'P104', N'Đang tuyển sinh', 'gv04', 15),
 (N'Tin học MOS - K03',      N'Tin học Văn phòng MOS',      '2027-03-02', 2, N'Ca chiều', N'P105', N'Đang tuyển sinh', 'gv05', 25);

-- NgayKetThuc = ngày của buổi học cuối cùng (tính theo SoBuoiHoc của khóa)
INSERT INTO dbo.LOP_HOC (TenLop, SiSoToiDa, SiSoHienTai, NgayBatDau, NgayKetThuc, TinhTrang, MaKhoa, MaNV)
SELECT c.TenLop, c.SiSoToiDa, 0, c.NgayBD,
       DATEADD(DAY, 7 * ((k.SoBuoiHoc - 1) / 2)
                    + CASE WHEN (k.SoBuoiHoc - 1) % 2 = 0 THEN 0 ELSE c.Gap END, c.NgayBD),
       c.TinhTrang, k.MaKhoa, nv.MaNV
FROM #Cfg c
JOIN dbo.KHOA_HOC  k  ON k.TenKhoaHoc = c.TenKhoaHoc
JOIN dbo.TAI_KHOAN tk ON tk.TenDangNhap = c.GV
JOIN dbo.NHAN_VIEN nv ON nv.MaTK = tk.MaTK;
SELECT * FROM LOP_HOC;

/* ===== 7. LỊCH HỌC: mỗi lớp 2 buổi/tuần, đủ số buổi của khóa ===== */
;WITH Nums AS (
    SELECT TOP (20) CAST(ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS INT) AS n
    FROM sys.all_objects
),
CauHinh AS (
    -- Gap = số ngày từ buổi 1 đến buổi 2 trong tuần
    SELECT * FROM (VALUES
        (N'Tiếng Anh Giao tiếp Cơ bản', 2, N'Ca sáng (8:00–10:00)',    N'P101'),
        (N'IELTS Foundation',           2, N'Ca chiều (15:00–17:00)',  N'P102'),
        (N'Lập trình Python Cơ bản',    2, N'Ca tối (19:00–21:00)',    N'P103'),
        (N'Thiết kế Đồ họa Photoshop',  3, N'Ca sáng (8:00–10:00)',    N'P104'),
        (N'Tin học Văn phòng MOS',      2, N'Ca chiều (15:00–17:00)',  N'P105')
    ) AS x(TenKhoaHoc, Gap, CaHoc, Phong)
)
INSERT INTO dbo.LICH_HOC (MaLop, NgayHoc, CaHoc, PhongHoc, BuoiSo)
SELECT l.MaLop,
       DATEADD(DAY, 7 * ((n.n - 1) / 2) + CASE WHEN (n.n - 1) % 2 = 0 THEN 0 ELSE c.Gap END, l.NgayBatDau),
       c.CaHoc, c.Phong, n.n
FROM dbo.LOP_HOC l
JOIN dbo.KHOA_HOC k ON k.MaKhoa = l.MaKhoa
JOIN CauHinh c      ON c.TenKhoaHoc = k.TenKhoaHoc
JOIN Nums n         ON n.n <= k.SoBuoiHoc;
GO
SELECT * FROM LICH_HOC

/* ===== 8. HỌC VIÊN (50 người) ===== */
INSERT INTO dbo.HOC_VIEN (HoTen, NgaySinh, GioiTinh, SDT, Email)
SELECT v.HoTen, CONVERT(DATE, v.NgaySinh, 23), v.GioiTinh,
       '0912' + RIGHT('000000' + CAST(v.STT AS VARCHAR(6)), 6),
       'hocvien' + RIGHT('000' + CAST(v.STT AS VARCHAR(3)), 3) + '@gmail.com'
FROM (VALUES
 (1,  N'Nguyễn Văn An',     N'Nam', '2003-05-14'), (2,  N'Trần Thị Bích',    N'Nữ',  '2004-02-20'),
 (3,  N'Lê Hoàng Cường',    N'Nam', '2001-11-08'), (4,  N'Phạm Thị Dung',    N'Nữ',  '2002-07-25'),
 (5,  N'Hoàng Văn Đạt',     N'Nam', '1999-09-30'), (6,  N'Vũ Thị Giang',     N'Nữ',  '2005-01-12'),
 (7,  N'Đặng Minh Hải',     N'Nam', '2000-03-18'), (8,  N'Bùi Thị Hạnh',     N'Nữ',  '2003-12-05'),
 (9,  N'Đỗ Quang Huy',      N'Nam', '2004-06-22'), (10, N'Ngô Thị Hoa',      N'Nữ',  '1998-08-15'),
 (11, N'Dương Văn Khánh',   N'Nam', '2002-04-03'), (12, N'Lý Thị Lan',       N'Nữ',  '2001-10-27'),
 (13, N'Trịnh Đức Long',    N'Nam', '1997-01-19'), (14, N'Phan Thị Mai',     N'Nữ',  '2005-05-09'),
 (15, N'Đinh Văn Nam',      N'Nam', '2003-08-21'), (16, N'Nguyễn Thị Ngọc',  N'Nữ',  '2004-11-30'),
 (17, N'Lê Minh Phúc',      N'Nam', '2000-02-14'), (18, N'Trần Thị Quyên',   N'Nữ',  '2002-09-06'),
 (19, N'Phạm Văn Quân',     N'Nam', '1996-12-23'), (20, N'Hoàng Thị Thảo',   N'Nữ',  '2003-03-17'),
 (21, N'Vũ Đình Sơn',       N'Nam', '2001-07-01'), (22, N'Đặng Thị Thu',     N'Nữ',  '2005-10-10'),
 (23, N'Bùi Văn Tài',       N'Nam', '1999-05-28'), (24, N'Đỗ Thị Trang',     N'Nữ',  '2004-01-25'),
 (25, N'Ngô Anh Tuấn',      N'Nam', '2002-06-13'), (26, N'Dương Thị Uyên',   N'Nữ',  '2000-12-02'),
 (27, N'Lý Văn Việt',       N'Nam', '2003-09-19'), (28, N'Trịnh Thị Vân',    N'Nữ',  '2001-04-08'),
 (29, N'Phan Văn Vinh',     N'Nam', '1995-11-16'), (30, N'Đinh Thị Xuân',    N'Nữ',  '2005-07-23'),
 (31, N'Nguyễn Hữu Bảo',    N'Nam', '2006-03-05'), (32, N'Trần Ngọc Châu',   N'Nữ',  '2006-08-18'),
 (33, N'Lê Thanh Dũng',     N'Nam', '1994-02-11'), (34, N'Phạm Thị Diệp',    N'Nữ',  '2003-10-29'),
 (35, N'Hoàng Gia Hưng',    N'Nam', '2004-04-16'), (36, N'Vũ Thị Hồng',      N'Nữ',  '2002-01-31'),
 (37, N'Đặng Quốc Khải',    N'Nam', '2005-12-14'), (38, N'Bùi Thị Kim',      N'Nữ',  '1998-06-07'),
 (39, N'Đỗ Văn Lộc',        N'Nam', '2000-09-24'), (40, N'Ngô Thị Linh',     N'Nữ',  '2001-02-09'),
 (41, N'Dương Minh Nhật',   N'Nam', '2006-11-21'), (42, N'Lý Thị Oanh',      N'Nữ',  '2003-05-30'),
 (43, N'Trịnh Văn Phong',   N'Nam', '1997-08-12'), (44, N'Phan Thị Phương',  N'Nữ',  '2004-03-27'),
 (45, N'Đinh Công Thành',   N'Nam', '2002-10-04'), (46, N'Nguyễn Thị Thủy',  N'Nữ',  '1999-01-15'),
 (47, N'Lê Văn Toàn',       N'Nam', '2005-09-02'), (48, N'Trần Thị Tuyết',   N'Nữ',  '2000-07-11'),
 (49, N'Phạm Hữu Trí',      N'Nam', '2003-02-26'), (50, N'Hoàng Thị Yến',    N'Nữ',  '2004-12-18')
) AS v(STT, HoTen, GioiTinh, NgaySinh)
ORDER BY v.STT;
GO
SELECT * FROM dbo.HOC_VIEN;