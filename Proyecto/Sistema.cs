using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app_tienda
{
    public partial class Sistema : Form
    {
        public Sistema()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Clientes cl = new Clientes();
            this.Hide();
            cl.Show();

        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            Productos pr = new Productos();
            this.Hide();
            pr.Show();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            Ventas vt = new Ventas();
            this.Hide();
            vt.Show();

        }
    }
}
