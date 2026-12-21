
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ModuleNhapLieu
{
    public partial class frmSanPham : Form
    {
        public frmSanPham()
        {
            InitializeComponent();

            LoadSanPham();
            LoadDanhMuc();
            LoadTrangThai();
        }

        // 1. TẢI DANH SÁCH SẢN PHẨM
        private void LoadSanPham()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = @"
                        SELECT
                            MaSanPham,
                            TenSanPham,
                            GiaSizeM,
                            GiaSizeL,
                            HinhAnh,
                            TrangThaiBan,
                            MaDanhMuc
                        FROM SAN_PHAM";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSanPham.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu sản phẩm: " + ex.Message);
            }
        }

        // 2. TẢI DANH MỤC VÀO COMBOBOX
        private void LoadDanhMuc()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = @"
                        SELECT MaDanhMuc, TenDanhMuc
                        FROM DANH_MUC
                        ORDER BY ThuTuHienThi, TenDanhMuc";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboDanhMuc.DataSource = dt;
                    cboDanhMuc.DisplayMember = "TenDanhMuc";
                    cboDanhMuc.ValueMember = "MaDanhMuc";
                    cboDanhMuc.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh mục: " + ex.Message);
            }
        }

        // 3. TẢI TRẠNG THÁI BÁN
        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Đang bán");
            cboTrangThai.Items.Add("Ngừng bán");

            cboTrangThai.SelectedIndex = 0;
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {

        }
    }
}
