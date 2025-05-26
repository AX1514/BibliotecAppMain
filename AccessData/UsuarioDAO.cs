using BibliotecaApp.Forms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibliotecaApp.AccessData
{
    internal class UsuarioDAO
    {
        private string connectionString = " server = 127.0.0.1; Database = biblioteca; User Id = root; password = 12345";

        public bool ValidarUsuario(string usuario, string contraseña, Form currentForm)
        {
            bool esValido = false;

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string sql = "SELECT usuario FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@contrasena", contraseña);

                    using (MySqlDataReader read = cmd.ExecuteReader())
                    {
                        if (read.Read())
                        {
                            esValido = true;
                            currentForm.Invoke((MethodInvoker)delegate {
                                currentForm.Hide();
                                MessageBox.Show("Bienvenido, " + usuario);
                                ElegirAccionForm elegirAccionForm = new ElegirAccionForm(usuario);
                                elegirAccionForm.Show();
                            });
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrectos.");
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            return esValido;
        }

        public bool RegistrarUsuario(string usuario, string contraseña, Form currentForm)
        {
            bool registrado = false;
        }
    }
}