using BibliotecaApp.AccessData;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class PrestamosDomicilioForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = DatabaseConfig.ConnectionString;
        public PrestamosDomicilioForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }

        private void registrarPrestamoBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string conexion = DatabaseConfig.ConnectionString;

                using (MySqlConnection conn = new MySqlConnection(conexion))
                {
                    conn.Open();

                    string query = @"INSERT INTO servicioPrestamo (
                        fechaPrestamo, nombreLibro)
                     VALUES (@fechaPrestamo, @nombreLibro)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@fechaPrestamo", fechaPrestamoDate.Value);
                        cmd.Parameters.AddWithValue("@nombreLibro", nombreLibroTxt.Text);


                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos guardados con éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message);
            }
        }
    }
}