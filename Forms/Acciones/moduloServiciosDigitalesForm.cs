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
    public partial class moduloServiciosDigitalesForm : Form
    {
        public moduloServiciosDigitalesForm()
        {
            InitializeComponent();
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            ElegirAccionForm elegirAccionForm = new ElegirAccionForm("NombreUsuario");
            this.Hide();
            elegirAccionForm.Show();
        }
    }
}
