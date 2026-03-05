using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace casodesarrollado5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            frmCredito ventanaCredito = new frmCredito();
            ventanaCredito.Show();
            this.Hide();
        }

        private void btnContado_Click(object sender, EventArgs e)
        {
            frmcontado ventanaContado = new frmcontado();
            ventanaContado.Show();
            this.Hide();
        }
    }
}
