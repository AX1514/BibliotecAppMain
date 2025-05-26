namespace BibliotecaApp.Forms
{
    partial class ReporteMensualForm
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox3 = new TextBox();
            textBox6 = new TextBox();
            volverBtn = new Button();
            registrarMaterialesBtn = new Button();
            label5 = new Label();
            coleccionGeneralNum = new NumericUpDown();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            textBox7 = new TextBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)coleccionGeneralNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 46);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Entidad";
            textBox1.Size = new Size(197, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 80);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Nombre de biblioteca";
            textBox2.Size = new Size(197, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(215, 46);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Localidad";
            textBox4.Size = new Size(197, 23);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(418, 46);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Municipio";
            textBox5.Size = new Size(197, 23);
            textBox5.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(418, 80);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Mes a reportar";
            textBox3.Size = new Size(197, 23);
            textBox3.TabIndex = 8;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(215, 80);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Nombre de encargado";
            textBox6.Size = new Size(197, 23);
            textBox6.TabIndex = 7;
            // 
            // volverBtn
            // 
            volverBtn.BackColor = Color.DarkRed;
            volverBtn.FlatStyle = FlatStyle.Flat;
            volverBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            volverBtn.ForeColor = Color.White;
            volverBtn.Location = new Point(12, 12);
            volverBtn.Name = "volverBtn";
            volverBtn.Size = new Size(124, 28);
            volverBtn.TabIndex = 22;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // registrarMaterialesBtn
            // 
            registrarMaterialesBtn.BackColor = Color.DarkRed;
            registrarMaterialesBtn.FlatStyle = FlatStyle.Flat;
            registrarMaterialesBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarMaterialesBtn.ForeColor = Color.White;
            registrarMaterialesBtn.Location = new Point(321, 226);
            registrarMaterialesBtn.Name = "registrarMaterialesBtn";
            registrarMaterialesBtn.Size = new Size(197, 34);
            registrarMaterialesBtn.TabIndex = 34;
            registrarMaterialesBtn.Text = "Realizar reporte mensual";
            registrarMaterialesBtn.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(179, 15);
            label5.Name = "label5";
            label5.Size = new Size(271, 25);
            label5.TabIndex = 35;
            label5.Text = "DATOS DE IDENTIFICACIÓN";
            // 
            // coleccionGeneralNum
            // 
            coleccionGeneralNum.Location = new Point(36, 172);
            coleccionGeneralNum.Name = "coleccionGeneralNum";
            coleccionGeneralNum.Size = new Size(150, 23);
            coleccionGeneralNum.TabIndex = 36;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(44, 150);
            label3.Name = "label3";
            label3.Size = new Size(132, 19);
            label3.TabIndex = 37;
            label3.Text = "No. de colección:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(638, 65);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(230, 23);
            dateTimePicker1.TabIndex = 38;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(718, 43);
            label1.Name = "label1";
            label1.Size = new Size(53, 19);
            label1.TabIndex = 39;
            label1.Text = "Fecha";
            // 
            // textBox7
            // 
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Location = new Point(215, 139);
            textBox7.Multiline = true;
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(400, 81);
            textBox7.TabIndex = 46;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(351, 117);
            label2.Name = "label2";
            label2.Size = new Size(131, 19);
            label2.TabIndex = 47;
            label2.Text = "OBSERVACIONES";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(638, 117);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(229, 103);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 48;
            pictureBox1.TabStop = false;
            // 
            // ReporteMensualForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(879, 272);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(textBox7);
            Controls.Add(label1);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(coleccionGeneralNum);
            Controls.Add(label5);
            Controls.Add(registrarMaterialesBtn);
            Controls.Add(volverBtn);
            Controls.Add(textBox3);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReporteMensualForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EntradaDatosForm";
            ((System.ComponentModel.ISupportInitialize)coleccionGeneralNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox3;
        private TextBox textBox6;
        private Button volverBtn;
        private Button registrarMaterialesBtn;
        private Label label5;
        private NumericUpDown coleccionGeneralNum;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private TextBox textBox7;
        private Label label2;
        private PictureBox pictureBox1;
    }
}