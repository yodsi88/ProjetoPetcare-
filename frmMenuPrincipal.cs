using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoADS
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            frmLogin abrir = new frmLogin();
            abrir.Show();
            this.Hide();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            frmCliente abrir = new frmCliente();
            abrir.Show();
            this.Hide();
        }

        private void btnAnimal_Click(object sender, EventArgs e)
        {
            frmAnimal abrir = new frmAnimal();
            abrir.Show();
            this.Hide();
        }

        private void btnVeterinario_Click(object sender, EventArgs e)
        {
            frmVeterinario abrir = new frmVeterinario();
            abrir.Show();
            this.Hide();
        }
    }
}
