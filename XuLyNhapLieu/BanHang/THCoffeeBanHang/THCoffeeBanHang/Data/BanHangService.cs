using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace THCoffee.BanHang.Data;

/// <summary>Các thao tác của màn hình bán hàng. Nghiệp vụ nhiều bước gọi thủ tục trong file 03.</summary>
public static class BanHangService
{
    static readonly CultureInfo VN = CultureInfo.GetCultureInfo("vi-VN");

    public static string Tien(decimal x)
    {
        return x.ToString("N0", VN) + " đ";
    }

    // ---------- Dữ liệu để đổ vào các ô chọn ----------

    public static DataTable NhanVienBanHang()
    {
        return Db.Query(@"SELECT MaNguoiDung, HoTen + N' (' + VaiTro + N')' AS HienThi
                          FROM NGUOI_DUNG
                          WHERE TrangThai = 1 AND VaiTro IN ('Cashier', 'Waiter', 'Manager')
                          ORDER BY HoTen");
    }

    public static DataTable DanhMucDoUong()
    {
        return Db.Query(@"SELECT MaDanhMuc, TenDanhMuc FROM DANH_MUC
                          WHERE LoaiDanhMuc = 'DoUong' ORDER BY ThuTuHienThi");
    }

    public static DataTable DoUong(int maDanhMuc)
    {
        return Db.Query(@"SELECT MaSanPham, TenSanPham, GiaSizeM, GiaSizeL, TrangThaiBan
                          FROM SAN_PHAM
                          WHERE MaDanhMuc = @dm AND TrangThaiBan <> 'NgungKinhDoanh'
                          ORDER BY TenSanPham",
                        Db.P("@dm", maDanhMuc));
    }

    public static DataTable Topping()
    {
        return Db.Query(@"SELECT sp.MaSanPham,
                                 sp.TenSanPham + N' (+' + CAST(CAST(sp.GiaSizeM AS INT) AS NVARCHAR(10)) + N'đ)' AS HienThi
                          FROM SAN_PHAM sp
                          JOIN DANH_MUC dm ON dm.MaDanhMuc = sp.MaDanhMuc
                          WHERE dm.LoaiDanhMuc = 'Topping' AND sp.TrangThaiBan = 'ConHang'
                          ORDER BY sp.TenSanPham");
    }

    public static DataTable Ban()
    {
        return Db.Query("SELECT MaBan, TenBan FROM BAN_PHUC_VU WHERE TrangThai <> 'BaoTri' ORDER BY TenBan");
    }

    public static DataTable TimKhach(string soDienThoai)
    {
        return Db.Query("SELECT MaKhachHang, HoTen, DiemTichLuy, HangThanhVien FROM vw_KhachHang WHERE SoDienThoai = @s",
                        Db.P("@s", soDienThoai));
    }

    // ---------- Đơn hàng ----------

    /// <summary>Tạo hóa đơn mới (chưa có món), trả về mã hóa đơn.</summary>
    public static string TaoHoaDon(int maNhanVien, int? maKhachHang, int? maBan, string hinhThuc, string phuongThucTT)
    {
        using var cn = Db.Mo();
        using var cmd = new SqlCommand("dbo.sp_TaoHoaDon", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add(Db.P("@MaNhanVien", maNhanVien));
        cmd.Parameters.Add(Db.P("@MaKhachHang", maKhachHang));
        cmd.Parameters.Add(Db.P("@MaBan", maBan));
        cmd.Parameters.Add(Db.P("@HinhThucPhucVu", hinhThuc));
        cmd.Parameters.Add(Db.P("@PhuongThucTT", phuongThucTT));
        var ma = new SqlParameter("@MaHoaDon", SqlDbType.Char, 8) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(ma);
        cmd.ExecuteNonQuery();
        return ((string)ma.Value).Trim();
    }

    public static void ThemMon(string maHoaDon, int maSanPham, string kichCo, string mucDuong, string mucDa,
                               byte soLuong, string ghiChu, IList<int> topping)
    {
        int? t1 = topping.Count > 0 ? topping[0] : null;
        int? t2 = topping.Count > 1 ? topping[1] : null;
        int? t3 = topping.Count > 2 ? topping[2] : null;
        Db.Proc("dbo.sp_ThemMonVaoHoaDon",
                Db.P("@MaHoaDon", maHoaDon), Db.P("@MaSanPham", maSanPham), Db.P("@KichCo", kichCo),
                Db.P("@MucDuong", mucDuong), Db.P("@MucDa", mucDa), Db.P("@SoLuong", soLuong),
                Db.P("@GhiChu", string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu),
                Db.P("@Topping1", t1), Db.P("@Topping2", t2), Db.P("@Topping3", t3));
    }

    public static DataTable GioHang(string maHoaDon)
    {
        return Db.Query(@"SELECT MaChiTietHD, TenSanPham, KichCo, MucDuong, MucDa, Topping,
                                 SoLuong, DonGiaLy, TienTopping, ThanhTienDong
                          FROM vw_ChiTietHoaDon WHERE MaHoaDon = @m ORDER BY MaChiTietHD",
                        Db.P("@m", maHoaDon));
    }

    /// <summary>Trả về (tiền giảm, thành tiền) hiện tại của hóa đơn.</summary>
    public static (decimal giam, decimal thanhTien) TongTien(string maHoaDon)
    {
        var dt = Db.Query("SELECT TienGiamGia, ThanhTien FROM HOA_DON WHERE MaHoaDon = @m", Db.P("@m", maHoaDon));
        if (dt.Rows.Count == 0) return (0, 0);
        return (Convert.ToDecimal(dt.Rows[0]["TienGiamGia"]), Convert.ToDecimal(dt.Rows[0]["ThanhTien"]));
    }

    public static void ApDungKhuyenMai(string maHoaDon, string maVoucher)
    {
        Db.Proc("dbo.sp_ApDungKhuyenMai", Db.P("@MaHoaDon", maHoaDon), Db.P("@MaVoucher", maVoucher));
    }

    /// <summary>Xóa một món (kèm topping) khỏi đơn chưa thanh toán, rồi tính lại tiền.</summary>
    public static void XoaMon(string maHoaDon, int maChiTietHD)
    {
        Db.Exec(@"SET XACT_ABORT ON;
                  BEGIN TRAN;
                  IF NOT EXISTS (SELECT 1 FROM HOA_DON WHERE MaHoaDon = @m AND TrangThaiDon = 'ChoThanhToan')
                      THROW 50090, N'Đơn đã thanh toán hoặc đã hủy, không xóa được món.', 1;
                  DELETE FROM CHI_TIET_TOPPING
                  WHERE MaChiTietHD IN (SELECT MaChiTietHD FROM CHI_TIET_HOA_DON
                                        WHERE MaChiTietHD = @c AND MaHoaDon = @m);
                  DELETE FROM CHI_TIET_HOA_DON WHERE MaChiTietHD = @c AND MaHoaDon = @m;
                  EXEC dbo.sp_CapNhatTongTien @m;
                  COMMIT;",
                Db.P("@m", maHoaDon), Db.P("@c", maChiTietHD));
    }

    public static void ThanhToan(string maHoaDon, string phuongThucTT)
    {
        Db.Proc("dbo.sp_ThanhToan", Db.P("@MaHoaDon", maHoaDon), Db.P("@PhuongThucTT", phuongThucTT));
    }

    public static void HuyDon(string maHoaDon, int maNguoiThucHien, string lyDo)
    {
        Db.Proc("dbo.sp_HuyDon", Db.P("@MaHoaDon", maHoaDon),
                Db.P("@MaNguoiThucHien", maNguoiThucHien), Db.P("@LyDo", lyDo));
    }

    // ---------- Nội dung hóa đơn để hiển thị ----------

    static string TenDa(string v)
    {
        return v == "KhongDa" ? "không đá" : v == "ItDa" ? "ít đá" : v + " đá";
    }

    public static string NoiDungHoaDon(string maHoaDon)
    {
        var h = Db.Query(@"SELECT h.MaHoaDon, h.SoThuTuCho, h.ThoiGianTao, h.PhuongThucTT, h.TienGiamGia, h.ThanhTien,
                                  nv.HoTen AS NhanVien, b.TenBan
                           FROM HOA_DON h
                           LEFT JOIN NGUOI_DUNG nv ON nv.MaNguoiDung = h.MaNhanVien
                           LEFT JOIN BAN_PHUC_VU b ON b.MaBan = h.MaBan
                           WHERE h.MaHoaDon = @m", Db.P("@m", maHoaDon));
        if (h.Rows.Count == 0) return "";
        var r = h.Rows[0];
        var dong = GioHang(maHoaDon);
        decimal giam = Convert.ToDecimal(r["TienGiamGia"]);
        decimal thanhTien = Convert.ToDecimal(r["ThanhTien"]);

        var sb = new StringBuilder();
        sb.AppendLine("          TH COFFEE AND TEA");
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"Mã HĐ    : {r["MaHoaDon"]}    Số chờ: #{Convert.ToInt32(r["SoThuTuCho"]):000}");
        sb.AppendLine($"Ngày     : {Convert.ToDateTime(r["ThoiGianTao"]):dd/MM/yyyy HH:mm}");
        sb.AppendLine($"Thu ngân : {r["NhanVien"]}");
        sb.AppendLine($"Bàn      : {(r["TenBan"] == DBNull.Value ? "Mang về" : r["TenBan"])}");
        sb.AppendLine("------------------------------------------");
        int stt = 1;
        foreach (DataRow d in dong.Rows)
        {
            sb.AppendLine($"{stt}. {d["TenSanPham"]} ({d["KichCo"]}) x{d["SoLuong"]}");
            sb.AppendLine($"   {d["MucDuong"]} đường, {TenDa((string)d["MucDa"])}");
            if (d["Topping"] != DBNull.Value) sb.AppendLine($"   + {d["Topping"]}");
            sb.AppendLine($"{Tien(Convert.ToDecimal(d["ThanhTienDong"])),42}");
            stt++;
        }
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"Tạm tính  : {Tien(thanhTien + giam),28}");
        sb.AppendLine($"Giảm giá  : {Tien(giam),28}");
        sb.AppendLine($"THÀNH TIỀN: {Tien(thanhTien),28}");
        sb.AppendLine($"Thanh toán: {r["PhuongThucTT"]}");
        sb.AppendLine("------------------------------------------");
        sb.AppendLine("        Cảm ơn quý khách!");
        return sb.ToString();
    }
}
