namespace ProyectoGrupo2
{
    partial class FrmAdmEstudiantes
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
            dataestud = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label9 = new Label();
            chkstd = new CheckBox();
            bteliminar = new Button();
            btmodificar = new Button();
            btguardar = new Button();
            btnuevo = new Button();
            label7 = new Label();
            txmatri = new TextBox();
            cbgenero = new ComboBox();
            label8 = new Label();
            txtape = new TextBox();
            txtnomb = new TextBox();
            txtmail = new TextBox();
            txtcontra = new TextBox();
            txtuser = new TextBox();
            label6 = new Label();
            label2 = new Label();
            label5 = new Label();
            label3 = new Label();
            label4 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataestud).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dataestud
            // 
            dataestud.AllowUserToAddRows = false;
            dataestud.AllowUserToDeleteRows = false;
            dataestud.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataestud.Location = new Point(17, 22);
            dataestud.Name = "dataestud";
            dataestud.ReadOnly = true;
            dataestud.RowTemplate.Height = 25;
            dataestud.Size = new Size(771, 228);
            dataestud.TabIndex = 0;
            dataestud.CellClick += dataestud_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataestud);
            groupBox1.Location = new Point(5, 282);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(794, 269);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lista datos";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(chkstd);
            groupBox2.Controls.Add(bteliminar);
            groupBox2.Controls.Add(btmodificar);
            groupBox2.Controls.Add(btguardar);
            groupBox2.Controls.Add(btnuevo);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txmatri);
            groupBox2.Controls.Add(cbgenero);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtape);
            groupBox2.Controls.Add(txtnomb);
            groupBox2.Controls.Add(txtmail);
            groupBox2.Controls.Add(txtcontra);
            groupBox2.Controls.Add(txtuser);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(12, 67);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(781, 207);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Gestion datos";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(310, 155);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 35;
            label9.Text = "Estado:";
            // 
            // chkstd
            // 
            chkstd.AutoSize = true;
            chkstd.Checked = true;
            chkstd.CheckState = CheckState.Checked;
            chkstd.Location = new Point(387, 154);
            chkstd.Name = "chkstd";
            chkstd.Size = new Size(60, 19);
            chkstd.TabIndex = 34;
            chkstd.Text = "Activo";
            chkstd.UseVisualStyleBackColor = true;
            chkstd.CheckedChanged += chkstd_CheckedChanged;
            // 
            // bteliminar
            // 
            bteliminar.Location = new Point(635, 145);
            bteliminar.Name = "bteliminar";
            bteliminar.Size = new Size(92, 23);
            bteliminar.TabIndex = 33;
            bteliminar.Text = "Eliminar";
            bteliminar.UseVisualStyleBackColor = true;
            bteliminar.Click += bteliminar_Click;
            // 
            // btmodificar
            // 
            btmodificar.Location = new Point(635, 107);
            btmodificar.Name = "btmodificar";
            btmodificar.Size = new Size(92, 23);
            btmodificar.TabIndex = 32;
            btmodificar.Text = "Modificar";
            btmodificar.UseVisualStyleBackColor = true;
            btmodificar.Click += btmodificar_Click;
            // 
            // btguardar
            // 
            btguardar.Location = new Point(635, 64);
            btguardar.Name = "btguardar";
            btguardar.Size = new Size(92, 23);
            btguardar.TabIndex = 31;
            btguardar.Text = "Registrar";
            btguardar.UseVisualStyleBackColor = true;
            btguardar.Click += btguardar_Click;
            // 
            // btnuevo
            // 
            btnuevo.Location = new Point(635, 27);
            btnuevo.Name = "btnuevo";
            btnuevo.Size = new Size(92, 23);
            btnuevo.TabIndex = 30;
            btnuevo.Text = "Nuevo";
            btnuevo.UseVisualStyleBackColor = true;
            btnuevo.Click += btnuevo_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 26);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 29;
            label7.Text = "Matricula:";
            // 
            // txmatri
            // 
            txmatri.Location = new Point(81, 22);
            txmatri.Name = "txmatri";
            txmatri.ReadOnly = true;
            txmatri.Size = new Size(153, 23);
            txmatri.TabIndex = 28;
            // 
            // cbgenero
            // 
            cbgenero.FormattingEnabled = true;
            cbgenero.Items.AddRange(new object[] { "Masculino", "Femenino" });
            cbgenero.Location = new Point(383, 68);
            cbgenero.Name = "cbgenero";
            cbgenero.Size = new Size(172, 23);
            cbgenero.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(299, 73);
            label8.Name = "label8";
            label8.Size = new Size(48, 15);
            label8.TabIndex = 26;
            label8.Text = "Genero:";
            // 
            // txtape
            // 
            txtape.Location = new Point(381, 28);
            txtape.Name = "txtape";
            txtape.Size = new Size(174, 23);
            txtape.TabIndex = 19;
            // 
            // txtnomb
            // 
            txtnomb.Location = new Point(81, 64);
            txtnomb.Name = "txtnomb";
            txtnomb.Size = new Size(153, 23);
            txtnomb.TabIndex = 16;
            // 
            // txtmail
            // 
            txtmail.Location = new Point(383, 113);
            txtmail.Name = "txtmail";
            txtmail.Size = new Size(172, 23);
            txtmail.TabIndex = 17;
            // 
            // txtcontra
            // 
            txtcontra.Location = new Point(82, 149);
            txtcontra.Name = "txtcontra";
            txtcontra.Size = new Size(153, 23);
            txtcontra.TabIndex = 25;
            // 
            // txtuser
            // 
            txtuser.Location = new Point(82, 107);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(153, 23);
            txtuser.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(297, 32);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 24;
            label6.Text = "Apellidos:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(306, 117);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 20;
            label2.Text = "E-mail:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 68);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 23;
            label5.Text = "Nombres:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(4, 153);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 21;
            label3.Text = "Contraseña:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 114);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 22;
            label4.Text = "Usuario:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(15, 21);
            label1.Name = "label1";
            label1.Size = new Size(177, 27);
            label1.TabIndex = 3;
            label1.Text = "Lista Estudiantes";
            // 
            // FrmAdmEstudiantes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 559);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FrmAdmEstudiantes";
            Text = "FrmAdmEstudiantes";
            WindowState = FormWindowState.Maximized;
            Load += FrmAdmEstudiantes_Load;
            ((System.ComponentModel.ISupportInitialize)dataestud).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataestud;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private Label label7;
        private TextBox txmatri;
        private ComboBox cbgenero;
        private Label label8;
        private TextBox txtape;
        private TextBox txtnomb;
        private TextBox txtmail;
        private TextBox txtcontra;
        private TextBox txtuser;
        private Label label6;
        private Label label2;
        private Label label5;
        private Label label3;
        private Label label4;
        private Label label9;
        private CheckBox chkstd;
        private Button bteliminar;
        private Button btmodificar;
        private Button btguardar;
        private Button btnuevo;
    }
}