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
using BibliotecaApp.Controllers;
using MySql.Data.MySqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BibliotecaApp.Forms
{
    public partial class RegistroForm : Form
    {
        private readonly AuthController _authController;

        public RegistroForm()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        private void RegistrarUsuarioBtn_Click(object sender, EventArgs e)
        {
            string usuario = usuarioRegTxt.Text;
            string contrasena = contraRegTxt.Text;

            // Validaciones más estrictas
            if (string.IsNullOrWhiteSpace(usuario) || usuario.Length < 4)
            {
                MessageBox.Show("El usuario debe tener al menos 4 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.");
                return;
            }

            _authController.RegistrarUsuario(usuario, contrasena, this);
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
