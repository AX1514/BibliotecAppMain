using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class FomentoLecturaForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = "Server=localhost;Database=biblioteca;Uid=root;Pwd=12345;";

        public FomentoLecturaForm(string nombreUsuario)
        {
            InitializeComponent();
            CargarDatosIniciales();
            _nombreUsuario = nombreUsuario;
        }

        private void CargarDatosIniciales()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    ActualizarTotalesInterfaz(connection);
                    CargarResumenPorRangoEdad(connection);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos iniciales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }

        private void registrarLecturaBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    CargarDatos(connection);
                    ActualizarTotalesInterfaz(connection);
                    CargarResumenPorRangoEdad(connection);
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
                // Verificar que al menos un campo tenga datos
                if (TodosLosCamposVacios())
                {
                    MessageBox.Show("Por favor ingrese datos en al menos un campo", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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

                MessageBox.Show("Datos registrados correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TodosLosCamposVacios()
        {
            return numAdultos60Actividades.Value == 0 && numAdultos60Hombres.Value == 0 && numAdultos60Mujeres.Value == 0 &&
                   numAdultos3059Actividades.Value == 0 && numAdultos3059Hombres.Value == 0 && numAdultos3059Mujeres.Value == 0 &&
                   numJovenes1829Actividades.Value == 0 && numJovenes1829Hombres.Value == 0 && numJovenes1829Mujeres.Value == 0 &&
                   numAdolescentes1317Actividades.Value == 0 && numAdolescentes1317Hombres.Value == 0 && numAdolescentes1317Mujeres.Value == 0 &&
                   numNinos012Actividades.Value == 0 && numNinos012Hombres.Value == 0 && numNinos012Mujeres.Value == 0;
        }

        private void LimpiarCampos()
        {
            numAdultos60Actividades.Value = 0;
            numAdultos60Hombres.Value = 0;
            numAdultos60Mujeres.Value = 0;

            numAdultos3059Actividades.Value = 0;
            numAdultos3059Hombres.Value = 0;
            numAdultos3059Mujeres.Value = 0;

            numJovenes1829Actividades.Value = 0;
            numJovenes1829Hombres.Value = 0;
            numJovenes1829Mujeres.Value = 0;

            numAdolescentes1317Actividades.Value = 0;
            numAdolescentes1317Hombres.Value = 0;
            numAdolescentes1317Mujeres.Value = 0;

            numNinos012Actividades.Value = 0;
            numNinos012Hombres.Value = 0;
            numNinos012Mujeres.Value = 0;
        }

        private void ActualizarTotalesInterfaz(MySqlConnection connection)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener totales: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarResumenPorRangoEdad(MySqlConnection connection)
        {
            try
            {
                string query = "SELECT * FROM Vista_Fomento_Consolidado";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    DataTable dt = new DataTable();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    listBoxResumen.Items.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        listBoxResumen.Items.Add($"{row["Rango_Edad"]}: " +
                            $"{row["Total_Actividades"]} actividades, " +
                            $"{row["Total_Hombres"]} hombres, " +
                            $"{row["Total_Mujeres"]} mujeres");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar resumen: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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