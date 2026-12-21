
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ModuleNhapLieu
{
    public partial class frmDanhMuc : Form
    {
        public frmDanhMuc()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;

            LoadDanhMuc();
        }

        // 1. HIỂN THỊ DANH MỤC
        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = @"
                        SELECT MaDanhMuc, TenDanhMuc,
                               LoaiDanhMuc, ThuTuHienThi
                        FROM DANH_MUC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    dgvDanhMuc.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // 2. CHỌN DÒNG
        private void dgvDanhMuc_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];

            txtMaDanhMuc.Text =
                row.Cells["MaDanhMuc"].Value.ToString();

            txtTenDanhMuc.Text =
                row.Cells["TenDanhMuc"].Value.ToString();

            txtLoaiDanhMuc.Text =
                row.Cells["LoaiDanhMuc"].Value.ToString();

            txtThuTuHienThi.Text =
                row.Cells["ThuTuHienThi"].Value == DBNull.Value
                ? ""
                : row.Cells["ThuTuHienThi"].Value.ToString();
        }

        // 3. THÊM DANH MỤC
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDanhMuc.Text) ||
                string.IsNullOrWhiteSpace(txtLoaiDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên và loại danh mục!");
                return;
            }

            if (txtTenDanhMuc.Text.Trim().Length > 50 ||
                txtLoaiDanhMuc.Text.Trim().Length > 30)
            {
                MessageBox.Show("Tên hoặc loại danh mục vượt quá giới hạn!");
                return;
            }

            byte thuTu = 0;

            if (!string.IsNullOrWhiteSpace(txtThuTuHienThi.Text) &&
                !byte.TryParse(txtThuTuHienThi.Text, out thuTu))
            {
                MessageBox.Show("Thứ tự phải từ 0 đến 255!");
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        INSERT INTO DANH_MUC
                        (TenDanhMuc, LoaiDanhMuc, ThuTuHienThi)
                        VALUES
                        (@TenDanhMuc, @LoaiDanhMuc, @ThuTuHienThi)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenDanhMuc",
                            SqlDbType.NVarChar, 50).Value =
                            txtTenDanhMuc.Text.Trim();

                        cmd.Parameters.Add("@LoaiDanhMuc",
                            SqlDbType.NVarChar, 30).Value =
                            txtLoaiDanhMuc.Text.Trim();

                        cmd.Parameters.Add("@ThuTuHienThi",
                            SqlDbType.TinyInt).Value =
                            string.IsNullOrWhiteSpace(txtThuTuHienThi.Text)
                            ? (object)DBNull.Value
                            : thuTu;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm danh mục thành công!");

                LoadDanhMuc();
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // 4. SỬA DANH MỤC
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenDanhMuc.Text) ||
                string.IsNullOrWhiteSpace(txtLoaiDanhMuc.Text))
            {
                MessageBox.Show("Tên và loại danh mục không được để trống!");
                return;
            }

            if (txtTenDanhMuc.Text.Trim().Length > 50 ||
                txtLoaiDanhMuc.Text.Trim().Length > 30)
            {
                MessageBox.Show("Tên hoặc loại danh mục vượt quá giới hạn!");
                return;
            }

            byte thuTu = 0;

            if (!string.IsNullOrWhiteSpace(txtThuTuHienThi.Text) &&
                !byte.TryParse(txtThuTuHienThi.Text, out thuTu))
            {
                MessageBox.Show("Thứ tự phải từ 0 đến 255!");
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE DANH_MUC
                        SET TenDanhMuc = @TenDanhMuc,
                            LoaiDanhMuc = @LoaiDanhMuc,
                            ThuTuHienThi = @ThuTuHienThi
                        WHERE MaDanhMuc = @MaDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@TenDanhMuc",
                            SqlDbType.NVarChar, 50).Value =
                            txtTenDanhMuc.Text.Trim();

                        cmd.Parameters.Add("@LoaiDanhMuc",
                            SqlDbType.NVarChar, 30).Value =
                            txtLoaiDanhMuc.Text.Trim();

                        cmd.Parameters.Add("@ThuTuHienThi",
                            SqlDbType.TinyInt).Value =
                            string.IsNullOrWhiteSpace(txtThuTuHienThi.Text)
                            ? (object)DBNull.Value
                            : thuTu;

                        cmd.Parameters.Add("@MaDanhMuc",
                            SqlDbType.Int).Value =
                            int.Parse(txtMaDanhMuc.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sửa danh mục thành công!");

                LoadDanhMuc();
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // 5. XÓA DANH MỤC
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc chắn muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        DELETE FROM DANH_MUC
                        WHERE MaDanhMuc = @MaDanhMuc";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaDanhMuc",
                            SqlDbType.Int).Value =
                            int.Parse(txtMaDanhMuc.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa danh mục thành công!");

                LoadDanhMuc();
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa danh mục: " + ex.Message);
            }
        }

        // 6. LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtLoaiDanhMuc.Clear();
            txtThuTuHienThi.Clear();

            dgvDanhMuc.ClearSelection();
            txtTenDanhMuc.Focus();
        }
    }
}
