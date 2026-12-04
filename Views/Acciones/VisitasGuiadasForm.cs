using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class VisitasGuiadasForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = "Server=localhost;Database=bibliotecaMain;Uid=root;Pwd=;";

        public VisitasGuiadasForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
            CargarDatosIniciales();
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

        private void registrarVisitaBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    CargarDatos(connection);
                    ActualizarTotalesInterfaz(connection);
                    CargarResumenPorRangoEdad(connection);
                    LimpiarCampos();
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

                // Registrar visitas para cada rango de edad
                RegistrarVisitas(connection, 1, "Hombre", (int)numAdultos60Hombres.Value);
                RegistrarVisitas(connection, 1, "Mujer", (int)numAdultos60Mujeres.Value);

                RegistrarVisitas(connection, 2, "Hombre", (int)numAdultos3059Hombres.Value);
                RegistrarVisitas(connection, 2, "Mujer", (int)numAdultos3059Mujeres.Value);

                RegistrarVisitas(connection, 3, "Hombre", (int)numJovenes1829Hombres.Value);
                RegistrarVisitas(connection, 3, "Mujer", (int)numJovenes1829Mujeres.Value);

                RegistrarVisitas(connection, 4, "Hombre", (int)numAdolescentes1317Hombres.Value);
                RegistrarVisitas(connection, 4, "Mujer", (int)numAdolescentes1317Mujeres.Value);

                RegistrarVisitas(connection, 5, "Hombre", (int)numNinos012Hombres.Value);
                RegistrarVisitas(connection, 5, "Mujer", (int)numNinos012Mujeres.Value);

                MessageBox.Show("Visitas registradas correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarVisitas(MySqlConnection connection, int rangoEdadId, string genero, int cantidad)
        {
            if (cantidad > 0)
            {
                string query = "INSERT INTO asistencia (rango_edad_id, genero, cantidad) " +
                              "VALUES (@rangoEdadId, @genero, @cantidad)";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@rangoEdadId", rangoEdadId);
                    cmd.Parameters.AddWithValue("@genero", genero);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool TodosLosCamposVacios()
        {
            return numAdultos60Hombres.Value == 0 && numAdultos60Mujeres.Value == 0 &&
                   numAdultos3059Hombres.Value == 0 && numAdultos3059Mujeres.Value == 0 &&
                   numJovenes1829Hombres.Value == 0 && numJovenes1829Mujeres.Value == 0 &&
                   numAdolescentes1317Hombres.Value == 0 && numAdolescentes1317Mujeres.Value == 0 &&
                   numNinos012Hombres.Value == 0 && numNinos012Mujeres.Value == 0;
        }

        private void LimpiarCampos()
        {
            numAdultos60Hombres.Value = 0;
            numAdultos60Mujeres.Value = 0;

            numAdultos3059Hombres.Value = 0;
            numAdultos3059Mujeres.Value = 0;

            numJovenes1829Hombres.Value = 0;
            numJovenes1829Mujeres.Value = 0;

            numAdolescentes1317Hombres.Value = 0;
            numAdolescentes1317Mujeres.Value = 0;

            numNinos012Hombres.Value = 0;
            numNinos012Mujeres.Value = 0;
        }

        private void ActualizarTotalesInterfaz(MySqlConnection connection)
        {
            try
            {
                string query = "SELECT " +
                              "SUM(CASE WHEN genero = 'Hombre' THEN cantidad ELSE 0 END) AS Total_Hombres, " +
                              "SUM(CASE WHEN genero = 'Mujer' THEN cantidad ELSE 0 END) AS Total_Mujeres, " +
                              "SUM(cantidad) AS Total_General " +
                              "FROM asistencia";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotalHombres.Text = reader["Total_Hombres"] != DBNull.Value ?
                                reader["Total_Hombres"].ToString() : "0";
                            lblTotalMujeres.Text = reader["Total_Mujeres"] != DBNull.Value ?
                                reader["Total_Mujeres"].ToString() : "0";
                            lblTotalGeneral.Text = reader["Total_General"] != DBNull.Value ?
                                reader["Total_General"].ToString() : "0";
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
                string query = "SELECT re.descripcion AS Rango_Edad, " +
                              "SUM(CASE WHEN a.genero = 'Hombre' THEN a.cantidad ELSE 0 END) AS Total_Hombres, " +
                              "SUM(CASE WHEN a.genero = 'Mujer' THEN a.cantidad ELSE 0 END) AS Total_Mujeres, " +
                              "SUM(a.cantidad) AS Total_General " +
                              "FROM asistencia a " +
                              "RIGHT JOIN rango_edad re ON a.rango_edad_id = re.id " +
                              "GROUP BY re.id, re.descripcion " +
                              "ORDER BY re.id";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    DataTable dt = new DataTable();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);

                    listBoxResumen.Items.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        listBoxResumen.Items.Add($"{row["Rango_Edad"]}: " +
                            $"{row["Total_Hombres"]} hombres, " +
                            $"{row["Total_Mujeres"]} mujeres, " +
                            $"{row["Total_General"]} total");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar resumen: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }
    }
}