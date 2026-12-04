using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class FomentoLecturaForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = "Server=localhost;Database=bibliotecaMain;Uid=root;Pwd=;";

        public FomentoLecturaForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
            CargarTotales();
            CargarResumen();
        }

        private void registrarLecturaBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (TodosLosCamposVacios())
                {
                    MessageBox.Show("Por favor ingrese al menos un dato.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    InsertarDatosLectura(connection);
                    CargarTotales();
                    CargarResumen();
                    LimpiarCampos();
                    MessageBox.Show("Datos registrados correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertarDatosLectura(MySqlConnection connection)
        {
            RegistrarLectura(connection, 5, (int)numNinos012Actividades.Value, (int)numNinos012Hombres.Value, (int)numNinos012Mujeres.Value);
            RegistrarLectura(connection, 4, (int)numAdolescentes1317Actividades.Value, (int)numAdolescentes1317Hombres.Value, (int)numAdolescentes1317Mujeres.Value);
            RegistrarLectura(connection, 3, (int)numJovenes1829Actividades.Value, (int)numJovenes1829Hombres.Value, (int)numJovenes1829Mujeres.Value);
            RegistrarLectura(connection, 2, (int)numAdultos3059Actividades.Value, (int)numAdultos3059Hombres.Value, (int)numAdultos3059Mujeres.Value);
            RegistrarLectura(connection, 1, (int)numAdultos60Actividades.Value, (int)numAdultos60Hombres.Value, (int)numAdultos60Mujeres.Value);
        }

        private void RegistrarLectura(MySqlConnection connection, int grupoEdadId, int actividades, int hombres, int mujeres)
        {
            if (actividades > 0 || hombres > 0 || mujeres > 0)
            {
                string query = "INSERT INTO LecturaAsistentes (fecha, grupo_edad_id, actividades, hombres, mujeres) " +
                               "VALUES (@fecha, @grupoEdadId, @actividades, @hombres, @mujeres)";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Today);
                    cmd.Parameters.AddWithValue("@grupoEdadId", grupoEdadId);
                    cmd.Parameters.AddWithValue("@actividades", actividades);
                    cmd.Parameters.AddWithValue("@hombres", hombres);
                    cmd.Parameters.AddWithValue("@mujeres", mujeres);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool TodosLosCamposVacios()
        {
            return numNinos012Actividades.Value == 0 && numNinos012Hombres.Value == 0 && numNinos012Mujeres.Value == 0 &&
                   numAdolescentes1317Actividades.Value == 0 && numAdolescentes1317Hombres.Value == 0 && numAdolescentes1317Mujeres.Value == 0 &&
                   numJovenes1829Actividades.Value == 0 && numJovenes1829Hombres.Value == 0 && numJovenes1829Mujeres.Value == 0 &&
                   numAdultos3059Actividades.Value == 0 && numAdultos3059Hombres.Value == 0 && numAdultos3059Mujeres.Value == 0 &&
                   numAdultos60Actividades.Value == 0 && numAdultos60Hombres.Value == 0 && numAdultos60Mujeres.Value == 0;
        }

        private void LimpiarCampos()
        {
            numNinos012Actividades.Value = numNinos012Hombres.Value = numNinos012Mujeres.Value = 0;
            numAdolescentes1317Actividades.Value = numAdolescentes1317Hombres.Value = numAdolescentes1317Mujeres.Value = 0;
            numJovenes1829Actividades.Value = numJovenes1829Hombres.Value = numJovenes1829Mujeres.Value = 0;
            numAdultos3059Actividades.Value = numAdultos3059Hombres.Value = numAdultos3059Mujeres.Value = 0;
            numAdultos60Actividades.Value = numAdultos60Hombres.Value = numAdultos60Mujeres.Value = 0;
        }

        private void CargarTotales()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT SUM(actividades) AS Total_Actividades, SUM(hombres) AS Total_Hombres, SUM(mujeres) AS Total_Mujeres, " +
                               "SUM(hombres + mujeres) AS Total_Asistentes FROM LecturaAsistentes";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalActividades.Text = reader["Total_Actividades"]?.ToString() ?? "0";
                        lblTotalHombres.Text = reader["Total_Hombres"]?.ToString() ?? "0";
                        lblTotalMujeres.Text = reader["Total_Mujeres"]?.ToString() ?? "0";
                        lblTotalAsistentes.Text = reader["Total_Asistentes"]?.ToString() ?? "0";
                    }
                }
            }
        }

        private void CargarResumen()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT g.descripcion, SUM(l.actividades) AS Actividades, SUM(l.hombres) AS Hombres, " +
                               "SUM(l.mujeres) AS Mujeres, SUM(l.hombres + l.mujeres) AS Total " +
                               "FROM LecturaAsistentes l " +
                               "JOIN GrupoEdad g ON l.grupo_edad_id = g.id " +
                               "GROUP BY g.id, g.descripcion ORDER BY g.id";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    DataTable dt = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(dt);

                    listBoxResumen.Items.Clear();
                    foreach (DataRow row in dt.Rows)
                    {
                        listBoxResumen.Items.Add($"{row["descripcion"]}: " +
                            $"{row["Actividades"]} actividades, " +
                            $"{row["Hombres"]} hombres, {row["Mujeres"]} mujeres, total {row["Total"]}");
                    }
                }
            }
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }
    }
}