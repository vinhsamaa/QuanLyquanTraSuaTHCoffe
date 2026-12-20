/* =====================================================================
   TH Coffee and Tea - Phần 3: Hàm, thủ tục lưu trữ và view

   ===================================================================== */
USE THCoffeeTea;
GO

/* =====================================================================
   A. HÀM
   ===================================================================== */

-- A1. Hạng thành viên theo điểm tích lũy (ngưỡng do nhóm tự đặt)
CREATE OR ALTER FUNCTION dbo.fn_HangThanhVien (@Diem INT)
RETURNS NVARCHAR(20)
AS
BEGIN
    RETURN CASE WHEN @Diem >= 500 THEN N'Kim Cương'
                WHEN @Diem >= 200 THEN N'Vàng'
                ELSE N'Bạc' END;
END;
GO

-- A2. Giá 1 ly theo size. Trả về NULL nếu món không bán, hết hàng hoặc không có size đó
CREATE OR ALTER FUNCTION dbo.fn_GiaSanPham (@MaSanPham INT, @KichCo CHAR(1))
RETURNS DECIMAL(11,2)
AS
BEGIN
    DECLARE @gia DECIMAL(11,2);
    SELECT @gia = CASE WHEN @KichCo = 'M' THEN sp.GiaSizeM
                       WHEN @KichCo = 'L' THEN sp.GiaSizeL END
    FROM SAN_PHAM sp
    JOIN DANH_MUC dm ON dm.MaDanhMuc = sp.MaDanhMuc
    WHERE sp.MaSanPham = @MaSanPham
      AND dm.LoaiDanhMuc = 'DoUong'
      AND sp.TrangThaiBan = 'ConHang';
    RETURN @gia;
END;
GO

-- A3. Tổng tiền topping của 1 ly (một dòng chi tiết)
CREATE OR ALTER FUNCTION dbo.fn_TongTienTopping (@MaChiTietHD INT)
RETURNS DECIMAL(11,2)
AS
BEGIN
    DECLARE @tong DECIMAL(11,2);
    SELECT @tong = ISNULL(SUM(DonGia * SoLuong), 0)
    FROM CHI_TIET_TOPPING
    WHERE MaChiTietHD = @MaChiTietHD;
    RETURN @tong;
END;
GO

-- A4. Số tiền được giảm. Trả về 0 nếu mã hết hạn hoặc đơn chưa đủ giá trị tối thiểu
CREATE OR ALTER FUNCTION dbo.fn_TinhGiamGia (@MaKhuyenMai INT, @TongTien DECIMAL(11,2), @ThoiDiem DATETIME)
RETURNS DECIMAL(11,2)
AS
BEGIN
    DECLARE @giam DECIMAL(11,2) = 0;
    SELECT @giam = CASE WHEN LoaiGiam = 'PhanTram'
                        THEN ROUND(@TongTien * GiaTriGiam / 100, 0)
                        ELSE GiaTriGiam END
    FROM KHUYEN_MAI
    WHERE MaKhuyenMai = @MaKhuyenMai
      AND @ThoiDiem BETWEEN NgayBatDau AND NgayKetThuc
      AND @TongTien >= DonToiThieu;
    IF @giam > @TongTien SET @giam = @TongTien;
    RETURN @giam;
END;
GO

-- A5. Sinh mã hóa đơn dạng HDnnnnnn (đúng 8 ký tự), tăng dần
CREATE OR ALTER FUNCTION dbo.fn_SinhMaHoaDon ()
RETURNS CHAR(8)
AS
BEGIN
    DECLARE @so INT;
    SELECT @so = ISNULL(MAX(CAST(SUBSTRING(MaHoaDon, 3, 6) AS INT)), 0) + 1
    FROM HOA_DON;
    RETURN 'HD' + RIGHT('000000' + CAST(@so AS VARCHAR(6)), 6);
END;
GO

-- A6. Nguyên liệu cần dùng cho cả hóa đơn (gồm cả topping), dùng để trừ hoặc hoàn kho
CREATE OR ALTER FUNCTION dbo.fn_NguyenLieuCan (@MaHoaDon CHAR(8))
RETURNS TABLE
AS
RETURN
(
    SELECT x.MaNguyenLieu, SUM(x.SoLuongCan) AS SoLuongCan
    FROM (
        SELECT ct.MaNguyenLieu, c.SoLuong * ct.DinhLuong AS SoLuongCan
        FROM CHI_TIET_HOA_DON c
        JOIN CONG_THUC ct ON ct.MaSanPham = c.MaSanPham AND ct.KichCo = c.KichCo
        WHERE c.MaHoaDon = @MaHoaDon
        UNION ALL
        SELECT ct.MaNguyenLieu, c.SoLuong * t.SoLuong * ct.DinhLuong
        FROM CHI_TIET_HOA_DON c
        JOIN CHI_TIET_TOPPING t ON t.MaChiTietHD = c.MaChiTietHD
        JOIN CONG_THUC ct ON ct.MaSanPham = t.MaTopping AND ct.KichCo = 'M'
        WHERE c.MaHoaDon = @MaHoaDon
    ) x
    GROUP BY x.MaNguyenLieu
);
GO

-- A7. Doanh thu theo ngày trong một khoảng. Chỉ tính đơn đã thanh toán và chưa hủy
CREATE OR ALTER FUNCTION dbo.fn_DoanhThuTheoKhoang (@TuNgay DATE, @DenNgay DATE)
RETURNS TABLE
AS
RETURN
(
    SELECT CAST(h.ThoiGianTao AS DATE) AS Ngay,
           COUNT(*)                    AS SoDon,
           SUM(ly.SoLy)                AS SoLy,
           SUM(h.ThanhTien + h.TienGiamGia)          AS DoanhThuGoc,
           SUM(h.TienGiamGia)          AS TienGiam,
           SUM(h.ThanhTien)            AS DoanhThuThuan
    FROM HOA_DON h
    CROSS APPLY (SELECT ISNULL(SUM(c.SoLuong), 0) AS SoLy
                 FROM CHI_TIET_HOA_DON c
                 WHERE c.MaHoaDon = h.MaHoaDon) ly
    WHERE h.TrangThaiDon IN ('ChoPhaChe', 'DangPhaChe', 'DaPhaXong', 'DaGiaoKhach')
      AND CAST(h.ThoiGianTao AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(h.ThoiGianTao AS DATE)
);
GO

/* =====================================================================
   B. VIEW
   ===================================================================== */

-- B1. Thực đơn đầy đủ (dùng cho POS và menu QR)
CREATE OR ALTER VIEW dbo.vw_ThucDon
AS
SELECT sp.MaSanPham, sp.TenSanPham, dm.TenDanhMuc, dm.LoaiDanhMuc,
       sp.GiaSizeM, sp.GiaSizeL, sp.TrangThaiBan, dm.ThuTuHienThi
FROM SAN_PHAM sp
JOIN DANH_MUC dm ON dm.MaDanhMuc = sp.MaDanhMuc;
GO

-- B2. Chi tiết hóa đơn: từng ly kèm topping và thành tiền của dòng
CREATE OR ALTER VIEW dbo.vw_ChiTietHoaDon
AS
SELECT c.MaHoaDon, c.MaChiTietHD, sp.TenSanPham, c.KichCo, c.MucDuong, c.MucDa,
       tp.DanhSach AS Topping, c.GhiChuPhaChe, c.SoLuong, c.DonGiaLy,
       dbo.fn_TongTienTopping(c.MaChiTietHD)                         AS TienTopping,
       (c.DonGiaLy + dbo.fn_TongTienTopping(c.MaChiTietHD)) * c.SoLuong AS ThanhTienDong
FROM CHI_TIET_HOA_DON c
JOIN SAN_PHAM sp ON sp.MaSanPham = c.MaSanPham
OUTER APPLY (SELECT STRING_AGG(s2.TenSanPham, N', ') AS DanhSach
             FROM CHI_TIET_TOPPING t
             JOIN SAN_PHAM s2 ON s2.MaSanPham = t.MaTopping
             WHERE t.MaChiTietHD = c.MaChiTietHD) tp;
GO

-- B3. Màn hình pha chế: các đơn đang chờ hoặc đang pha (khi dùng thì ORDER BY ThoiGianTao)
CREATE OR ALTER VIEW dbo.vw_DonChoPhaChe
AS
SELECT h.MaHoaDon, h.SoThuTuCho, h.TrangThaiDon, h.ThoiGianTao,
       b.TenBan, h.HinhThucPhucVu,
       d.TenSanPham, d.KichCo, d.MucDuong, d.MucDa, d.Topping, d.GhiChuPhaChe, d.SoLuong
FROM HOA_DON h
JOIN vw_ChiTietHoaDon d ON d.MaHoaDon = h.MaHoaDon
LEFT JOIN BAN_PHUC_VU b ON b.MaBan = h.MaBan
WHERE h.TrangThaiDon IN ('ChoPhaChe', 'DangPhaChe');
GO

-- B4. Doanh thu theo ngày
CREATE OR ALTER VIEW dbo.vw_DoanhThuNgay
AS
SELECT CAST(h.ThoiGianTao AS DATE) AS Ngay,
       COUNT(*)                    AS SoDon,
       SUM(h.ThanhTien + h.TienGiamGia)          AS DoanhThuGoc,
       SUM(h.TienGiamGia)          AS TienGiam,
       SUM(h.ThanhTien)            AS DoanhThuThuan
FROM HOA_DON h
WHERE h.TrangThaiDon IN ('ChoPhaChe', 'DangPhaChe', 'DaPhaXong', 'DaGiaoKhach')
GROUP BY CAST(h.ThoiGianTao AS DATE);
GO

-- B5. Sản phẩm bán chạy (số ly bán, chưa tính tiền topping)
CREATE OR ALTER VIEW dbo.vw_SanPhamBanChay
AS
SELECT sp.MaSanPham, sp.TenSanPham,
       SUM(c.SoLuong)              AS SoLyBan,
       SUM(c.DonGiaLy * c.SoLuong) AS DoanhThuChuaTopping
FROM CHI_TIET_HOA_DON c
JOIN HOA_DON h  ON h.MaHoaDon = c.MaHoaDon
JOIN SAN_PHAM sp ON sp.MaSanPham = c.MaSanPham
WHERE h.TrangThaiDon IN ('ChoPhaChe', 'DangPhaChe', 'DaPhaXong', 'DaGiaoKhach')
GROUP BY sp.MaSanPham, sp.TenSanPham;
GO

-- B6. Tồn kho kèm cảnh báo sắp hết
CREATE OR ALTER VIEW dbo.vw_TonKho
AS
SELECT MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon, MucTonToiThieu,
       CASE WHEN SoLuongTon < MucTonToiThieu THEN N'Sắp hết' ELSE N'Đủ' END AS TinhTrang
FROM NGUYEN_LIEU;
GO

-- B7. Chấm công: giờ làm thực tế của từng nhân viên
CREATE OR ALTER VIEW dbo.vw_ChamCong
AS
SELECT nd.MaNguoiDung AS MaNhanVien, nd.HoTen, nd.VaiTro,
       pc.NgayLam, ca.TenCa, cc.GioVao, cc.GioRa,
       CASE WHEN cc.GioRa IS NULL THEN NULL
            ELSE CAST(DATEDIFF(MINUTE, cc.GioVao, cc.GioRa) / 60.0 AS DECIMAL(5,2)) END AS SoGioLam
FROM PHAN_CA pc
JOIN NGUOI_DUNG nd ON nd.MaNguoiDung = pc.MaNhanVien
JOIN CA_LAM ca     ON ca.MaCa = pc.MaCa
LEFT JOIN CHAM_CONG cc ON cc.MaPhanCa = pc.MaPhanCa;
GO

-- B8. Khách hàng kèm hạng thành viên (hạng tính từ điểm, không lưu trong bảng)
CREATE OR ALTER VIEW dbo.vw_KhachHang
AS
SELECT MaNguoiDung AS MaKhachHang, HoTen, SoDienThoai, DiemTichLuy,
       dbo.fn_HangThanhVien(DiemTichLuy) AS HangThanhVien
FROM NGUOI_DUNG
WHERE VaiTro = 'Customer';
GO

-- B9. Phiếu nhập kèm tổng tiền (tổng tính từ các dòng chi tiết, không lưu trong bảng)
CREATE OR ALTER VIEW dbo.vw_PhieuNhap
AS
SELECT pn.MaPhieuNhap, pn.NgayNhap, ncc.TenNCC, nd.HoTen AS NhanVienNhap,
       ISNULL(SUM(ct.SoLuong * ct.DonGiaNhap), 0) AS TongTien
FROM PHIEU_NHAP pn
JOIN NHA_CUNG_CAP ncc ON ncc.MaNCC = pn.MaNCC
JOIN NGUOI_DUNG nd    ON nd.MaNguoiDung = pn.MaNhanVien
LEFT JOIN CHI_TIET_PHIEU_NHAP ct ON ct.MaPhieuNhap = pn.MaPhieuNhap
GROUP BY pn.MaPhieuNhap, pn.NgayNhap, ncc.TenNCC, nd.HoTen;
GO

/* =====================================================================
   C. THỦ TỤC LƯU TRỮ
   ===================================================================== */

-- C1. (nội bộ) Tính lại tổng tiền, tiền giảm và thành tiền của hóa đơn
CREATE OR ALTER PROCEDURE dbo.sp_CapNhatTongTien
    @MaHoaDon CHAR(8)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tong DECIMAL(11,2), @giam DECIMAL(11,2), @km INT;

    SELECT @tong = ISNULL(SUM((c.DonGiaLy + dbo.fn_TongTienTopping(c.MaChiTietHD)) * c.SoLuong), 0)
    FROM CHI_TIET_HOA_DON c
    WHERE c.MaHoaDon = @MaHoaDon;

    SELECT @km = MaKhuyenMai FROM HOA_DON WHERE MaHoaDon = @MaHoaDon;
    SET @giam = CASE WHEN @km IS NULL THEN 0
                     ELSE dbo.fn_TinhGiamGia(@km, @tong, GETDATE()) END;

    UPDATE HOA_DON
    SET TienGiamGia = @giam, ThanhTien = @tong - @giam
    WHERE MaHoaDon = @MaHoaDon;
END;
GO

-- C2. Tạo hóa đơn mới (chưa có món). Trả mã hóa đơn qua @MaHoaDon
CREATE OR ALTER PROCEDURE dbo.sp_TaoHoaDon
    @MaNhanVien     INT = NULL,          -- NULL nếu khách tự đặt qua QR
    @MaKhachHang    INT = NULL,
    @MaBan          INT = NULL,
    @HinhThucPhucVu VARCHAR(10),
    @PhuongThucTT   VARCHAR(10),
    @MaHoaDon       CHAR(8) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;   -- tránh 2 máy POS sinh trùng mã
        BEGIN TRAN;

        IF @HinhThucPhucVu = 'TaiQuan' AND @MaBan IS NULL
            THROW 50001, N'Đơn tại quán phải chọn bàn.', 1;
        IF @MaBan IS NOT NULL AND NOT EXISTS
           (SELECT 1 FROM BAN_PHUC_VU WHERE MaBan = @MaBan AND TrangThai <> 'BaoTri')
            THROW 50002, N'Bàn không tồn tại hoặc đang bảo trì.', 1;
        IF @MaNhanVien IS NOT NULL AND NOT EXISTS
           (SELECT 1 FROM NGUOI_DUNG WHERE MaNguoiDung = @MaNhanVien AND TrangThai = 1
              AND VaiTro IN ('Manager', 'Cashier', 'Waiter'))
            THROW 50003, N'Nhân viên lập đơn không hợp lệ.', 1;
        IF @MaKhachHang IS NOT NULL AND NOT EXISTS
           (SELECT 1 FROM NGUOI_DUNG WHERE MaNguoiDung = @MaKhachHang AND TrangThai = 1
              AND VaiTro = 'Customer')
            THROW 50004, N'Khách hàng không tồn tại hoặc đã bị khóa.', 1;

        DECLARE @homnay DATE = CAST(GETDATE() AS DATE);
        DECLARE @so INT = (SELECT ISNULL(MAX(SoThuTuCho), 0) + 1
                           FROM HOA_DON WHERE CAST(ThoiGianTao AS DATE) = @homnay);
        IF @so > 999 SET @so = 1;
        SET @MaHoaDon = dbo.fn_SinhMaHoaDon();

        INSERT INTO HOA_DON (MaHoaDon, SoThuTuCho, MaNhanVien, MaKhachHang, MaBan, MaKhuyenMai,
                             HinhThucPhucVu, TienGiamGia, ThanhTien,
                             PhuongThucTT, TrangThaiDon)
        VALUES (@MaHoaDon, @so, @MaNhanVien, @MaKhachHang, @MaBan, NULL,
                @HinhThucPhucVu, 0, 0, @PhuongThucTT, 'ChoThanhToan');

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C3. Thêm một ly (kèm tối đa 3 topping) vào hóa đơn chưa thanh toán
CREATE OR ALTER PROCEDURE dbo.sp_ThemMonVaoHoaDon
    @MaHoaDon  CHAR(8),
    @MaSanPham INT,
    @KichCo    CHAR(1),
    @MucDuong  VARCHAR(20) = '70%',
    @MucDa     VARCHAR(20) = '70%',
    @SoLuong   TINYINT = 1,
    @GhiChu    NVARCHAR(255) = NULL,
    @Topping1  INT = NULL,
    @Topping2  INT = NULL,
    @Topping3  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        IF NOT EXISTS (SELECT 1 FROM HOA_DON WITH (UPDLOCK)
                       WHERE MaHoaDon = @MaHoaDon AND TrangThaiDon = 'ChoThanhToan')
            THROW 50010, N'Hóa đơn không tồn tại hoặc đã thanh toán, không thể thêm món.', 1;

        DECLARE @gia DECIMAL(11,2) = dbo.fn_GiaSanPham(@MaSanPham, @KichCo);
        IF @gia IS NULL
            THROW 50011, N'Món không hợp lệ, đã hết hàng hoặc không có size này.', 1;

        DECLARE @tp TABLE (MaTopping INT);
        INSERT INTO @tp (MaTopping)
        SELECT v FROM (VALUES (@Topping1), (@Topping2), (@Topping3)) x(v) WHERE v IS NOT NULL;

        IF (SELECT COUNT(*) FROM @tp) <> (SELECT COUNT(DISTINCT MaTopping) FROM @tp)
            THROW 50012, N'Một ly không được chọn trùng topping.', 1;

        IF (SELECT COUNT(*)
            FROM @tp t
            JOIN SAN_PHAM sp ON sp.MaSanPham = t.MaTopping
            JOIN DANH_MUC dm ON dm.MaDanhMuc = sp.MaDanhMuc
            WHERE dm.LoaiDanhMuc = 'Topping' AND sp.TrangThaiBan = 'ConHang')
           <> (SELECT COUNT(*) FROM @tp)
            THROW 50013, N'Có topping không hợp lệ hoặc đã hết hàng.', 1;

        DECLARE @ma INT = (SELECT ISNULL(MAX(MaChiTietHD), 0) + 1
                           FROM CHI_TIET_HOA_DON WITH (UPDLOCK, HOLDLOCK));

        INSERT INTO CHI_TIET_HOA_DON (MaChiTietHD, MaHoaDon, MaSanPham, KichCo, MucDuong, MucDa,
                                      SoLuong, DonGiaLy, GhiChuPhaChe)
        VALUES (@ma, @MaHoaDon, @MaSanPham, @KichCo, @MucDuong, @MucDa, @SoLuong, @gia, @GhiChu);

        INSERT INTO CHI_TIET_TOPPING (MaChiTietHD, MaTopping, SoLuong, DonGia)
        SELECT @ma, t.MaTopping, 1, sp.GiaSizeM
        FROM @tp t
        JOIN SAN_PHAM sp ON sp.MaSanPham = t.MaTopping;

        EXEC dbo.sp_CapNhatTongTien @MaHoaDon;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C4. Áp dụng mã khuyến mãi cho hóa đơn chưa thanh toán
CREATE OR ALTER PROCEDURE dbo.sp_ApDungKhuyenMai
    @MaHoaDon CHAR(8),
    @MaVoucher VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @tong DECIMAL(11,2);
        SELECT @tong = ThanhTien + TienGiamGia FROM HOA_DON WITH (UPDLOCK)
        WHERE MaHoaDon = @MaHoaDon AND TrangThaiDon = 'ChoThanhToan';
        IF @tong IS NULL
            THROW 50020, N'Hóa đơn không tồn tại hoặc đã thanh toán.', 1;

        DECLARE @km INT = (SELECT MaKhuyenMai FROM KHUYEN_MAI WHERE MaVoucher = @MaVoucher);
        IF @km IS NULL
            THROW 50021, N'Mã khuyến mãi không tồn tại.', 1;
        IF dbo.fn_TinhGiamGia(@km, @tong, GETDATE()) = 0
            THROW 50022, N'Mã đã hết hạn hoặc đơn chưa đạt giá trị tối thiểu.', 1;

        UPDATE HOA_DON SET MaKhuyenMai = @km WHERE MaHoaDon = @MaHoaDon;
        EXEC dbo.sp_CapNhatTongTien @MaHoaDon;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C5. Thanh toán: đổi trạng thái, cộng điểm và trừ nguyên liệu trong cùng một giao dịch
CREATE OR ALTER PROCEDURE dbo.sp_ThanhToan
    @MaHoaDon     CHAR(8),
    @PhuongThucTT VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @tt VARCHAR(15), @kh INT, @thanhtien DECIMAL(11,2);
        SELECT @tt = TrangThaiDon, @kh = MaKhachHang, @thanhtien = ThanhTien
        FROM HOA_DON WITH (UPDLOCK) WHERE MaHoaDon = @MaHoaDon;

        IF @tt IS NULL
            THROW 50030, N'Hóa đơn không tồn tại.', 1;
        IF @tt <> 'ChoThanhToan'
            THROW 50031, N'Hóa đơn này đã thanh toán hoặc đã hủy.', 1;
        IF NOT EXISTS (SELECT 1 FROM CHI_TIET_HOA_DON WHERE MaHoaDon = @MaHoaDon)
            THROW 50032, N'Hóa đơn chưa có món nào.', 1;

        IF EXISTS (SELECT 1
                   FROM dbo.fn_NguyenLieuCan(@MaHoaDon) c
                   JOIN NGUYEN_LIEU n WITH (UPDLOCK) ON n.MaNguyenLieu = c.MaNguyenLieu
                   WHERE n.SoLuongTon < c.SoLuongCan)
            THROW 50033, N'Không đủ nguyên liệu để pha chế đơn này.', 1;

        UPDATE n SET n.SoLuongTon = n.SoLuongTon - c.SoLuongCan
        FROM NGUYEN_LIEU n
        JOIN dbo.fn_NguyenLieuCan(@MaHoaDon) c ON c.MaNguyenLieu = n.MaNguyenLieu;

        UPDATE HOA_DON
        SET PhuongThucTT = @PhuongThucTT, TrangThaiDon = 'ChoPhaChe'
        WHERE MaHoaDon = @MaHoaDon;

        -- cứ 10.000đ được 1 điểm
        IF @kh IS NOT NULL
        BEGIN
            DECLARE @diem INT = (SELECT DiemTichLuy FROM NGUOI_DUNG WHERE MaNguoiDung = @kh)
                              + CAST(FLOOR(@thanhtien / 10000) AS INT);
            UPDATE NGUOI_DUNG
            SET DiemTichLuy = @diem
            WHERE MaNguoiDung = @kh;
        END

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C6. Pha chế cập nhật trạng thái: chỉ đi tiến theo thứ tự
--     ChoPhaChe -> DangPhaChe -> DaPhaXong -> DaGiaoKhach
CREATE OR ALTER PROCEDURE dbo.sp_CapNhatTrangThaiDon
    @MaHoaDon CHAR(8),
    @TrangThaiMoi VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE HOA_DON
    SET TrangThaiDon = @TrangThaiMoi
    WHERE MaHoaDon = @MaHoaDon
      AND ((TrangThaiDon = 'ChoPhaChe'  AND @TrangThaiMoi = 'DangPhaChe')
        OR (TrangThaiDon = 'DangPhaChe' AND @TrangThaiMoi = 'DaPhaXong')
        OR (TrangThaiDon = 'DaPhaXong'  AND @TrangThaiMoi = 'DaGiaoKhach'));
    IF @@ROWCOUNT = 0
        THROW 50040, N'Không chuyển được trạng thái: đơn không tồn tại hoặc sai thứ tự.', 1;
END;
GO

-- C7. Hủy đơn: đơn đang pha phải do Quản lý hoặc Admin duyệt. Có ghi nhật ký, hoàn kho và trừ điểm
CREATE OR ALTER PROCEDURE dbo.sp_HuyDon
    @MaHoaDon        CHAR(8),
    @MaNguoiThucHien INT,
    @LyDo            NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF LEN(LTRIM(RTRIM(ISNULL(@LyDo, N'')))) = 0
            THROW 50050, N'Phải nhập lý do hủy đơn.', 1;

        DECLARE @tt VARCHAR(15), @kh INT, @thanhtien DECIMAL(11,2);
        SELECT @tt = TrangThaiDon, @kh = MaKhachHang, @thanhtien = ThanhTien
        FROM HOA_DON WITH (UPDLOCK) WHERE MaHoaDon = @MaHoaDon;
        IF @tt IS NULL
            THROW 50051, N'Hóa đơn không tồn tại.', 1;
        IF @tt IN ('DaPhaXong', 'DaGiaoKhach', 'DaHuy')
            THROW 50052, N'Đơn đã pha xong, đã giao hoặc đã hủy, không thể hủy.', 1;

        DECLARE @vaitro VARCHAR(15) = (SELECT VaiTro FROM NGUOI_DUNG
                                       WHERE MaNguoiDung = @MaNguoiThucHien AND TrangThai = 1);
        IF @vaitro IS NULL
            THROW 50053, N'Người thực hiện không hợp lệ.', 1;
        IF @tt = 'DangPhaChe' AND @vaitro NOT IN ('Manager', 'Admin')
            THROW 50054, N'Đơn đang pha chế, cần Quản lý duyệt mới được hủy.', 1;

        -- đơn đã thanh toán (đã trừ kho, đã cộng điểm) thì hoàn lại
        IF @tt IN ('ChoPhaChe', 'DangPhaChe')
        BEGIN
            UPDATE n SET n.SoLuongTon = n.SoLuongTon + c.SoLuongCan
            FROM NGUYEN_LIEU n
            JOIN dbo.fn_NguyenLieuCan(@MaHoaDon) c ON c.MaNguyenLieu = n.MaNguyenLieu;

            IF @kh IS NOT NULL
            BEGIN
                DECLARE @diem INT = (SELECT DiemTichLuy FROM NGUOI_DUNG WHERE MaNguoiDung = @kh)
                                  - CAST(FLOOR(@thanhtien / 10000) AS INT);
                IF @diem < 0 SET @diem = 0;
                UPDATE NGUOI_DUNG
                SET DiemTichLuy = @diem
                WHERE MaNguoiDung = @kh;
            END
        END

        UPDATE HOA_DON SET TrangThaiDon = 'DaHuy' WHERE MaHoaDon = @MaHoaDon;

        INSERT INTO NHAT_KY_HUY_DON (MaNhatKy, MaHoaDon, MaNguoiThucHien, TrangThaiTruoc, LyDo)
        SELECT ISNULL(MAX(MaNhatKy), 0) + 1, @MaHoaDon, @MaNguoiThucHien, @tt, @LyDo
        FROM NHAT_KY_HUY_DON WITH (UPDLOCK, HOLDLOCK);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C8. Tạo phiếu nhập kho (phần đầu phiếu)
CREATE OR ALTER PROCEDURE dbo.sp_TaoPhieuNhap
    @MaNCC INT,
    @MaNhanVien INT,
    @MaPhieuNhap INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM NHA_CUNG_CAP WHERE MaNCC = @MaNCC)
            THROW 50060, N'Nhà cung cấp không tồn tại.', 1;
        IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaNguoiDung = @MaNhanVien AND TrangThai = 1
                         AND VaiTro IN ('Storekeeper', 'Manager'))
            THROW 50061, N'Chỉ nhân viên kho hoặc quản lý mới được lập phiếu nhập.', 1;

        SELECT @MaPhieuNhap = ISNULL(MAX(MaPhieuNhap), 0) + 1
        FROM PHIEU_NHAP WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO PHIEU_NHAP (MaPhieuNhap, MaNCC, MaNhanVien)
        VALUES (@MaPhieuNhap, @MaNCC, @MaNhanVien);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C9. Thêm một dòng nguyên liệu vào phiếu nhập: cộng tồn kho và cập nhật tổng tiền phiếu
CREATE OR ALTER PROCEDURE dbo.sp_ThemChiTietPhieuNhap
    @MaPhieuNhap  INT,
    @MaNguyenLieu INT,
    @SoLuong      DECIMAL(12,2),
    @DonGiaNhap   DECIMAL(11,2),
    @HanSuDung    DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM PHIEU_NHAP WHERE MaPhieuNhap = @MaPhieuNhap)
            THROW 50062, N'Phiếu nhập không tồn tại.', 1;
        IF NOT EXISTS (SELECT 1 FROM NGUYEN_LIEU WHERE MaNguyenLieu = @MaNguyenLieu)
            THROW 50063, N'Nguyên liệu không tồn tại.', 1;
        IF EXISTS (SELECT 1 FROM CHI_TIET_PHIEU_NHAP
                   WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguyenLieu = @MaNguyenLieu)
            THROW 50064, N'Nguyên liệu này đã có trong phiếu nhập.', 1;

        INSERT INTO CHI_TIET_PHIEU_NHAP (MaPhieuNhap, MaNguyenLieu, SoLuong, DonGiaNhap, HanSuDung)
        VALUES (@MaPhieuNhap, @MaNguyenLieu, @SoLuong, @DonGiaNhap, @HanSuDung);

        UPDATE NGUYEN_LIEU SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaNguyenLieu = @MaNguyenLieu;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C10. Tạo phiếu xuất kho
CREATE OR ALTER PROCEDURE dbo.sp_TaoPhieuXuat
    @MaNhanVien INT,
    @LyDo NVARCHAR(255),
    @MaPhieuXuat INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM NGUOI_DUNG WHERE MaNguoiDung = @MaNhanVien AND TrangThai = 1
                         AND VaiTro IN ('Storekeeper', 'Manager'))
            THROW 50065, N'Chỉ nhân viên kho hoặc quản lý mới được lập phiếu xuất.', 1;

        SELECT @MaPhieuXuat = ISNULL(MAX(MaPhieuXuat), 0) + 1
        FROM PHIEU_XUAT WITH (UPDLOCK, HOLDLOCK);

        INSERT INTO PHIEU_XUAT (MaPhieuXuat, MaNhanVien, LyDo)
        VALUES (@MaPhieuXuat, @MaNhanVien, @LyDo);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C11. Thêm một dòng vào phiếu xuất: không cho xuất quá số lượng tồn
CREATE OR ALTER PROCEDURE dbo.sp_ThemChiTietPhieuXuat
    @MaPhieuXuat  INT,
    @MaNguyenLieu INT,
    @SoLuong      DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM PHIEU_XUAT WHERE MaPhieuXuat = @MaPhieuXuat)
            THROW 50066, N'Phiếu xuất không tồn tại.', 1;

        DECLARE @ton DECIMAL(12,2) = (SELECT SoLuongTon FROM NGUYEN_LIEU WITH (UPDLOCK)
                                      WHERE MaNguyenLieu = @MaNguyenLieu);
        IF @ton IS NULL
            THROW 50067, N'Nguyên liệu không tồn tại.', 1;
        IF @SoLuong > @ton
            THROW 50068, N'Số lượng xuất vượt quá số lượng tồn kho.', 1;

        INSERT INTO CHI_TIET_PHIEU_XUAT (MaPhieuXuat, MaNguyenLieu, SoLuong)
        VALUES (@MaPhieuXuat, @MaNguyenLieu, @SoLuong);

        UPDATE NGUYEN_LIEU SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaNguyenLieu = @MaNguyenLieu;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C12. Chấm công vào ca
CREATE OR ALTER PROCEDURE dbo.sp_ChamCongVao
    @MaPhanCa INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        IF NOT EXISTS (SELECT 1 FROM PHAN_CA WHERE MaPhanCa = @MaPhanCa)
            THROW 50070, N'Không có lần phân ca này.', 1;
        IF EXISTS (SELECT 1 FROM CHAM_CONG WHERE MaPhanCa = @MaPhanCa)
            THROW 50071, N'Ca này đã được chấm công vào rồi.', 1;

        INSERT INTO CHAM_CONG (MaChamCong, MaPhanCa, GioVao, GioRa)
        SELECT ISNULL(MAX(MaChamCong), 0) + 1, @MaPhanCa, GETDATE(), NULL
        FROM CHAM_CONG WITH (UPDLOCK, HOLDLOCK);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- C13. Chấm công ra ca
CREATE OR ALTER PROCEDURE dbo.sp_ChamCongRa
    @MaPhanCa INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE CHAM_CONG SET GioRa = GETDATE()
    WHERE MaPhanCa = @MaPhanCa AND GioRa IS NULL AND GETDATE() > GioVao;
    IF @@ROWCOUNT = 0
        THROW 50072, N'Chưa chấm công vào ca hoặc đã chấm công ra rồi.', 1;
END;
GO

-- C14. Báo cáo doanh thu: bảng 1 theo ngày, bảng 2 theo phương thức thanh toán
CREATE OR ALTER PROCEDURE dbo.sp_BaoCaoDoanhThu
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.fn_DoanhThuTheoKhoang(@TuNgay, @DenNgay) ORDER BY Ngay;

    SELECT h.PhuongThucTT, COUNT(*) AS SoDon, SUM(h.ThanhTien) AS DoanhThuThuan
    FROM HOA_DON h
    WHERE h.TrangThaiDon IN ('ChoPhaChe', 'DangPhaChe', 'DaPhaXong', 'DaGiaoKhach')
      AND CAST(h.ThoiGianTao AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY h.PhuongThucTT
    ORDER BY DoanhThuThuan DESC;
END;
GO
