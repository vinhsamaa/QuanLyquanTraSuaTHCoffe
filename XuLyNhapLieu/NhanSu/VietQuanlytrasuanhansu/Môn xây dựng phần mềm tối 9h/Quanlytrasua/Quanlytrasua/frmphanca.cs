using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quanlytrasua
{
    public partial class frmphanca : Form
    {
        public frmphanca()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(
            @"Data Source=P201-GV\MISASME2017;
      Initial Catalog=THCoffeeTea;
      Integrated Security=True");
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql = @"INSERT INTO PHAN_CA
        (MaPhanCa, MaNhanVien, MaCa, NgayLam)
        VALUES (@MaPhanCa, @MaNhanVien, @MaCa, @NgayLam)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaPhanCa", int.Parse(txtMaPhanCa.Text));
                cmd.Parameters.AddWithValue("@MaNhanVien", int.Parse(cboMaNhanVien.Text));
                cmd.Parameters.AddWithValue("@MaCa", int.Parse(cboMaCa.Text));
                cmd.Parameters.AddWithValue("@NgayLam", dtpNgayLam.Value.Date);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm phân ca thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql = @"UPDATE PHAN_CA SET
        MaNhanVien = @MaNhanVien,
        MaCa = @MaCa,
        NgayLam = @NgayLam
        WHERE MaPhanCa = @MaPhanCa";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaPhanCa", int.Parse(txtMaPhanCa.Text));
                cmd.Parameters.AddWithValue("@MaNhanVien", int.Parse(cboMaNhanVien.Text));
                cmd.Parameters.AddWithValue("@MaCa", int.Parse(cboMaCa.Text));
                cmd.Parameters.AddWithValue("@NgayLam", dtpNgayLam.Value.Date);

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                    MessageBox.Show("Sửa phân ca thành công!");
                else
                    MessageBox.Show("Không tìm thấy mã phân ca!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();

                    string sql = "DELETE FROM PHAN_CA WHERE MaPhanCa = @MaPhanCa";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@MaPhanCa",
                        int.Parse(txtMaPhanCa.Text));

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                        MessageBox.Show("Xóa thành công!");
                    else
                        MessageBox.Show("Không tìm thấy mã phân ca!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql = @"INSERT INTO PHAN_CA
        (MaPhanCa, MaNhanVien, MaCa, NgayLam)
        VALUES (@MaPhanCa, @MaNhanVien, @MaCa, @NgayLam)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaPhanCa",
                    int.Parse(txtMaPhanCa.Text));

                cmd.Parameters.AddWithValue("@MaNhanVien",
                    int.Parse(cboMaNhanVien.Text));

                cmd.Parameters.AddWithValue("@MaCa",
                    int.Parse(cboMaCa.Text));

                cmd.Parameters.AddWithValue("@NgayLam",
                    dtpNgayLam.Value.Date);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Nhập dữ liệu phân ca thành công!");

                LoadPhanCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadPhanCa()
        {
            throw new NotImplementedException();
        }
    }
}
