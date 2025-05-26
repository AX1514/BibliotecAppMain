using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BibliotecaApp.Forms.Acciones;
using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public partial class ElegirAccionForm : Form
    {

        public ElegirAccionForm(string nombreUsuario) // Constructor modificado
        {
            InitializeComponent();
            usuarioLbl.Text = $"Bienvenido, {nombreUsuario}"; // Muestra el nombre en el label
        }

        /*
        public ElegirAccionForm()
        {
            InitializeComponent();
            usuarioLbl.Text = $"Bienvenido, usuario";
        } */

        private void cerrarSesionBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Hasta pronto!"); // Mensaje sin el label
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

        private void prestamosBtn_Click(object sender, EventArgs e)
        {
            PrestamosDomicilioForm prestamosDomicilioForm = new PrestamosDomicilioForm();
            this.Hide();
            prestamosDomicilioForm.Show();
        }

        private void lecturaBtn_Click(object sender, EventArgs e)
        {
            FomentoLecturaForm fomentoLecturaForm = new FomentoLecturaForm();
            this.Hide();
            fomentoLecturaForm.Show();
        }

        private void visitasBtn_Click(object sender, EventArgs e)
        {
            VisitasForm visitasForm = new VisitasForm();
            this.Hide();
            visitasForm.Show();
        }

        private void serviciosDigitalesBtn_Click(object sender, EventArgs e)
        {
            moduloServiciosDigitalesForm moduloServiciosDigitalesForm = new moduloServiciosDigitalesForm();
            this.Hide();
            moduloServiciosDigitalesForm.Show();
        }

        private void actividadesBtn_Click(object sender, EventArgs e)
        {
            ActividadesForm actividadesForm = new ActividadesForm();
            this.Hide();
            actividadesForm.Show();
        }

        // Explicación profesor - Similar a "session_start();" de PHP
       /* private void ElegirAccionForm_Load(object sender, EventArgs e)
        {
            usuarioLbl.Text = Usuario.
        }*/
    }
}
