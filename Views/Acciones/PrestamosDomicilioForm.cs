using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class PrestamosDomicilioForm : Form
    {
        private string _nombreUsuario;
        public PrestamosDomicilioForm(string nombreUsuario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }

        private void registrarLibrosbtn_Click(object sender, EventArgs e)
        {
            RegistrarLibrosForm registrarLibros = new RegistrarLibrosForm(_nombreUsuario);
            this.Hide();
            registrarLibros.Show();
        }
    }
}
