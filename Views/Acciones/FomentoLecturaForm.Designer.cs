namespace BibliotecaApp.Forms.Acciones
{
    partial class FomentoLecturaForm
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
            volverBtn = new Button();
            pictureBox1 = new PictureBox();
            lblTotalHombres = new Label();
            lblTotalMujeres = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            numNinos012Mujeres = new NumericUpDown();
            numNinos012Hombres = new NumericUpDown();
            numAdolescentes1317Mujeres = new NumericUpDown();
            numAdolescentes1317Hombres = new NumericUpDown();
            numJovenes1829Mujeres = new NumericUpDown();
            numJovenes1829Hombres = new NumericUpDown();
            numAdultos3059Mujeres = new NumericUpDown();
            numAdultos3059Hombres = new NumericUpDown();
            registrarLecturaBtn = new Button();
            label2 = new Label();
            label1 = new Label();
            numAdultos60Mujeres = new NumericUpDown();
            numAdultos60Hombres = new NumericUpDown();
            label5 = new Label();
            label3 = new Label();
            numNinos012Actividades = new NumericUpDown();
            numAdolescentes1317Actividades = new NumericUpDown();
            numJovenes1829Actividades = new NumericUpDown();
            numAdultos3059Actividades = new NumericUpDown();
            numAdultos60Actividades = new NumericUpDown();
            label14 = new Label();
            lblTotalActividades = new Label();
            lblTotalAsistentes = new Label();
            label4 = new Label();
            listBoxResumen = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Mujeres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Hombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Mujeres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Hombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Mujeres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Hombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Mujeres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Hombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Mujeres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Hombres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Actividades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Actividades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Actividades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Actividades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Actividades).BeginInit();
            SuspendLayout();
            // 
            // volverBtn
            // 
            volverBtn.BackColor = Color.DarkRed;
            volverBtn.FlatStyle = FlatStyle.Flat;
            volverBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            volverBtn.ForeColor = Color.White;
            volverBtn.Location = new Point(12, 12);
            volverBtn.Name = "volverBtn";
            volverBtn.Size = new Size(68, 28);
            volverBtn.TabIndex = 44;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(678, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 142);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 110;
            pictureBox1.TabStop = false;
            // 
            // lblTotalHombres
            // 
            lblTotalHombres.AutoSize = true;
            lblTotalHombres.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalHombres.Location = new Point(436, 237);
            lblTotalHombres.Name = "lblTotalHombres";
            lblTotalHombres.Size = new Size(69, 19);
            lblTotalHombres.TabIndex = 109;
            lblTotalHombres.Text = "TOTAL H";
            // 
            // lblTotalMujeres
            // 
            lblTotalMujeres.AutoSize = true;
            lblTotalMujeres.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalMujeres.Location = new Point(554, 237);
            lblTotalMujeres.Name = "lblTotalMujeres";
            lblTotalMujeres.Size = new Size(73, 19);
            lblTotalMujeres.TabIndex = 108;
            lblTotalMujeres.Text = "TOTAL M";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Bahnschrift", 14.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.DarkRed;
            label11.Location = new Point(199, 233);
            label11.Name = "label11";
            label11.Size = new Size(86, 23);
            label11.TabIndex = 107;
            label11.Text = "TOTALES";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkRed;
            label10.Location = new Point(100, 205);
            label10.Name = "label10";
            label10.Size = new Size(185, 21);
            label10.TabIndex = 106;
            label10.Text = "Niños entre 0 y 12 años";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkRed;
            label9.Location = new Point(26, 179);
            label9.Name = "label9";
            label9.Size = new Size(259, 21);
            label9.TabIndex = 105;
            label9.Text = "Adolescentes entre 13 y 17 años";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkRed;
            label8.Location = new Point(9, 150);
            label8.Name = "label8";
            label8.Size = new Size(276, 21);
            label8.TabIndex = 104;
            label8.Text = "Adultos jóvenes entre 18 y 29 años";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkRed;
            label7.Location = new Point(72, 121);
            label7.Name = "label7";
            label7.Size = new Size(213, 21);
            label7.TabIndex = 103;
            label7.Text = "Adultos entre 30 y 59 años";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(58, 92);
            label6.Name = "label6";
            label6.Size = new Size(227, 21);
            label6.TabIndex = 102;
            label6.Text = "Adultos mayores de 60 años";
            // 
            // numNinos012Mujeres
            // 
            numNinos012Mujeres.Location = new Point(533, 211);
            numNinos012Mujeres.Name = "numNinos012Mujeres";
            numNinos012Mujeres.Size = new Size(115, 23);
            numNinos012Mujeres.TabIndex = 101;
            // 
            // numNinos012Hombres
            // 
            numNinos012Hombres.Location = new Point(412, 211);
            numNinos012Hombres.Name = "numNinos012Hombres";
            numNinos012Hombres.Size = new Size(115, 23);
            numNinos012Hombres.TabIndex = 100;
            // 
            // numAdolescentes1317Mujeres
            // 
            numAdolescentes1317Mujeres.Location = new Point(533, 182);
            numAdolescentes1317Mujeres.Name = "numAdolescentes1317Mujeres";
            numAdolescentes1317Mujeres.Size = new Size(115, 23);
            numAdolescentes1317Mujeres.TabIndex = 99;
            // 
            // numAdolescentes1317Hombres
            // 
            numAdolescentes1317Hombres.Location = new Point(412, 182);
            numAdolescentes1317Hombres.Name = "numAdolescentes1317Hombres";
            numAdolescentes1317Hombres.Size = new Size(115, 23);
            numAdolescentes1317Hombres.TabIndex = 98;
            // 
            // numJovenes1829Mujeres
            // 
            numJovenes1829Mujeres.Location = new Point(533, 153);
            numJovenes1829Mujeres.Name = "numJovenes1829Mujeres";
            numJovenes1829Mujeres.Size = new Size(115, 23);
            numJovenes1829Mujeres.TabIndex = 97;
            // 
            // numJovenes1829Hombres
            // 
            numJovenes1829Hombres.Location = new Point(412, 153);
            numJovenes1829Hombres.Name = "numJovenes1829Hombres";
            numJovenes1829Hombres.Size = new Size(115, 23);
            numJovenes1829Hombres.TabIndex = 96;
            // 
            // numAdultos3059Mujeres
            // 
            numAdultos3059Mujeres.Location = new Point(533, 124);
            numAdultos3059Mujeres.Name = "numAdultos3059Mujeres";
            numAdultos3059Mujeres.Size = new Size(115, 23);
            numAdultos3059Mujeres.TabIndex = 95;
            // 
            // numAdultos3059Hombres
            // 
            numAdultos3059Hombres.Location = new Point(412, 124);
            numAdultos3059Hombres.Name = "numAdultos3059Hombres";
            numAdultos3059Hombres.Size = new Size(115, 23);
            numAdultos3059Hombres.TabIndex = 94;
            // 
            // registrarLecturaBtn
            // 
            registrarLecturaBtn.BackColor = Color.DarkRed;
            registrarLecturaBtn.FlatStyle = FlatStyle.Flat;
            registrarLecturaBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarLecturaBtn.ForeColor = Color.White;
            registrarLecturaBtn.Location = new Point(353, 266);
            registrarLecturaBtn.Name = "registrarLecturaBtn";
            registrarLecturaBtn.Size = new Size(143, 42);
            registrarLecturaBtn.TabIndex = 91;
            registrarLecturaBtn.Text = "Registrar datos";
            registrarLecturaBtn.UseVisualStyleBackColor = false;
            registrarLecturaBtn.Click += registrarLecturaBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(554, 70);
            label2.Name = "label2";
            label2.Size = new Size(82, 22);
            label2.TabIndex = 90;
            label2.Text = "Mujeres";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(424, 71);
            label1.Name = "label1";
            label1.Size = new Size(93, 22);
            label1.TabIndex = 89;
            label1.Text = "Hombres";
            // 
            // numAdultos60Mujeres
            // 
            numAdultos60Mujeres.Location = new Point(533, 95);
            numAdultos60Mujeres.Name = "numAdultos60Mujeres";
            numAdultos60Mujeres.Size = new Size(115, 23);
            numAdultos60Mujeres.TabIndex = 88;
            // 
            // numAdultos60Hombres
            // 
            numAdultos60Hombres.Location = new Point(412, 95);
            numAdultos60Hombres.Name = "numAdultos60Hombres";
            numAdultos60Hombres.Size = new Size(115, 23);
            numAdultos60Hombres.TabIndex = 87;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(118, 14);
            label5.Name = "label5";
            label5.Size = new Size(378, 25);
            label5.TabIndex = 86;
            label5.Text = "FOMENTO AL HÁBITO DE LA LECTURA";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(479, 45);
            label3.Name = "label3";
            label3.Size = new Size(101, 22);
            label3.TabIndex = 85;
            label3.Text = "Asistentes";
            // 
            // numNinos012Actividades
            // 
            numNinos012Actividades.Location = new Point(291, 211);
            numNinos012Actividades.Name = "numNinos012Actividades";
            numNinos012Actividades.Size = new Size(115, 23);
            numNinos012Actividades.TabIndex = 115;
            // 
            // numAdolescentes1317Actividades
            // 
            numAdolescentes1317Actividades.Location = new Point(291, 182);
            numAdolescentes1317Actividades.Name = "numAdolescentes1317Actividades";
            numAdolescentes1317Actividades.Size = new Size(115, 23);
            numAdolescentes1317Actividades.TabIndex = 114;
            // 
            // numJovenes1829Actividades
            // 
            numJovenes1829Actividades.Location = new Point(291, 153);
            numJovenes1829Actividades.Name = "numJovenes1829Actividades";
            numJovenes1829Actividades.Size = new Size(115, 23);
            numJovenes1829Actividades.TabIndex = 113;
            // 
            // numAdultos3059Actividades
            // 
            numAdultos3059Actividades.Location = new Point(291, 124);
            numAdultos3059Actividades.Name = "numAdultos3059Actividades";
            numAdultos3059Actividades.Size = new Size(115, 23);
            numAdultos3059Actividades.TabIndex = 112;
            // 
            // numAdultos60Actividades
            // 
            numAdultos60Actividades.Location = new Point(291, 95);
            numAdultos60Actividades.Name = "numAdultos60Actividades";
            numAdultos60Actividades.Size = new Size(115, 23);
            numAdultos60Actividades.TabIndex = 111;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Century Gothic", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.DarkRed;
            label14.Location = new Point(291, 70);
            label14.Name = "label14";
            label14.Size = new Size(121, 22);
            label14.TabIndex = 116;
            label14.Text = "Actividades";
            // 
            // lblTotalActividades
            // 
            lblTotalActividades.AutoSize = true;
            lblTotalActividades.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalActividades.Location = new Point(316, 237);
            lblTotalActividades.Name = "lblTotalActividades";
            lblTotalActividades.Size = new Size(70, 19);
            lblTotalActividades.TabIndex = 117;
            lblTotalActividades.Text = "TOTAL A";
            // 
            // lblTotalAsistentes
            // 
            lblTotalAsistentes.AutoSize = true;
            lblTotalAsistentes.Font = new Font("Century Gothic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalAsistentes.Location = new Point(763, 183);
            lblTotalAsistentes.Name = "lblTotalAsistentes";
            lblTotalAsistentes.Size = new Size(78, 19);
            lblTotalAsistentes.TabIndex = 118;
            lblTotalAsistentes.Text = "TOTAL AS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 14.25F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(712, 157);
            label4.Name = "label4";
            label4.Size = new Size(187, 22);
            label4.TabIndex = 119;
            label4.Text = "TOTAL DE ASISTENTES";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // listBoxResumen
            // 
            listBoxResumen.Font = new Font("Bahnschrift SemiCondensed", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxResumen.FormattingEnabled = true;
            listBoxResumen.Location = new Point(654, 205);
            listBoxResumen.Name = "listBoxResumen";
            listBoxResumen.Size = new Size(308, 84);
            listBoxResumen.TabIndex = 120;
            // 
            // FomentoLecturaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 318);
            Controls.Add(listBoxResumen);
            Controls.Add(label4);
            Controls.Add(lblTotalAsistentes);
            Controls.Add(lblTotalActividades);
            Controls.Add(label14);
            Controls.Add(numNinos012Actividades);
            Controls.Add(numAdolescentes1317Actividades);
            Controls.Add(numJovenes1829Actividades);
            Controls.Add(numAdultos3059Actividades);
            Controls.Add(numAdultos60Actividades);
            Controls.Add(pictureBox1);
            Controls.Add(lblTotalHombres);
            Controls.Add(lblTotalMujeres);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(numNinos012Mujeres);
            Controls.Add(numNinos012Hombres);
            Controls.Add(numAdolescentes1317Mujeres);
            Controls.Add(numAdolescentes1317Hombres);
            Controls.Add(numJovenes1829Mujeres);
            Controls.Add(numJovenes1829Hombres);
            Controls.Add(numAdultos3059Mujeres);
            Controls.Add(numAdultos3059Hombres);
            Controls.Add(registrarLecturaBtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numAdultos60Mujeres);
            Controls.Add(numAdultos60Hombres);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FomentoLecturaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FomentoLecturaForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Mujeres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Hombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Mujeres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Hombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Mujeres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Hombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Mujeres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Hombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Mujeres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Hombres).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNinos012Actividades).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdolescentes1317Actividades).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJovenes1829Actividades).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos3059Actividades).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAdultos60Actividades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button volverBtn;
        private PictureBox pictureBox1;
        private Label lblTotalHombres;
        private Label lblTotalMujeres;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private NumericUpDown numNinos012Mujeres;
        private NumericUpDown numNinos012Hombres;
        private NumericUpDown numAdolescentes1317Mujeres;
        private NumericUpDown numAdolescentes1317Hombres;
        private NumericUpDown numJovenes1829Mujeres;
        private NumericUpDown numJovenes1829Hombres;
        private NumericUpDown numAdultos3059Mujeres;
        private NumericUpDown numAdultos3059Hombres;
        private Button registrarLecturaBtn;
        private Label label2;
        private Label label1;
        private NumericUpDown numAdultos60Mujeres;
        private NumericUpDown numAdultos60Hombres;
        private Label label5;
        private Label label3;
        private NumericUpDown numNinos012Actividades;
        private NumericUpDown numAdolescentes1317Actividades;
        private NumericUpDown numJovenes1829Actividades;
        private NumericUpDown numAdultos3059Actividades;
        private NumericUpDown numAdultos60Actividades;
        private Label label14;
        private Label lblTotalActividades;
        private Label lblTotalAsistentes;
        private Label label4;
        private ListBox listBoxResumen;
    }
}