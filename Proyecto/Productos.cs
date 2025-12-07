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

namespace app_tienda
{
    public partial class Productos : Form
    {
        public Productos()
        {
            InitializeComponent();
        }

        private MySqlConnection CrearConexion()
        {
            return new MySqlConnection("Server=localhost; Database=bd_tienda; Uid=root; Pwd=;");
        }


        private void rbInsertarProductos_CheckedChanged(object sender, EventArgs e)
        {
            if (rbInsertarProductos.Checked)
            {
                txtIDProductos.Enabled = false;
                btActualizarProductos.Enabled = false;
                btEliminarProductos.Enabled = false;
                btInsertarProductos.Enabled = true;
            }
        }


        private void rbACTELPR_CheckedChanged(object sender, EventArgs e)
        {
            if (rbACTELPR.Checked)
            {
                txtIDProductos.Enabled = true;
                btActualizarProductos.Enabled = true;
                btEliminarProductos.Enabled = true;
                btInsertarProductos.Enabled = false;

            }
        }

        private void Productos_Load(object sender, EventArgs e)
        {
            txtIDProductos.Enabled = false;
            btActualizarProductos.Enabled = false;
            btEliminarProductos.Enabled = false;
            btInsertarProductos.Enabled = true;


        }


        private void btInsertarProductos_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "INSERT INTO productos (Producto, Descripcion, Cantidad, Precio) VALUES (@Producto, @Descripcion, @Cantidad, @Precio)";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Producto", txtNombreProductos.Text);
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcionProductos.Text);
                    cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidadProductos.Text));
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecioProductos.Text));


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto insertado con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }



        }

        private void btActualizarProductos_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "UPDATE productos SET Producto=@Producto, Descripcion=@Descripcion, Cantidad=@Cantidad, Precio=@Precio WHERE IDProducto=@IDProducto";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Producto", txtNombreProductos.Text);
                    cmd.Parameters.AddWithValue("@Descripcion", txtDescripcionProductos.Text);
                    cmd.Parameters.AddWithValue("@Cantidad", int.Parse(txtCantidadProductos.Text));
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecioProductos.Text));
                    cmd.Parameters.AddWithValue("@IDProducto", int.Parse(txtIDProductos.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Informacion actualizada con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }


        }


        private void btEliminarProductos_Click(object sender, EventArgs e)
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

                    string query = "DELETE FROM productos WHERE IDProducto=@IDProducto";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@IDProducto", int.Parse(txtIDProductos.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("La informacion del producto fue eliminada con exito");


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btMostrarProductos_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "SELECT * FROM productos";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProductos.DataSource = dt;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void btVolverProductos_Click(object sender, EventArgs e)
        {
            Sistema sisProductos = new Sistema();
            this.Hide();
            sisProductos.Show();


        }
    }

}


