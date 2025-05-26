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
        private string connectionString = "server=127.0.0.1;Database=biblioteca;User Id=root;password=12345";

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
                            MessageBox.Show("Bienvenido, " + usuario);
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

        public bool RegistrarUsuario(string usuario, string contraseña)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string sql = "INSERT INTO usuarios (usuario, contrasena) VALUES (@usuario, @contrasena)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@usuario", usuario.Trim());
                    cmd.Parameters.AddWithValue("@contrasena", contraseña.Trim());

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex)
                {
                    throw new Exception("Error al registrar usuario: " + ex.Message);
                }
            }
        }
    }
}