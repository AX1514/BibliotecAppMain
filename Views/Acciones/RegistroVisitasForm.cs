using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms
{
    public partial class RegistroVisitasForm : Form
    {
        private string _nombreUsuario;
        private string _connectionString = "server=localhost;database=bibliotecaMain;uid=root;pwd=;";

        public RegistroVisitasForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
        }

        private string NormalizarGenero(string valorSeleccionado)
        {
            return valorSeleccionado?.Trim() switch
            {
                "Hombre" => "Masculino",
                "Mujer" => "Femenino",
                "Masculino" => "Masculino",
                "Femenino" => "Femenino",
                "Otro" => "Otro",
                _ => "Otro"
            };
        }

        private void registrarBtn_Click(object sender, EventArgs e)
        {
            string nombre = nombreTxt.Text.Trim();
            int edad = (int)edadNum.Value;
            string generoSeleccionado = generoCmb.SelectedItem?.ToString();
            string nivelAcademico = nivelAcademicoCmb.SelectedItem?.ToString();
            string ocupacion = ocupacionCmb.SelectedItem?.ToString();

            bool discapacidad = discapacidadSiChk.Checked;

            if (string.IsNullOrWhiteSpace(nombre) || generoSeleccionado == null || nivelAcademico == null || ocupacion == null)
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string genero = NormalizarGenero(generoSeleccionado);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO visitantes (nombre, edad, genero, nivel_academico, ocupacion, discapacidad)
                                     VALUES (@nombre, @edad, @genero, @nivel, @ocupacion, @discapacidad)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@edad", edad);
                        cmd.Parameters.AddWithValue("@genero", genero);
                        cmd.Parameters.AddWithValue("@nivel", nivelAcademico);
                        cmd.Parameters.AddWithValue("@ocupacion", ocupacion);
                        cmd.Parameters.AddWithValue("@discapacidad", discapacidad);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos registrados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            nombreTxt.Clear();
            edadNum.Value = 0;
            generoCmb.SelectedIndex = -1;
            nivelAcademicoCmb.SelectedIndex = -1;
            ocupacionCmb.SelectedIndex = -1;
            discapacidadSiChk.Checked = false;
        }

        private void discapacidadSiChk_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }
    }
}