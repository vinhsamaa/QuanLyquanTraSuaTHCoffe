/* =====================================================================
   TH Coffee and Tea - Phần 4: Chạy thử
   Chạy sau file 01, 02, 03. Bôi đen từng đoạn rồi Execute để xem kết quả.
   Mỗi lần chạy sẽ tạo thêm đơn mới và làm thay đổi tồn kho.
   ===================================================================== */
USE THCoffeeTea;
GO

/* ---- 1. Xem nhanh các view ---- */
SELECT * FROM vw_ThucDon ORDER BY ThuTuHienThi, MaSanPham;
SELECT * FROM vw_ChiTietHoaDon WHERE MaHoaDon = 'HD000001';
SELECT * FROM vw_TonKho;                                    -- siro đào phải báo "Sắp hết"
SELECT * FROM vw_DonChoPhaChe ORDER BY ThoiGianTao;
SELECT * FROM vw_DoanhThuNgay ORDER BY Ngay;
SELECT * FROM vw_SanPhamBanChay ORDER BY SoLyBan DESC;
SELECT * FROM vw_ChamCong ORDER BY NgayLam, MaNhanVien;
SELECT * FROM vw_KhachHang;                                 -- hạng tính từ điểm
SELECT * FROM vw_PhieuNhap;                                 -- tổng tiền tính từ chi tiết

/* ---- 2. Gọi thử hàm ---- */
SELECT dbo.fn_GiaSanPham(1, 'L')                  AS GiaTSTCDD_SizeL,       -- 49000
       dbo.fn_GiaSanPham(6, 'M')                  AS GiaMatcha_TamHetHang,  -- NULL
       dbo.fn_TinhGiamGia(1, 149000, GETDATE())   AS Giam20Phan_Tram,       -- 29800
       dbo.fn_TinhGiamGia(2, 50000, GETDATE())    AS DonChuaDuToiThieu,     -- 0
       dbo.fn_HangThanhVien(260)                  AS Hang;                  -- Vàng

/* ---- 3. Luồng bán hàng đầy đủ: tạo đơn, thêm món, áp mã, thanh toán ---- */
DECLARE @ma CHAR(8);

EXEC dbo.sp_TaoHoaDon @MaNhanVien = 4, @MaKhachHang = 7, @MaBan = 5,
                      @HinhThucPhucVu = 'TaiQuan', @PhuongThucTT = 'VietQR',
                      @MaHoaDon = @ma OUTPUT;

EXEC dbo.sp_ThemMonVaoHoaDon @MaHoaDon = @ma, @MaSanPham = 1, @KichCo = 'L',
                             @MucDuong = '50%', @MucDa = '50%', @SoLuong = 1,
                             @GhiChu = N'Ít kem, khuấy đều', @Topping1 = 7, @Topping2 = 10;
EXEC dbo.sp_ThemMonVaoHoaDon @MaHoaDon = @ma, @MaSanPham = 3, @KichCo = 'M', @SoLuong = 2;

EXEC dbo.sp_ApDungKhuyenMai @MaHoaDon = @ma, @MaVoucher = 'TRASUA20';

SELECT MaHoaDon, TienGiamGia, ThanhTien, TrangThaiDon     -- giảm 29800, thành tiền 119200
FROM HOA_DON WHERE MaHoaDon = @ma;

SELECT * FROM vw_KhachHang WHERE MaKhachHang = 7;  -- trước
EXEC dbo.sp_ThanhToan @MaHoaDon = @ma, @PhuongThucTT = 'VietQR';
SELECT * FROM vw_KhachHang WHERE MaKhachHang = 7;  -- sau: +11 điểm
SELECT * FROM vw_TonKho;                                                               -- nguyên liệu đã bị trừ

-- pha chế đi hết vòng đời đơn
EXEC dbo.sp_CapNhatTrangThaiDon @MaHoaDon = @ma, @TrangThaiMoi = 'DangPhaChe';
EXEC dbo.sp_CapNhatTrangThaiDon @MaHoaDon = @ma, @TrangThaiMoi = 'DaPhaXong';
EXEC dbo.sp_CapNhatTrangThaiDon @MaHoaDon = @ma, @TrangThaiMoi = 'DaGiaoKhach';
SELECT MaHoaDon, TrangThaiDon FROM HOA_DON WHERE MaHoaDon = @ma;
GO

/* ---- 4. Các trường hợp phải báo lỗi (chạy từng câu một) ---- */
-- 4a. Thêm món hết hàng (Matcha đang TamHetHang)
DECLARE @m1 CHAR(8);
EXEC dbo.sp_TaoHoaDon @MaNhanVien = 4, @MaBan = 1, @HinhThucPhucVu = 'TaiQuan', @PhuongThucTT = 'TienMat', @MaHoaDon = @m1 OUTPUT;
EXEC dbo.sp_ThemMonVaoHoaDon @MaHoaDon = @m1, @MaSanPham = 6, @KichCo = 'M';
GO
-- 4b. Hủy đơn đang pha chế bằng tài khoản thu ngân (HD000004 đang DangPhaChe): phải bị chặn
EXEC dbo.sp_HuyDon @MaHoaDon = 'HD000004', @MaNguoiThucHien = 4, @LyDo = N'Thử hủy bằng thu ngân';
GO
-- 4c. Hủy cùng đơn đó bằng quản lý (nhân viên 2): được, tồn kho và điểm của khách 9 được hoàn lại
EXEC dbo.sp_HuyDon @MaHoaDon = 'HD000004', @MaNguoiThucHien = 2, @LyDo = N'Khách đổi ý sau khi đã đặt';
SELECT * FROM NHAT_KY_HUY_DON;
GO
-- 4d. Xuất kho vượt số lượng tồn
DECLARE @px INT;
EXEC dbo.sp_TaoPhieuXuat @MaNhanVien = 6, @LyDo = N'Thử xuất quá tồn', @MaPhieuXuat = @px OUTPUT;
EXEC dbo.sp_ThemChiTietPhieuXuat @MaPhieuXuat = @px, @MaNguyenLieu = 10, @SoLuong = 999999;
GO

/* ---- 5. Nhập kho và báo cáo ---- */
DECLARE @pn INT;
EXEC dbo.sp_TaoPhieuNhap @MaNCC = 3, @MaNhanVien = 6, @MaPhieuNhap = @pn OUTPUT;
EXEC dbo.sp_ThemChiTietPhieuNhap @MaPhieuNhap = @pn, @MaNguyenLieu = 10, @SoLuong = 3000, @DonGiaNhap = 70, @HanSuDung = '20270630';
SELECT * FROM vw_TonKho WHERE MaNguyenLieu = 10;          -- 1500 + 3000 trừ phần đã dùng
SELECT * FROM vw_PhieuNhap WHERE MaPhieuNhap = @pn;
GO

EXEC dbo.sp_BaoCaoDoanhThu @TuNgay = '20261201', @DenNgay = '20261231';
GO
