namespace BibliotecaApp.Forms
{
    partial class RegistroForm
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            usuarioRegTxt = new TextBox();
            contraRegTxt = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            RegistrarUsuarioBtn = new Button();
            volverBtn = new Button();
            mostrarContraCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(38, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Montserrat SemiBold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(60, 178);
            label1.Name = "label1";
            label1.Size = new Size(175, 37);
            label1.TabIndex = 2;
            label1.Text = "Registrarse";
            // 
            // usuarioRegTxt
            // 
            usuarioRegTxt.BorderStyle = BorderStyle.FixedSingle;
            usuarioRegTxt.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usuarioRegTxt.Location = new Point(316, 92);
            usuarioRegTxt.Name = "usuarioRegTxt";
            usuarioRegTxt.PlaceholderText = "Ingresar usuario";
            usuarioRegTxt.Size = new Size(252, 27);
            usuarioRegTxt.TabIndex = 3;
            usuarioRegTxt.TextAlign = HorizontalAlignment.Center;
            // 
            // contraRegTxt
            // 
            contraRegTxt.BorderStyle = BorderStyle.FixedSingle;
            contraRegTxt.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contraRegTxt.Location = new Point(316, 199);
            contraRegTxt.Name = "contraRegTxt";
            contraRegTxt.PlaceholderText = "Ingresar contraseña";
            contraRegTxt.Size = new Size(250, 27);
            contraRegTxt.TabIndex = 4;
            contraRegTxt.TextAlign = HorizontalAlignment.Center;
            contraRegTxt.UseSystemPasswordChar = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkRed;
            panel1.Location = new Point(316, 118);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 1);
            panel1.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkRed;
            panel2.Location = new Point(318, 225);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 1);
            panel2.TabIndex = 8;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user_icon;
            pictureBox2.Location = new Point(426, 21);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 44);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.password_icon;
            pictureBox3.Location = new Point(426, 134);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(411, 68);
            label2.Name = "label2";
            label2.Size = new Size(66, 18);
            label2.TabIndex = 11;
            label2.Text = "Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(396, 178);
            label3.Name = "label3";
            label3.Size = new Size(94, 18);
            label3.TabIndex = 12;
            label3.Text = "Contraseña";
            // 
            // RegistrarUsuarioBtn
            // 
            RegistrarUsuarioBtn.BackColor = Color.DarkRed;
            RegistrarUsuarioBtn.FlatStyle = FlatStyle.Flat;
            RegistrarUsuarioBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegistrarUsuarioBtn.ForeColor = Color.White;
            RegistrarUsuarioBtn.Location = new Point(359, 253);
            RegistrarUsuarioBtn.Name = "RegistrarUsuarioBtn";
            RegistrarUsuarioBtn.Size = new Size(160, 30);
            RegistrarUsuarioBtn.TabIndex = 13;
            RegistrarUsuarioBtn.Text = "Registrar usuario";
            RegistrarUsuarioBtn.UseVisualStyleBackColor = false;
            RegistrarUsuarioBtn.Click += RegistrarUsuarioBtn_Click;
            // 
            // volverBtn
            // 
            volverBtn.BackColor = Color.DarkRed;
            volverBtn.FlatStyle = FlatStyle.Flat;
            volverBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            volverBtn.ForeColor = Color.White;
            volverBtn.Location = new Point(12, 258);
            volverBtn.Name = "volverBtn";
            volverBtn.Size = new Size(70, 30);
            volverBtn.TabIndex = 14;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // mostrarContraCheckBox
            // 
            mostrarContraCheckBox.AutoSize = true;
            mostrarContraCheckBox.BackColor = Color.Transparent;
            mostrarContraCheckBox.FlatStyle = FlatStyle.Popup;
            mostrarContraCheckBox.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mostrarContraCheckBox.Location = new Point(493, 228);
            mostrarContraCheckBox.Name = "mostrarContraCheckBox";
            mostrarContraCheckBox.Size = new Size(75, 19);
            mostrarContraCheckBox.TabIndex = 16;
            mostrarContraCheckBox.Text = "Mostrar";
            mostrarContraCheckBox.UseVisualStyleBackColor = false;
            mostrarContraCheckBox.CheckedChanged += mostrarContraCheckBox_CheckedChanged;
            // 
            // RegistroForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 300);
            Controls.Add(mostrarContraCheckBox);
            Controls.Add(volverBtn);
            Controls.Add(RegistrarUsuarioBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(contraRegTxt);
            Controls.Add(usuarioRegTxt);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegistroForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrarse";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox contraRegTxt;
        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label2;
        private Label label3;
        private Button RegistrarUsuarioBtn;
        public TextBox usuarioRegTxt;
        private Button volverBtn;
        private CheckBox mostrarContraCheckBox;
    }
}