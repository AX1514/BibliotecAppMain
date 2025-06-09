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

namespace BibliotecaApp.Forms
{
    public partial class RegistroMaterialesForm : Form
    {
        private string _nombreUsuario;

        public RegistroMaterialesForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;

        }

        private void registrarMaterialesBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string conexion = DatabaseConfig.ConnectionString;

                using (MySqlConnection conn = new MySqlConnection(conexion))
                {
                    conn.Open();

                    string query = @"INSERT INTO materiales (
                     coleccion_general, coleccion_consulta, coleccion_infantil,
                     publicaciones, audiovisual, ludoteca, braille,
                     coleccion_estatal, coleccion_especial, otra)
                     VALUES (@coleccionGeneral, @coleccionConsulta, @coleccionInfantil,
                          @publicaciones, @audiovisual, @ludoteca, @braille,
                          @coleccionEstatal, @coleccionEspecial, @otra)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@coleccionGeneral", coleccionGeneralNum.Value);
                        cmd.Parameters.AddWithValue("@coleccionConsulta", coleccionConsultaNum.Value);
                        cmd.Parameters.AddWithValue("@coleccionInfantil", coleccionInfantilNum.Value);
                        cmd.Parameters.AddWithValue("@publicaciones", publicacionesPeriodicasNum.Value);
                        cmd.Parameters.AddWithValue("@audiovisual", audiovisualNum.Value);
                        cmd.Parameters.AddWithValue("@ludoteca", ludotecaNum.Value);
                        cmd.Parameters.AddWithValue("@braille", brailleNum.Value);
                        cmd.Parameters.AddWithValue("@coleccionEstatal", coleccionEstatalNum.Value);
                        cmd.Parameters.AddWithValue("@coleccionEspecial", coleccionEspecialNum.Value);
                        cmd.Parameters.AddWithValue("@otra", otraTxt.Text);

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


        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }


    }
}