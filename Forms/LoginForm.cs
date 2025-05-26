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

            MySqlConnection con = new MySqlConnection("server = 127.0.0.1; Database = biblioteca; User Id = root; password = 12345");
            try
            {
                con.Open();
                string sql = "SELECT usuario, contrasena FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@usuario", nombre);
                cmd.Parameters.AddWithValue("@contrasena", contraseña);

                MySqlDataReader read = cmd.ExecuteReader();
                if (read.Read())
                {
                    this.Hide();
                    MessageBox.Show("Bienvenido, " + nombre);
                    ElegirAccionForm elegirAccionForm = new ElegirAccionForm(nombre); // Pasa el nombre
                    elegirAccionForm.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        /*
        private void iniciarSesionBtn_Click(object sender, EventArgs e)
        {
            string nombre = usuarioTxt.Text.Trim();
            string contraseña = contraTxt.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || nombre == "Ingrese un usuario, por favor.")
            {
                MessageBox.Show("Por favor, ingrese un usuario válido.");
                return;
            }

            if (string.IsNullOrEmpty(contraseña) || contraseña == "Ingrese una contraseña, por favor.")
            {
                MessageBox.Show("Por favor, ingrese una contraseña válida.");
                return;
            }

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
            string sql = "SELECT usuario, contrasena FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@usuario", nombre);
            cmd.Parameters.AddWithValue("@contrasena", contraseña);

            MySqlDataReader read = cmd.ExecuteReader();
            if (read.Read())
            {
                this.Hide();
                MessageBox.Show("Bienvenido " + nombre);
                ElegirAccionForm elegirAccionForm = new ElegirAccionForm();
                elegirAccionForm.Show();
            }
            else
            {
                MessageBox.Show("No existe el usuario: " + nombre);
            }


        }
        */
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
