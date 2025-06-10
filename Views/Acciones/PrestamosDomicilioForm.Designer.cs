namespace BibliotecaApp.Forms.Acciones
{
    partial class PrestamosDomicilioForm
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
            label6 = new Label();
            label5 = new Label();
            registrarPrestamoBtn = new Button();
            volverBtn = new Button();
            label1 = new Label();
            nombreClienteTxt = new TextBox();
            nombreLibroTxt = new TextBox();
            label2 = new Label();
            fechaPrestamoDate = new DateTimePicker();
            registrarLibrosbtn = new Button();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(48, 55);
            label6.Name = "label6";
            label6.Size = new Size(170, 24);
            label6.TabIndex = 46;
            label6.Text = "Nombre del cliente";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Bahnschrift", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(213, 12);
            label5.Name = "label5";
            label5.Size = new Size(375, 25);
            label5.TabIndex = 45;
            label5.Text = "SERVICIO DE PRÉSTAMO A DOMICILIO";
            // 
            // registrarPrestamoBtn
            // 
            registrarPrestamoBtn.BackColor = Color.DarkRed;
            registrarPrestamoBtn.FlatStyle = FlatStyle.Flat;
            registrarPrestamoBtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarPrestamoBtn.ForeColor = Color.White;
            registrarPrestamoBtn.Location = new Point(315, 126);
            registrarPrestamoBtn.Name = "registrarPrestamoBtn";
            registrarPrestamoBtn.Size = new Size(162, 31);
            registrarPrestamoBtn.TabIndex = 44;
            registrarPrestamoBtn.Text = "Registrar préstamo";
            registrarPrestamoBtn.UseVisualStyleBackColor = false;
            registrarPrestamoBtn.Click += registrarPrestamoBtn_Click;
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
            volverBtn.TabIndex = 43;
            volverBtn.Text = "Volver";
            volverBtn.UseVisualStyleBackColor = false;
            volverBtn.Click += volverBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkRed;
            label1.Location = new Point(315, 55);
            label1.Name = "label1";
            label1.Size = new Size(151, 24);
            label1.TabIndex = 48;
            label1.Text = "Nombre del libro";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nombreClienteTxt
            // 
            nombreClienteTxt.Location = new Point(48, 80);
            nombreClienteTxt.Name = "nombreClienteTxt";
            nombreClienteTxt.Size = new Size(182, 23);
            nombreClienteTxt.TabIndex = 49;
            // 
            // nombreLibroTxt
            // 
            nombreLibroTxt.Location = new Point(293, 80);
            nombreLibroTxt.Name = "nombreLibroTxt";
            nombreLibroTxt.Size = new Size(199, 23);
            nombreLibroTxt.TabIndex = 50;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkRed;
            label2.Location = new Point(565, 55);
            label2.Name = "label2";
            label2.Size = new Size(174, 24);
            label2.TabIndex = 51;
            label2.Text = "Fecha de préstamo";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // fechaPrestamoDate
            // 
            fechaPrestamoDate.Location = new Point(545, 80);
            fechaPrestamoDate.Name = "fechaPrestamoDate";
            fechaPrestamoDate.Size = new Size(230, 23);
            fechaPrestamoDate.TabIndex = 52;
            // 
            // registrarLibrosbtn
            // 
            registrarLibrosbtn.BackColor = Color.DarkRed;
            registrarLibrosbtn.FlatStyle = FlatStyle.Flat;
            registrarLibrosbtn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            registrarLibrosbtn.ForeColor = Color.White;
            registrarLibrosbtn.Location = new Point(48, 126);
            registrarLibrosbtn.Name = "registrarLibrosbtn";
            registrarLibrosbtn.Size = new Size(182, 31);
            registrarLibrosbtn.TabIndex = 53;
            registrarLibrosbtn.Text = "Registrar libros";
            registrarLibrosbtn.UseVisualStyleBackColor = false;
            // 
            // PrestamosDomicilioForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 174);
            Controls.Add(registrarLibrosbtn);
            Controls.Add(fechaPrestamoDate);
            Controls.Add(label2);
            Controls.Add(nombreLibroTxt);
            Controls.Add(nombreClienteTxt);
            Controls.Add(label1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(registrarPrestamoBtn);
            Controls.Add(volverBtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PrestamosDomicilioForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PrestamosDomicilioForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label6;
        private Label label5;
        private Button registrarPrestamoBtn;
        private Button volverBtn;
        private Label label1;
        private TextBox nombreClienteTxt;
        private TextBox nombreLibroTxt;
        private Label label2;
        private DateTimePicker fechaPrestamoDate;
        private Button registrarLibrosbtn;
    }
}