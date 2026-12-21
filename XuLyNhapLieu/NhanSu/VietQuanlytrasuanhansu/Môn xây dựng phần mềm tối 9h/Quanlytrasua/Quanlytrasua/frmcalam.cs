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
    public partial class frmcalam : Form
    {
        public frmcalam()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(
@"Data Source=.;Initial Catalog=TenDatabase;Integrated Security=True");
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maCa = txtMaCa.Text;
            string tenCa = txtTenCa.Text;

            string gioBatDau = dtpGioBatDau.Value.ToString("HH:mm");
            string gioKetThuc = dtpGioKetThuc.Value.ToString("HH:mm");

            MessageBox.Show(
                "Mã ca: " + maCa +
                "\nTên ca: " + tenCa +
                "\nGiờ bắt đầu: " + gioBatDau +
                "\nGiờ kết thúc: " + gioKetThuc);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCaLam.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn ca cần sửa!");
                return;
            }

            dgvCaLam.CurrentRow.Cells[0].Value = txtMaCa.Text;
            dgvCaLam.CurrentRow.Cells[1].Value = txtTenCa.Text;
            dgvCaLam.CurrentRow.Cells[2].Value =
                dtpGioBatDau.Value.ToString("HH:mm");
            dgvCaLam.CurrentRow.Cells[3].Value =
                dtpGioKetThuc.Value.ToString("HH:mm");

            MessageBox.Show("Sửa ca làm thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCaLam.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn ca cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa ca này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                dgvCaLam.Rows.Remove(dgvCaLam.CurrentRow);
                MessageBox.Show("Xóa thành công!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KetNoiSQL.GetConnection())
            {
                try
                {
                    conn.Open();

                    string sql = @"INSERT INTO CA_LAM
                (MaCa, TenCa, GioBatDau, GioKetThuc)
                VALUES (@MaCa, @TenCa, @GioBatDau, @GioKetThuc)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaCa", int.Parse(txtMaCa.Text));

                        cmd.Parameters.AddWithValue(
                            "@TenCa", txtTenCa.Text);

                        cmd.Parameters.Add("@GioBatDau", SqlDbType.Time)
                            .Value = dtpGioBatDau.Value.TimeOfDay;

                        cmd.Parameters.Add("@GioKetThuc", SqlDbType.Time)
                            .Value = dtpGioKetThuc.Value.TimeOfDay;

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Nhập ca làm thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void LoadCaLam()
        {
            throw new NotImplementedException();
        }
    }
}
