using BibliotecaApp.AccessData;
using BibliotecaApp.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;
namespace BibliotecaApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void iniciarSesionBtn_Click(object sender, EventArgs e)
        {
            string nombre = usuarioTxt.Text.Trim();
            string contraseña = contraTxt.Text.Trim();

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
            // UsuarioDAO
            UsuarioDAO usuarioDAO = new UsuarioDAO();

            usuarioDAO.ValidarUsuario(nombre, contraseña, this);
        }

        private void registrarseBtn_Click(object sender, EventArgs e)
        {
            RegistroForm registroForm = new RegistroForm();
            this.Hide();
            registroForm.Show();
        }

        private void usuarioTxt_Enter(object sender, EventArgs e)
        {
            if (usuarioTxt.Text == "Ingrese un usuario, por favor.")
            {
                usuarioTxt.Text = "";
                usuarioTxt.ForeColor = Color.Black;
            }
        }

        private void contraTxt_Enter(object sender, EventArgs e)
        {

            if (contraTxt.Text == "Ingrese una contraseña, por favor.")
            {
                contraTxt.Text = "";
                contraTxt.ForeColor = Color.Black;
                contraTxt.UseSystemPasswordChar = true;
            }
        }

        private void mostrarContraCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (mostrarContraCheckBox.Checked)
            {
                contraTxt.UseSystemPasswordChar = false;
            }
            else
            {
                contraTxt.UseSystemPasswordChar = true;
            }
        }

        private void limpiarCamposLbl_Click(object sender, EventArgs e)
        {
            usuarioTxt.Text = "";
            contraTxt.Text = "";
            usuarioTxt.Focus();
        }

        private void cerrarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
