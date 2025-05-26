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
    public partial class ActividadesForm : Form
    {
        public ActividadesForm()
        {
            InitializeComponent();
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            ElegirAccionForm elegirForm = new ElegirAccionForm("NombreUsuario");
            this.Hide();
            elegirForm.Show();
        }
    }
}
