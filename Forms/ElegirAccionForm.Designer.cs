namespace BibliotecaApp.Forms
{
    partial class ElegirAccionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cerrarSesionBtn = new Button();
            reporteMensualBtn = new Button();
            RegistroVisitasBtn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            registroMaterialesBtn = new Button();
            visitasBtn = new Button();
            prestamosBtn = new Button();
            lecturaBtn = new Button();
            serviciosDigitalesBtn = new Button();
            actividadesBtn = new Button();
            observacionesBtn = new Button();
            pictureBox2 = new PictureBox();
            usuarioLbl = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // cerrarSesionBtn
            // 
            cerrarSesionBtn.BackColor = Color.DarkRed;
            cerrarSesionBtn.FlatStyle = FlatStyle.Flat;
            cerrarSesionBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cerrarSesionBtn.ForeColor = Color.White;
            cerrarSesionBtn.Location = new Point(458, 12);
            cerrarSesionBtn.Name = "cerrarSesionBtn";
            cerrarSesionBtn.Size = new Size(119, 28);
            cerrarSesionBtn.TabIndex = 21;
            cerrarSesionBtn.Text = "Cerrar Sesión";
            cerrarSesionBtn.UseVisualStyleBackColor = false;
            cerrarSesionBtn.Click += cerrarSesionBtn_Click;
            // 
            // reporteMensualBtn
            // 
            reporteMensualBtn.BackColor = Color.DarkRed;
            reporteMensualBtn.FlatStyle = FlatStyle.Flat;
            reporteMensualBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            reporteMensualBtn.ForeColor = Color.White;
            reporteMensualBtn.Location = new Point(272, 46);
            reporteMensualBtn.Name = "reporteMensualBtn";
            reporteMensualBtn.Size = new Size(241, 28);
            reporteMensualBtn.TabIndex = 20;
            reporteMensualBtn.Text = "Reporte mensual";
            reporteMensualBtn.UseVisualStyleBackColor = false;
            reporteMensualBtn.Click += reporteMensualBtn_Click;
            // 
            // RegistroVisitasBtn
            // 
            RegistroVisitasBtn.BackColor = Color.DarkRed;
            RegistroVisitasBtn.FlatStyle = FlatStyle.Flat;
            RegistroVisitasBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegistroVisitasBtn.ForeColor = Color.White;
            RegistroVisitasBtn.Location = new Point(272, 80);
            RegistroVisitasBtn.Name = "RegistroVisitasBtn";
            RegistroVisitasBtn.Size = new Size(241, 30);
            RegistroVisitasBtn.TabIndex = 19;
            RegistroVisitasBtn.Text = "Registro de visitas";
            RegistroVisitasBtn.UseVisualStyleBackColor = false;
            RegistroVisitasBtn.Click += RegistroVisitasBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(68, 152);
            label1.Name = "label1";
            label1.Size = new Size(129, 22);
            label1.TabIndex = 18;
            label1.Text = "Elegir acción";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(26, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // registroMaterialesBtn
            // 
            registroMaterialesBtn.BackColor = Color.DarkRed;
            registroMaterialesBtn.FlatStyle = FlatStyle.Flat;
            registroMaterialesBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registroMaterialesBtn.ForeColor = Color.White;
            registroMaterialesBtn.Location = new Point(272, 116);
            registroMaterialesBtn.Name = "registroMaterialesBtn";
            registroMaterialesBtn.Size = new Size(241, 30);
            registroMaterialesBtn.TabIndex = 22;
            registroMaterialesBtn.Text = "Registro de materiales";
            registroMaterialesBtn.UseVisualStyleBackColor = false;
            registroMaterialesBtn.Click += registroMaterialesBtn_Click;
            // 
            // visitasBtn
            // 
            visitasBtn.BackColor = Color.DarkRed;
            visitasBtn.FlatStyle = FlatStyle.Flat;
            visitasBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            visitasBtn.ForeColor = Color.White;
            visitasBtn.Location = new Point(519, 80);
            visitasBtn.Name = "visitasBtn";
            visitasBtn.Size = new Size(241, 30);
            visitasBtn.TabIndex = 25;
            visitasBtn.Text = "Visitas guiadas";
            visitasBtn.UseVisualStyleBackColor = false;
            visitasBtn.Click += visitasBtn_Click;
            // 
            // prestamosBtn
            // 
            prestamosBtn.BackColor = Color.DarkRed;
            prestamosBtn.FlatStyle = FlatStyle.Flat;
            prestamosBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            prestamosBtn.ForeColor = Color.White;
            prestamosBtn.Location = new Point(272, 152);
            prestamosBtn.Name = "prestamosBtn";
            prestamosBtn.Size = new Size(241, 28);
            prestamosBtn.TabIndex = 26;
            prestamosBtn.Text = "Préstamos a domicilio";
            prestamosBtn.UseVisualStyleBackColor = false;
            prestamosBtn.Click += prestamosBtn_Click;
            // 
            // lecturaBtn
            // 
            lecturaBtn.BackColor = Color.DarkRed;
            lecturaBtn.FlatStyle = FlatStyle.Flat;
            lecturaBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lecturaBtn.ForeColor = Color.White;
            lecturaBtn.Location = new Point(519, 46);
            lecturaBtn.Name = "lecturaBtn";
            lecturaBtn.Size = new Size(241, 30);
            lecturaBtn.TabIndex = 27;
            lecturaBtn.Text = "Fomento al hábito de la lectura";
            lecturaBtn.UseVisualStyleBackColor = false;
            lecturaBtn.Click += lecturaBtn_Click;
            // 
            // serviciosDigitalesBtn
            // 
            serviciosDigitalesBtn.BackColor = Color.DarkRed;
            serviciosDigitalesBtn.FlatStyle = FlatStyle.Flat;
            serviciosDigitalesBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            serviciosDigitalesBtn.ForeColor = Color.White;
            serviciosDigitalesBtn.Location = new Point(519, 116);
            serviciosDigitalesBtn.Name = "serviciosDigitalesBtn";
            serviciosDigitalesBtn.Size = new Size(241, 30);
            serviciosDigitalesBtn.TabIndex = 28;
            serviciosDigitalesBtn.Text = "Módulo de servicios digitales";
            serviciosDigitalesBtn.UseVisualStyleBackColor = false;
            serviciosDigitalesBtn.Click += serviciosDigitalesBtn_Click;
            // 
            // actividadesBtn
            // 
            actividadesBtn.BackColor = Color.DarkRed;
            actividadesBtn.FlatStyle = FlatStyle.Flat;
            actividadesBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            actividadesBtn.ForeColor = Color.White;
            actividadesBtn.Location = new Point(519, 152);
            actividadesBtn.Name = "actividadesBtn";
            actividadesBtn.Size = new Size(241, 28);
            actividadesBtn.TabIndex = 29;
            actividadesBtn.Text = "Actividades artísticas y culturales";
            actividadesBtn.UseVisualStyleBackColor = false;
            actividadesBtn.Click += actividadesBtn_Click;
            // 
            // observacionesBtn
            // 
            observacionesBtn.BackColor = Color.DarkRed;
            observacionesBtn.FlatStyle = FlatStyle.Flat;
            observacionesBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            observacionesBtn.ForeColor = Color.White;
            observacionesBtn.Location = new Point(395, 186);
            observacionesBtn.Name = "observacionesBtn";
            observacionesBtn.Size = new Size(241, 28);
            observacionesBtn.TabIndex = 30;
            observacionesBtn.Text = "Observaciones";
            observacionesBtn.UseVisualStyleBackColor = false;
            observacionesBtn.Click += observacionesBtn_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user_icon;
            pictureBox2.Location = new Point(26, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 36);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 31;
            pictureBox2.TabStop = false;
            // 
            // usuarioLbl
            // 
            usuarioLbl.AutoSize = true;
            usuarioLbl.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            usuarioLbl.ForeColor = Color.Teal;
            usuarioLbl.Location = new Point(62, 12);
            usuarioLbl.Name = "usuarioLbl";
            usuarioLbl.Size = new Size(67, 21);
            usuarioLbl.TabIndex = 32;
            usuarioLbl.Text = "Usuario";
            // 
            // ElegirAccionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(766, 228);
            Controls.Add(usuarioLbl);
            Controls.Add(pictureBox2);
            Controls.Add(observacionesBtn);
            Controls.Add(actividadesBtn);
            Controls.Add(serviciosDigitalesBtn);
            Controls.Add(lecturaBtn);
            Controls.Add(prestamosBtn);
            Controls.Add(visitasBtn);
            Controls.Add(registroMaterialesBtn);
            Controls.Add(cerrarSesionBtn);
            Controls.Add(reporteMensualBtn);
            Controls.Add(RegistroVisitasBtn);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ElegirAccionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ElegirAccionForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cerrarSesionBtn;
        private Button reporteMensualBtn;
        private Button RegistroVisitasBtn;
        private Label label1;
        private PictureBox pictureBox1;
        private Button registroMaterialesBtn;
        private Button visitasBtn;
        private Button prestamosBtn;
        private Button lecturaBtn;
        private Button serviciosDigitalesBtn;
        private Button actividadesBtn;
        private Button observacionesBtn;
        private PictureBox pictureBox2;
        private Label usuarioLbl;
    }
}