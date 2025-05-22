namespace BibliotecaApp
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            iniciarSesionBtn = new Button();
            label4 = new Label();
            button2 = new Button();
            usuarioTxt = new TextBox();
            contraTxt = new TextBox();
            mostrarContraCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ayuntamientologo;
            pictureBox1.Location = new Point(41, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(84, 146);
            label1.Name = "label1";
            label1.Size = new Size(133, 22);
            label1.TabIndex = 1;
            label1.Text = "Iniciar Sesión";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(116, 188);
            label2.Name = "label2";
            label2.Size = new Size(66, 18);
            label2.TabIndex = 2;
            label2.Text = "Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Montserrat Medium", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkRed;
            label3.Location = new Point(106, 253);
            label3.Name = "label3";
            label3.Size = new Size(94, 18);
            label3.TabIndex = 3;
            label3.Text = "Contraseña";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user_icon;
            pictureBox2.Location = new Point(26, 199);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(35, 44);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.password_icon;
            pictureBox3.Location = new Point(26, 272);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(35, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkRed;
            panel1.Location = new Point(31, 249);
            panel1.Name = "panel1";
            panel1.Size = new Size(236, 1);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkRed;
            panel2.Location = new Point(31, 319);
            panel2.Name = "panel2";
            panel2.Size = new Size(236, 1);
            panel2.TabIndex = 8;
            // 
            // iniciarSesionBtn
            // 
            iniciarSesionBtn.BackColor = Color.DarkRed;
            iniciarSesionBtn.FlatStyle = FlatStyle.Flat;
            iniciarSesionBtn.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            iniciarSesionBtn.ForeColor = Color.White;
            iniciarSesionBtn.Location = new Point(26, 350);
            iniciarSesionBtn.Name = "iniciarSesionBtn";
            iniciarSesionBtn.Size = new Size(241, 30);
            iniciarSesionBtn.TabIndex = 9;
            iniciarSesionBtn.Text = "Iniciar Sesión";
            iniciarSesionBtn.UseVisualStyleBackColor = false;
            iniciarSesionBtn.Click += iniciarSesionBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(26, 331);
            label4.Name = "label4";
            label4.Size = new Size(103, 16);
            label4.TabIndex = 10;
            label4.Text = "Limpiar campos";
            // 
            // button2
            // 
            button2.BackColor = Color.DarkRed;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(81, 386);
            button2.Name = "button2";
            button2.Size = new Size(136, 28);
            button2.TabIndex = 12;
            button2.Text = "Registrarse";
            button2.UseVisualStyleBackColor = false;
            // 
            // usuarioTxt
            // 
            usuarioTxt.BorderStyle = BorderStyle.FixedSingle;
            usuarioTxt.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usuarioTxt.Location = new Point(67, 216);
            usuarioTxt.Name = "usuarioTxt";
            usuarioTxt.PlaceholderText = "Ingresar usuario";
            usuarioTxt.Size = new Size(202, 27);
            usuarioTxt.TabIndex = 13;
            // 
            // contraTxt
            // 
            contraTxt.BorderStyle = BorderStyle.FixedSingle;
            contraTxt.Font = new Font("Montserrat Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            contraTxt.Location = new Point(67, 286);
            contraTxt.Name = "contraTxt";
            contraTxt.PasswordChar = '*';
            contraTxt.PlaceholderText = "Ingresar contraseña";
            contraTxt.Size = new Size(200, 27);
            contraTxt.TabIndex = 14;
            contraTxt.Tag = "";
            // 
            // mostrarContraCheckBox
            // 
            mostrarContraCheckBox.AutoSize = true;
            mostrarContraCheckBox.BackColor = Color.Transparent;
            mostrarContraCheckBox.FlatStyle = FlatStyle.Popup;
            mostrarContraCheckBox.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mostrarContraCheckBox.Location = new Point(194, 322);
            mostrarContraCheckBox.Name = "mostrarContraCheckBox";
            mostrarContraCheckBox.Size = new Size(75, 19);
            mostrarContraCheckBox.TabIndex = 15;
            mostrarContraCheckBox.Text = "Mostrar";
            mostrarContraCheckBox.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(292, 447);
            Controls.Add(mostrarContraCheckBox);
            Controls.Add(contraTxt);
            Controls.Add(usuarioTxt);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(iniciarSesionBtn);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Iniciar Sesión";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Panel panel1;
        private Panel panel2;
        private Button iniciarSesionBtn;
        private Label label4;
        private Button button2;
        private TextBox usuarioTxt;
        private TextBox contraTxt;
        private CheckBox mostrarContraCheckBox;
    }
}
