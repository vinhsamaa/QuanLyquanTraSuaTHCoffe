using System.Data;
using Microsoft.Data.SqlClient;

namespace THCoffeeApp;

/// <summary>Tab Kho gồm 4 form: Nguyên liệu, Nhà cung cấp, Nhập kho (master-detail), Xuất kho.</summary>
public class StockTab : UserControl
{
    readonly Func<int> staffId;
    readonly TabControl inner = new() { Dock = DockStyle.Fill };

    // Nguyên liệu
    DataGridView gridIng = null!;
    TextBox txtIngName = null!, txtIngUnit = null!;
    NumericUpDown numIngMin = null!;

    // Nhà cung cấp
    DataGridView gridSup = null!;
    TextBox txtSupName = null!, txtSupPhone = null!, txtSupAddr = null!;

    // Nhập kho
    ComboBox cboInSup = null!, cboInIng = null!;
    NumericUpDown numInQty = null!, numInPrice = null!;
    DateTimePicker dtpInExp = null!;
    Label lblInCur = null!, lblInTotal = null!;
    DataGridView gridInDetail = null!, gridInHist = null!;
    int? curIn;

    // Xuất kho
    TextBox txtOutReason = null!;
    ComboBox cboOutIng = null!;
    NumericUpDown numOutQty = null!;
    Label lblOutCur = null!, lblOutTotal = null!;
    DataGridView gridOutDetail = null!, gridOutHist = null!;
    int? curOut;

    public StockTab(Func<int> staffId)
    {
        this.staffId = staffId;
        Dock = DockStyle.Fill;
        inner.TabPages.Add(new TabPage("Nguyên liệu") { Controls = { BuildIngredients() } });
        inner.TabPages.Add(new TabPage("Nhà cung cấp") { Controls = { BuildSuppliers() } });
        inner.TabPages.Add(new TabPage("Nhập kho") { Controls = { BuildImport() } });
        inner.TabPages.Add(new TabPage("Xuất kho") { Controls = { BuildExport() } });
        Controls.Add(inner);
        inner.SelectedIndexChanged += (_, _) => MainForm.Safe(Reload);
    }

    // ------------------------------------------------------------ tiện ích
    static void Add(FlowLayoutPanel bar, string label, Control c)
    {
        bar.Controls.Add(new Label { Text = label, AutoSize = true, Padding = new Padding(8, 6, 0, 0) });
        bar.Controls.Add(c);
    }

    static Label Header(string text) => new()
    {
        Text = text, Dock = DockStyle.Top, Height = 28,
        Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold), Padding = new Padding(4, 6, 0, 0),
    };

    static string? NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    /// <summary>Nạp lại combo nhưng giữ nguyên mục đang chọn.</summary>
    static void Refill(ComboBox c, string sql, string text, string val)
    {
        var old = (c.SelectedItem as Item)?.Value;
        MainForm.FillFromSql(c, sql, text, val);
        if (old == null) return;
        for (int i = 0; i < c.Items.Count; i++)
            if (Equals(((Item)c.Items[i]!).Value, old)) { c.SelectedIndex = i; break; }
    }

    static int? CurrentId(DataGridView g, string col) =>
        g.CurrentRow == null ? null : Convert.ToInt32(g.CurrentRow.Cells[col].Value);

    public void Reload()
    {
        LoadIngredients();
        LoadSuppliers();
        Refill(cboInSup, "SELECT MaNCC, TenNCC FROM NHA_CUNG_CAP ORDER BY TenNCC", "TenNCC", "MaNCC");
        Refill(cboInIng,
            "SELECT MaNguyenLieu, TenNguyenLieu + N' (' + DonViTinh + N')' AS Ten FROM NGUYEN_LIEU ORDER BY TenNguyenLieu",
            "Ten", "MaNguyenLieu");
        Refill(cboOutIng,
            "SELECT MaNguyenLieu, TenNguyenLieu + N' (tồn ' + CAST(SoLuongTon AS NVARCHAR(20)) + N' ' + DonViTinh + N')' AS Ten " +
            "FROM NGUYEN_LIEU ORDER BY TenNguyenLieu", "Ten", "MaNguyenLieu");
        LoadInHistory();
        LoadOutHistory();
    }

    // ============================================================ 1. NGUYÊN LIỆU
    Control BuildIngredients()
    {
        var p = new Panel { Dock = DockStyle.Fill };
        gridIng = MainForm.Grid();
        p.Controls.Add(gridIng);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(6), WrapContents = true };
        txtIngName = new TextBox { Width = 230 };
        txtIngUnit = new TextBox { Width = 70 };
        numIngMin = new NumericUpDown { Minimum = 0, Maximum = 1_000_000, DecimalPlaces = 2, Width = 110 };
        var btnAdd = new Button { Text = "Thêm mới", Width = 100, Height = 30 };
        var btnSave = new Button { Text = "Lưu thay đổi", Width = 120, Height = 30 };
        var btnDel = new Button { Text = "Xóa", Width = 80, Height = 30 };
        Add(bar, "Tên nguyên liệu:", txtIngName);
        Add(bar, "Đơn vị tính:", txtIngUnit);
        Add(bar, "Mức tồn tối thiểu:", numIngMin);
        bar.Controls.AddRange(new Control[] { btnAdd, btnSave, btnDel });
        p.Controls.Add(bar);
        p.Controls.Add(Header("Nguyên liệu (dòng đỏ là sắp hết). Số lượng tồn chỉ thay đổi qua phiếu nhập / xuất."));

        gridIng.SelectionChanged += (_, _) =>
        {
            var r = gridIng.CurrentRow;
            if (r == null) return;
            txtIngName.Text = Convert.ToString(r.Cells["Nguyên liệu"].Value);
            txtIngUnit.Text = Convert.ToString(r.Cells["ĐVT"].Value);
            numIngMin.Value = Convert.ToDecimal(r.Cells["Tối thiểu"].Value);
        };
        btnAdd.Click += (_, _) => MainForm.Safe(AddIngredient);
        btnSave.Click += (_, _) => MainForm.Safe(SaveIngredient);
        btnDel.Click += (_, _) => MainForm.Safe(DeleteIngredient);
        return p;
    }

    void LoadIngredients()
    {
        gridIng.DataSource = Db.Query(
            "SELECT MaNguyenLieu AS [Mã], TenNguyenLieu AS [Nguyên liệu], DonViTinh AS [ĐVT], SoLuongTon AS [Tồn], " +
            "MucTonToiThieu AS [Tối thiểu], TinhTrang AS [Tình trạng] FROM vw_TonKho ORDER BY MaNguyenLieu");
        foreach (DataGridViewRow r in gridIng.Rows)
            if ((r.Cells["Tình trạng"].Value as string) == "Sắp hết")
                r.DefaultCellStyle.BackColor = Color.MistyRose;
    }

    bool IngredientInputOk()
    {
        if (txtIngName.Text.Trim() != "" && txtIngUnit.Text.Trim() != "") return true;
        MessageBox.Show("Hãy nhập tên nguyên liệu và đơn vị tính.");
        return false;
    }

    void AddIngredient()
    {
        if (!IngredientInputOk()) return;
        Db.NonQuery(
            "INSERT INTO NGUYEN_LIEU (MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon, MucTonToiThieu) " +
            "SELECT ISNULL(MAX(MaNguyenLieu), 0) + 1, @t, @u, 0, @m FROM NGUYEN_LIEU WITH (UPDLOCK, HOLDLOCK)",
            Db.P("@t", txtIngName.Text.Trim()), Db.P("@u", txtIngUnit.Text.Trim()), Db.P("@m", numIngMin.Value));
        Reload();
    }

    void SaveIngredient()
    {
        var id = CurrentId(gridIng, "Mã");
        if (id == null || !IngredientInputOk()) return;
        Db.NonQuery(
            "UPDATE NGUYEN_LIEU SET TenNguyenLieu = @t, DonViTinh = @u, MucTonToiThieu = @m WHERE MaNguyenLieu = @id",
            Db.P("@t", txtIngName.Text.Trim()), Db.P("@u", txtIngUnit.Text.Trim()),
            Db.P("@m", numIngMin.Value), Db.P("@id", id));
        Reload();
    }

    void DeleteIngredient()
    {
        var id = CurrentId(gridIng, "Mã");
        if (id == null) return;
        if (MessageBox.Show("Xóa nguyên liệu đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { Db.NonQuery("DELETE FROM NGUYEN_LIEU WHERE MaNguyenLieu = @id", Db.P("@id", id)); }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show("Nguyên liệu đã được dùng trong công thức hoặc phiếu nhập / xuất nên không xóa được.");
            return;
        }
        Reload();
    }

    // ============================================================ 2. NHÀ CUNG CẤP
    Control BuildSuppliers()
    {
        var p = new Panel { Dock = DockStyle.Fill };
        gridSup = MainForm.Grid();
        p.Controls.Add(gridSup);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(6), WrapContents = true };
        txtSupName = new TextBox { Width = 230 };
        txtSupPhone = new TextBox { Width = 130 };
        txtSupAddr = new TextBox { Width = 300 };
        var btnAdd = new Button { Text = "Thêm mới", Width = 100, Height = 30 };
        var btnSave = new Button { Text = "Lưu thay đổi", Width = 120, Height = 30 };
        var btnDel = new Button { Text = "Xóa", Width = 80, Height = 30 };
        Add(bar, "Tên nhà cung cấp:", txtSupName);
        Add(bar, "Điện thoại:", txtSupPhone);
        Add(bar, "Địa chỉ:", txtSupAddr);
        bar.Controls.AddRange(new Control[] { btnAdd, btnSave, btnDel });
        p.Controls.Add(bar);
        p.Controls.Add(Header("Danh mục nhà cung cấp"));

        gridSup.SelectionChanged += (_, _) =>
        {
            var r = gridSup.CurrentRow;
            if (r == null) return;
            txtSupName.Text = Convert.ToString(r.Cells["Tên"].Value);
            txtSupPhone.Text = Convert.ToString(r.Cells["Điện thoại"].Value);
            txtSupAddr.Text = Convert.ToString(r.Cells["Địa chỉ"].Value);
        };
        btnAdd.Click += (_, _) => MainForm.Safe(AddSupplier);
        btnSave.Click += (_, _) => MainForm.Safe(SaveSupplier);
        btnDel.Click += (_, _) => MainForm.Safe(DeleteSupplier);
        return p;
    }

    void LoadSuppliers()
    {
        gridSup.DataSource = Db.Query(
            "SELECT MaNCC AS [Mã], TenNCC AS [Tên], SoDienThoai AS [Điện thoại], DiaChi AS [Địa chỉ] FROM NHA_CUNG_CAP ORDER BY MaNCC");
    }

    bool SupplierInputOk()
    {
        if (txtSupName.Text.Trim() != "") return true;
        MessageBox.Show("Hãy nhập tên nhà cung cấp.");
        return false;
    }

    void AddSupplier()
    {
        if (!SupplierInputOk()) return;
        Db.NonQuery(
            "INSERT INTO NHA_CUNG_CAP (MaNCC, TenNCC, SoDienThoai, DiaChi) " +
            "SELECT ISNULL(MAX(MaNCC), 0) + 1, @t, @s, @d FROM NHA_CUNG_CAP WITH (UPDLOCK, HOLDLOCK)",
            Db.P("@t", txtSupName.Text.Trim()), Db.P("@s", NullIfEmpty(txtSupPhone.Text)), Db.P("@d", NullIfEmpty(txtSupAddr.Text)));
        Reload();
    }

    void SaveSupplier()
    {
        var id = CurrentId(gridSup, "Mã");
        if (id == null || !SupplierInputOk()) return;
        Db.NonQuery(
            "UPDATE NHA_CUNG_CAP SET TenNCC = @t, SoDienThoai = @s, DiaChi = @d WHERE MaNCC = @id",
            Db.P("@t", txtSupName.Text.Trim()), Db.P("@s", NullIfEmpty(txtSupPhone.Text)),
            Db.P("@d", NullIfEmpty(txtSupAddr.Text)), Db.P("@id", id));
        Reload();
    }

    void DeleteSupplier()
    {
        var id = CurrentId(gridSup, "Mã");
        if (id == null) return;
        if (MessageBox.Show("Xóa nhà cung cấp đang chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { Db.NonQuery("DELETE FROM NHA_CUNG_CAP WHERE MaNCC = @id", Db.P("@id", id)); }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show("Nhà cung cấp đã có phiếu nhập nên không xóa được.");
            return;
        }
        Reload();
    }

    // ============================================================ 3. NHẬP KHO (master-detail)
    Control BuildImport()
    {
        var p = new Panel { Dock = DockStyle.Fill };

        // dưới: chi tiết phiếu đang lập + lịch sử phiếu
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 230 };
        gridInDetail = MainForm.Grid();
        gridInHist = MainForm.Grid();
        lblInTotal = new Label { Dock = DockStyle.Bottom, Height = 28, Text = "Chưa có phiếu", Font = new Font(Font, FontStyle.Bold), Padding = new Padding(4, 6, 0, 0) };
        split.Panel1.Controls.Add(gridInDetail);
        split.Panel1.Controls.Add(lblInTotal);
        split.Panel2.Controls.Add(gridInHist);
        split.Panel2.Controls.Add(Header("Lịch sử phiếu nhập (bấm vào một phiếu để xem chi tiết)"));
        p.Controls.Add(split);

        // trên: đầu phiếu + nhập dòng
        var head = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 104, Padding = new Padding(6), WrapContents = true };
        cboInSup = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        var btnNew = new Button { Text = "Tạo phiếu nhập mới", Width = 170, Height = 30 };
        lblInCur = new Label { Text = "(chưa có phiếu)", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Padding = new Padding(8, 6, 0, 0) };
        cboInIng = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        numInQty = new NumericUpDown { Minimum = 0, Maximum = 1_000_000, DecimalPlaces = 2, Width = 110 };
        numInPrice = new NumericUpDown { Minimum = 0, Maximum = 100_000_000, DecimalPlaces = 0, Width = 120 };
        dtpInExp = new DateTimePicker { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 140 };
        var btnLine = new Button { Text = "Thêm dòng vào phiếu", Width = 170, Height = 30 };
        Add(head, "Nhà cung cấp:", cboInSup);
        head.Controls.Add(btnNew);
        head.Controls.Add(lblInCur);
        head.SetFlowBreak(lblInCur, true);
        Add(head, "Nguyên liệu:", cboInIng);
        Add(head, "Số lượng:", numInQty);
        Add(head, "Đơn giá nhập:", numInPrice);
        Add(head, "Hạn dùng:", dtpInExp);
        head.Controls.Add(btnLine);
        p.Controls.Add(head);

        btnNew.Click += (_, _) => MainForm.Safe(CreateImport);
        btnLine.Click += (_, _) => MainForm.Safe(AddImportLine);
        gridInHist.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            MainForm.Safe(() => LoadInDetail(Convert.ToInt32(gridInHist.Rows[e.RowIndex].Cells["Mã phiếu"].Value)));
        };
        return p;
    }

    void CreateImport()
    {
        var o = new SqlParameter("@MaPhieuNhap", SqlDbType.Int) { Direction = ParameterDirection.Output };
        Db.Exec("dbo.sp_TaoPhieuNhap", Db.P("@MaNCC", MainForm.Sel(cboInSup)), Db.P("@MaNhanVien", staffId()), o);
        curIn = (int)o.Value;
        lblInCur.Text = $"Đang lập phiếu nhập số {curIn}";
        LoadInDetail(curIn);
        LoadInHistory();
    }

    void AddImportLine()
    {
        if (curIn == null) { MessageBox.Show("Hãy tạo phiếu nhập mới trước."); return; }
        if (numInQty.Value <= 0) { MessageBox.Show("Số lượng phải lớn hơn 0."); return; }
        Db.Exec("dbo.sp_ThemChiTietPhieuNhap",
            Db.P("@MaPhieuNhap", curIn),
            Db.P("@MaNguyenLieu", MainForm.Sel(cboInIng)),
            Db.P("@SoLuong", numInQty.Value),
            Db.P("@DonGiaNhap", numInPrice.Value),
            Db.P("@HanSuDung", dtpInExp.Checked ? dtpInExp.Value.Date : null));
        numInQty.Value = 0;
        LoadInDetail(curIn);
        LoadInHistory();
        LoadIngredients();   // tồn kho đã được cộng
    }

    void LoadInDetail(int? ma)
    {
        if (ma == null) { gridInDetail.DataSource = null; lblInTotal.Text = "Chưa có phiếu"; return; }
        gridInDetail.DataSource = Db.Query(
            "SELECT nl.TenNguyenLieu AS [Nguyên liệu], nl.DonViTinh AS [ĐVT], ct.SoLuong AS [Số lượng], " +
            "ct.DonGiaNhap AS [Đơn giá], ct.SoLuong * ct.DonGiaNhap AS [Thành tiền], ct.HanSuDung AS [Hạn dùng] " +
            "FROM CHI_TIET_PHIEU_NHAP ct JOIN NGUYEN_LIEU nl ON nl.MaNguyenLieu = ct.MaNguyenLieu " +
            "WHERE ct.MaPhieuNhap = @m", Db.P("@m", ma));
        var t = Db.Scalar("SELECT ISNULL(SUM(SoLuong * DonGiaNhap), 0) FROM CHI_TIET_PHIEU_NHAP WHERE MaPhieuNhap = @m", Db.P("@m", ma));
        lblInTotal.Text = $"Phiếu nhập {ma} - tổng tiền: {Convert.ToDecimal(t):N0}đ";
    }

    void LoadInHistory()
    {
        gridInHist.DataSource = Db.Query(
            "SELECT MaPhieuNhap AS [Mã phiếu], NgayNhap AS [Ngày nhập], TenNCC AS [Nhà cung cấp], " +
            "NhanVienNhap AS [Nhân viên], TongTien AS [Tổng tiền] FROM vw_PhieuNhap ORDER BY MaPhieuNhap DESC");
    }

    // ============================================================ 4. XUẤT KHO (giống form nhập)
    Control BuildExport()
    {
        var p = new Panel { Dock = DockStyle.Fill };

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 230 };
        gridOutDetail = MainForm.Grid();
        gridOutHist = MainForm.Grid();
        lblOutTotal = new Label { Dock = DockStyle.Bottom, Height = 28, Text = "Chưa có phiếu", Font = new Font(Font, FontStyle.Bold), Padding = new Padding(4, 6, 0, 0) };
        split.Panel1.Controls.Add(gridOutDetail);
        split.Panel1.Controls.Add(lblOutTotal);
        split.Panel2.Controls.Add(gridOutHist);
        split.Panel2.Controls.Add(Header("Lịch sử phiếu xuất (bấm vào một phiếu để xem chi tiết)"));
        p.Controls.Add(split);

        var head = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 104, Padding = new Padding(6), WrapContents = true };
        txtOutReason = new TextBox { Width = 300 };
        var btnNew = new Button { Text = "Tạo phiếu xuất mới", Width = 170, Height = 30 };
        lblOutCur = new Label { Text = "(chưa có phiếu)", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Padding = new Padding(8, 6, 0, 0) };
        cboOutIng = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
        numOutQty = new NumericUpDown { Minimum = 0, Maximum = 1_000_000, DecimalPlaces = 2, Width = 110 };
        var btnLine = new Button { Text = "Thêm dòng vào phiếu", Width = 170, Height = 30 };
        Add(head, "Lý do xuất:", txtOutReason);
        head.Controls.Add(btnNew);
        head.Controls.Add(lblOutCur);
        head.SetFlowBreak(lblOutCur, true);
        Add(head, "Nguyên liệu:", cboOutIng);
        Add(head, "Số lượng xuất:", numOutQty);
        head.Controls.Add(btnLine);
        p.Controls.Add(head);

        btnNew.Click += (_, _) => MainForm.Safe(CreateExport);
        btnLine.Click += (_, _) => MainForm.Safe(AddExportLine);
        gridOutHist.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            MainForm.Safe(() => LoadOutDetail(Convert.ToInt32(gridOutHist.Rows[e.RowIndex].Cells["Mã phiếu"].Value)));
        };
        return p;
    }

    void CreateExport()
    {
        if (string.IsNullOrWhiteSpace(txtOutReason.Text)) { MessageBox.Show("Hãy nhập lý do xuất kho."); return; }
        var o = new SqlParameter("@MaPhieuXuat", SqlDbType.Int) { Direction = ParameterDirection.Output };
        Db.Exec("dbo.sp_TaoPhieuXuat", Db.P("@MaNhanVien", staffId()), Db.P("@LyDo", txtOutReason.Text.Trim()), o);
        curOut = (int)o.Value;
        lblOutCur.Text = $"Đang lập phiếu xuất số {curOut}";
        LoadOutDetail(curOut);
        LoadOutHistory();
    }

    void AddExportLine()
    {
        if (curOut == null) { MessageBox.Show("Hãy tạo phiếu xuất mới trước."); return; }
        if (numOutQty.Value <= 0) { MessageBox.Show("Số lượng phải lớn hơn 0."); return; }
        Db.Exec("dbo.sp_ThemChiTietPhieuXuat",
            Db.P("@MaPhieuXuat", curOut),
            Db.P("@MaNguyenLieu", MainForm.Sel(cboOutIng)),
            Db.P("@SoLuong", numOutQty.Value));
        numOutQty.Value = 0;
        LoadOutDetail(curOut);
        LoadIngredients();   // tồn kho đã bị trừ
        Refill(cboOutIng,
            "SELECT MaNguyenLieu, TenNguyenLieu + N' (tồn ' + CAST(SoLuongTon AS NVARCHAR(20)) + N' ' + DonViTinh + N')' AS Ten " +
            "FROM NGUYEN_LIEU ORDER BY TenNguyenLieu", "Ten", "MaNguyenLieu");
    }

    void LoadOutDetail(int? ma)
    {
        if (ma == null) { gridOutDetail.DataSource = null; lblOutTotal.Text = "Chưa có phiếu"; return; }
        gridOutDetail.DataSource = Db.Query(
            "SELECT nl.TenNguyenLieu AS [Nguyên liệu], nl.DonViTinh AS [ĐVT], ct.SoLuong AS [Số lượng xuất] " +
            "FROM CHI_TIET_PHIEU_XUAT ct JOIN NGUYEN_LIEU nl ON nl.MaNguyenLieu = ct.MaNguyenLieu " +
            "WHERE ct.MaPhieuXuat = @m", Db.P("@m", ma));
        lblOutTotal.Text = $"Phiếu xuất {ma} - {gridOutDetail.Rows.Count} dòng";
    }

    void LoadOutHistory()
    {
        gridOutHist.DataSource = Db.Query(
            "SELECT px.MaPhieuXuat AS [Mã phiếu], px.NgayXuat AS [Ngày xuất], nd.HoTen AS [Nhân viên], px.LyDo AS [Lý do] " +
            "FROM PHIEU_XUAT px JOIN NGUOI_DUNG nd ON nd.MaNguoiDung = px.MaNhanVien ORDER BY px.MaPhieuXuat DESC");
    }
}
