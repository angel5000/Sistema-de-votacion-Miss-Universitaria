namespace ProyectoGrupo2
{
    partial class FrmFotoComenta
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
            groupBox1 = new GroupBox();
            btcomentar = new Button();
            label2 = new Label();
            richTextBox1 = new RichTextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btcomentar);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(12, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(844, 441);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Comentarios";
            // 
            // btcomentar
            // 
            btcomentar.Font = new Font("Times New Roman", 12F, FontStyle.Italic, GraphicsUnit.Point);
            btcomentar.Location = new Point(208, 380);
            btcomentar.Name = "btcomentar";
            btcomentar.Size = new Size(404, 29);
            btcomentar.TabIndex = 3;
            btcomentar.Text = "Comentar";
            btcomentar.UseVisualStyleBackColor = true;
            btcomentar.Click += btcomentar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 263);
            label2.Name = "label2";
            label2.Size = new Size(128, 15);
            label2.TabIndex = 2;
            label2.Text = "Ingrese un Comentario";
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(255, 224, 192);
            richTextBox1.Font = new Font("Times New Roman", 14.25F, FontStyle.Italic, GraphicsUnit.Point);
            richTextBox1.Location = new Point(109, 293);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(614, 73);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(180, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(468, 225);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 27.75F, FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(283, 44);
            label1.TabIndex = 1;
            label1.Text = "Sala de Comentarios";
            // 
            // FrmFotoComenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 200, 200);
            ClientSize = new Size(868, 521);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "FrmFotoComenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmFotoComenta";
            Load += FrmFotoComenta_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btcomentar;
        private Label label2;
        private RichTextBox richTextBox1;
        private PictureBox pictureBox1;
        private Label label1;
    }
}