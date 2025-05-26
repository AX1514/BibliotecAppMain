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
        public PrestamosDomicilioForm()
        {
            InitializeComponent();
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            ElegirAccionForm elegirAccionForm = new ElegirAccionForm("NombreUsuario");
            this.Hide();
            elegirAccionForm.Show();
        }

        private void registrarLibrosbtn_Click(object sender, EventArgs e)
        {
            RegistrarLibrosForm registrarLibros = new RegistrarLibrosForm();
            this.Hide();
            registrarLibros.Show();
        }
    }
}
