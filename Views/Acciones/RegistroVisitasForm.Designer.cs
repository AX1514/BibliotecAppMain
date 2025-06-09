namespace BibliotecaApp.Forms
{
    partial class RegistroVisitasForm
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
            nivelAcademicoCmb = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            ocupacionCmb = new ComboBox();
            label3 = new Label();
            generoCmb = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            registrarBtn = new Button();
            pictureBox1 = new PictureBox();
            nombreTxt = new TextBox();
            label6 = new Label();
            edadNum = new NumericUpDown();
            label7 = new Label();
            discapacidadSiChk = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)edadNum).BeginInit();
            SuspendLayout();
            // 
            // volverBtn
            // 
            volverBtn.BackColor = Color.DarkRed;
            volverBtn.FlatStyle = FlatStyle.Flat;
            volverBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            volverBtn.ForeColor = Color.White;
            volverBtn.Location = new Point(12, 12);
            volverBtn.Name = "volverBtn";
            volverBtn.Size = new Size(68, 28);
            volverBtn.TabIndex = 22;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // nivelAcademicoCmb
            // 
            nivelAcademicoCmb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nivelAcademicoCmb.FormattingEnabled = true;
            nivelAcademicoCmb.Items.AddRange(new object[] { "Preescolar", "Primaria", "Secundaria", "Bachillerato o preparatoria", "Licenciatura", "Posgrado" });
            nivelAcademicoCmb.Location = new Point(591, 80);
            nivelAcademicoCmb.Name = "nivelAcademicoCmb";
            nivelAcademicoCmb.Size = new Size(241, 24);
            nivelAcademicoCmb.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(626, 55);
            label1.Name = "label1";
            label1.Size = new Size(150, 24);
            label1.TabIndex = 24;
            label1.Text = "Nivel académico";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(651, 114);
            label2.Name = "label2";
            label2.Size = new Size(103, 24);
            label2.TabIndex = 25;
            label2.Text = "Ocupación";
            // 
            // ocupacionCmb
            // 
            ocupacionCmb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ocupacionCmb.FormattingEnabled = true;
            ocupacionCmb.Items.AddRange(new object[] { "Hogar", "Trabajador", "Estudiante", "Desocupado" });
            ocupacionCmb.Location = new Point(626, 139);
            ocupacionCmb.Name = "ocupacionCmb";
            ocupacionCmb.Size = new Size(151, 24);
            ocupacionCmb.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(152, 114);
            label3.Name = "label3";
            label3.Size = new Size(74, 24);
            label3.TabIndex = 27;
            label3.Text = "Género";
            // 
            // generoCmb
            // 
            generoCmb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            generoCmb.FormattingEnabled = true;
            generoCmb.Items.AddRange(new object[] { "Hombre", "Mujer" });
            generoCmb.Location = new Point(124, 139);
            generoCmb.Name = "generoCmb";
            generoCmb.Size = new Size(129, 24);
            generoCmb.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(404, 114);
            label4.Name = "label4";
            label4.Size = new Size(123, 24);
            label4.TabIndex = 29;
            label4.Text = "Discapacidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(424, 9);
            label5.Name = "label5";
            label5.Size = new Size(227, 25);
            label5.TabIndex = 30;
            label5.Text = "DATOS DEL VISITANTE";
            // 
            // registrarBtn
            // 
            registrarBtn.BackColor = Color.DarkRed;
            registrarBtn.FlatStyle = FlatStyle.Flat;
            registrarBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarBtn.ForeColor = Color.White;
            registrarBtn.Location = new Point(903, 154);
            registrarBtn.Name = "registrarBtn";
            registrarBtn.Size = new Size(141, 43);
            registrarBtn.TabIndex = 32;
            registrarBtn.Text = "Registrar datos del visitante";
            registrarBtn.UseVisualStyleBackColor = false;
            registrarBtn.Click += registrarBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(857, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // nombreTxt
            // 
            nombreTxt.Location = new Point(42, 80);
            nombreTxt.Name = "nombreTxt";
            nombreTxt.Size = new Size(307, 23);
            nombreTxt.TabIndex = 34;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(150, 53);
            label6.Name = "label6";
            label6.Size = new Size(79, 24);
            label6.TabIndex = 35;
            label6.Text = "Nombre";
            // 
            // edadNum
            // 
            edadNum.Location = new Point(389, 82);
            edadNum.Name = "edadNum";
            edadNum.Size = new Size(151, 23);
            edadNum.TabIndex = 36;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkRed;
            label7.Location = new Point(435, 55);
            label7.Name = "label7";
            label7.Size = new Size(55, 24);
            label7.TabIndex = 37;
            label7.Text = "Edad";
            // 
            // discapacidadSiChk
            // 
            discapacidadSiChk.AutoSize = true;
            discapacidadSiChk.Location = new Point(455, 144);
            discapacidadSiChk.Name = "discapacidadSiChk";
            discapacidadSiChk.Size = new Size(35, 19);
            discapacidadSiChk.TabIndex = 39;
            discapacidadSiChk.Text = "Sí";
            discapacidadSiChk.UseVisualStyleBackColor = true;
            // 
            // RegistroVisitasForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 230);
            Controls.Add(discapacidadSiChk);
            Controls.Add(label7);
            Controls.Add(edadNum);
            Controls.Add(label6);
            Controls.Add(nombreTxt);
            Controls.Add(pictureBox1);
            Controls.Add(registrarBtn);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(generoCmb);
            Controls.Add(label3);
            Controls.Add(ocupacionCmb);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nivelAcademicoCmb);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistroVisitasForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistroAtendidosForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)edadNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button volverBtn;
        private ComboBox nivelAcademicoCmb;
        private Label label1;
        private Label label2;
        private ComboBox ocupacionCmb;
        private Label label3;
        private ComboBox generoCmb;
        private Label label4;
        private Label label5;
        private Button registrarBtn;
        private PictureBox pictureBox1;
        private TextBox nombreTxt;
        private Label label6;
        private NumericUpDown edadNum;
        private Label label7;
        private CheckBox discapacidadSiChk;
    }
}