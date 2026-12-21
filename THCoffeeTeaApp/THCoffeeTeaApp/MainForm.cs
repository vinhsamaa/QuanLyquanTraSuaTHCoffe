using System.Data;
using Microsoft.Data.SqlClient;

namespace THCoffeeApp;

sealed record Item(string Text, object? Value)
{
    public override string ToString() => Text;
}

public class MainForm : Form
{
    // ---- chung ----
    readonly ComboBox cboStaff = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    readonly TabControl tabs = new() { Dock = DockStyle.Fill };

    // ---- bán hàng ----
    DataGridView gridMenu = null!, gridCart = null!;
    ComboBox cboKind = null!, cboTable = null!, cboCustomer = null!, cboPay = null!;
    ComboBox cboSize = null!, cboSugar = null!, cboIce = null!;
    ComboBox cboTop1 = null!, cboTop2 = null!, cboTop3 = null!;
    NumericUpDown numQty = null!;
    TextBox txtNote = null!, txtVoucher = null!;
    Label lblInvoice = null!, lblTotal = null!;
    string? currentInvoice;

    // ---- pha chế ----
    DataGridView gridKitchen = null!;

    // ---- kho ----
    StockTab stock = null!;

    // ---- báo cáo ----
    DateTimePicker dtpFrom = null!, dtpTo = null!;
    DataGridView gridRevDay = null!, gridRevPay = null!;

    public MainForm()
    {
        Text = "TH Coffee and Tea - Quản lý quán";
        Width = 1250; Height = 780;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10f);

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8) };
        top.Controls.Add(new Label { Text = "Nhân viên đang thao tác:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        top.Controls.Add(cboStaff);

        tabs.TabPages.Add(new TabPage("Bán hàng") { Controls = { BuildPos() } });
        tabs.TabPages.Add(new TabPage("Pha chế") { Controls = { BuildKitchen() } });
        stock = new StockTab(() => StaffId);
        tabs.TabPages.Add(new TabPage("Kho") { Controls = { stock } });
        tabs.TabPages.Add(new TabPage("Báo cáo") { Controls = { BuildReport() } });
        Controls.Add(tabs);
        Controls.Add(top);

        tabs.SelectedIndexChanged += (_, _) => Safe(RefreshCurrentTab);
        Load += (_, _) => Safe(LoadLookups);
    }

    // =============================================================== tiện ích
    int StaffId => (int)((Item)cboStaff.SelectedItem!).Value!;

    internal static object? Sel(ComboBox c) => (c.SelectedItem as Item)?.Value;
    internal static string SelS(ComboBox c) => (string)Sel(c)!;

    internal static void Safe(Action a)
    {
        try { a(); }
        catch (SqlException ex) { MessageBox.Show(ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    internal static void FillCombo(ComboBox c, IEnumerable<Item> items)
    {
        c.BeginUpdate();
        c.Items.Clear();
        foreach (var it in items) c.Items.Add(it);
        c.EndUpdate();
        c.SelectedIndex = c.Items.Count > 0 ? 0 : -1;
    }

    internal static void FillFromSql(ComboBox c, string sql, string textCol, string valCol, bool allowNone = false)
    {
        var items = new List<Item>();
        if (allowNone) items.Add(new Item("(không)", null));
        foreach (DataRow r in Db.Query(sql).Rows)
            items.Add(new Item(r[textCol].ToString()!, r[valCol]));
        FillCombo(c, items);
    }

    static ComboBox Combo(params (string text, string value)[] opts)
    {
        var c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        FillCombo(c, opts.Select(o => new Item(o.text, o.value)));
        return c;
    }

    internal static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
        RowHeadersVisible = false,
        BackgroundColor = SystemColors.Window,
    };

    static void AddRow(TableLayoutPanel t, string label, Control c)
    {
        int r = t.RowCount++;
        t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        t.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(0, 6, 8, 0) }, 0, r);
        t.Controls.Add(c, 1, r);
    }

    static TableLayoutPanel Form2Col() => new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 2,
        AutoScroll = true,
        Padding = new Padding(8),
    };

    static string? Prompt(string title, string label)
    {
        using var f = new Form
        {
            Text = title, Width = 440, Height = 170,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false,
        };
        var lbl = new Label { Text = label, Left = 12, Top = 12, Width = 400 };
        var txt = new TextBox { Left = 12, Top = 40, Width = 400 };
        var ok = new Button { Text = "OK", Left = 242, Top = 80, Width = 80, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Hủy", Left = 332, Top = 80, Width = 80, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
        f.AcceptButton = ok; f.CancelButton = cancel;
        return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
    }

    // =============================================================== nạp dữ liệu danh mục
    void LoadLookups()
    {
        FillFromSql(cboStaff,
            "SELECT MaNguoiDung, HoTen + N' (' + VaiTro + N')' AS Ten FROM NGUOI_DUNG " +
            "WHERE VaiTro <> 'Customer' AND TrangThai = 1 ORDER BY MaNguoiDung",
            "Ten", "MaNguoiDung");

        FillFromSql(cboTable,
            "SELECT MaBan, TenBan + N' [' + TrangThai + N']' AS Ten FROM BAN_PHUC_VU WHERE TrangThai <> 'BaoTri' ORDER BY MaBan",
            "Ten", "MaBan");
        FillFromSql(cboCustomer,
            "SELECT MaKhachHang, HoTen + N' - ' + SoDienThoai + N' (' + HangThanhVien + N')' AS Ten FROM vw_KhachHang ORDER BY HoTen",
            "Ten", "MaKhachHang", allowNone: true);

        var topSql = "SELECT MaSanPham, TenSanPham + N' (+' + CAST(CAST(GiaSizeM AS INT) AS NVARCHAR(12)) + N'đ)' AS Ten " +
                     "FROM vw_ThucDon WHERE LoaiDanhMuc = 'Topping' AND TrangThaiBan = 'ConHang' ORDER BY TenSanPham";
        foreach (var c in new[] { cboTop1, cboTop2, cboTop3 })
            FillFromSql(c, topSql, "Ten", "MaSanPham", allowNone: true);

        RefreshMenu();
    }

    void RefreshCurrentTab()
    {
        switch (tabs.SelectedIndex)
        {
            case 0: RefreshMenu(); break;
            case 1: RefreshKitchen(); break;
            case 2: stock.Reload(); break;
        }
    }

    // =============================================================== TAB 1: BÁN HÀNG
    Control BuildPos()
    {
        var outer = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 470 };
        gridMenu = Grid();
        outer.Panel1.Controls.Add(gridMenu);
        outer.Panel1.Controls.Add(new Label
        {
            Text = "Thực đơn (chọn một đồ uống)", Dock = DockStyle.Top, Height = 28,
            Font = new Font(Font, FontStyle.Bold), Padding = new Padding(4, 6, 0, 0),
        });

        var right = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 400 };
        outer.Panel2.Controls.Add(right);

        // --- phần trên: thông tin đơn + chọn món ---
        var f = Form2Col();
        cboKind = Combo(("Tại quán", "TaiQuan"), ("Mang về", "MangVe"), ("Giao hàng", "GiaoHang"));
        cboTable = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        cboCustomer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        cboPay = Combo(("Tiền mặt", "TienMat"), ("VietQR", "VietQR"), ("MoMo", "MoMo"), ("VNPay", "VNPay"), ("Thẻ", "The"));
        cboKind.SelectedIndexChanged += (_, _) => cboTable.Enabled = SelS(cboKind) == "TaiQuan";

        lblInvoice = new Label { Text = "(chưa có đơn)", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Padding = new Padding(0, 6, 0, 0) };
        var btnNew = new Button { Text = "Tạo đơn mới", Width = 130, Height = 30 };
        btnNew.Click += (_, _) => Safe(CreateInvoice);

        AddRow(f, "Hình thức:", cboKind);
        AddRow(f, "Bàn:", cboTable);
        AddRow(f, "Khách thành viên:", cboCustomer);
        AddRow(f, "Thanh toán:", cboPay);
        AddRow(f, "", btnNew);
        AddRow(f, "Đơn hiện tại:", lblInvoice);

        cboSize = Combo(("M", "M"), ("L", "L"));
        cboSugar = Combo(("0%", "0%"), ("30%", "30%"), ("50%", "50%"), ("70%", "70%"), ("100%", "100%"));
        cboSugar.SelectedIndex = 3;
        cboIce = Combo(("Không đá", "KhongDa"), ("Ít đá", "ItDa"), ("50%", "50%"), ("70%", "70%"), ("100%", "100%"));
        cboIce.SelectedIndex = 3;
        numQty = new NumericUpDown { Minimum = 1, Maximum = 20, Value = 1, Width = 80 };
        cboTop1 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        cboTop2 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        cboTop3 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        txtNote = new TextBox { Width = 260 };
        var btnAdd = new Button { Text = "Thêm món vào đơn", Width = 170, Height = 30 };
        btnAdd.Click += (_, _) => Safe(AddItem);

        AddRow(f, "Size:", cboSize);
        AddRow(f, "Đường:", cboSugar);
        AddRow(f, "Đá:", cboIce);
        AddRow(f, "Số lượng:", numQty);
        AddRow(f, "Topping 1:", cboTop1);
        AddRow(f, "Topping 2:", cboTop2);
        AddRow(f, "Topping 3:", cboTop3);
        AddRow(f, "Ghi chú pha chế:", txtNote);
        AddRow(f, "", btnAdd);
        right.Panel1.Controls.Add(f);

        // --- phần dưới: giỏ + thanh toán ---
        gridCart = Grid();
        right.Panel2.Controls.Add(gridCart);

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 84, Padding = new Padding(4) };
        lblTotal = new Label { Text = "Thành tiền: 0đ", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Padding = new Padding(0, 6, 16, 0) };
        txtVoucher = new TextBox { Width = 130, PlaceholderText = "Mã voucher" };
        var btnVoucher = new Button { Text = "Áp dụng", Width = 80 };
        var btnPay = new Button { Text = "Thanh toán", Width = 110, Height = 30 };
        var btnCancel = new Button { Text = "Hủy đơn", Width = 90, Height = 30 };
        btnVoucher.Click += (_, _) => Safe(ApplyVoucher);
        btnPay.Click += (_, _) => Safe(PayInvoice);
        btnCancel.Click += (_, _) => Safe(CancelInvoice);
        bottom.Controls.AddRange(new Control[] { lblTotal, txtVoucher, btnVoucher, btnPay, btnCancel });
        right.Panel2.Controls.Add(bottom);

        return outer;
    }

    void RefreshMenu()
    {
        gridMenu.DataSource = Db.Query(
            "SELECT MaSanPham AS [Mã], TenSanPham AS [Tên], TenDanhMuc AS [Danh mục], GiaSizeM AS [Giá M], GiaSizeL AS [Giá L] " +
            "FROM vw_ThucDon WHERE LoaiDanhMuc = 'DoUong' AND TrangThaiBan = 'ConHang' ORDER BY ThuTuHienThi, TenSanPham");
    }

    void CreateInvoice()
    {
        string kind = SelS(cboKind);
        var outId = new SqlParameter("@MaHoaDon", SqlDbType.Char, 8) { Direction = ParameterDirection.Output };
        Db.Exec("dbo.sp_TaoHoaDon",
            Db.P("@MaNhanVien", StaffId),
            Db.P("@MaKhachHang", Sel(cboCustomer)),
            Db.P("@MaBan", kind == "TaiQuan" ? Sel(cboTable) : null),
            Db.P("@HinhThucPhucVu", kind),
            Db.P("@PhuongThucTT", SelS(cboPay)),
            outId);
        currentInvoice = ((string)outId.Value).Trim();
        lblInvoice.Text = currentInvoice;
        RefreshCart();
    }

    bool NeedInvoice()
    {
        if (currentInvoice != null) return true;
        MessageBox.Show("Hãy tạo đơn mới trước.", "TH Coffee");
        return false;
    }

    void AddItem()
    {
        if (!NeedInvoice()) return;
        if (gridMenu.CurrentRow == null) { MessageBox.Show("Hãy chọn một đồ uống ở thực đơn."); return; }
        int maSp = Convert.ToInt32(gridMenu.CurrentRow.Cells["Mã"].Value);
        Db.Exec("dbo.sp_ThemMonVaoHoaDon",
            Db.P("@MaHoaDon", currentInvoice),
            Db.P("@MaSanPham", maSp),
            Db.P("@KichCo", SelS(cboSize)),
            Db.P("@MucDuong", SelS(cboSugar)),
            Db.P("@MucDa", SelS(cboIce)),
            Db.P("@SoLuong", (byte)numQty.Value),
            Db.P("@GhiChu", string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()),
            Db.P("@Topping1", Sel(cboTop1)),
            Db.P("@Topping2", Sel(cboTop2)),
            Db.P("@Topping3", Sel(cboTop3)));
        txtNote.Clear();
        numQty.Value = 1;
        RefreshCart();
    }

    void RefreshCart()
    {
        if (currentInvoice == null) { gridCart.DataSource = null; lblTotal.Text = "Thành tiền: 0đ"; return; }
        gridCart.DataSource = Db.Query(
            "SELECT TenSanPham AS [Món], KichCo AS [Size], MucDuong AS [Đường], MucDa AS [Đá], Topping, " +
            "SoLuong AS [SL], ThanhTienDong AS [Thành tiền] FROM vw_ChiTietHoaDon WHERE MaHoaDon = @m ORDER BY MaChiTietHD",
            Db.P("@m", currentInvoice));
        var t = Db.Query("SELECT ThanhTien, TienGiamGia FROM HOA_DON WHERE MaHoaDon = @m", Db.P("@m", currentInvoice));
        if (t.Rows.Count > 0)
            lblTotal.Text = $"Thành tiền: {Convert.ToDecimal(t.Rows[0]["ThanhTien"]):N0}đ   (giảm {Convert.ToDecimal(t.Rows[0]["TienGiamGia"]):N0}đ)";
    }

    void ApplyVoucher()
    {
        if (!NeedInvoice()) return;
        if (string.IsNullOrWhiteSpace(txtVoucher.Text)) return;
        Db.Exec("dbo.sp_ApDungKhuyenMai", Db.P("@MaHoaDon", currentInvoice), Db.P("@MaVoucher", txtVoucher.Text.Trim()));
        RefreshCart();
    }

    void PayInvoice()
    {
        if (!NeedInvoice()) return;
        if (gridCart.Rows.Count == 0) { MessageBox.Show("Đơn chưa có món nào."); return; }
        Db.Exec("dbo.sp_ThanhToan", Db.P("@MaHoaDon", currentInvoice), Db.P("@PhuongThucTT", SelS(cboPay)));
        MessageBox.Show($"Đã thanh toán đơn {currentInvoice}. Đơn đã chuyển sang pha chế.", "TH Coffee");
        currentInvoice = null;
        lblInvoice.Text = "(chưa có đơn)";
        txtVoucher.Clear();
        RefreshCart();
    }

    void CancelInvoice()
    {
        if (!NeedInvoice()) return;
        var reason = Prompt("Hủy đơn", "Lý do hủy đơn (bắt buộc):");
        if (reason == null) return;
        Db.Exec("dbo.sp_HuyDon",
            Db.P("@MaHoaDon", currentInvoice),
            Db.P("@MaNguoiThucHien", StaffId),
            Db.P("@LyDo", reason));
        MessageBox.Show($"Đã hủy đơn {currentInvoice}.", "TH Coffee");
        currentInvoice = null;
        lblInvoice.Text = "(chưa có đơn)";
        RefreshCart();
    }

    // =============================================================== TAB 2: PHA CHẾ
    Control BuildKitchen()
    {
        var p = new Panel { Dock = DockStyle.Fill };
        gridKitchen = Grid();
        p.Controls.Add(gridKitchen);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        var btnRefresh = new Button { Text = "Làm mới", Width = 100 };
        var btnNext = new Button { Text = "Chuyển sang bước tiếp theo", Width = 220 };
        btnRefresh.Click += (_, _) => Safe(RefreshKitchen);
        btnNext.Click += (_, _) => Safe(AdvanceOrder);
        bar.Controls.Add(btnRefresh);
        bar.Controls.Add(btnNext);
        bar.Controls.Add(new Label { Text = "Chờ pha chế → Đang pha → Đã pha xong → Đã giao khách", AutoSize = true, Padding = new Padding(10, 8, 0, 0) });
        p.Controls.Add(bar);
        return p;
    }

    void RefreshKitchen()
    {
        gridKitchen.DataSource = Db.Query(
            "SELECT h.MaHoaDon AS [Mã đơn], h.SoThuTuCho AS [STT], h.TrangThaiDon AS [Trạng thái], b.TenBan AS [Bàn], " +
            "d.TenSanPham AS [Món], d.KichCo AS [Size], d.MucDuong AS [Đường], d.MucDa AS [Đá], d.Topping AS [Topping], " +
            "d.GhiChuPhaChe AS [Ghi chú], d.SoLuong AS [SL] " +
            "FROM HOA_DON h JOIN vw_ChiTietHoaDon d ON d.MaHoaDon = h.MaHoaDon " +
            "LEFT JOIN BAN_PHUC_VU b ON b.MaBan = h.MaBan " +
            "WHERE h.TrangThaiDon IN ('ChoPhaChe','DangPhaChe','DaPhaXong') ORDER BY h.ThoiGianTao, h.MaHoaDon");
    }

    void AdvanceOrder()
    {
        var row = gridKitchen.CurrentRow;
        if (row == null) return;
        string id = ((string)row.Cells["Mã đơn"].Value).Trim();
        string next = (string)row.Cells["Trạng thái"].Value switch
        {
            "ChoPhaChe" => "DangPhaChe",
            "DangPhaChe" => "DaPhaXong",
            "DaPhaXong" => "DaGiaoKhach",
            _ => throw new InvalidOperationException("Đơn này không thể chuyển tiếp."),
        };
        Db.Exec("dbo.sp_CapNhatTrangThaiDon", Db.P("@MaHoaDon", id), Db.P("@TrangThaiMoi", next));
        RefreshKitchen();
    }

    // =============================================================== TAB 4: BÁO CÁO
    Control BuildReport()
    {
        var p = new Panel { Dock = DockStyle.Fill };

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 280 };
        gridRevDay = Grid();
        gridRevPay = Grid();
        split.Panel1.Controls.Add(gridRevDay);
        split.Panel2.Controls.Add(gridRevPay);
        p.Controls.Add(split);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 130, Value = DateTime.Today.AddDays(-30) };
        dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 130, Value = DateTime.Today };
        var btn = new Button { Text = "Xem báo cáo", Width = 130 };
        btn.Click += (_, _) => Safe(LoadReport);
        bar.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        bar.Controls.Add(dtpFrom);
        bar.Controls.Add(new Label { Text = "đến ngày:", AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
        bar.Controls.Add(dtpTo);
        bar.Controls.Add(btn);
        p.Controls.Add(bar);
        return p;
    }

    void LoadReport()
    {
        var ds = Db.ProcToDataSet("dbo.sp_BaoCaoDoanhThu",
            new SqlParameter("@TuNgay", SqlDbType.Date) { Value = dtpFrom.Value.Date },
            new SqlParameter("@DenNgay", SqlDbType.Date) { Value = dtpTo.Value.Date });
        gridRevDay.DataSource = ds.Tables.Count > 0 ? ds.Tables[0] : null;
        gridRevPay.DataSource = ds.Tables.Count > 1 ? ds.Tables[1] : null;
    }
}
