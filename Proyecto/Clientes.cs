using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Cms;

namespace app_tienda
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
        }

        private MySqlConnection CrearConexion()
        {
            return new MySqlConnection("Server=localhost; Database= bd_tienda; Uid=root; Pwd=;");
        }


        private void rbInsertar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbInsertar.Checked)
            {
                txtIDCliente.Enabled = false;
                btActualizar.Enabled = false;
                btEliminar.Enabled = false;
                btInsertar.Enabled = true;
            }

        }

        private void rbACTEL_CheckedChanged(object sender, EventArgs e)
        {

            if (rbACTEL.Checked)
            {
                txtIDCliente.Enabled = true;
                btActualizar.Enabled = true;
                btEliminar.Enabled = true;
                btInsertar.Enabled = false;

            }
        }

        private void Clientes_Load(object sender, EventArgs e)
        {

            txtIDCliente.Enabled = false;
            btActualizar.Enabled = false;
            btEliminar.Enabled = false;
            btInsertar.Enabled = true;

        }

        private void btInsertar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "INSERT INTO clientes (Nombre, Domicilio, Telefono, Correo) VALUES (@Nombre, @Domicilio, @Telefono, @Correo)";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombreCliente.Text);
                    cmd.Parameters.AddWithValue("@Domicilio", txtDomicilioCliente.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefonoCliente.Text);
                    cmd.Parameters.AddWithValue("@Correo", txtCorreoCliente.Text);


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cliente registrado con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void btActualizar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "UPDATE clientes SET Nombre=@Nombre, Domicilio=@Domicilio, Telefono=@Telefono, Correo=@Correo WHERE IDCliente=@IDCliente";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Nombre", txtNombreCliente.Text);
                    cmd.Parameters.AddWithValue("@Domicilio", txtDomicilioCliente.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefonoCliente.Text);
                    cmd.Parameters.AddWithValue("@Correo", txtCorreoCliente.Text);
                    cmd.Parameters.AddWithValue("@IDCliente", int.Parse(txtIDCliente.Text));


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Informacion actualizada con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {

            DialogResult dr = MessageBox.Show(
                "El boton eliminar solo cuenta el ID introducido en el campo de texto",
                "Aviso",
                MessageBoxButtons.OKCancel);

            if (dr == DialogResult.Cancel)
            {
                MessageBox.Show("La operacion se cancelo");
                return;
            }

            MessageBox.Show("La operacion continua en curso");


            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "DELETE FROM clientes WHERE IDCliente = @IDCliente";

                    MySqlCommand cmd = new MySqlCommand(query, cn);

                    cmd.Parameters.AddWithValue("IDCliente", int.Parse(txtIDCliente.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("El registro del cliente fue eliminado con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void btCargar_Click(object sender, EventArgs e)
        {

            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "SELECT * FROM clientes";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgv.DataSource = dt;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void btVolverClientes_Click(object sender, EventArgs e)
        {

            Sistema sisClientes = new Sistema();
            this.Hide();
            sisClientes.Show();

        }
    }
}
