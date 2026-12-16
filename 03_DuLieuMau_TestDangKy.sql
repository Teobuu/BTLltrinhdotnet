/* =====================================================================
   Script dữ liệu mẫu cho bảng PHIEU_DANG_KY & PHIEU_THANH_TOAN
   Dùng để test đầy đủ các chức năng của frmDangKy + merge test với
   FrmDiemdanhvabaocao & FrmTracuulichsudiemdanh của bạn Lan.
   An toàn khi chạy trên CSDL chung của nhóm (chỉ thêm nếu chưa có phiếu).
   ===================================================================== */
USE QuanLyTrungTam;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PHIEU_DANG_KY)
BEGIN
    DECLARE @MaNV_TS INT = (SELECT TOP 1 nv.MaNV FROM dbo.NHAN_VIEN nv JOIN dbo.CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu WHERE cv.TenChucVu = N'Nhân viên tuyển sinh');
    DECLARE @MaNV_KT INT = (SELECT TOP 1 nv.MaNV FROM dbo.NHAN_VIEN nv JOIN dbo.CHUC_VU cv ON cv.MaChucVu = nv.MaChucVu WHERE cv.TenChucVu = N'Kế toán');

    -- Lấy mã lớp theo tên trong script CSDL chung của nhóm
    DECLARE @Lop_GT_K02 INT = (SELECT TOP 1 MaLop FROM dbo.LOP_HOC WHERE TenLop = N'Giao tiếp CB - K02'); -- Đang diễn ra (test điểm danh + chuyển lớp + hủy)
    DECLARE @Lop_GT_K03 INT = (SELECT TOP 1 MaLop FROM dbo.LOP_HOC WHERE TenLop = N'Giao tiếp CB - K03'); -- Đang tuyển sinh (test đăng ký mới + duyệt + chuyển sang)
    DECLARE @Lop_PY_K02 INT = (SELECT TOP 1 MaLop FROM dbo.LOP_HOC WHERE TenLop = N'Python CB - K02');    -- Đang diễn ra
    DECLARE @Lop_PY_K03 INT = (SELECT TOP 1 MaLop FROM dbo.LOP_HOC WHERE TenLop = N'Python CB - K03');    -- Đang tuyển sinh

    -- 1) Phiếu Chờ duyệt (MaTrangThai = 0) -> Test nút Duyệt & Từ chối
    INSERT INTO dbo.PHIEU_DANG_KY (MaHV, MaLop, MaNV, MaTrangThai, NgayDangKy, NgayDuyet, HocPhiPhaiDong)
    VALUES
        (1, @Lop_GT_K03, NULL, 0, CAST(GETDATE() AS DATE), NULL, 2400000),
        (2, @Lop_PY_K03, NULL, 0, CAST(GETDATE() AS DATE), NULL, 3200000);

    -- 2) Phiếu Đã duyệt (MaTrangThai = 1) -> Test Chuyển lớp & Hủy chưa đóng phí
    INSERT INTO dbo.PHIEU_DANG_KY (MaHV, MaLop, MaNV, MaTrangThai, NgayDangKy, NgayDuyet, HocPhiPhaiDong)
    VALUES
        (3, @Lop_GT_K03, @MaNV_TS, 1, DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), 2400000);

    -- 3) Phiếu Đã đóng học phí (MaTrangThai = 2) -> Test Chuyển lớp, Hủy hoàn phí, VÀ test ngay Form Điểm danh của bạn Lan!
    INSERT INTO dbo.PHIEU_DANG_KY (MaHV, MaLop, MaNV, MaTrangThai, NgayDangKy, NgayDuyet, HocPhiPhaiDong)
    VALUES
        (4, @Lop_GT_K02, @MaNV_TS, 2, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, -19, CAST(GETDATE() AS DATE)), 2400000),
        (5, @Lop_GT_K02, @MaNV_TS, 2, DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, -19, CAST(GETDATE() AS DATE)), 2400000),
        (6, @Lop_GT_K03, @MaNV_TS, 2, DATEADD(DAY, -3,  CAST(GETDATE() AS DATE)), DATEADD(DAY, -2,  CAST(GETDATE() AS DATE)), 2400000),
        (7, @Lop_PY_K02, @MaNV_TS, 2, DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), DATEADD(DAY, -9,  CAST(GETDATE() AS DATE)), 3200000);

    -- Ghi nhận phiếu Thu tương ứng cho các phiếu Đã đóng học phí (MaTrangThai = 2)
    INSERT INTO dbo.PHIEU_THANH_TOAN (MaDK, MaNV, LoaiPhieu, SoTien, NgayThanhToan, HinhThucThanhToan)
    SELECT MaDK, @MaNV_KT, N'Thu', HocPhiPhaiDong, NgayDuyet, N'Chuyển khoản'
    FROM dbo.PHIEU_DANG_KY
    WHERE MaTrangThai = 2;

    -- Đồng bộ lại SiSoHienTai cho tất cả các lớp dựa trên số phiếu Đã duyệt (1) & Đã đóng học phí (2)
    UPDATE l
    SET l.SiSoHienTai = ISNULL(x.SoHV, 0)
    FROM dbo.LOP_HOC l
    LEFT JOIN (
        SELECT MaLop, COUNT(*) AS SoHV
        FROM dbo.PHIEU_DANG_KY
        WHERE MaTrangThai IN (1, 2)
        GROUP BY MaLop
    ) x ON x.MaLop = l.MaLop;
END
GO

-- Kiểm tra nhanh kết quả sau khi chạy
SELECT dk.MaDK, hv.HoTen, l.TenLop, l.SiSoHienTai, l.SiSoToiDa, dk.NgayDangKy, tt.TenTrangThai, dk.HocPhiPhaiDong
FROM dbo.PHIEU_DANG_KY dk
JOIN dbo.HOC_VIEN hv ON hv.MaHV = dk.MaHV
JOIN dbo.LOP_HOC l ON l.MaLop = dk.MaLop
JOIN dbo.TRANG_THAI_DANG_KY tt ON tt.MaTrangThai = dk.MaTrangThai
ORDER BY dk.MaDK;
GO
