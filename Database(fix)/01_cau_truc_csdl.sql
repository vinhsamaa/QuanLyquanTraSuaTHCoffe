/* =====================================================================
   TH Coffee and Tea - Hệ thống quản lý quán
   Phần 1: Cấu trúc CSDL (SQL Server / T-SQL), 19 bảng
   ===================================================================== */

USE master;
GO
IF DB_ID(N'THCoffeeTea') IS NOT NULL
BEGIN
    ALTER DATABASE THCoffeeTea SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE THCoffeeTea;
END
GO
CREATE DATABASE THCoffeeTea;
GO
USE THCoffeeTea;
GO

/* ---------------------------------------------------------------------
   1. Nhóm danh mục gốc (không phụ thuộc bảng nào)
   --------------------------------------------------------------------- */

CREATE TABLE NGUOI_DUNG (
    MaNguoiDung    INT           NOT NULL,
    HoTen          NVARCHAR(60) NOT NULL,
    SoDienThoai    VARCHAR(15)   NOT NULL,
    MatKhauHash    VARCHAR(150)  NULL,          -- NULL với khách tích điểm nhanh
    VaiTro         VARCHAR(15)   NOT NULL,
    DiemTichLuy    INT           NOT NULL CONSTRAINT DF_ND_Diem DEFAULT 0,
    TrangThai      BIT           NOT NULL CONSTRAINT DF_ND_TrangThai DEFAULT 1,
    CONSTRAINT PK_NGUOI_DUNG PRIMARY KEY (MaNguoiDung),
    CONSTRAINT UQ_ND_SDT UNIQUE (SoDienThoai),
    CONSTRAINT CK_ND_VaiTro CHECK (VaiTro IN
        ('Admin','Manager','Waiter','Cashier','Barista','Storekeeper','Customer')),
    CONSTRAINT CK_ND_Diem CHECK (DiemTichLuy >= 0)
);

CREATE TABLE BAN_PHUC_VU (
    MaBan      INT           NOT NULL,
    TenBan     NVARCHAR(50)  NOT NULL,
    KhuVuc     NVARCHAR(50)  NOT NULL,
    MaQRCode   VARCHAR(255)  NOT NULL,
    TrangThai  VARCHAR(15)   NOT NULL CONSTRAINT DF_BAN_TrangThai DEFAULT 'Trong',
    CONSTRAINT PK_BAN_PHUC_VU PRIMARY KEY (MaBan),
    CONSTRAINT UQ_BAN_QR UNIQUE (MaQRCode),
    CONSTRAINT CK_BAN_TrangThai CHECK (TrangThai IN ('Trong','DangPhucVu','BaoTri'))
);

CREATE TABLE DANH_MUC (
    MaDanhMuc     INT           NOT NULL,
    TenDanhMuc    NVARCHAR(100) NOT NULL,
    LoaiDanhMuc   VARCHAR(10)   NOT NULL,       -- DoUong hoặc Topping
    ThuTuHienThi  INT           NOT NULL CONSTRAINT DF_DM_ThuTu DEFAULT 0,
    CONSTRAINT PK_DANH_MUC PRIMARY KEY (MaDanhMuc),
    CONSTRAINT CK_DM_Loai CHECK (LoaiDanhMuc IN ('DoUong','Topping'))
);

CREATE TABLE KHUYEN_MAI (
    MaKhuyenMai     INT           NOT NULL,
    MaVoucher       VARCHAR(30)   NOT NULL,
    TenChuongTrinh  NVARCHAR(150) NOT NULL,
    LoaiGiam        VARCHAR(15)   NOT NULL,     -- PhanTram hoặc SoTienCoDinh
    GiaTriGiam      DECIMAL(11,2) NOT NULL,
    DonToiThieu     DECIMAL(11,2) NOT NULL CONSTRAINT DF_KM_DonToiThieu DEFAULT 0,
    NgayBatDau      DATETIME      NOT NULL,
    NgayKetThuc     DATETIME      NOT NULL,
    CONSTRAINT PK_KHUYEN_MAI PRIMARY KEY (MaKhuyenMai),
    CONSTRAINT UQ_KM_Voucher UNIQUE (MaVoucher),
    CONSTRAINT CK_KM_Loai CHECK (LoaiGiam IN ('PhanTram','SoTienCoDinh')),
    CONSTRAINT CK_KM_GiaTri CHECK (GiaTriGiam > 0
        AND (LoaiGiam <> 'PhanTram' OR GiaTriGiam <= 100)),
    CONSTRAINT CK_KM_Ngay CHECK (NgayKetThuc > NgayBatDau)
);

CREATE TABLE NGUYEN_LIEU (
    MaNguyenLieu    INT           NOT NULL,
    TenNguyenLieu   NVARCHAR(100) NOT NULL,
    DonViTinh       NVARCHAR(20)  NOT NULL,     -- g, ml, cái...
    SoLuongTon      DECIMAL(12,2) NOT NULL CONSTRAINT DF_NL_Ton DEFAULT 0,
    MucTonToiThieu  DECIMAL(12,2) NOT NULL CONSTRAINT DF_NL_Min DEFAULT 0,
    CONSTRAINT PK_NGUYEN_LIEU PRIMARY KEY (MaNguyenLieu),
    CONSTRAINT CK_NL_Ton CHECK (SoLuongTon >= 0 AND MucTonToiThieu >= 0)
);

CREATE TABLE NHA_CUNG_CAP (
    MaNCC        INT           NOT NULL,
    TenNCC       NVARCHAR(150) NOT NULL,
    SoDienThoai  VARCHAR(15)   NULL,
    DiaChi       NVARCHAR(255) NULL,
    CONSTRAINT PK_NHA_CUNG_CAP PRIMARY KEY (MaNCC)
);

CREATE TABLE CA_LAM (
    MaCa         INT          NOT NULL,
    TenCa        NVARCHAR(50) NOT NULL,
    GioBatDau    TIME         NOT NULL,
    GioKetThuc   TIME         NOT NULL,
    CONSTRAINT PK_CA_LAM PRIMARY KEY (MaCa),
    CONSTRAINT CK_CA_Gio CHECK (GioBatDau <> GioKetThuc)  -- cho phép ca qua đêm
);
GO

/* ---------------------------------------------------------------------
   2. Nhóm thực đơn
   --------------------------------------------------------------------- */

CREATE TABLE SAN_PHAM (
    MaSanPham     INT           NOT NULL,
    MaDanhMuc     INT           NOT NULL,
    TenSanPham    NVARCHAR(150) NOT NULL,
    GiaSizeM      DECIMAL(11,2) NOT NULL,       -- topping dùng chung cột này
    GiaSizeL      DECIMAL(11,2) NULL,           -- NULL nếu là topping
    HinhAnh       VARCHAR(255)  NULL,
    TrangThaiBan  VARCHAR(20)   NOT NULL CONSTRAINT DF_SP_TrangThai DEFAULT 'ConHang',
    CONSTRAINT PK_SAN_PHAM PRIMARY KEY (MaSanPham),
    CONSTRAINT FK_SP_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DANH_MUC(MaDanhMuc),
    CONSTRAINT CK_SP_TrangThai CHECK (TrangThaiBan IN ('ConHang','TamHetHang','NgungKinhDoanh')),
    CONSTRAINT CK_SP_Gia CHECK (GiaSizeM >= 0 AND (GiaSizeL IS NULL OR GiaSizeL >= 0))
);

CREATE TABLE CONG_THUC (
    MaSanPham     INT           NOT NULL,
    MaNguyenLieu  INT           NOT NULL,
    KichCo        CHAR(1)       NOT NULL,
    DinhLuong     DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_CONG_THUC PRIMARY KEY (MaSanPham, MaNguyenLieu, KichCo),
    CONSTRAINT FK_CT_SanPham FOREIGN KEY (MaSanPham) REFERENCES SAN_PHAM(MaSanPham),
    CONSTRAINT FK_CT_NguyenLieu FOREIGN KEY (MaNguyenLieu) REFERENCES NGUYEN_LIEU(MaNguyenLieu),
    CONSTRAINT CK_CT_KichCo CHECK (KichCo IN ('M','L')),
    CONSTRAINT CK_CT_DinhLuong CHECK (DinhLuong > 0)
);
GO

/* ---------------------------------------------------------------------
   3. Nhóm bán hàng
   --------------------------------------------------------------------- */

CREATE TABLE HOA_DON (
    MaHoaDon        CHAR(8)   NOT NULL,     -- ví dụ HD000001
    SoThuTuCho      INT           NOT NULL,
    MaNhanVien      INT           NULL,         -- NULL nếu khách tự đặt qua QR
    MaKhachHang     INT           NULL,         -- NULL nếu khách vãng lai
    MaBan           INT           NULL,         -- NULL nếu mang về
    MaKhuyenMai     INT           NULL,
    HinhThucPhucVu  NVARCHAR(10)   NOT NULL,
    TienGiamGia     DECIMAL(11,2) NOT NULL CONSTRAINT DF_HD_Giam DEFAULT 0,
    ThanhTien       DECIMAL(11,2) NOT NULL,
    PhuongThucTT    NVARCHAR(10)   NOT NULL,
    TrangThaiDon    NVARCHAR(15)   NOT NULL,
    ThoiGianTao     DATETIME      NOT NULL CONSTRAINT DF_HD_ThoiGian DEFAULT GETDATE(),
    CONSTRAINT PK_HOA_DON PRIMARY KEY (MaHoaDon),
    CONSTRAINT FK_HD_NhanVien FOREIGN KEY (MaNhanVien)  REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_HD_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_HD_Ban FOREIGN KEY (MaBan) REFERENCES BAN_PHUC_VU(MaBan),
    CONSTRAINT FK_HD_KhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES KHUYEN_MAI(MaKhuyenMai),
    CONSTRAINT CK_HD_SoThuTu CHECK (SoThuTuCho BETWEEN 1 AND 999),
    CONSTRAINT CK_HD_HinhThuc CHECK (HinhThucPhucVu IN ('TaiQuan','MangVe','GiaoHang')),
    CONSTRAINT CK_HD_PTTT CHECK (PhuongThucTT IN ('TienMat','VietQR','MoMo','VNPay','The')),
    CONSTRAINT CK_HD_TrangThai CHECK (TrangThaiDon IN
        ('ChoThanhToan','ChoPhaChe','DangPhaChe','DaPhaXong','DaGiaoKhach','DaHuy')),
    CONSTRAINT CK_HD_Tien CHECK (TienGiamGia >= 0 AND ThanhTien >= 0)
);

CREATE TABLE CHI_TIET_HOA_DON (
    MaChiTietHD   INT           NOT NULL,
    MaHoaDon      CHAR(8)   NOT NULL,
    MaSanPham     INT           NOT NULL,
    KichCo        CHAR(1)       NOT NULL,
    MucDuong      VARCHAR(20)   NOT NULL CONSTRAINT DF_CTHD_Duong DEFAULT '70%',
    MucDa         VARCHAR(20)   NOT NULL CONSTRAINT DF_CTHD_Da DEFAULT '70%',
    SoLuong       TINYINT       NOT NULL,
    DonGiaLy      DECIMAL(11,2) NOT NULL,       -- giá 1 ly lúc bán, chưa gồm topping
    GhiChuPhaChe  NVARCHAR(255) NULL,
    CONSTRAINT PK_CHI_TIET_HOA_DON PRIMARY KEY (MaChiTietHD),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HOA_DON(MaHoaDon),
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSanPham) REFERENCES SAN_PHAM(MaSanPham),
    CONSTRAINT CK_CTHD_KichCo CHECK (KichCo IN ('M','L')),
    CONSTRAINT CK_CTHD_Duong CHECK (MucDuong IN ('0%','30%','50%','70%','100%')),
    CONSTRAINT CK_CTHD_Da CHECK (MucDa IN ('KhongDa','ItDa','50%','70%','100%')),
    CONSTRAINT CK_CTHD_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTHD_DonGia CHECK (DonGiaLy >= 0)
);

CREATE TABLE CHI_TIET_TOPPING (
    MaChiTietHD  INT           NOT NULL,
    MaTopping    INT           NOT NULL,        -- trỏ tới SAN_PHAM thuộc danh mục Topping
    SoLuong      TINYINT       NOT NULL CONSTRAINT DF_CTT_SL DEFAULT 1,
    DonGia       DECIMAL(11,2) NOT NULL,
    CONSTRAINT PK_CHI_TIET_TOPPING PRIMARY KEY (MaChiTietHD, MaTopping),
    CONSTRAINT FK_CTT_ChiTiet FOREIGN KEY (MaChiTietHD) REFERENCES CHI_TIET_HOA_DON(MaChiTietHD),
    CONSTRAINT FK_CTT_Topping FOREIGN KEY (MaTopping) REFERENCES SAN_PHAM(MaSanPham),
    CONSTRAINT CK_CTT_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTT_DonGia CHECK (DonGia >= 0)
);
GO

/* ---------------------------------------------------------------------
   4. Nhóm kho
   --------------------------------------------------------------------- */

CREATE TABLE PHIEU_NHAP (
    MaPhieuNhap  INT           NOT NULL,
    MaNCC        INT           NOT NULL,
    MaNhanVien   INT           NOT NULL,
    NgayNhap     DATETIME      NOT NULL CONSTRAINT DF_PN_Ngay DEFAULT GETDATE(),
    CONSTRAINT PK_PHIEU_NHAP PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT FK_PN_NCC FOREIGN KEY (MaNCC) REFERENCES NHA_CUNG_CAP(MaNCC),
    CONSTRAINT FK_PN_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NGUOI_DUNG(MaNguoiDung)
);

CREATE TABLE CHI_TIET_PHIEU_NHAP (
    MaPhieuNhap   INT           NOT NULL,
    MaNguyenLieu  INT           NOT NULL,
    SoLuong       DECIMAL(12,2) NOT NULL,
    DonGiaNhap    DECIMAL(11,2) NOT NULL,
    HanSuDung     DATE          NULL,
    CONSTRAINT PK_CT_PHIEU_NHAP PRIMARY KEY (MaPhieuNhap, MaNguyenLieu),
    CONSTRAINT FK_CTPN_Phieu FOREIGN KEY (MaPhieuNhap) REFERENCES PHIEU_NHAP(MaPhieuNhap),
    CONSTRAINT FK_CTPN_NguyenLieu FOREIGN KEY (MaNguyenLieu) REFERENCES NGUYEN_LIEU(MaNguyenLieu),
    CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTPN_DonGia CHECK (DonGiaNhap >= 0)
);

CREATE TABLE PHIEU_XUAT (
    MaPhieuXuat  INT           NOT NULL,
    MaNhanVien   INT           NOT NULL,
    NgayXuat     DATETIME      NOT NULL CONSTRAINT DF_PX_Ngay DEFAULT GETDATE(),
    LyDo         NVARCHAR(255) NULL,
    CONSTRAINT PK_PHIEU_XUAT PRIMARY KEY (MaPhieuXuat),
    CONSTRAINT FK_PX_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NGUOI_DUNG(MaNguoiDung)
);

CREATE TABLE CHI_TIET_PHIEU_XUAT (
    MaPhieuXuat   INT           NOT NULL,
    MaNguyenLieu  INT           NOT NULL,
    SoLuong       DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_CT_PHIEU_XUAT PRIMARY KEY (MaPhieuXuat, MaNguyenLieu),
    CONSTRAINT FK_CTPX_Phieu FOREIGN KEY (MaPhieuXuat) REFERENCES PHIEU_XUAT(MaPhieuXuat),
    CONSTRAINT FK_CTPX_NguyenLieu FOREIGN KEY (MaNguyenLieu) REFERENCES NGUYEN_LIEU(MaNguyenLieu),
    CONSTRAINT CK_CTPX_SoLuong CHECK (SoLuong > 0)
);
GO

/* ---------------------------------------------------------------------
   5. Nhóm ca làm, chấm công và nhật ký hủy đơn
   --------------------------------------------------------------------- */

CREATE TABLE PHAN_CA (
    MaPhanCa    INT  NOT NULL,
    MaNhanVien  INT  NOT NULL,
    MaCa        INT  NOT NULL,
    NgayLam     DATE NOT NULL,
    CONSTRAINT PK_PHAN_CA PRIMARY KEY (MaPhanCa),
    CONSTRAINT FK_PC_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT FK_PC_Ca FOREIGN KEY (MaCa) REFERENCES CA_LAM(MaCa),
    CONSTRAINT UQ_PC_NhanVien_Ca_Ngay UNIQUE (MaNhanVien, MaCa, NgayLam)
);

CREATE TABLE CHAM_CONG (
    MaChamCong  INT      NOT NULL,
    MaPhanCa    INT      NOT NULL,
    GioVao      DATETIME NOT NULL,
    GioRa       DATETIME NULL,
    CONSTRAINT PK_CHAM_CONG PRIMARY KEY (MaChamCong),
    CONSTRAINT FK_CC_PhanCa FOREIGN KEY (MaPhanCa) REFERENCES PHAN_CA(MaPhanCa),
    CONSTRAINT UQ_CC_PhanCa UNIQUE (MaPhanCa),            -- mỗi lần phân ca chấm công 1 lần
    CONSTRAINT CK_CC_Gio CHECK (GioRa IS NULL OR GioRa > GioVao)
);
GO

CREATE TABLE NHAT_KY_HUY_DON (
    MaNhatKy         INT           NOT NULL,
    MaHoaDon         CHAR(8)   NOT NULL,
    MaNguoiThucHien  INT           NOT NULL,
    TrangThaiTruoc   VARCHAR(15)   NOT NULL,    -- trạng thái đơn ngay trước khi hủy
    LyDo             NVARCHAR(255) NOT NULL,
    ThoiGian         DATETIME      NOT NULL CONSTRAINT DF_NK_ThoiGian DEFAULT GETDATE(),
    CONSTRAINT PK_NHAT_KY_HUY_DON PRIMARY KEY (MaNhatKy),
    CONSTRAINT FK_NK_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HOA_DON(MaHoaDon),
    CONSTRAINT FK_NK_NguoiThucHien FOREIGN KEY (MaNguoiThucHien) REFERENCES NGUOI_DUNG(MaNguoiDung),
    CONSTRAINT CK_NK_LyDo CHECK (LEN(LTRIM(RTRIM(LyDo))) > 0)
);
GO

/* ---------------------------------------------------------------------
   6. Chỉ mục phục vụ truy vấn thường dùng
   --------------------------------------------------------------------- */

CREATE INDEX IX_SanPham_DanhMuc     ON SAN_PHAM(MaDanhMuc);
CREATE INDEX IX_HoaDon_ThoiGian     ON HOA_DON(ThoiGianTao);
CREATE INDEX IX_HoaDon_TrangThai    ON HOA_DON(TrangThaiDon);
CREATE INDEX IX_HoaDon_KhachHang    ON HOA_DON(MaKhachHang);
CREATE INDEX IX_CTHD_HoaDon         ON CHI_TIET_HOA_DON(MaHoaDon);
CREATE INDEX IX_CTHD_SanPham        ON CHI_TIET_HOA_DON(MaSanPham);
CREATE INDEX IX_PhanCa_Ngay         ON PHAN_CA(NgayLam);
GO
