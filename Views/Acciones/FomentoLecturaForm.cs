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

namespace BibliotecaApp.Forms.Acciones
{
    public partial class FomentoLecturaForm : Form
    {
        private string connectionString = "Server = localhost; Database = biblioteca; Uid = root; Password = 12345;";

        public FomentoLecturaForm()
        {
            InitializeComponent();
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            ElegirAccionForm elegirAccionForm = new ElegirAccionForm("NombreUsuario");
            this.Hide();
            elegirAccionForm.Show();
        }

        private void registrarLecturaBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    CargarDatos(connection); // Usar solo esta versión
                    ActualizarTotalesInterfaz(connection); // Asegúrate que este método también reciba la conexión
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos(MySqlConnection connection)
        {
            try
            {
                ClearTables(connection);

                // Insertar los datos para cada rango de edad
                InsertarDatosRangoEdad(connection, "Fomento_AdultosM_60",
                    numAdultos60Actividades.Value, numAdultos60Hombres.Value, numAdultos60Mujeres.Value);

                InsertarDatosRangoEdad(connection, "Fomento_Adultos30_59",
                    numAdultos3059Actividades.Value, numAdultos3059Hombres.Value, numAdultos3059Mujeres.Value);

                InsertarDatosRangoEdad(connection, "Fomento_AdultosJo_18_29",
                    numJovenes1829Actividades.Value, numJovenes1829Hombres.Value, numJovenes1829Mujeres.Value);

                InsertarDatosRangoEdad(connection, "Fomento_Adolescentes13_17",
                    numAdolescentes1317Actividades.Value, numAdolescentes1317Hombres.Value, numAdolescentes1317Mujeres.Value);

                InsertarDatosRangoEdad(connection, "Fomento_Niños0_12",
                    numNinos012Actividades.Value, numNinos012Hombres.Value, numNinos012Mujeres.Value);

                MessageBox.Show("Datos guardados correctamente en MySQL", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void ActualizarTotalesInterfaz(MySqlConnection connection)
        {
            try
            {
                // using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = "SELECT Total_Actividades, Total_Hombres, Total_Mujeres FROM Fomento_Totales";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTotalActividades.Text = reader["Total_Actividades"].ToString();
                                lblTotalHombres.Text = reader["Total_Hombres"].ToString();
                                lblTotalMujeres.Text = reader["Total_Mujeres"].ToString();
                                lblTotalGeneral.Text = (Convert.ToInt32(reader["Total_Hombres"]) +
                                                    Convert.ToInt32(reader["Total_Mujeres"])).ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener totales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearTables(MySqlConnection connection)
        {
            string[] tables = {
                "Fomento_AdultosM_60",
                "Fomento_Adultos30_59",
                "Fomento_AdultosJo_18_29",
                "Fomento_Adolescentes13_17",
                "Fomento_Niños0_12",
                "Fomento_Totales"
            };

            foreach (string table in tables)
            {
                string query = $"DELETE FROM {table}";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            string initTotales = "INSERT INTO Fomento_Totales (Total_Hombres, Total_Mujeres) VALUES (0, 0)";
            using (MySqlCommand cmd = new MySqlCommand(initTotales, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertarDatosRangoEdad(MySqlConnection connection, string tableName,
                                          decimal actividades, decimal hombres, decimal mujeres)
        {
            if (actividades > 0 || hombres > 0 || mujeres > 0)
            {
                string query = $"INSERT INTO {tableName} (Actividades, Cantidad_Hombres, Cantidad_Mujeres) " +
                              $"VALUES (@actividades, @hombres, @mujeres)";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@actividades", (int)actividades);
                    cmd.Parameters.AddWithValue("@hombres", (int)hombres);
                    cmd.Parameters.AddWithValue("@mujeres", (int)mujeres);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}