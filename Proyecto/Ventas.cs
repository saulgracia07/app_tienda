using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using MySql.Data.MySqlClient;

namespace app_tienda
{
    public partial class Ventas : Form
    {
        public Ventas()
        {
            InitializeComponent();
        }

        private MySqlConnection CrearConexion()
        {
            return new MySqlConnection("Server=localhost; Database=bd_tienda; Uid=root; Pwd=;");
        }

        private void btInsertarVentas_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "INSERT INTO ventas (Total, Precio, FechaVenta) VALUES (@Total, @Precio, @FechaVenta)";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@Total", decimal.Parse(txtTotalVentas.Text));
                    cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecioVentas.Text));
                    cmd.Parameters.AddWithValue("@FechaVenta", dtpVentas.Value);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("La informacion de venta fue insertada con exito");



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }


            }


        }

        private void btMostrarVentas_Click(object sender, EventArgs e)
        {
            using (MySqlConnection cn = CrearConexion())
            {
                try
                {
                    cn.Open();

                    string query = "SELECT * FROM ventas";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvVentas.DataSource = dt;


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        private void btReporte_Click(object sender, EventArgs e)
        {

            CrearPDF();

        }

        private void CrearPDF()
        {
            using (MySqlConnection cn = CrearConexion())
            {

                PdfWriter pdfWriter = new PdfWriter("ReporteVentas.pdf");
                PdfDocument pdf = new PdfDocument(pdfWriter);
                Document documento = new Document(pdf, PageSize.LETTER);

                documento.SetMargins(60, 20, 55, 20);

                PdfFont fontColumnas = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
                PdfFont fontContenido = PdfFontFactory.CreateFont(StandardFonts.TIMES_ROMAN);


                string[] columnas = { "IDVenta", "Total", "Precio", "FechaVenta" };
                float[] tam = { 2, 4, 4, 3 };


                Table tabla = new Table(UnitValue.CreatePercentArray(tam));
                tabla.SetWidth(UnitValue.CreatePercentValue(100));

                foreach (string columna in columnas)
                {
                    tabla.AddHeaderCell(new Cell().Add(new Paragraph(columna).SetFont(fontColumnas)));
                }



                try
                {
                    cn.Open();

                    string query = "SELECT * FROM ventas";

                    MySqlCommand cmd = new MySqlCommand(query, cn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        tabla.AddCell(new Cell().Add(new Paragraph(reader["IDVenta"].ToString()).SetFont(fontContenido)));
                        tabla.AddCell(new Cell().Add(new Paragraph(reader["Total"].ToString()).SetFont(fontContenido)));
                        tabla.AddCell(new Cell().Add(new Paragraph(reader["Precio"].ToString()).SetFont(fontContenido)));
                        tabla.AddCell(new Cell().Add(new Paragraph(reader["FechaVenta"].ToString()).SetFont(fontContenido)));
                    }


                    documento.Add(tabla);
                    documento.Close();


                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);

                }



            }


        }

        private void btVolverVentas_Click(object sender, EventArgs e)
        {
            Sistema sisVentas = new Sistema();
            this.Hide();
            sisVentas.Show();

        }
    }
}



