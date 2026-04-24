namespace ProyectoGrupo2
{
    partial class FrmRegistro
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
            label1 = new Label();
            txtnomb = new TextBox();
            txtmail = new TextBox();
            txtuser = new TextBox();
            txtape = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtcontra = new TextBox();
            cbperfil = new ComboBox();
            groupBox1 = new GroupBox();
            cbgenero = new ComboBox();
            label8 = new Label();
            button1 = new Button();
            button2 = new Button();
            groupBox2 = new GroupBox();
            label9 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 16);
            label1.Name = "label1";
            label1.Size = new Size(197, 27);
            label1.TabIndex = 0;
            label1.Text = "Registro de usuario";
            // 
            // txtnomb
            // 
            txtnomb.Location = new Point(154, 43);
            txtnomb.Name = "txtnomb";
            txtnomb.Size = new Size(153, 23);
            txtnomb.TabIndex = 1;
            // 
            // txtmail
            // 
            txtmail.Location = new Point(154, 124);
            txtmail.Name = "txtmail";
            txtmail.Size = new Size(153, 23);
            txtmail.TabIndex = 2;
            // 
            // txtuser
            // 
            txtuser.Location = new Point(154, 87);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(153, 23);
            txtuser.TabIndex = 3;
            // 
            // txtape
            // 
            txtape.Location = new Point(455, 42);
            txtape.Name = "txtape";
            txtape.Size = new Size(174, 23);
            txtape.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 127);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 5;
            label2.Text = "E-mail:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 171);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 6;
            label3.Text = "Contraseña:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(84, 87);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 7;
            label4.Text = "Usuario:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(84, 46);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 8;
            label5.Text = "Nombres:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(371, 46);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 9;
            label6.Text = "Apellidos:";
            // 
            // txtcontra
            // 
            txtcontra.Location = new Point(156, 165);
            txtcontra.Name = "txtcontra";
            txtcontra.Size = new Size(150, 23);
            txtcontra.TabIndex = 10;
            // 
            // cbperfil
            // 
            cbperfil.FormattingEnabled = true;
            cbperfil.Items.AddRange(new object[] { "Estudiante", "Gestor" });
            cbperfil.Location = new Point(116, 26);
            cbperfil.Name = "cbperfil";
            cbperfil.Size = new Size(150, 23);
            cbperfil.TabIndex = 11;
            cbperfil.SelectedIndexChanged += cbperfil_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbgenero);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtape);
            groupBox1.Controls.Add(txtnomb);
            groupBox1.Controls.Add(txtmail);
            groupBox1.Controls.Add(txtcontra);
            groupBox1.Controls.Add(txtuser);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(23, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(774, 274);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingreso datos";
            // 
            // cbgenero
            // 
            cbgenero.FormattingEnabled = true;
            cbgenero.Items.AddRange(new object[] { "Masculino", "Femenino" });
            cbgenero.Location = new Point(455, 82);
            cbgenero.Name = "cbgenero";
            cbgenero.Size = new Size(150, 23);
            cbgenero.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(371, 87);
            label8.Name = "label8";
            label8.Size = new Size(48, 15);
            label8.TabIndex = 14;
            label8.Text = "Genero:";
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(215, 205);
            button1.Name = "button1";
            button1.Size = new Size(335, 32);
            button1.TabIndex = 13;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(729, 19);
            button2.Name = "button2";
            button2.Size = new Size(91, 27);
            button2.TabIndex = 14;
            button2.Text = "Regresar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(cbperfil);
            groupBox2.Location = new Point(23, 55);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(774, 59);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tipo de Usuario";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(11, 29);
            label9.Name = "label9";
            label9.Size = new Size(101, 15);
            label9.TabIndex = 16;
            label9.Text = "Registrarse como:";
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 437);
            ControlBox = false;
            Controls.Add(groupBox2);
            Controls.Add(button2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRegistro";
            FormClosing += FrmRegistro_FormClosing;
            Load += FrmRegistro_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnomb;
        private TextBox txtmail;
        private TextBox txtuser;
        private TextBox txtape;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtcontra;
        private ComboBox cbperfil;
        private GroupBox groupBox1;
        private Button button1;
        private ComboBox cbgenero;
        private Label label8;
        private Button button2;
        private GroupBox groupBox2;
        private Label label9;
    }
}