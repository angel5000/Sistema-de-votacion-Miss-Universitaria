namespace ProyectoGrupo2
{
    partial class FrmVotacion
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            lbaspir = new Label();
            lbinter = new Label();
            label5 = new Label();
            label4 = new Label();
            btporta = new Button();
            lbnomb = new Label();
            lbcandi = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            cbcandid = new ComboBox();
            label6 = new Label();
            panel2 = new Panel();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Location = new Point(9, 22);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(912, 468);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lbaspir);
            panel1.Controls.Add(lbinter);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btporta);
            panel1.Controls.Add(lbnomb);
            panel1.Controls.Add(lbcandi);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(892, 146);
            panel1.TabIndex = 0;
            // 
            // lbaspir
            // 
            lbaspir.AutoSize = true;
            lbaspir.Location = new Point(573, 81);
            lbaspir.Name = "lbaspir";
            lbaspir.Size = new Size(52, 15);
            lbaspir.TabIndex = 9;
            lbaspir.Text = "_________";
            // 
            // lbinter
            // 
            lbinter.AutoSize = true;
            lbinter.Location = new Point(552, 26);
            lbinter.Name = "lbinter";
            lbinter.Size = new Size(52, 15);
            lbinter.TabIndex = 8;
            lbinter.Text = "_________";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(490, 81);
            label5.Name = "label5";
            label5.Size = new Size(77, 15);
            label5.TabIndex = 7;
            label5.Text = "Aspiraciones:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(490, 26);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 6;
            label4.Text = "Intereses:";
            // 
            // btporta
            // 
            btporta.Location = new Point(794, 22);
            btporta.Name = "btporta";
            btporta.Size = new Size(75, 23);
            btporta.TabIndex = 5;
            btporta.Text = "Ir al perfil";
            btporta.UseVisualStyleBackColor = true;
            btporta.Click += btporta_Click;
            // 
            // lbnomb
            // 
            lbnomb.AutoSize = true;
            lbnomb.Location = new Point(244, 25);
            lbnomb.Name = "lbnomb";
            lbnomb.Size = new Size(52, 15);
            lbnomb.TabIndex = 4;
            lbnomb.Text = "_________";
            // 
            // lbcandi
            // 
            lbcandi.AutoSize = true;
            lbcandi.Location = new Point(258, 84);
            lbcandi.Name = "lbcandi";
            lbcandi.Size = new Size(67, 15);
            lbcandi.TabIndex = 3;
            lbcandi.Text = "____________";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(177, 84);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 2;
            label3.Text = "Candidatura:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(15, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 138);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(177, 26);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 0;
            label2.Text = "Nombres:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(flowLayoutPanel1);
            groupBox1.Location = new Point(12, 141);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(927, 496);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Votaciones";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(21, 21);
            label1.Name = "label1";
            label1.Size = new Size(116, 27);
            label1.TabIndex = 2;
            label1.Text = "Votaciones";
            label1.Click += label1_Click;
            // 
            // cbcandid
            // 
            cbcandid.FormattingEnabled = true;
            cbcandid.Items.AddRange(new object[] { "Reina FCMF", "Miss Fotogenia" });
            cbcandid.Location = new Point(106, 13);
            cbcandid.Name = "cbcandid";
            cbcandid.Size = new Size(153, 23);
            cbcandid.TabIndex = 3;
            cbcandid.SelectedIndexChanged += cbcandid_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 18);
            label6.Name = "label6";
            label6.Size = new Size(80, 15);
            label6.TabIndex = 10;
            label6.Text = "Candidaturas:";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(cbcandid);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(17, 62);
            panel2.Name = "panel2";
            panel2.Size = new Size(859, 58);
            panel2.TabIndex = 11;
            // 
            // FrmVotacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 649);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "FrmVotacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmVotacion";
            WindowState = FormWindowState.Maximized;
            FormClosing += FrmVotacion_FormClosing;
            Load += FrmVotacion_Load;
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private GroupBox groupBox1;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label lbaspir;
        private Label lbinter;
        private Label label5;
        private Label label4;
        private Button btporta;
        private Label lbnomb;
        private Label lbcandi;
        private Label label3;
        private ComboBox cbcandid;
        private Label label6;
        private Panel panel2;
    }
}