
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quanlytrasua
{
    public partial class frmmenuNHANSU : Form
    {
        public frmmenuNHANSU()
        {
            InitializeComponent();
        }

        private void phânCaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmcalam f = new frmcalam();
            f.ShowDialog();
        }

        private void phânCaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmphanca f = new frmphanca();
            f.ShowDialog();
        }

        private void chấmCôngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmchamcong f = new frmchamcong();
            f.ShowDialog();
        }

        private void frmmenuNHANSU_Load(object sender, EventArgs e)
        {
            if (KetNoiSQL.KiemTraKetNoi())
            {
                MessageBox.Show("Kết nối SQL thành công!");
            }
        }
    }
}
