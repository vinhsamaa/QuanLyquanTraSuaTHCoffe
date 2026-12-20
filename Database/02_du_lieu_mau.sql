/* =====================================================================
   TH Coffee and Tea - Phần 2: Dữ liệu mẫu
   Chạy sau 01_cau_truc_csdl.sql. Chạy lại nhiều lần sẽ lỗi trùng khóa,
   muốn nạp lại thì xóa CSDL rồi chạy từ file 01.
   ===================================================================== */
USE THCoffeeTea;
GO

/* ---------- Người dùng: 6 nhân viên và 3 khách thành viên ---------- */
-- MatKhauHash chỉ là chuỗi giả cho dữ liệu mẫu, không phải hash thật
INSERT INTO NGUOI_DUNG (MaNguoiDung, HoTen, SoDienThoai, MatKhauHash, VaiTro, DiemTichLuy, TrangThai) VALUES
(1, N'Lê Quang Hải',     '0901000001', '$2a$10$mau-admin',   'Admin',       0, 1),
(2, N'Nguyễn Thị Mai',   '0901000002', '$2a$10$mau-manager', 'Manager',     0, 1),
(3, N'Trần Văn Nam',     '0901000003', '$2a$10$mau-waiter',  'Waiter',      0, 1),
(4, N'Phạm Thị Lan',     '0901000004', '$2a$10$mau-cashier', 'Cashier',     0, 1),
(5, N'Đỗ Minh Tuấn',     '0901000005', '$2a$10$mau-barista', 'Barista',     0, 1),
(6, N'Vũ Thị Hoa',       '0901000006', '$2a$10$mau-kho',     'Storekeeper', 0, 1),
(7, N'Nguyễn Minh Anh',  '0912000007', '$2a$10$mau-khach',   'Customer',    260, 1),
(8, N'Lê Hoàng Long',    '0912000008', NULL,                 'Customer',    30, 1),
(9, N'Bùi Thu Trang',    '0912000009', '$2a$10$mau-khach',   'Customer',    560, 1);

/* ---------- Bàn ---------- */
INSERT INTO BAN_PHUC_VU (MaBan, TenBan, KhuVuc, MaQRCode, TrangThai) VALUES
(1, N'Tầng 1 - Bàn 01', N'Tầng 1',   'QR-T1-B01', 'Trong'),
(2, N'Tầng 1 - Bàn 02', N'Tầng 1',   'QR-T1-B02', 'Trong'),
(3, N'Tầng 1 - Bàn 03', N'Tầng 1',   'QR-T1-B03', 'DangPhucVu'),
(4, N'Tầng 2 - Bàn 01', N'Tầng 2',   'QR-T2-B01', 'DangPhucVu'),
(5, N'Tầng 2 - Bàn 05', N'Tầng 2',   'QR-T2-B05', 'Trong'),
(6, N'Sân vườn - Bàn 01', N'Sân vườn', 'QR-SV-B01', 'BaoTri');

/* ---------- Danh mục và sản phẩm ---------- */
INSERT INTO DANH_MUC (MaDanhMuc, TenDanhMuc, LoaiDanhMuc, ThuTuHienThi) VALUES
(1, N'Trà sữa',      'DoUong',  1),
(2, N'Trà trái cây', 'DoUong',  2),
(3, N'Macchiato',    'DoUong',  3),
(4, N'Topping',      'Topping', 4);

INSERT INTO SAN_PHAM (MaSanPham, MaDanhMuc, TenSanPham, GiaSizeM, GiaSizeL, HinhAnh, TrangThaiBan) VALUES
(1,  1, N'Trà sữa trân châu đường đen', 42000, 49000, 'img/tstc-dd.jpg',   'ConHang'),
(2,  1, N'Ô long nhài sữa',             42000, 49000, 'img/olong-sua.jpg', 'ConHang'),
(3,  2, N'Trà đào cam sả',              40000, 47000, 'img/dao-cam-sa.jpg','ConHang'),
(4,  2, N'Trà vải hoa hồng',            40000, 47000, 'img/vai-hh.jpg',    'ConHang'),
(5,  3, N'Hồng trà kem cheese',         45000, 52000, 'img/htr-cheese.jpg','ConHang'),
(6,  3, N'Matcha latte kem sữa',        45000, 52000, 'img/matcha.jpg',    'TamHetHang'),
(7,  4, N'Trân châu đen',                8000, NULL,  NULL,                'ConHang'),
(8,  4, N'Trân châu trắng',              8000, NULL,  NULL,                'ConHang'),
(9,  4, N'Thạch dừa',                    8000, NULL,  NULL,                'ConHang'),
(10, 4, N'Kem cheese',                  12000, NULL,  NULL,                'ConHang'),
(11, 4, N'Pudding trứng',               12000, NULL,  NULL,                'ConHang');

/* ---------- Khuyến mãi ---------- */
INSERT INTO KHUYEN_MAI (MaKhuyenMai, MaVoucher, TenChuongTrinh, LoaiGiam, GiaTriGiam, DonToiThieu, NgayBatDau, NgayKetThuc) VALUES
(1, 'TRASUA20',  N'Giảm 20% tháng 12',        'PhanTram',     20,    100000, '20261201 00:00:00', '20261231 23:59:59'),
(2, 'GIAM15K',   N'Giảm 15.000đ đơn từ 80k',  'SoTienCoDinh', 15000, 80000,  '20261101 00:00:00', '20270131 23:59:59'),
(3, 'HAPPYHOUR', N'Giờ vàng tháng 10 (đã hết hạn)', 'PhanTram', 10,   0,      '20261001 00:00:00', '20261031 23:59:59');

/* ---------- Nguyên liệu và nhà cung cấp ---------- */
INSERT INTO NGUYEN_LIEU (MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon, MucTonToiThieu) VALUES
(1,  N'Cốt hồng trà',     N'ml',  18000, 3000),
(2,  N'Cốt trà ô long',   N'ml',  12000, 3000),
(3,  N'Cốt trà đen',      N'ml',  15000, 3000),
(4,  N'Bột sữa',          N'g',    9000, 2000),
(5,  N'Đường nước',       N'ml',  10000, 2000),
(6,  N'Trân châu đen',    N'g',    6000, 1500),
(7,  N'Trân châu trắng',  N'g',    4000, 1500),
(8,  N'Thạch dừa',        N'g',    3500, 1000),
(9,  N'Kem cheese',       N'g',    2500, 1000),
(10, N'Siro đào',         N'ml',   1500, 2000),   -- cố ý để dưới mức tối thiểu
(11, N'Ly nhựa size M',   N'cái',   800, 200),
(12, N'Ly nhựa size L',   N'cái',   450, 200);

INSERT INTO NHA_CUNG_CAP (MaNCC, TenNCC, SoDienThoai, DiaChi) VALUES
(1, N'Công ty TNHH Nguyên liệu Trà Việt', '0283800001', N'Quận 7, TP.HCM'),
(2, N'Cơ sở bao bì Minh Phát',            '0283800002', N'Quận Bình Tân, TP.HCM'),
(3, N'Đại lý sữa và kem Hưng Thịnh',      '0283800003', N'TP. Thủ Đức, TP.HCM');

/* ---------- Công thức: định lượng cho 1 ly ----------
   Topping không có size nên quy ước lưu ở KichCo = 'M'. */
INSERT INTO CONG_THUC (MaSanPham, MaNguyenLieu, KichCo, DinhLuong) VALUES
(1, 1, 'M', 150), (1, 4, 'M', 35), (1, 5, 'M', 20), (1, 11, 'M', 1),
(1, 1, 'L', 200), (1, 4, 'L', 45), (1, 5, 'L', 25), (1, 12, 'L', 1),
(2, 2, 'M', 160), (2, 4, 'M', 30), (2, 5, 'M', 20), (2, 11, 'M', 1),
(2, 2, 'L', 210), (2, 4, 'L', 40), (2, 5, 'L', 25), (2, 12, 'L', 1),
(3, 3, 'M', 180), (3, 10, 'M', 30), (3, 11, 'M', 1),
(3, 3, 'L', 240), (3, 10, 'L', 40), (3, 12, 'L', 1),
(4, 3, 'M', 180), (4, 5, 'M', 25), (4, 11, 'M', 1),
(4, 3, 'L', 240), (4, 5, 'L', 30), (4, 12, 'L', 1),
(5, 1, 'M', 170), (5, 5, 'M', 25), (5, 9, 'M', 45), (5, 11, 'M', 1),
(5, 1, 'L', 220), (5, 5, 'L', 30), (5, 9, 'L', 60), (5, 12, 'L', 1),
(7, 6, 'M', 50), (8, 7, 'M', 50), (9, 8, 'M', 40), (10, 9, 'M', 45);

/* ---------- Phiếu nhập và phiếu xuất ---------- */
INSERT INTO PHIEU_NHAP (MaPhieuNhap, MaNCC, MaNhanVien, NgayNhap) VALUES
(1, 1, 6, '20261205 08:30:00'),    -- tổng 890.000 = 200.000 + 450.000 + 240.000 (xem vw_PhieuNhap)
(2, 2, 6, '20261208 09:00:00');   -- tổng 1.300.000 = 800.000 + 500.000

INSERT INTO CHI_TIET_PHIEU_NHAP (MaPhieuNhap, MaNguyenLieu, SoLuong, DonGiaNhap, HanSuDung) VALUES
(1, 1, 5000, 40, '20270601'),
(1, 4, 5000, 90, '20270901'),
(1, 6, 4000, 60, '20270301'),
(2, 11, 1000, 800,  NULL),
(2, 12, 500,  1000, NULL);

INSERT INTO PHIEU_XUAT (MaPhieuXuat, MaNhanVien, NgayXuat, LyDo) VALUES
(1, 6, '20261209 21:00:00', N'Xuất hủy kem cheese quá hạn');
INSERT INTO CHI_TIET_PHIEU_XUAT (MaPhieuXuat, MaNguyenLieu, SoLuong) VALUES
(1, 9, 200);

/* ---------- Ca làm, phân ca, chấm công ---------- */
INSERT INTO CA_LAM (MaCa, TenCa, GioBatDau, GioKetThuc) VALUES
(1, N'Ca sáng', '08:00', '15:00'),
(2, N'Ca tối',  '15:00', '23:00');

INSERT INTO PHAN_CA (MaPhanCa, MaNhanVien, MaCa, NgayLam) VALUES
(1, 3, 1, '20261210'),
(2, 4, 1, '20261210'),
(3, 5, 2, '20261210'),
(4, 4, 1, '20261211'),
(5, 5, 1, '20261211');

INSERT INTO CHAM_CONG (MaChamCong, MaPhanCa, GioVao, GioRa) VALUES
(1, 1, '20261210 07:55:00', '20261210 15:02:00'),
(2, 2, '20261210 08:00:00', '20261210 15:00:00'),
(3, 3, '20261210 14:58:00', '20261210 23:05:00'),
(4, 4, '20261211 07:58:00', NULL);          -- đang trong ca

/* ---------- Hóa đơn ----------
   Quy ước tính tiền: mỗi dòng = (DonGiaLy + tiền topping) x SoLuong
   ThanhTien = tổng tiền các dòng - TienGiamGia */
INSERT INTO HOA_DON (MaHoaDon, SoThuTuCho, MaNhanVien, MaKhachHang, MaBan, MaKhuyenMai, HinhThucPhucVu,
                     TienGiamGia, ThanhTien, PhuongThucTT, TrangThaiDon, ThoiGianTao) VALUES
('HD000001', 1, 4,    7,    1,    1,    'TaiQuan', 23400, 93600, 'VietQR',  'DaGiaoKhach', '20261209 14:15:00'),
('HD000002', 2, NULL, 8,    2,    NULL, 'TaiQuan', 0, 114000, 'MoMo',    'DaGiaoKhach', '20261209 19:40:00'),
('HD000003', 1, 4,    NULL, NULL, 2,    'MangVe', 15000, 70000, 'TienMat', 'DaGiaoKhach', '20261210 10:30:00'),
('HD000004', 1, 4,    9,    3,    NULL, 'TaiQuan', 0, 97000, 'VietQR',  'DangPhaChe',  '20261211 09:05:00'),
('HD000005', 2, 4,    NULL, 4,    NULL, 'TaiQuan', 0, 42000, 'TienMat', 'ChoPhaChe',   '20261211 09:10:00'),
('HD000006', 3, 4,    NULL, 5,    NULL, 'TaiQuan', 0, 40000, 'TienMat', 'DaHuy',       '20261211 09:12:00');

INSERT INTO CHI_TIET_HOA_DON (MaChiTietHD, MaHoaDon, MaSanPham, KichCo, MucDuong, MucDa, SoLuong, DonGiaLy, GhiChuPhaChe) VALUES
(1, 'HD000001', 1, 'L', '50%',  '50%',     1, 49000, N'Ít kem, khuấy đều'),
(2, 'HD000001', 3, 'M', '70%',  '70%',     1, 40000, NULL),
(3, 'HD000002', 2, 'L', '30%',  'ItDa',    2, 49000, NULL),
(4, 'HD000003', 5, 'M', '70%',  '70%',     1, 45000, NULL),
(5, 'HD000003', 4, 'M', '50%',  '50%',     1, 40000, NULL),
(6, 'HD000004', 1, 'M', '70%',  '70%',     1, 42000, NULL),
(7, 'HD000004', 3, 'L', '100%', '100%',    1, 47000, N'Nhiều đá'),
(8, 'HD000005', 2, 'M', '70%',  '70%',     1, 42000, NULL),
(9, 'HD000006', 4, 'M', '70%',  '70%',     1, 40000, NULL);

INSERT INTO CHI_TIET_TOPPING (MaChiTietHD, MaTopping, SoLuong, DonGia) VALUES
(1, 7,  1, 8000),     -- trân châu đen
(1, 10, 1, 12000),    -- kem cheese
(2, 9,  1, 8000),     -- thạch dừa
(3, 8,  1, 8000),     -- trân châu trắng
(6, 7,  1, 8000);

INSERT INTO NHAT_KY_HUY_DON (MaNhatKy, MaHoaDon, MaNguoiThucHien, TrangThaiTruoc, LyDo, ThoiGian) VALUES
(1, 'HD000006', 4, 'ChoThanhToan', N'Khách đổi ý, không gọi nữa', '20261211 09:14:00');
GO
