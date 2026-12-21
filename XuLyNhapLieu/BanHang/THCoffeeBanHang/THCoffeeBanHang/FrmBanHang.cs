using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using THCoffee.BanHang.Data;

namespace THCoffee.BanHang;

public partial class FrmBanHang : Form
{
    string _maHoaDon;
    int? _maKhach;
    bool _dangResetTopping;

    public FrmBanHang()
    {
        InitializeComponent();

        GanDanhSach(cboHinhThuc, ("TaiQuan", "Tại quán"), ("MangVe", "Mang về"));
        GanDanhSach(cboDuong, ("0%", "0%"), ("30%", "30%"), ("50%", "50%"), ("70%", "70%"), ("100%", "100%"));
        GanDanhSach(cboDa, ("KhongDa", "Không đá"), ("ItDa", "Ít đá"), ("50%", "50%"), ("70%", "70%"), ("100%", "100%"));
        GanDanhSach(cboPTTT, ("TienMat", "Tiền mặt"), ("VietQR", "VietQR"), ("MoMo", "MoMo"), ("VNPay", "VNPay"), ("The", "Thẻ"));

        cboDuong.SelectedValue = "70%";
        cboDa.SelectedValue = "70%";

        cboHinhThuc.SelectedIndexChanged += (s, e) => CapNhatTrangThaiBan();
        cboDanhMuc.SelectedIndexChanged += (s, e) => TaiDoUong();
        btnTim.Click += (s, e) => TimKhach();
        btnThem.Click += (s, e) => ThemMon();
        btnVoucher.Click += (s, e) => ApDungVoucher();
        btnXoaMon.Click += (s, e) => XoaMon();
        btnThanhToan.Click += (s, e) => ThanhToan();
        btnHuyDon.Click += (s, e) => HuyDon();
        dgvDoUong.DataBindingComplete += (s, e) => ToMonHetHang();
        dgvDoUong.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ThemMon(); };
        clbTopping.ItemCheck += ClbTopping_ItemCheck;

        Load += (s, e) => TaiDuLieuBanDau();
        FormClosing += FrmBanHang_FormClosing;
    }

    static void Cot(DataGridView g, string ten, string tieuDe, bool hienThi = true, string dinhDang = null)
    {
        var c = g.Columns[ten];
        if (c == null) return;
        c.HeaderText = tieuDe;
        c.Visible = hienThi;
        if (dinhDang != null) c.DefaultCellStyle.Format = dinhDang;
    }

    static void GanDanhSach(ComboBox cbo, params (string ma, string hienThi)[] muc)
    {
        var ds = muc.Select(m => new KeyValuePair<string, string>(m.ma, m.hienThi)).ToList();
        cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        cbo.DisplayMember = "Value";
        cbo.ValueMember = "Key";
        cbo.DataSource = ds;
    }

    void TaiDuLieuBanDau()
    {
        try
        {
            cboNhanVien.DisplayMember = "HienThi";
            cboNhanVien.ValueMember = "MaNguoiDung";
            cboNhanVien.DataSource = BanHangService.NhanVienBanHang();

            cboBan.DisplayMember = "TenBan";
            cboBan.ValueMember = "MaBan";
            cboBan.DataSource = BanHangService.Ban();

            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
            cboDanhMuc.DataSource = BanHangService.DanhMucDoUong();

            clbTopping.DisplayMember = "HienThi";
            clbTopping.ValueMember = "MaSanPham";
            clbTopping.DataSource = BanHangService.Topping();

            CapNhatTrangThaiBan();
            TaiDoUong();
            TaiLaiDon();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không kết nối được CSDL THCoffeeTea.\nKiểm tra chuỗi kết nối trong Data/Db.cs.\n\n" + ex.Message,
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void TaiDoUong()
    {
        if (cboDanhMuc.SelectedValue is not int maDanhMuc) return;
        dgvDoUong.DataSource = BanHangService.DoUong(maDanhMuc);
        Cot(dgvDoUong, "MaSanPham", "Mã", false);
        Cot(dgvDoUong, "TenSanPham", "Tên món");
        Cot(dgvDoUong, "GiaSizeM", "Giá M", true, "N0");
        Cot(dgvDoUong, "GiaSizeL", "Giá L", true, "N0");
        Cot(dgvDoUong, "TrangThaiBan", "Tình trạng");
    }

    void ToMonHetHang()
    {
        foreach (DataGridViewRow dong in dgvDoUong.Rows)
        {
            if (dong.DataBoundItem is DataRowView rv && (string)rv["TrangThaiBan"] != "ConHang")
            {
                dong.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }
    }

    void CapNhatTrangThaiBan()
    {
        bool taiQuan = (string)cboHinhThuc.SelectedValue == "TaiQuan";
        cboBan.Enabled = taiQuan && _maHoaDon == null;
    }

    void Loi(string noiDung) =>
        MessageBox.Show(noiDung, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    void KhoaDauDon(bool khoa)
    {
        cboNhanVien.Enabled = !khoa;
        cboHinhThuc.Enabled = !khoa;
        txtSdt.Enabled = !khoa;
        btnTim.Enabled = !khoa;
        CapNhatTrangThaiBan();
    }

    void TimKhach()
    {
        try
        {
            string sdt = txtSdt.Text.Trim();
            if (sdt.Length == 0)
            {
                _maKhach = null;
                lblKhach.Text = "";
                return;
            }
            var dt = BanHangService.TimKhach(sdt);
            if (dt.Rows.Count == 0)
            {
                _maKhach = null;
                lblKhach.ForeColor = Color.Firebrick;
                lblKhach.Text = "Không thấy khách, bán cho khách vãng lai";
                return;
            }
            var r = dt.Rows[0];
            _maKhach = Convert.ToInt32(r["MaKhachHang"]);
            lblKhach.ForeColor = Color.DarkGreen;
            lblKhach.Text = $"{r["HoTen"]} - hạng {r["HangThanhVien"]} - {r["DiemTichLuy"]} điểm";
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void ThemMon()
    {
        try
        {
            if (cboNhanVien.SelectedValue == null) { Loi("Chọn nhân viên bán hàng."); return; }
            if (dgvDoUong.CurrentRow?.DataBoundItem is not DataRowView mon) { Loi("Chọn một món trong thực đơn."); return; }
            if ((string)mon["TrangThaiBan"] != "ConHang") { Loi("Món này đang tạm hết hàng."); return; }

            string hinhThuc = (string)cboHinhThuc.SelectedValue;
            bool taiQuan = hinhThuc == "TaiQuan";
            if (taiQuan && cboBan.SelectedValue == null) { Loi("Đơn tại quán phải chọn bàn."); return; }

            string kichCo = rbL.Checked ? "L" : "M";
            if (kichCo == "L" && mon["GiaSizeL"] == DBNull.Value) { Loi("Món này không có size L."); return; }

            if (_maHoaDon == null)
            {
                _maHoaDon = BanHangService.TaoHoaDon(
                    Convert.ToInt32(cboNhanVien.SelectedValue),
                    _maKhach,
                    taiQuan ? Convert.ToInt32(cboBan.SelectedValue) : null,
                    hinhThuc,
                    (string)cboPTTT.SelectedValue);
                KhoaDauDon(true);
            }

            var topping = new List<int>();
            foreach (var item in clbTopping.CheckedItems)
            {
                if (item is DataRowView rv && rv["MaSanPham"] != DBNull.Value)
                    topping.Add(Convert.ToInt32(rv["MaSanPham"]));
            }

            BanHangService.ThemMon(
                _maHoaDon,
                Convert.ToInt32(mon["MaSanPham"]),
                kichCo,
                (string)cboDuong.SelectedValue,
                (string)cboDa.SelectedValue,
                (byte)nudSoLuong.Value,
                txtGhiChu.Text,
                topping);

            txtGhiChu.Clear();
            nudSoLuong.Value = 1;
            ResetTopping();

            TaiLaiDon();
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void ResetTopping()
    {
        _dangResetTopping = true;
        try
        {
            for (int i = 0; i < clbTopping.Items.Count; i++)
                clbTopping.SetItemChecked(i, false);
        }
        finally
        {
            _dangResetTopping = false;
        }
    }

    void ClbTopping_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        if (_dangResetTopping) return;

        if (e.NewValue == CheckState.Checked && clbTopping.CheckedItems.Count >= 3)
        {
            e.NewValue = CheckState.Unchecked;
            Loi("Mỗi ly chỉ được chọn tối đa 3 topping.");
        }
    }

    void TaiLaiDon()
    {
        if (_maHoaDon == null)
        {
            dgvGioHang.DataSource = null;
            lblMaDon.Text = "Đơn mới (chưa có món)";
            HienTongTien(0, 0);
            return;
        }

        dgvGioHang.DataSource = BanHangService.GioHang(_maHoaDon);
        Cot(dgvGioHang, "MaChiTietHD", "Mã", false);
        Cot(dgvGioHang, "TenSanPham", "Món");
        Cot(dgvGioHang, "KichCo", "Size");
        Cot(dgvGioHang, "MucDuong", "Đường");
        Cot(dgvGioHang, "MucDa", "Đá");
        Cot(dgvGioHang, "Topping", "Topping");
        Cot(dgvGioHang, "SoLuong", "SL");
        Cot(dgvGioHang, "DonGiaLy", "Đơn giá", false);
        Cot(dgvGioHang, "TienTopping", "Topping (đ)", false);
        Cot(dgvGioHang, "ThanhTienDong", "Thành tiền", true, "N0");

        lblMaDon.Text = "Đơn " + _maHoaDon;
        var (giam, thanhTien) = BanHangService.TongTien(_maHoaDon);
        HienTongTien(giam, thanhTien);
    }

    void HienTongTien(decimal giam, decimal thanhTien)
    {
        lblTamTinh.Text = BanHangService.Tien(thanhTien + giam);
        lblGiam.Text = BanHangService.Tien(giam);
        lblThanhTien.Text = BanHangService.Tien(thanhTien);
    }

    void ApDungVoucher()
    {
        try
        {
            if (_maHoaDon == null) { Loi("Thêm món vào đơn trước khi nhập mã giảm giá."); return; }
            string ma = txtVoucher.Text.Trim();
            if (ma.Length == 0) { Loi("Nhập mã giảm giá."); return; }
            BanHangService.ApDungKhuyenMai(_maHoaDon, ma);
            TaiLaiDon();
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void XoaMon()
    {
        try
        {
            if (_maHoaDon == null || dgvGioHang.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                Loi("Chọn một món trong đơn để xóa.");
                return;
            }
            BanHangService.XoaMon(_maHoaDon, Convert.ToInt32(dong["MaChiTietHD"]));
            TaiLaiDon();
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void ThanhToan()
    {
        try
        {
            if (_maHoaDon == null || dgvGioHang.Rows.Count == 0) { Loi("Đơn chưa có món nào."); return; }

            string pttt = (string)cboPTTT.SelectedValue;
            var xacNhan = MessageBox.Show($"Thanh toán {lblThanhTien.Text} bằng {cboPTTT.Text}?", Text,
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan != DialogResult.Yes) return;

            string ma = _maHoaDon;
            BanHangService.ThanhToan(ma, pttt);
            string hoaDon = BanHangService.NoiDungHoaDon(ma);

            DonMoi();
            HienHoaDon(hoaDon);
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void HuyDon()
    {
        try
        {
            if (_maHoaDon == null) { DonMoi(); return; }
            string lyDo = HoiLyDo("Hủy đơn " + _maHoaDon, "Lý do hủy đơn:");
            if (string.IsNullOrWhiteSpace(lyDo)) return;

            BanHangService.HuyDon(_maHoaDon, Convert.ToInt32(cboNhanVien.SelectedValue), lyDo);
            DonMoi();
        }
        catch (SqlException ex) { Loi(ex.Message); }
    }

    void DonMoi()
    {
        _maHoaDon = null;
        _maKhach = null;
        txtSdt.Clear();
        txtVoucher.Clear();
        lblKhach.Text = "";
        KhoaDauDon(false);
        TaiLaiDon();
    }

    void FrmBanHang_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_maHoaDon == null) return;

        var tl = MessageBox.Show("Đơn hiện tại chưa thanh toán. Đóng chương trình sẽ hủy đơn này. Tiếp tục?",
                                 Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (tl != DialogResult.Yes) { e.Cancel = true; return; }

        try
        {
            BanHangService.HuyDon(_maHoaDon, Convert.ToInt32(cboNhanVien.SelectedValue), "Đóng chương trình khi chưa thanh toán");
        }
        catch (SqlException)
        {
        }
    }

    string HoiLyDo(string tieuDe, string cauHoi)
    {
        using var f = new Form
        {
            Text = tieuDe,
            Width = 430,
            Height = 180,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var lb = new Label { Text = cauHoi, Left = 12, Top = 14, AutoSize = true };
        var tb = new TextBox { Left = 12, Top = 42, Width = 390 };
        var ok = new Button { Text = "OK", Left = 242, Top = 86, Width = 75, DialogResult = DialogResult.OK };
        var huy = new Button { Text = "Bỏ qua", Left = 327, Top = 86, Width = 75, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange([lb, tb, ok, huy]);
        f.AcceptButton = ok;
        f.CancelButton = huy;
        return f.ShowDialog(this) == DialogResult.OK ? tb.Text.Trim() : null;
    }

    void HienHoaDon(string noiDung)
    {
        using var f = new Form
        {
            Text = "Hóa đơn",
            Width = 480,
            Height = 620,
            StartPosition = FormStartPosition.CenterParent
        };
        var tb = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 10f),
            Text = noiDung
        };
        tb.Select(0, 0);
        f.Controls.Add(tb);
        f.ShowDialog(this);
    }

    private void cboDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
