using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class frmCad : Form
    {
        public frmCad()
        {
            InitializeComponent();
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            frmConsulta form3 = new frmConsulta();
            form3.Show();
            this.Hide();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {

        }
    }
}
