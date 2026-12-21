namespace THCoffee.BanHang;

partial class FrmBanHang
{
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel goc;
    private FlowLayoutPanel thanhTren;
    private TableLayoutPanel noiDung;
    private TableLayoutPanel cotTrai;
    private GroupBox nhomTuyChon;
    private FlowLayoutPanel luoiTuyChon;
    private TableLayoutPanel cotPhai;
    private FlowLayoutPanel hangMa;
    private TableLayoutPanel tongTien;
    private TableLayoutPanel cụmNut;

    private Label lblNhanVien, lblHinhThuc, lblBan, lblSdt, lblDuong, lblDa, lblSoLuong, lblGhiChu, lblTopping;
    private Label lblMaGiamGia, lblThanhToan, lblTamTinhText, lblGiamText, lblThanhTienText;

    private ComboBox cboNhanVien, cboHinhThuc, cboBan, cboDanhMuc, cboDuong, cboDa, cboPTTT;
    private TextBox txtSdt, txtGhiChu, txtVoucher;
    private Button btnTim, btnThem, btnVoucher, btnThanhToan, btnXoaMon, btnHuyDon;
    private Label lblKhach, lblMaDon, lblTamTinh, lblGiam, lblThanhTien;
    private RadioButton rbM, rbL;
    private NumericUpDown nudSoLuong;
    private CheckedListBox clbTopping;
    private DataGridView dgvDoUong, dgvGioHang;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        goc = new TableLayoutPanel();
        thanhTren = new FlowLayoutPanel();
        lblNhanVien = new Label();
        cboNhanVien = new ComboBox();
        lblHinhThuc = new Label();
        cboHinhThuc = new ComboBox();
        lblBan = new Label();
        cboBan = new ComboBox();
        lblSdt = new Label();
        txtSdt = new TextBox();
        btnTim = new Button();
        lblKhach = new Label();
        noiDung = new TableLayoutPanel();
        cotTrai = new TableLayoutPanel();
        cboDanhMuc = new ComboBox();
        dgvDoUong = new DataGridView();
        nhomTuyChon = new GroupBox();
        luoiTuyChon = new FlowLayoutPanel();
        rbM = new RadioButton();
        rbL = new RadioButton();
        lblDuong = new Label();
        cboDuong = new ComboBox();
        lblDa = new Label();
        cboDa = new ComboBox();
        lblSoLuong = new Label();
        nudSoLuong = new NumericUpDown();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        lblTopping = new Label();
        clbTopping = new CheckedListBox();
        btnThem = new Button();
        cotPhai = new TableLayoutPanel();
        lblMaDon = new Label();
        dgvGioHang = new DataGridView();
        hangMa = new FlowLayoutPanel();
        lblMaGiamGia = new Label();
        txtVoucher = new TextBox();
        btnVoucher = new Button();
        lblThanhToan = new Label();
        cboPTTT = new ComboBox();
        tongTien = new TableLayoutPanel();
        lblTamTinhText = new Label();
        lblTamTinh = new Label();
        lblGiamText = new Label();
        lblGiam = new Label();
        lblThanhTienText = new Label();
        lblThanhTien = new Label();
        cụmNut = new TableLayoutPanel();
        btnThanhToan = new Button();
        btnXoaMon = new Button();
        btnHuyDon = new Button();
        goc.SuspendLayout();
        thanhTren.SuspendLayout();
        noiDung.SuspendLayout();
        cotTrai.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDoUong).BeginInit();
        nhomTuyChon.SuspendLayout();
        luoiTuyChon.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
        cotPhai.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
        hangMa.SuspendLayout();
        tongTien.SuspendLayout();
        cụmNut.SuspendLayout();
        SuspendLayout();
        // 
        // goc
        // 
        goc.ColumnCount = 1;
        goc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        goc.Controls.Add(thanhTren, 0, 0);
        goc.Controls.Add(noiDung, 0, 1);
        goc.Dock = DockStyle.Fill;
        goc.Location = new Point(0, 0);
        goc.Name = "goc";
        goc.RowCount = 2;
        goc.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        goc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        goc.Size = new Size(1250, 760);
        goc.TabIndex = 0;
        // 
        // thanhTren
        // 
        thanhTren.Controls.Add(lblNhanVien);
        thanhTren.Controls.Add(cboNhanVien);
        thanhTren.Controls.Add(lblHinhThuc);
        thanhTren.Controls.Add(cboHinhThuc);
        thanhTren.Controls.Add(lblBan);
        thanhTren.Controls.Add(cboBan);
        thanhTren.Controls.Add(lblSdt);
        thanhTren.Controls.Add(txtSdt);
        thanhTren.Controls.Add(btnTim);
        thanhTren.Controls.Add(lblKhach);
        thanhTren.Dock = DockStyle.Fill;
        thanhTren.Location = new Point(3, 3);
        thanhTren.Name = "thanhTren";
        thanhTren.Padding = new Padding(6, 4, 6, 4);
        thanhTren.Size = new Size(1244, 46);
        thanhTren.TabIndex = 0;
        thanhTren.WrapContents = false;
        // 
        // lblNhanVien
        // 
        lblNhanVien.Location = new Point(9, 4);
        lblNhanVien.Name = "lblNhanVien";
        lblNhanVien.Size = new Size(100, 23);
        lblNhanVien.TabIndex = 0;
        // 
        // cboNhanVien
        // 
        cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNhanVien.Location = new Point(115, 7);
        cboNhanVien.Name = "cboNhanVien";
        cboNhanVien.Size = new Size(230, 31);
        cboNhanVien.TabIndex = 1;
        // 
        // lblHinhThuc
        // 
        lblHinhThuc.Location = new Point(351, 4);
        lblHinhThuc.Name = "lblHinhThuc";
        lblHinhThuc.Size = new Size(100, 23);
        lblHinhThuc.TabIndex = 2;
        // 
        // cboHinhThuc
        // 
        cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHinhThuc.Location = new Point(457, 7);
        cboHinhThuc.Name = "cboHinhThuc";
        cboHinhThuc.Size = new Size(110, 31);
        cboHinhThuc.TabIndex = 3;
        // 
        // lblBan
        // 
        lblBan.Location = new Point(573, 4);
        lblBan.Name = "lblBan";
        lblBan.Size = new Size(100, 23);
        lblBan.TabIndex = 4;
        // 
        // cboBan
        // 
        cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBan.Location = new Point(679, 7);
        cboBan.Name = "cboBan";
        cboBan.Size = new Size(160, 31);
        cboBan.TabIndex = 5;
        // 
        // lblSdt
        // 
        lblSdt.Location = new Point(845, 4);
        lblSdt.Name = "lblSdt";
        lblSdt.Size = new Size(100, 23);
        lblSdt.TabIndex = 6;
        // 
        // txtSdt
        // 
        txtSdt.Location = new Point(951, 7);
        txtSdt.Name = "txtSdt";
        txtSdt.Size = new Size(120, 30);
        txtSdt.TabIndex = 7;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.Location = new Point(1077, 7);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(98, 33);
        btnTim.TabIndex = 8;
        btnTim.Text = "Tìm khách";
        // 
        // lblKhach
        // 
        lblKhach.AutoSize = true;
        lblKhach.ForeColor = Color.DarkGreen;
        lblKhach.Location = new Point(1186, 13);
        lblKhach.Margin = new Padding(8, 9, 0, 0);
        lblKhach.Name = "lblKhach";
        lblKhach.Size = new Size(0, 23);
        lblKhach.TabIndex = 9;
        // 
        // noiDung
        // 
        noiDung.ColumnCount = 2;
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        noiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        noiDung.Controls.Add(cotTrai, 0, 0);
        noiDung.Controls.Add(cotPhai, 1, 0);
        noiDung.Dock = DockStyle.Fill;
        noiDung.Location = new Point(3, 55);
        noiDung.Name = "noiDung";
        noiDung.RowCount = 1;
        noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        noiDung.Size = new Size(1244, 702);
        noiDung.TabIndex = 1;
        // 
        // cotTrai
        // 
        cotTrai.ColumnCount = 1;
        cotTrai.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        cotTrai.Controls.Add(cboDanhMuc, 0, 0);
        cotTrai.Controls.Add(dgvDoUong, 0, 1);
        cotTrai.Controls.Add(nhomTuyChon, 0, 2);
        cotTrai.Dock = DockStyle.Fill;
        cotTrai.Location = new Point(3, 3);
        cotTrai.Name = "cotTrai";
        cotTrai.Padding = new Padding(6);
        cotTrai.RowCount = 3;
        cotTrai.RowStyles.Add(new RowStyle());
        cotTrai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cotTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
        cotTrai.Size = new Size(703, 696);
        cotTrai.TabIndex = 0;
        // 
        // cboDanhMuc
        // 
        cboDanhMuc.Dock = DockStyle.Top;
        cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDanhMuc.Location = new Point(9, 9);
        cboDanhMuc.Name = "cboDanhMuc";
        cboDanhMuc.Size = new Size(685, 31);
        cboDanhMuc.TabIndex = 0;
        cboDanhMuc.SelectedIndexChanged += cboDanhMuc_SelectedIndexChanged;
        // 
        // dgvDoUong
        // 
        dgvDoUong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDoUong.ColumnHeadersHeight = 29;
        dgvDoUong.Location = new Point(9, 46);
        dgvDoUong.Name = "dgvDoUong";
        dgvDoUong.RowHeadersWidth = 51;
        dgvDoUong.Size = new Size(685, 159);
        dgvDoUong.TabIndex = 1;
        // 
        // nhomTuyChon
        // 
        nhomTuyChon.Controls.Add(luoiTuyChon);
        nhomTuyChon.Dock = DockStyle.Fill;
        nhomTuyChon.Location = new Point(9, 423);
        nhomTuyChon.Name = "nhomTuyChon";
        nhomTuyChon.Size = new Size(685, 264);
        nhomTuyChon.TabIndex = 2;
        nhomTuyChon.TabStop = false;
        nhomTuyChon.Text = "Tùy chọn món đang chọn";
        // 
        // luoiTuyChon
        // 
        luoiTuyChon.Controls.Add(rbM);
        luoiTuyChon.Controls.Add(rbL);
        luoiTuyChon.Controls.Add(lblDuong);
        luoiTuyChon.Controls.Add(cboDuong);
        luoiTuyChon.Controls.Add(lblDa);
        luoiTuyChon.Controls.Add(cboDa);
        luoiTuyChon.Controls.Add(lblSoLuong);
        luoiTuyChon.Controls.Add(nudSoLuong);
        luoiTuyChon.Controls.Add(lblGhiChu);
        luoiTuyChon.Controls.Add(txtGhiChu);
        luoiTuyChon.Controls.Add(lblTopping);
        luoiTuyChon.Controls.Add(clbTopping);
        luoiTuyChon.Controls.Add(btnThem);
        luoiTuyChon.Dock = DockStyle.Fill;
        luoiTuyChon.Location = new Point(3, 26);
        luoiTuyChon.Name = "luoiTuyChon";
        luoiTuyChon.Padding = new Padding(4);
        luoiTuyChon.Size = new Size(679, 235);
        luoiTuyChon.TabIndex = 0;
        // 
        // rbM
        // 
        rbM.AutoSize = true;
        rbM.Checked = true;
        rbM.Location = new Point(7, 7);
        rbM.Name = "rbM";
        rbM.Size = new Size(81, 27);
        rbM.TabIndex = 0;
        rbM.TabStop = true;
        rbM.Text = "Size M";
        // 
        // rbL
        // 
        rbL.AutoSize = true;
        rbL.Location = new Point(94, 7);
        rbL.Name = "rbL";
        rbL.Size = new Size(74, 27);
        rbL.TabIndex = 1;
        rbL.Text = "Size L";
        // 
        // lblDuong
        // 
        lblDuong.Location = new Point(174, 4);
        lblDuong.Name = "lblDuong";
        lblDuong.Size = new Size(100, 23);
        lblDuong.TabIndex = 2;
        // 
        // cboDuong
        // 
        cboDuong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDuong.Location = new Point(280, 7);
        cboDuong.Name = "cboDuong";
        cboDuong.Size = new Size(80, 31);
        cboDuong.TabIndex = 3;
        // 
        // lblDa
        // 
        lblDa.Location = new Point(366, 4);
        lblDa.Name = "lblDa";
        lblDa.Size = new Size(100, 23);
        lblDa.TabIndex = 4;
        // 
        // cboDa
        // 
        cboDa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDa.Location = new Point(472, 7);
        cboDa.Name = "cboDa";
        cboDa.Size = new Size(100, 31);
        cboDa.TabIndex = 5;
        // 
        // lblSoLuong
        // 
        lblSoLuong.Location = new Point(7, 41);
        lblSoLuong.Name = "lblSoLuong";
        lblSoLuong.Size = new Size(100, 23);
        lblSoLuong.TabIndex = 6;
        // 
        // nudSoLuong
        // 
        luoiTuyChon.SetFlowBreak(nudSoLuong, true);
        nudSoLuong.Location = new Point(113, 44);
        nudSoLuong.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoLuong.Name = "nudSoLuong";
        nudSoLuong.Size = new Size(60, 30);
        nudSoLuong.TabIndex = 7;
        nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblGhiChu
        // 
        lblGhiChu.Location = new Point(7, 77);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(100, 23);
        lblGhiChu.TabIndex = 8;
        // 
        // txtGhiChu
        // 
        luoiTuyChon.SetFlowBreak(txtGhiChu, true);
        txtGhiChu.Location = new Point(113, 80);
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(380, 30);
        txtGhiChu.TabIndex = 9;
        // 
        // lblTopping
        // 
        lblTopping.Location = new Point(7, 113);
        lblTopping.Name = "lblTopping";
        lblTopping.Size = new Size(100, 23);
        lblTopping.TabIndex = 10;
        // 
        // clbTopping
        // 
        clbTopping.CheckOnClick = true;
        luoiTuyChon.SetFlowBreak(clbTopping, true);
        clbTopping.Location = new Point(113, 116);
        clbTopping.Name = "clbTopping";
        clbTopping.Size = new Size(380, 79);
        clbTopping.TabIndex = 11;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.SeaGreen;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(7, 201);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(380, 36);
        btnThem.TabIndex = 12;
        btnThem.Text = "Thêm vào đơn  (hoặc nhấp đúp vào món)";
        btnThem.UseVisualStyleBackColor = false;
        // 
        // cotPhai
        // 
        cotPhai.ColumnCount = 1;
        cotPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        cotPhai.Controls.Add(lblMaDon, 0, 0);
        cotPhai.Controls.Add(dgvGioHang, 0, 1);
        cotPhai.Controls.Add(hangMa, 0, 2);
        cotPhai.Controls.Add(tongTien, 0, 3);
        cotPhai.Controls.Add(cụmNut, 0, 4);
        cotPhai.Dock = DockStyle.Fill;
        cotPhai.Location = new Point(712, 3);
        cotPhai.Name = "cotPhai";
        cotPhai.Padding = new Padding(6);
        cotPhai.RowCount = 5;
        cotPhai.RowStyles.Add(new RowStyle());
        cotPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cotPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        cotPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        cotPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        cotPhai.Size = new Size(529, 696);
        cotPhai.TabIndex = 1;
        // 
        // lblMaDon
        // 
        lblMaDon.AutoSize = true;
        lblMaDon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMaDon.Location = new Point(9, 6);
        lblMaDon.Name = "lblMaDon";
        lblMaDon.Padding = new Padding(0, 4, 0, 6);
        lblMaDon.Size = new Size(0, 35);
        lblMaDon.TabIndex = 0;
        // 
        // dgvGioHang
        // 
        dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGioHang.ColumnHeadersHeight = 29;
        dgvGioHang.Location = new Point(9, 44);
        dgvGioHang.Name = "dgvGioHang";
        dgvGioHang.RowHeadersWidth = 51;
        dgvGioHang.Size = new Size(511, 432);
        dgvGioHang.TabIndex = 1;
        // 
        // hangMa
        // 
        hangMa.Controls.Add(lblMaGiamGia);
        hangMa.Controls.Add(txtVoucher);
        hangMa.Controls.Add(btnVoucher);
        hangMa.Controls.Add(lblThanhToan);
        hangMa.Controls.Add(cboPTTT);
        hangMa.Dock = DockStyle.Fill;
        hangMa.Location = new Point(9, 497);
        hangMa.Name = "hangMa";
        hangMa.Size = new Size(511, 38);
        hangMa.TabIndex = 2;
        hangMa.WrapContents = false;
        // 
        // lblMaGiamGia
        // 
        lblMaGiamGia.Location = new Point(3, 0);
        lblMaGiamGia.Name = "lblMaGiamGia";
        lblMaGiamGia.Size = new Size(100, 23);
        lblMaGiamGia.TabIndex = 0;
        // 
        // txtVoucher
        // 
        txtVoucher.Location = new Point(109, 3);
        txtVoucher.Name = "txtVoucher";
        txtVoucher.Size = new Size(120, 30);
        txtVoucher.TabIndex = 1;
        // 
        // btnVoucher
        // 
        btnVoucher.AutoSize = true;
        btnVoucher.Location = new Point(235, 3);
        btnVoucher.Name = "btnVoucher";
        btnVoucher.Size = new Size(86, 33);
        btnVoucher.TabIndex = 2;
        btnVoucher.Text = "Áp dụng";
        // 
        // lblThanhToan
        // 
        lblThanhToan.Location = new Point(327, 0);
        lblThanhToan.Name = "lblThanhToan";
        lblThanhToan.Size = new Size(100, 23);
        lblThanhToan.TabIndex = 3;
        // 
        // cboPTTT
        // 
        cboPTTT.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPTTT.Location = new Point(433, 3);
        cboPTTT.Name = "cboPTTT";
        cboPTTT.Size = new Size(110, 31);
        cboPTTT.TabIndex = 4;
        // 
        // tongTien
        // 
        tongTien.ColumnCount = 2;
        tongTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tongTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tongTien.Controls.Add(lblTamTinhText, 0, 0);
        tongTien.Controls.Add(lblTamTinh, 1, 0);
        tongTien.Controls.Add(lblGiamText, 0, 1);
        tongTien.Controls.Add(lblGiam, 1, 1);
        tongTien.Controls.Add(lblThanhTienText, 0, 2);
        tongTien.Controls.Add(lblThanhTien, 1, 2);
        tongTien.Dock = DockStyle.Fill;
        tongTien.Location = new Point(9, 541);
        tongTien.Name = "tongTien";
        tongTien.RowCount = 3;
        tongTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tongTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tongTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tongTien.Size = new Size(511, 90);
        tongTien.TabIndex = 3;
        // 
        // lblTamTinhText
        // 
        lblTamTinhText.Dock = DockStyle.Fill;
        lblTamTinhText.Location = new Point(3, 0);
        lblTamTinhText.Name = "lblTamTinhText";
        lblTamTinhText.Size = new Size(249, 20);
        lblTamTinhText.TabIndex = 0;
        lblTamTinhText.Text = "Tạm tính";
        lblTamTinhText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTamTinh
        // 
        lblTamTinh.Dock = DockStyle.Fill;
        lblTamTinh.Location = new Point(258, 0);
        lblTamTinh.Name = "lblTamTinh";
        lblTamTinh.Size = new Size(250, 20);
        lblTamTinh.TabIndex = 1;
        lblTamTinh.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblGiamText
        // 
        lblGiamText.Dock = DockStyle.Fill;
        lblGiamText.Location = new Point(3, 20);
        lblGiamText.Name = "lblGiamText";
        lblGiamText.Size = new Size(249, 20);
        lblGiamText.TabIndex = 2;
        lblGiamText.Text = "Giảm giá";
        lblGiamText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblGiam
        // 
        lblGiam.Dock = DockStyle.Fill;
        lblGiam.Location = new Point(258, 20);
        lblGiam.Name = "lblGiam";
        lblGiam.Size = new Size(250, 20);
        lblGiam.TabIndex = 3;
        lblGiam.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblThanhTienText
        // 
        lblThanhTienText.Dock = DockStyle.Fill;
        lblThanhTienText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblThanhTienText.Location = new Point(3, 40);
        lblThanhTienText.Name = "lblThanhTienText";
        lblThanhTienText.Size = new Size(249, 50);
        lblThanhTienText.TabIndex = 4;
        lblThanhTienText.Text = "THÀNH TIỀN";
        lblThanhTienText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblThanhTien
        // 
        lblThanhTien.Dock = DockStyle.Fill;
        lblThanhTien.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblThanhTien.ForeColor = Color.Firebrick;
        lblThanhTien.Location = new Point(258, 40);
        lblThanhTien.Name = "lblThanhTien";
        lblThanhTien.Size = new Size(250, 50);
        lblThanhTien.TabIndex = 5;
        lblThanhTien.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cụmNut
        // 
        cụmNut.ColumnCount = 3;
        cụmNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        cụmNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        cụmNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        cụmNut.Controls.Add(btnThanhToan, 0, 0);
        cụmNut.Controls.Add(btnXoaMon, 1, 0);
        cụmNut.Controls.Add(btnHuyDon, 2, 0);
        cụmNut.Dock = DockStyle.Fill;
        cụmNut.Location = new Point(9, 637);
        cụmNut.Name = "cụmNut";
        cụmNut.RowCount = 1;
        cụmNut.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        cụmNut.Size = new Size(511, 50);
        cụmNut.TabIndex = 4;
        // 
        // btnThanhToan
        // 
        btnThanhToan.BackColor = Color.SeaGreen;
        btnThanhToan.Dock = DockStyle.Fill;
        btnThanhToan.FlatStyle = FlatStyle.Flat;
        btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnThanhToan.ForeColor = Color.White;
        btnThanhToan.Location = new Point(3, 3);
        btnThanhToan.Name = "btnThanhToan";
        btnThanhToan.Size = new Size(198, 44);
        btnThanhToan.TabIndex = 0;
        btnThanhToan.Text = "THANH TOÁN";
        btnThanhToan.UseVisualStyleBackColor = false;
        // 
        // btnXoaMon
        // 
        btnXoaMon.Dock = DockStyle.Fill;
        btnXoaMon.FlatStyle = FlatStyle.Flat;
        btnXoaMon.Location = new Point(207, 3);
        btnXoaMon.Name = "btnXoaMon";
        btnXoaMon.Size = new Size(147, 44);
        btnXoaMon.TabIndex = 1;
        btnXoaMon.Text = "Xóa món chọn";
        // 
        // btnHuyDon
        // 
        btnHuyDon.Dock = DockStyle.Fill;
        btnHuyDon.FlatStyle = FlatStyle.Flat;
        btnHuyDon.Location = new Point(360, 3);
        btnHuyDon.Name = "btnHuyDon";
        btnHuyDon.Size = new Size(148, 44);
        btnHuyDon.TabIndex = 2;
        btnHuyDon.Text = "Hủy đơn";
        // 
        // FrmBanHang
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1250, 760);
        Controls.Add(goc);
        Font = new Font("Segoe UI", 10F);
        Name = "FrmBanHang";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TH Coffee and Tea - Bán hàng";
        goc.ResumeLayout(false);
        thanhTren.ResumeLayout(false);
        thanhTren.PerformLayout();
        noiDung.ResumeLayout(false);
        cotTrai.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDoUong).EndInit();
        nhomTuyChon.ResumeLayout(false);
        luoiTuyChon.ResumeLayout(false);
        luoiTuyChon.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
        cotPhai.ResumeLayout(false);
        cotPhai.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
        hangMa.ResumeLayout(false);
        hangMa.PerformLayout();
        tongTien.ResumeLayout(false);
        cụmNut.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigLabel(Label lbl, string text)
    {
        lbl.Text = text;
        lbl.AutoSize = true;
        lbl.Margin = new Padding(10, 9, 2, 0);
    }

    private static void ConfigGrid(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.BackgroundColor = SystemColors.Window;
    }
}