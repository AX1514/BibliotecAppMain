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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class ActividadesForm : Form
    {
        private string _nombreUsuario;
        private string connectionString = DatabaseConfig.ConnectionString;
        public ActividadesForm(string nombreUusario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUusario;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }

        private void registrarActividadesBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string conexion = DatabaseConfig.ConnectionString;

                using (MySqlConnection conn = new MySqlConnection(conexion))
                {
                    conn.Open();

                    string query = @"INSERT INTO Asistentes (
                           actividad, categoria_edad, hombres, mujeres, observaciones
                           ) VALUES (
                          @actividad, @categoriaEdad, @hombres, @mujeres, @observaciones
                      );";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Adultos mayores de 60 años
                        cmd.Parameters.AddWithValue("@actividad", actividadesAdultos60Num.Text);
                        cmd.Parameters.AddWithValue("@categoriaEdad", "Adultos mayores de 60 años");
                        cmd.Parameters.AddWithValue("@hombres", (int)adultosHombres60Num.Value);
                        cmd.Parameters.AddWithValue("@mujeres", (int)AdultosMujeres60Num.Value);
                        cmd.Parameters.AddWithValue("@observaciones", observacionesTxt.Text);

                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // Adultos entre 30 y 59 años
                        cmd.Parameters.AddWithValue("@actividad", actividadesAdultos30Num.Text);
                        cmd.Parameters.AddWithValue("@categoriaEdad", "Adultos entre 30 y 59 años");
                        cmd.Parameters.AddWithValue("@hombres", (int)adultosHombres30Num.Value);
                        cmd.Parameters.AddWithValue("@mujeres", (int)AdultosMujeres30Num.Value);
                        cmd.Parameters.AddWithValue("@observaciones", observacionesTxt.Text);

                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // Adultos jóvenes entre 18 y 29 años
                        cmd.Parameters.AddWithValue("@actividad", actividadesAdultos18Num.Text);
                        cmd.Parameters.AddWithValue("@categoriaEdad", "Adultos jóvenes entre 18 y 29 años");
                        cmd.Parameters.AddWithValue("@hombres", (int)adultosHombres18Num.Value);
                        cmd.Parameters.AddWithValue("@mujeres", (int)AdultosMujeres18Num.Value);
                        cmd.Parameters.AddWithValue("@observaciones", observacionesTxt.Text);

                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // Adolescentes entre 13 y 17 años
                        cmd.Parameters.AddWithValue("@actividad", actividadesAdolescentesNum.Text);
                        cmd.Parameters.AddWithValue("@categoriaEdad", "Adolescentes entre 13 y 17 años");
                        cmd.Parameters.AddWithValue("@hombres", (int)adolescentesHombres13Num.Value);
                        cmd.Parameters.AddWithValue("@mujeres", (int)adolescentesMujeres13Num.Value);
                        cmd.Parameters.AddWithValue("@observaciones", observacionesTxt.Text);

                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();

                        // Niños entre 0 y 12 años
                        cmd.Parameters.AddWithValue("@actividad", actividadesNinosNum.Text);
                        cmd.Parameters.AddWithValue("@categoriaEdad", "Niños entre 0 y 12 años");
                        cmd.Parameters.AddWithValue("@hombres", (int)ninosHombresNum.Value);
                        cmd.Parameters.AddWithValue("@mujeres", (int)ninosMujeresNum.Value);
                        cmd.Parameters.AddWithValue("@observaciones", observacionesTxt.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Datos guardados con éxito");
                #region suma actividades
                int totalA = 0;


                totalA += (int)actividadesAdultos60Num.Value;
                totalA += (int)actividadesAdultos30Num.Value;
                totalA += (int)actividadesAdultos18Num.Value;
                totalA += (int)actividadesAdolescentesNum.Value;
                totalA += (int)actividadesNinosNum.Value;


                totalActividadesLbl.Text = $"TotalA: {totalA}";

                #endregion
                #region sumaHombres
                int totalH = 0;


                totalH += (int)adultosHombres60Num.Value;
                totalH += (int)adultosHombres30Num.Value;
                totalH += (int)adultosHombres18Num.Value;
                totalH += (int)adolescentesHombres13Num.Value;
                totalH += (int)ninosHombresNum.Value;


                totalHombresLbl.Text = $"TotalH {totalH}";

                #endregion
                #region sumaMujeres
                int totalM = 0;


                totalM += (int)AdultosMujeres60Num.Value;
                totalM += (int)AdultosMujeres30Num.Value;
                totalM += (int)AdultosMujeres18Num.Value;
                totalM += (int)adolescentesMujeres13Num.Value;
                totalM += (int)ninosMujeresNum.Value;


                totalMujeresLbl.Text = $"TotalM: {totalM}";

                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message);
            }
        }
    }
}

