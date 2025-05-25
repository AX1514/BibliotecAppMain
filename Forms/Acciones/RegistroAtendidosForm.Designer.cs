namespace BibliotecaApp.Forms
{
    partial class RegistroAtendidosForm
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
            academicoComboBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            ocupacionComboBox = new ComboBox();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            discapacidadListBox = new CheckedListBox();
            label5 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            volverBtn.TabIndex = 22;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // academicoComboBox
            // 
            academicoComboBox.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            academicoComboBox.FormattingEnabled = true;
            academicoComboBox.Items.AddRange(new object[] { "Preescolar", "Primaria", "Secundaria", "Bachillerato o preparatoria", "Licenciatura", "Posgrado" });
            academicoComboBox.Location = new Point(591, 80);
            academicoComboBox.Name = "academicoComboBox";
            academicoComboBox.Size = new Size(241, 25);
            academicoComboBox.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(626, 55);
            label1.Name = "label1";
            label1.Size = new Size(160, 22);
            label1.TabIndex = 24;
            label1.Text = "Nivel académico";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(433, 55);
            label2.Name = "label2";
            label2.Size = new Size(108, 22);
            label2.TabIndex = 25;
            label2.Text = "Ocupación";
            // 
            // ocupacionComboBox
            // 
            ocupacionComboBox.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ocupacionComboBox.FormattingEnabled = true;
            ocupacionComboBox.Items.AddRange(new object[] { "Hogar", "Trabajador", "Estudiante", "Desocupado" });
            ocupacionComboBox.Location = new Point(408, 80);
            ocupacionComboBox.Name = "ocupacionComboBox";
            ocupacionComboBox.Size = new Size(151, 25);
            ocupacionComboBox.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(79, 55);
            label3.Name = "label3";
            label3.Size = new Size(77, 22);
            label3.TabIndex = 27;
            label3.Text = "Género";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Hombre", "Mujer" });
            comboBox1.Location = new Point(51, 80);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(129, 25);
            comboBox1.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(223, 55);
            label4.Name = "label4";
            label4.Size = new Size(135, 22);
            label4.TabIndex = 29;
            label4.Text = "Discapacidad";
            // 
            // discapacidadListBox
            // 
            discapacidadListBox.BorderStyle = BorderStyle.FixedSingle;
            discapacidadListBox.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            discapacidadListBox.FormattingEnabled = true;
            discapacidadListBox.Items.AddRange(new object[] { "Sí", "No" });
            discapacidadListBox.Location = new Point(223, 80);
            discapacidadListBox.Name = "discapacidadListBox";
            discapacidadListBox.Size = new Size(135, 38);
            discapacidadListBox.TabIndex = 2;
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
            // button1
            // 
            button1.BackColor = Color.DarkRed;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(903, 119);
            button1.Name = "button1";
            button1.Size = new Size(141, 43);
            button1.TabIndex = 32;
            button1.Text = "Registrar datos del visitante";
            button1.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(857, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 33;
            pictureBox1.TabStop = false;
            // 
            // RegistroAtendidosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 167);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(discapacidadListBox);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(ocupacionComboBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(academicoComboBox);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistroAtendidosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistroAtendidosForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button volverBtn;
        private ComboBox academicoComboBox;
        private Label label1;
        private Label label2;
        private ComboBox ocupacionComboBox;
        private Label label3;
        private ComboBox comboBox1;
        private Label label4;
        private CheckedListBox discapacidadListBox;
        private Label label5;
        private Button button1;
        private PictureBox pictureBox1;
    }
}