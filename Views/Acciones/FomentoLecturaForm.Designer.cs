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
            label3 = new Label();
            label5 = new Label();
            noActividadesNum = new NumericUpDown();
            label7 = new Label();
            hombresNum = new NumericUpDown();
            mujeresNum = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            registrarLecturaBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)noActividadesNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hombresNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)mujeresNum).BeginInit();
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(342, 51);
            label3.Name = "label3";
            label3.Size = new Size(101, 22);
            label3.TabIndex = 45;
            label3.Text = "Asistentes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(122, 15);
            label5.Name = "label5";
            label5.Size = new Size(378, 25);
            label5.TabIndex = 47;
            label5.Text = "FOMENTO AL HÁBITO DE LA LECTURA";
            // 
            // noActividadesNum
            // 
            noActividadesNum.Location = new Point(98, 98);
            noActividadesNum.Name = "noActividadesNum";
            noActividadesNum.Size = new Size(115, 23);
            noActividadesNum.TabIndex = 49;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkRed;
            label7.Location = new Point(81, 73);
            label7.Name = "label7";
            label7.Size = new Size(154, 22);
            label7.TabIndex = 48;
            label7.Text = "No. Actividades";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // hombresNum
            // 
            hombresNum.Location = new Point(269, 98);
            hombresNum.Name = "hombresNum";
            hombresNum.Size = new Size(115, 23);
            hombresNum.TabIndex = 50;
            // 
            // mujeresNum
            // 
            mujeresNum.Location = new Point(415, 98);
            mujeresNum.Name = "mujeresNum";
            mujeresNum.Size = new Size(115, 23);
            mujeresNum.TabIndex = 51;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(280, 73);
            label1.Name = "label1";
            label1.Size = new Size(93, 22);
            label1.TabIndex = 52;
            label1.Text = "Hombres";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(433, 73);
            label2.Name = "label2";
            label2.Size = new Size(82, 22);
            label2.TabIndex = 53;
            label2.Text = "Mujeres";
            // 
            // registrarLecturaBtn
            // 
            registrarLecturaBtn.BackColor = Color.DarkRed;
            registrarLecturaBtn.FlatStyle = FlatStyle.Flat;
            registrarLecturaBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarLecturaBtn.ForeColor = Color.White;
            registrarLecturaBtn.Location = new Point(209, 139);
            registrarLecturaBtn.Name = "registrarLecturaBtn";
            registrarLecturaBtn.Size = new Size(143, 42);
            registrarLecturaBtn.TabIndex = 54;
            registrarLecturaBtn.Text = "Registrar datos";
            registrarLecturaBtn.UseVisualStyleBackColor = false;
            // 
            // FomentoLecturaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 193);
            Controls.Add(registrarLecturaBtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(mujeresNum);
            Controls.Add(hombresNum);
            Controls.Add(noActividadesNum);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FomentoLecturaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FomentoLecturaForm";
            ((System.ComponentModel.ISupportInitialize)noActividadesNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)hombresNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)mujeresNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button volverBtn;
        private Label label3;
        private Label label5;
        private NumericUpDown noActividadesNum;
        private Label label7;
        private NumericUpDown hombresNum;
        private NumericUpDown mujeresNum;
        private Label label1;
        private Label label2;
        private Button registrarLecturaBtn;
    }
}