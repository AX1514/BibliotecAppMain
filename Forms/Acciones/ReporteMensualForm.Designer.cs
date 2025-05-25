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
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            label2 = new Label();
            volverBtn = new Button();
            registrarMaterialesBtn = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(85, 71);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Entidad";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(719, 71);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Nombre de biblioteca";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(247, 71);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Localidad";
            textBox4.Size = new Size(213, 23);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(613, 71);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Municipio";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(613, 100);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Mes a reportar";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 8;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(247, 100);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Nombre de encargado";
            textBox6.Size = new Size(213, 23);
            textBox6.TabIndex = 7;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(719, 100);
            textBox7.Name = "textBox7";
            textBox7.PlaceholderText = "Fecha";
            textBox7.Size = new Size(100, 23);
            textBox7.TabIndex = 6;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(85, 100);
            textBox8.Name = "textBox8";
            textBox8.PlaceholderText = "No. de colección";
            textBox8.Size = new Size(100, 23);
            textBox8.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(352, 28);
            label2.Name = "label2";
            label2.Size = new Size(274, 22);
            label2.TabIndex = 10;
            label2.Text = "DATOS DE IDENTIFICACIÓN";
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
            registrarMaterialesBtn.Location = new Point(398, 148);
            registrarMaterialesBtn.Name = "registrarMaterialesBtn";
            registrarMaterialesBtn.Size = new Size(187, 34);
            registrarMaterialesBtn.TabIndex = 34;
            registrarMaterialesBtn.Text = "Realizar reporte mensual";
            registrarMaterialesBtn.UseVisualStyleBackColor = false;
            // 
            // ReporteMensualForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 558);
            Controls.Add(registrarMaterialesBtn);
            Controls.Add(volverBtn);
            Controls.Add(label2);
            Controls.Add(textBox3);
            Controls.Add(textBox6);
            Controls.Add(textBox7);
            Controls.Add(textBox8);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReporteMensualForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EntradaDatosForm";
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
        private TextBox textBox7;
        private TextBox textBox8;
        private Label label2;
        private Button volverBtn;
        private Button registrarMaterialesBtn;
    }
}