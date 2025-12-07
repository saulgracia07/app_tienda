using MySql.Data.MySqlClient;

namespace app_tienda
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
          
        }

        private MySqlConnection CrearConexion()
        {
            return new MySqlConnection("Server=localhost; Database= bd_tienda; Uid=root; Pwd=;");
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Registrarse reg = new Registrarse();
            this.Hide();
            reg.Show();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    //Se selecciona y se cuenta el numero de empleados con el mismo nombre
                    
                    string query = "SELECT COUNT(*) FROM empleados WHERE Nombre = @nom"; 

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    //Se inserta el valor de textbox en nom, con trim se ignoran espacios vacios
                    cmd.Parameters.AddWithValue("@nom", txtEmpleado.Text.Trim());

                    //ExecuteScalar devuelve el numero de coincidencias, si es mayor a 0 entonces existe
                    //Se usa Convert.ToInt32 para convertir el objeto enviado por MySql a numero int
                    int existe = Convert.ToInt32 (cmd.ExecuteScalar());

                    if (existe > 0)
                    {
                        Sistema sis = new Sistema();
                        this.Hide();
                        sis.Show();
                    }
                    else
                    {
                        MessageBox.Show("Empleado no encontrado");
                    }


                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }


        }

    }
}
