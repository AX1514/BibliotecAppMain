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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cerrarSesionBtn
            // 
            cerrarSesionBtn.BackColor = Color.DarkRed;
            cerrarSesionBtn.FlatStyle = FlatStyle.Flat;
            cerrarSesionBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cerrarSesionBtn.ForeColor = Color.White;
            cerrarSesionBtn.Location = new Point(394, 12);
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
            RegistroVisitasBtn.Location = new Point(272, 83);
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
            label1.Location = new Point(53, 116);
            label1.Name = "label1";
            label1.Size = new Size(129, 22);
            label1.TabIndex = 18;
            label1.Text = "Elegir acción";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // ElegirAccionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(529, 147);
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cerrarSesionBtn;
        private Button reporteMensualBtn;
        private Button RegistroVisitasBtn;
        private Label label1;
        private PictureBox pictureBox1;
    }
}