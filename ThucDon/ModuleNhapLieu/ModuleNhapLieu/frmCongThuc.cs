
using ModuleNhapLieu;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ModuleNhapLieu
{
    public partial class frmCongThuc : Form
    {
        public frmCongThuc()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            cboSanPham.SelectedIndexChanged += cbo_SelectedIndexChanged;
            cboKichCo.SelectedIndexChanged += cbo_SelectedIndexChanged;
            dgvCongThuc.CellClick += dgvCongThuc_CellClick;

            Load += frmCongThuc_Load;
        }

        // Kết nối cơ sở dữ liệu
        private SqlConnection GetConnection()
        {
            return Db.GetConnection();
        }

        // Khi mở form
        private void frmCongThuc_Load(object sender, EventArgs e)
        {
            cboKichCo.Items.Clear();
            cboKichCo.Items.Add("M");
            cboKichCo.Items.Add("L");

            LoadSanPham();
            LoadNguyenLieu();

            if (cboSanPham.Items.Count > 0)
                cboSanPham.SelectedIndex = 0;

            if (cboKichCo.Items.Count > 0)
                cboKichCo.SelectedIndex = 0;

            LoadCongThuc();
        }

        // Load danh sách sản phẩm
        private void LoadSanPham()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        SELECT MaSanPham, TenSanPham
                        FROM SAN_PHAM
                        ORDER BY TenSanPham";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboSanPham.DataSource = dt;
                    cboSanPham.DisplayMember = "TenSanPham";
                    cboSanPham.ValueMember = "MaSanPham";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sản phẩm: " + ex.Message);
            }
        }

        // Load danh sách nguyên liệu
        private void LoadNguyenLieu()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        SELECT MaNguyenLieu, TenNguyenLieu,
                               DonViTinh
                        FROM NGUYEN_LIEU
                        ORDER BY TenNguyenLieu";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboNguyenLieu.DataSource = dt;
                    cboNguyenLieu.DisplayMember = "TenNguyenLieu";
                    cboNguyenLieu.ValueMember = "MaNguyenLieu";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nguyên liệu: " + ex.Message);
            }
        }

        // Load công thức theo sản phẩm và kích cỡ
        private void LoadCongThuc()
        {
            if (cboSanPham.SelectedValue == null ||
                cboKichCo.SelectedItem == null)
                return;

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        SELECT
                            CT.MaSanPham,
                            CT.MaNguyenLieu,
                            SP.TenSanPham,
                            NL.TenNguyenLieu,
                            NL.DonViTinh,
                            CT.KichCo,
                            CT.DinhLuong
                        FROM CONG_THUC CT
                        INNER JOIN SAN_PHAM SP
                            ON CT.MaSanPham = SP.MaSanPham
                        INNER JOIN NGUYEN_LIEU NL
                            ON CT.MaNguyenLieu = NL.MaNguyenLieu
                        WHERE CT.MaSanPham = @MaSanPham
                          AND CT.KichCo = @KichCo
                        ORDER BY NL.TenNguyenLieu";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int)
                            .Value = Convert.ToInt32(cboSanPham.SelectedValue);

                        cmd.Parameters.Add("@KichCo", SqlDbType.Char, 1)
                            .Value = cboKichCo.SelectedItem.ToString();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvCongThuc.DataSource = dt;

                        if (dgvCongThuc.Columns.Contains("MaSanPham"))
                            dgvCongThuc.Columns["MaSanPham"].Visible = false;

                        if (dgvCongThuc.Columns.Contains("MaNguyenLieu"))
                            dgvCongThuc.Columns["MaNguyenLieu"].Visible = false;

                        dgvCongThuc.Columns["TenSanPham"].HeaderText = "Sản phẩm";
                        dgvCongThuc.Columns["TenNguyenLieu"].HeaderText = "Nguyên liệu";
                        dgvCongThuc.Columns["DonViTinh"].HeaderText = "Đơn vị";
                        dgvCongThuc.Columns["KichCo"].HeaderText = "Kích cỡ";
                        dgvCongThuc.Columns["DinhLuong"].HeaderText = "Định lượng";

                        lblTongNguyenLieu.Text =
                            "Tổng nguyên liệu: " + dt.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải công thức: " + ex.Message);
            }
        }

        // Khi thay đổi sản phẩm hoặc kích cỡ
        private void cbo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCongThuc();
            txtDinhLuong.Clear();
        }

        // Kiểm tra dữ liệu nhập
        private bool KiemTraDuLieu()
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return false;
            }

            if (cboKichCo.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn kích cỡ!");
                return false;
            }

            if (cboNguyenLieu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu!");
                return false;
            }

            decimal dinhLuong;

            if (!decimal.TryParse(txtDinhLuong.Text.Trim(), out dinhLuong)
                || dinhLuong <= 0)
            {
                MessageBox.Show("Định lượng phải là số lớn hơn 0!");
                txtDinhLuong.Focus();
                return false;
            }

            // Size L không được áp dụng cho sản phẩm không có giá L
            if (cboKichCo.SelectedItem.ToString() == "L")
            {
                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        SELECT GiaSizeL
                        FROM SAN_PHAM
                        WHERE MaSanPham = @MaSanPham";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int)
                            .Value = Convert.ToInt32(cboSanPham.SelectedValue);

                        conn.Open();
                        object gia = cmd.ExecuteScalar();

                        if (gia == null || gia == DBNull.Value)
                        {
                            MessageBox.Show(
                                "Sản phẩm này không có giá size L!");
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        // Thêm công thức
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        INSERT INTO CONG_THUC
                        (MaSanPham, MaNguyenLieu, KichCo, DinhLuong)
                        VALUES
                        (@MaSanPham, @MaNguyenLieu, @KichCo, @DinhLuong)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int)
                            .Value = Convert.ToInt32(cboSanPham.SelectedValue);

                        cmd.Parameters.Add("@MaNguyenLieu", SqlDbType.Int)
                            .Value = Convert.ToInt32(cboNguyenLieu.SelectedValue);

                        cmd.Parameters.Add("@KichCo", SqlDbType.Char, 1)
                            .Value = cboKichCo.SelectedItem.ToString();

                        cmd.Parameters.Add("@DinhLuong", SqlDbType.Decimal)
                            .Value = decimal.Parse(txtDinhLuong.Text.Trim());

                        cmd.Parameters["@DinhLuong"].Precision = 12;
                        cmd.Parameters["@DinhLuong"].Scale = 2;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm công thức thành công!");
                LoadCongThuc();
                txtDinhLuong.Clear();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Nguyên liệu này đã có trong công thức!");
                else
                    MessageBox.Show("Lỗi SQL: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm công thức: " + ex.Message);
            }
        }

        // Sửa định lượng
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCongThuc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn công thức cần sửa!");
                return;
            }

            if (!KiemTraDuLieu())
                return;

            try
            {
                int maSanPham = Convert.ToInt32(
                    dgvCongThuc.CurrentRow.Cells["MaSanPham"].Value);

                int maNguyenLieu = Convert.ToInt32(
                    dgvCongThuc.CurrentRow.Cells["MaNguyenLieu"].Value);

                string kichCo = dgvCongThuc.CurrentRow.Cells["KichCo"].Value.ToString();

                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        UPDATE CONG_THUC
                        SET DinhLuong = @DinhLuong
                        WHERE MaSanPham = @MaSanPham
                          AND MaNguyenLieu = @MaNguyenLieu
                          AND KichCo = @KichCo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@DinhLuong", SqlDbType.Decimal)
                            .Value = decimal.Parse(txtDinhLuong.Text.Trim());

                        cmd.Parameters["@DinhLuong"].Precision = 12;
                        cmd.Parameters["@DinhLuong"].Scale = 2;

                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int)
                            .Value = maSanPham;

                        cmd.Parameters.Add("@MaNguyenLieu", SqlDbType.Int)
                            .Value = maNguyenLieu;

                        cmd.Parameters.Add("@KichCo", SqlDbType.Char, 1)
                            .Value = kichCo;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cập nhật công thức thành công!");
                LoadCongThuc();
                txtDinhLuong.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa công thức: " + ex.Message);
            }
        }

        // Xóa nguyên liệu khỏi công thức
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongThuc.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn công thức cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nguyên liệu này khỏi công thức?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int maSanPham = Convert.ToInt32(
                    dgvCongThuc.CurrentRow.Cells["MaSanPham"].Value);

                int maNguyenLieu = Convert.ToInt32(
                    dgvCongThuc.CurrentRow.Cells["MaNguyenLieu"].Value);

                string kichCo = dgvCongThuc.CurrentRow.Cells["KichCo"].Value.ToString();

                using (SqlConnection conn = GetConnection())
                {
                    string sql = @"
                        DELETE FROM CONG_THUC
                        WHERE MaSanPham = @MaSanPham
                          AND MaNguyenLieu = @MaNguyenLieu
                          AND KichCo = @KichCo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaSanPham", SqlDbType.Int)
                            .Value = maSanPham;

                        cmd.Parameters.Add("@MaNguyenLieu", SqlDbType.Int)
                            .Value = maNguyenLieu;

                        cmd.Parameters.Add("@KichCo", SqlDbType.Char, 1)
                            .Value = kichCo;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa công thức thành công!");
                LoadCongThuc();
                txtDinhLuong.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa công thức: " + ex.Message);
            }
        }

        // Làm mới
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtDinhLuong.Clear();

            LoadSanPham();
            LoadNguyenLieu();

            if (cboSanPham.Items.Count > 0)
                cboSanPham.SelectedIndex = 0;

            if (cboKichCo.Items.Count > 0)
                cboKichCo.SelectedIndex = 0;

            LoadCongThuc();
        }

        // Chọn dòng trên DataGridView
        private void dgvCongThuc_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCongThuc.Rows[e.RowIndex];

            cboNguyenLieu.SelectedValue =
                Convert.ToInt32(row.Cells["MaNguyenLieu"].Value);

            txtDinhLuong.Text =
                row.Cells["DinhLuong"].Value.ToString();
        }
    }
}
