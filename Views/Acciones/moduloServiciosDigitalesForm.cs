using BibliotecaApp.AccessData;
using MySql.Data.MySqlClient;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class moduloServiciosDigitalesForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = DatabaseConfig.ConnectionString;
        public moduloServiciosDigitalesForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }

        private void registrarLecturaBtn_Click(object sender, EventArgs e)
        {
            var edades = new[]
    {
        new { Categoria = "Niños entre 0 y 12 años", Hombres = (int)hombres0a12Num.Value, Mujeres = (int)mujeres0a12Num.Value, Cursos = (int)cursos0a12Num.Value, AsistentesCurso = (int)asistentes0a12Num.Value },
        new { Categoria = "Adolescentes entre 13 y 17 años", Hombres = (int)hombres13a17Num.Value, Mujeres = (int)mujeres13a17Num.Value, Cursos = (int)cursos13a17Num.Value, AsistentesCurso = (int)asistentes13a17Num.Value },
        new { Categoria = "Adultos jóvenes entre 18 y 29 años", Hombres = (int)hombres18a29Num.Value, Mujeres = (int)mujeres18a29Num.Value, Cursos = (int)cursos18a29Num.Value, AsistentesCurso = (int)asistentes18a29Num.Value },
        new { Categoria = "Adultos entre 30 y 59 años", Hombres = (int)hombres30a59Num.Value, Mujeres = (int)mujeres30a59Num.Value, Cursos = (int)cursos30a59Num.Value, AsistentesCurso = (int)asistentes30a59Num.Value },
        new { Categoria = "Adultos mayores de 60 años", Hombres = (int)hombres60Num.Value, Mujeres = (int)mujeres60Num.Value, Cursos = (int)cursos60Num.Value, AsistentesCurso = (int)asistentes60Num.Value }
    };

            try
            {
                string conexion = DatabaseConfig.ConnectionString;

                using (MySqlConnection conn = new MySqlConnection(conexion))
                {
                    conn.Open();

                    foreach (var edad in edades)
                    {
                        string query = "INSERT INTO ServiciosDigitales (categoria_edad, hombres, mujeres, cursos_realizados, asistentes_a_cursos) " +
               "VALUES (@categoria, @hombres, @mujeres, @cursos, @asistentesCurso)";


                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@categoria", edad.Categoria);
                            cmd.Parameters.AddWithValue("@hombres", edad.Hombres);
                            cmd.Parameters.AddWithValue("@mujeres", edad.Mujeres);
                            cmd.Parameters.AddWithValue("@cursos", edad.Cursos);
                            cmd.Parameters.AddWithValue("@asistentesCurso", edad.AsistentesCurso);

                            cmd.ExecuteNonQuery();
                        }

                        // Añadir resumen al ListBox
                        listBoxResumen.Items.Add($"{edad.Categoria} - H: {edad.Hombres}, M: {edad.Mujeres}, Cursos: {edad.Cursos}, Asist. a cursos: {edad.AsistentesCurso}");
                    }

                    MessageBox.Show("Datos registrados correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message);
            }
            #region sumalabels
            int totalH = 0;


            totalH += (int)hombres60Num.Value;
            totalH += (int)hombres30a59Num.Value;
            totalH += (int)hombres18a29Num.Value;
            totalH += (int)hombres13a17Num.Value;
            totalH += (int)hombres0a12Num.Value;


            lblTotalH.Text = $"TotalH {totalH}";


            int totalM = 0;


            totalM += (int)mujeres60Num.Value;
            totalM += (int)mujeres30a59Num.Value;
            totalM += (int)mujeres18a29Num.Value;
            totalM += (int)mujeres13a17Num.Value;
            totalM += (int)mujeres0a12Num.Value;


            lblTotalM.Text = $"TotalH {totalM}";
            #endregion
        }
    }
}