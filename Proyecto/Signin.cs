using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace app_tienda
{
    public partial class Registrarse : Form
    {
        public Registrarse()
        {
            InitializeComponent();
        }

        private MySqlConnection CrearConexion()
        {
            return new MySqlConnection("Server=localhost; Database= bd_tienda; Uid=root; Pwd=;");

        }

        private void btnLog_Click(object sender, EventArgs e)
        {

            Login log = new Login();
            this.Hide();
            log.Show();

        }

        private void btRegistrarse_Click_1(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {

                string nombre = txtNombre.Text.Trim();

                //Se utiliza una expresion regular para compararla con la cadena nombre
                //^ significa el inicio del texto y $ el fin del texto
                if (!Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
                {
                    MessageBox.Show("El nombre solo puede contener letras y espacios.");
                    return;
                }
                else
                {


                    try
                    {
                        cn.Open();
                        string query = "INSERT INTO empleados (Nombre) VALUES (@Nombre)";

                        MySqlCommand cmd = new MySqlCommand(query, cn);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);


                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Usuario insertado");



                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }


                }
            }
        }
    }
}
