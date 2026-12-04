using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms
{
    public partial class ReporteMensualForm : Form
    {
        private string _nombreUsuario;
        private string _connectionString = "server=localhost;database=bibliotecaMain;uid=root;pwd=;";

        public ReporteMensualForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
            registrarMaterialesBtn.Click += registrarMaterialesBtn_Click;
        }

        private void registrarMaterialesBtn_Click(object sender, EventArgs e)
        {
            string entidad = textBox1.Text.Trim();
            string nombreBiblioteca = textBox2.Text.Trim();
            string localidad = textBox4.Text.Trim();
            string municipio = textBox5.Text.Trim();
            string nombreEncargado = textBox6.Text.Trim();
            string mesReportar = textBox3.Text.Trim();
            DateTime fecha = dateTimePicker1.Value.Date;
            int noColeccion = (int)coleccionGeneralNum.Value;
            string observaciones = textBox7.Text.Trim();

            if (string.IsNullOrWhiteSpace(entidad) ||
                string.IsNullOrWhiteSpace(nombreBiblioteca) ||
                string.IsNullOrWhiteSpace(localidad) ||
                string.IsNullOrWhiteSpace(municipio) ||
                string.IsNullOrWhiteSpace(nombreEncargado) ||
                string.IsNullOrWhiteSpace(mesReportar))
            {
                MessageBox.Show("Por favor, completa todos los datos de identificación.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO reportes_mensuales
                                     (entidad, nombre_biblioteca, localidad, municipio, nombre_encargado, mes_reportar, fecha, no_coleccion, observaciones, usuario_registro)
                                     VALUES
                                     (@entidad, @nombreBiblioteca, @localidad, @municipio, @nombreEncargado, @mesReportar, @fecha, @noColeccion, @observaciones, @usuarioRegistro)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@entidad", entidad);
                        cmd.Parameters.AddWithValue("@nombreBiblioteca", nombreBiblioteca);
                        cmd.Parameters.AddWithValue("@localidad", localidad);
                        cmd.Parameters.AddWithValue("@municipio", municipio);
                        cmd.Parameters.AddWithValue("@nombreEncargado", nombreEncargado);
                        cmd.Parameters.AddWithValue("@mesReportar", mesReportar);
                        cmd.Parameters.AddWithValue("@fecha", fecha);
                        cmd.Parameters.AddWithValue("@noColeccion", noColeccion);
                        cmd.Parameters.AddWithValue("@observaciones", string.IsNullOrWhiteSpace(observaciones) ? (object)DBNull.Value : observaciones);
                        cmd.Parameters.AddWithValue("@usuarioRegistro", _nombreUsuario);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Reporte mensual guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el reporte mensual: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox3.Clear();
            textBox7.Clear();
            coleccionGeneralNum.Value = 0;
            dateTimePicker1.Value = DateTime.Today;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }
    }
}