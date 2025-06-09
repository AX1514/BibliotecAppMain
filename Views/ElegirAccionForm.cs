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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BibliotecaApp.Forms
{
    public partial class ElegirAccionForm : Form
    {
        private string _nombreUsuario;
        public ElegirAccionForm(string nombreUsuario) // Constructor modificado
        {
            InitializeComponent();
            _nombreUsuario = nombreUsuario;
            usuarioLbl.Text = $"Usuario: {_nombreUsuario}";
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
            this.Close();
            loginForm.Show();
        }

        private void reporteMensualBtn_Click(object sender, EventArgs e)
        {
            ReporteMensualForm reporteMensualForm = new ReporteMensualForm(_nombreUsuario);
            this.Hide();
            reporteMensualForm.Show();
        }

        private void RegistroVisitasBtn_Click(object sender, EventArgs e)
        {
            RegistroVisitasForm registroAtendidosForm = new RegistroVisitasForm(_nombreUsuario);
            this.Hide();
            registroAtendidosForm.Show();
        }

        private void registroMaterialesBtn_Click(object sender, EventArgs e)
        {
            RegistroMaterialesForm registroMaterialesForm = new RegistroMaterialesForm(_nombreUsuario);
            this.Hide();
            registroMaterialesForm.Show();
        }

        private void prestamosBtn_Click(object sender, EventArgs e)
        {
            PrestamosDomicilioForm prestamosForm = new PrestamosDomicilioForm(_nombreUsuario);
            this.Hide();
            prestamosForm.Show();
        }

        private void lecturaBtn_Click(object sender, EventArgs e)
        {
            FomentoLecturaForm fomentoLecturaForm = new FomentoLecturaForm(_nombreUsuario);
            this.Hide();
            fomentoLecturaForm.Show();
        }

        private void visitasBtn_Click(object sender, EventArgs e)
        {
            VisitasGuiadasForm visitasForm = new VisitasGuiadasForm(_nombreUsuario);
            this.Hide();
            visitasForm.Show();
        }

        private void serviciosDigitalesBtn_Click(object sender, EventArgs e)
        {
            moduloServiciosDigitalesForm moduloServiciosDigitalesForm = new moduloServiciosDigitalesForm(_nombreUsuario);
            this.Hide();
            moduloServiciosDigitalesForm.Show();
        }

        private void actividadesBtn_Click(object sender, EventArgs e)
        {
            ActividadesForm actividadesForm = new ActividadesForm(_nombreUsuario);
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
