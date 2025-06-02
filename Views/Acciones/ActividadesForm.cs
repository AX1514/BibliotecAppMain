using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BibliotecaApp.Forms.Acciones
{
    public partial class ActividadesForm : Form
    {
        private string _nombreUsuario;
        public ActividadesForm(string nombreUusario)
        {
            InitializeComponent();
            _nombreUsuario = nombreUusario;
        }

        private void volverBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            new ElegirAccionForm(_nombreUsuario).Show();
        }
    }
}
