using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibliotecaApp.Forms
{
    public partial class RegistroForm : Form
    {
        public RegistroForm()
        {
            InitializeComponent();
        }

        private void RegistrarUsuarioBtn_Click(object sender, EventArgs e)
        {
            string usuario = usuarioRegTxt.Text;
            string contrasena = contraRegTxt.Text;

            MySqlConnection con = new MySqlConnection("server = 127.0.0.1; Database = biblioteca; User Id = root; password = 12345");
            try
            {
                con.Open();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                throw;
            }
            string sql = "INSERT INTO usuarios (usuario, contrasena) VALUES (@usuario, @contrasena)";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@usuario", usuarioRegTxt.Text.Trim());
            cmd.Parameters.AddWithValue("@contrasena", contraRegTxt.Text.Trim());

            if (string.IsNullOrEmpty(usuario) || usuario == "Ingrese un usuario, por favor.")
            {
                MessageBox.Show("Por favor, ingrese un usuario válido.");
                return;
            }

            if (string.IsNullOrEmpty(contrasena) || contrasena == "Ingrese una contraseña, por favor.")
            {
                MessageBox.Show("Por favor, ingrese una contraseña válida.");
                return;
            }

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("El usuario: '" + usuarioRegTxt.Text + "' ha sido registrado.");
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                throw;
            }
        }

        private void mostrarContraCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (mostrarContraCheckBox.Checked)
            {
                contraRegTxt.UseSystemPasswordChar = false;
            }
            else
            {
                contraRegTxt.UseSystemPasswordChar = true;
            }
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.Show();
        }
    }
}
