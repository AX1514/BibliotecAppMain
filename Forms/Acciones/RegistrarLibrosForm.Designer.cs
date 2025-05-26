namespace BibliotecaApp.Forms.Acciones
{
    partial class RegistrarLibrosForm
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
            registrarLibrosbtn = new Button();
            volverBtn = new Button();
            nombreClienteTxt = new TextBox();
            label1 = new Label();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            numericUpDown1 = new NumericUpDown();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // registrarLibrosbtn
            // 
            registrarLibrosbtn.BackColor = Color.DarkRed;
            registrarLibrosbtn.FlatStyle = FlatStyle.Flat;
            registrarLibrosbtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarLibrosbtn.ForeColor = Color.White;
            registrarLibrosbtn.Location = new Point(336, 213);
            registrarLibrosbtn.Name = "registrarLibrosbtn";
            registrarLibrosbtn.Size = new Size(127, 31);
            registrarLibrosbtn.TabIndex = 55;
            registrarLibrosbtn.Text = "Registrar libro";
            registrarLibrosbtn.UseVisualStyleBackColor = false;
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
            volverBtn.TabIndex = 54;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // nombreClienteTxt
            // 
            nombreClienteTxt.Location = new Point(290, 79);
            nombreClienteTxt.Name = "nombreClienteTxt";
            nombreClienteTxt.Size = new Size(222, 23);
            nombreClienteTxt.TabIndex = 58;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(67, 52);
            label1.Name = "label1";
            label1.Size = new Size(151, 24);
            label1.TabIndex = 57;
            label1.Text = "Nombre del libro";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(371, 52);
            label6.Name = "label6";
            label6.Size = new Size(55, 24);
            label6.TabIndex = 56;
            label6.Text = "Autor";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(290, 15);
            label5.Name = "label5";
            label5.Size = new Size(222, 25);
            label5.TabIndex = 60;
            label5.Text = "REGISTRO DE LIBROS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(607, 52);
            label2.Name = "label2";
            label2.Size = new Size(77, 24);
            label2.TabIndex = 61;
            label2.Text = "Editorial";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(35, 166);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(192, 23);
            numericUpDown1.TabIndex = 63;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(48, 139);
            label3.Name = "label3";
            label3.Size = new Size(170, 24);
            label3.TabIndex = 64;
            label3.Text = "ISBN (identificador)";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(290, 165);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(222, 23);
            textBox2.TabIndex = 66;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(327, 138);
            label4.Name = "label4";
            label4.Size = new Size(146, 24);
            label4.TabIndex = 65;
            label4.Text = "Género del libro";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(539, 79);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(222, 23);
            textBox1.TabIndex = 67;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(35, 79);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(222, 23);
            textBox3.TabIndex = 68;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(539, 165);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(222, 23);
            dateTimePicker1.TabIndex = 69;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkRed;
            label7.Location = new Point(556, 138);
            label7.Name = "label7";
            label7.Size = new Size(193, 24);
            label7.TabIndex = 70;
            label7.Text = "Fecha de publicación";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RegistrarLibrosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 261);
            Controls.Add(label7);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(numericUpDown1);
            Controls.Add(label2);
            Controls.Add(label5);
            Controls.Add(nombreClienteTxt);
            Controls.Add(label1);
            Controls.Add(label6);
            Controls.Add(registrarLibrosbtn);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistrarLibrosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistrarLibrosForm";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button registrarLibrosbtn;
        private Button volverBtn;
        private TextBox nombreClienteTxt;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label2;
        private NumericUpDown numericUpDown1;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
        private Label label7;
    }
}