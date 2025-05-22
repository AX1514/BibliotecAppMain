using MySql.Data.MySqlClient;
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
            string nombre, contraseña;
            nombre = usuarioTxt.Text;
            contraseña = contraTxt.Text;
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
            String sql = "select usuario, contrasena from usuarios where usuario = '" + nombre + "' AND contrasena = '" + contraseña + "' ";
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader read = cmd.ExecuteReader();
            if (read.Read())
            {
                this.Hide();
                MessageBox.Show("Bienvenido " + nombre);
            } else
            {
                MessageBox.Show("No existe el usuario: " + nombre);
            }
        }
    }
}
