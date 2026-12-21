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
    public partial class frmchamcong : Form
    {
        public frmchamcong()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(
            @"Data Source=P201-GV\MISASME2017;
      Initial Catalog=THCoffeeTea;
      Integrated Security=True");
        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql = @"INSERT INTO CHAM_CONG
        (MaChamCong, MaPhanCa, GioVao, GioRa)
        VALUES (@MaChamCong, @MaPhanCa, @GioVao, @GioRa)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaChamCong",
                    int.Parse(txtMaChamCong.Text));

                cmd.Parameters.AddWithValue("@MaPhanCa",
                    int.Parse(cboMaPhanCa.Text));

                cmd.Parameters.AddWithValue("@GioVao",
                    dtpGioVao.Value);

                cmd.Parameters.Add("@GioRa", SqlDbType.DateTime).Value =
                    dtpGioRa.Checked
                    ? (object)dtpGioRa.Value
                    : DBNull.Value;

                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm chấm công thành công!");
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

                string sql = @"UPDATE CHAM_CONG SET
        MaPhanCa = @MaPhanCa,
        GioVao = @GioVao,
        GioRa = @GioRa
        WHERE MaChamCong = @MaChamCong";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaChamCong",
                    int.Parse(txtMaChamCong.Text));

                cmd.Parameters.AddWithValue("@MaPhanCa",
                    int.Parse(cboMaPhanCa.Text));

                cmd.Parameters.AddWithValue("@GioVao",
                    dtpGioVao.Value);

                cmd.Parameters.Add("@GioRa", SqlDbType.DateTime).Value =
                    dtpGioRa.Checked
                    ? (object)dtpGioRa.Value
                    : DBNull.Value;

                int kq = cmd.ExecuteNonQuery();

                if (kq > 0)
                    MessageBox.Show("Sửa chấm công thành công!");
                else
                    MessageBox.Show("Không tìm thấy mã chấm công!");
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
                if (MessageBox.Show("Bạn có muốn xóa chấm công này không?",
                    "Thông báo", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();

                    string sql = "DELETE FROM CHAM_CONG WHERE MaChamCong = @MaChamCong";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@MaChamCong",
                        int.Parse(txtMaChamCong.Text));

                    int kq = cmd.ExecuteNonQuery();

                    if (kq > 0)
                        MessageBox.Show("Xóa thành công!");
                    else
                        MessageBox.Show("Không tìm thấy mã chấm công!");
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

        private void dgvChamCong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadChamCong()
        {
            string sql = "SELECT * FROM CHAM_CONG";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvChamCong.DataSource = dt;
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string sql = @"INSERT INTO CHAM_CONG
        (MaChamCong, MaPhanCa, GioVao, GioRa)
        VALUES (@MaChamCong, @MaPhanCa, @GioVao, @GioRa)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaChamCong",
                    int.Parse(txtMaChamCong.Text));

                cmd.Parameters.AddWithValue("@MaPhanCa",
                    int.Parse(cboMaPhanCa.Text));

                cmd.Parameters.AddWithValue("@GioVao", dtpGioVao.Value);

                cmd.Parameters.Add("@GioRa", SqlDbType.DateTime).Value =
                    dtpGioRa.Checked ? (object)dtpGioRa.Value : DBNull.Value;

                cmd.ExecuteNonQuery();

                MessageBox.Show("Nhập dữ liệu thành công!");

                LoadChamCong();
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
    }
}
