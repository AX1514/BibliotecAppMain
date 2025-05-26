using BibliotecaApp.AccessData;
using BibliotecaApp.Forms;
using BibliotecaApp.Models;
using System;
using System.Windows.Forms;

namespace BibliotecaApp.Controllers
{
    public class AuthController
    {
        private readonly UsuarioDAO _usuarioDAO;

        public AuthController()
        {
            _usuarioDAO = new UsuarioDAO();
        }

        public void IniciarSesion(string nombre, string contraseña, Form currentForm)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Ingrese un usuario válido.");
                return;
            }

            if (string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Ingrese una contraseña válida.");
                return;
            }

            bool esValido = _usuarioDAO.ValidarUsuario(nombre, contraseña, currentForm);

            if (esValido)
            {
                currentForm.Invoke((MethodInvoker)delegate {
                    currentForm.Hide();
                    ElegirAccionForm elegirAccionForm = new ElegirAccionForm(nombre);
                    elegirAccionForm.Show();
                });
            }
        }

        public void RegistrarUsuario(string usuario, string contraseña, Form currentForm)
        {
            if (string.IsNullOrEmpty(usuario) || usuario == "Ingrese un usuario, por favor.")
            {
                MessageBox.Show("Por favor, ingrese un usuario válido.");
                return;
            }

            if (string.IsNullOrEmpty(contraseña) || contraseña == "Ingrese una contraseña, por favor.")
            {
                MessageBox.Show("Por favor, ingrese una contraseña válida.");
                return;
            }

            try
            {
                bool registrado = _usuarioDAO.RegistrarUsuario(usuario, contraseña);

                if (registrado)
                {
                    MessageBox.Show($"El usuario: '{usuario}' ha sido registrado.");
                    currentForm.Invoke((MethodInvoker)delegate {
                        currentForm.Hide();
                        LoginForm loginForm = new LoginForm();
                        loginForm.Show();
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}