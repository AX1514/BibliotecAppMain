using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaApp.Forms
{
    public partial class ElegirAccionForm : Form
    {
        public ElegirAccionForm()
        {
            InitializeComponent();
        }

        private void cerrarSesionBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.Show();
        }

        private void reporteMensualBtn_Click(object sender, EventArgs e)
        {
            ReporteMensualForm reporteMensualForm = new ReporteMensualForm();
            this.Hide();
            reporteMensualForm.Show();
        }

        private void RegistroVisitasBtn_Click(object sender, EventArgs e)
        {
            RegistroAtendidosForm registroAtendidosForm = new RegistroAtendidosForm();
            this.Hide();
            registroAtendidosForm.Show();
        }

        private void registroMaterialesBtn_Click(object sender, EventArgs e)
        {
            RegistroMaterialesForm registroMaterialesForm = new RegistroMaterialesForm();
            this.Hide();
            registroMaterialesForm.Show();
        }
    }
}
