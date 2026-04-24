namespace ProyectoGrupo2
{
    partial class FrmResultado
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            Grafico1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            Grafico2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label1 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            panel1 = new Panel();
            groupBox6 = new GroupBox();
            panel3 = new Panel();
            lbttvoto2 = new Label();
            label5 = new Label();
            lbcand2 = new Label();
            label6 = new Label();
            lbnomb2 = new Label();
            label7 = new Label();
            panel2 = new Panel();
            lbttvoto = new Label();
            lbcand = new Label();
            lbnombre = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox5 = new GroupBox();
            barra2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox4 = new GroupBox();
            barra1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)Grafico1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Grafico2).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            groupBox6.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)barra2).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)barra1).BeginInit();
            SuspendLayout();
            // 
            // Grafico1
            // 
            chartArea1.Name = "ChartArea1";
            Grafico1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            Grafico1.Legends.Add(legend1);
            Grafico1.Location = new Point(18, 28);
            Grafico1.Name = "Grafico1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            Grafico1.Series.Add(series1);
            Grafico1.Size = new Size(300, 300);
            Grafico1.TabIndex = 0;
            Grafico1.Text = "chart1";
            // 
            // Grafico2
            // 
            chartArea2.Name = "ChartArea1";
            Grafico2.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            Grafico2.Legends.Add(legend2);
            Grafico2.Location = new Point(20, 22);
            Grafico2.Name = "Grafico2";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            Grafico2.Series.Add(series2);
            Grafico2.Size = new Size(300, 300);
            Grafico2.TabIndex = 1;
            Grafico2.Text = "chart1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(257, 31);
            label1.TabIndex = 2;
            label1.Text = "Resultado Votaciones";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Grafico1);
            groupBox1.Location = new Point(27, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(378, 340);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Reina MCFC";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Grafico2);
            groupBox2.Location = new Point(485, 34);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(343, 340);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Miss Fotogenia";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(panel1);
            groupBox3.Location = new Point(12, 64);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(886, 472);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Resultado";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            panel1.AutoScroll = true;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(groupBox6);
            panel1.Controls.Add(groupBox5);
            panel1.Controls.Add(groupBox4);
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(6, 36);
            panel1.Name = "panel1";
            panel1.Size = new Size(874, 430);
            panel1.TabIndex = 5;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(panel3);
            groupBox6.Controls.Add(panel2);
            groupBox6.Location = new Point(24, 810);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(825, 192);
            groupBox6.TabIndex = 7;
            groupBox6.TabStop = false;
            groupBox6.Text = "Ganadora";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lbttvoto2);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(lbcand2);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(lbnomb2);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(440, 25);
            panel3.Name = "panel3";
            panel3.Size = new Size(379, 155);
            panel3.TabIndex = 2;
            // 
            // lbttvoto2
            // 
            lbttvoto2.AutoSize = true;
            lbttvoto2.Location = new Point(102, 102);
            lbttvoto2.Name = "lbttvoto2";
            lbttvoto2.Size = new Size(52, 15);
            lbttvoto2.TabIndex = 8;
            lbttvoto2.Text = "_________";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 66);
            label5.Name = "label5";
            label5.Size = new Size(75, 15);
            label5.TabIndex = 5;
            label5.Text = "Candidatura:";
            // 
            // lbcand2
            // 
            lbcand2.AutoSize = true;
            lbcand2.Location = new Point(102, 64);
            lbcand2.Name = "lbcand2";
            lbcand2.Size = new Size(52, 15);
            lbcand2.TabIndex = 7;
            lbcand2.Text = "_________";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 26);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 4;
            label6.Text = "Nombres:";
            // 
            // lbnomb2
            // 
            lbnomb2.AutoSize = true;
            lbnomb2.Location = new Point(102, 23);
            lbnomb2.Name = "lbnomb2";
            lbnomb2.Size = new Size(52, 15);
            lbnomb2.TabIndex = 6;
            lbnomb2.Text = "_________";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(19, 105);
            label7.Name = "label7";
            label7.Size = new Size(67, 15);
            label7.TabIndex = 3;
            label7.Text = "Total Votos:";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lbttvoto);
            panel2.Controls.Add(lbcand);
            panel2.Controls.Add(lbnombre);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(18, 25);
            panel2.Name = "panel2";
            panel2.Size = new Size(373, 155);
            panel2.TabIndex = 1;
            // 
            // lbttvoto
            // 
            lbttvoto.AutoSize = true;
            lbttvoto.Location = new Point(89, 101);
            lbttvoto.Name = "lbttvoto";
            lbttvoto.Size = new Size(52, 15);
            lbttvoto.TabIndex = 5;
            lbttvoto.Text = "_________";
            // 
            // lbcand
            // 
            lbcand.AutoSize = true;
            lbcand.Location = new Point(90, 64);
            lbcand.Name = "lbcand";
            lbcand.Size = new Size(52, 15);
            lbcand.TabIndex = 4;
            lbcand.Text = "_________";
            // 
            // lbnombre
            // 
            lbnombre.AutoSize = true;
            lbnombre.Location = new Point(90, 24);
            lbnombre.Name = "lbnombre";
            lbnombre.Size = new Size(52, 15);
            lbnombre.TabIndex = 3;
            lbnombre.Text = "_________";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 63);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 2;
            label4.Text = "Candidatura:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 23);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 1;
            label3.Text = "Nombres:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 102);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 0;
            label2.Text = "Total Votos:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(barra2);
            groupBox5.Location = new Point(464, 394);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(388, 401);
            groupBox5.TabIndex = 6;
            groupBox5.TabStop = false;
            groupBox5.Text = "Genero Miss Fotogenia";
            // 
            // barra2
            // 
            chartArea3.Name = "ChartArea1";
            barra2.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            barra2.Legends.Add(legend3);
            barra2.Location = new Point(28, 22);
            barra2.Name = "barra2";
            barra2.Size = new Size(312, 300);
            barra2.TabIndex = 0;
            barra2.Text = "chart2";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(barra1);
            groupBox4.Location = new Point(27, 390);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(388, 410);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "Genero ReinaFCMF";
            // 
            // barra1
            // 
            chartArea4.Name = "ChartArea1";
            barra1.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            barra1.Legends.Add(legend4);
            barra1.Location = new Point(28, 22);
            barra1.Name = "barra1";
            barra1.Size = new Size(312, 300);
            barra1.TabIndex = 0;
            barra1.Text = "chart1";
            // 
            // FrmResultado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(910, 548);
            Controls.Add(groupBox3);
            Controls.Add(label1);
            Name = "FrmResultado";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmResultado";
            Load += FrmResultado_Load;
            ((System.ComponentModel.ISupportInitialize)Grafico1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Grafico2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)barra2).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)barra1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart Grafico1;
        private System.Windows.Forms.DataVisualization.Charting.Chart Grafico2;
        private Label label1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Panel panel1;
        private GroupBox groupBox4;
        private GroupBox groupBox6;
        private Panel panel3;
        private Panel panel2;
        private Label label2;
        private GroupBox groupBox5;
        private System.Windows.Forms.DataVisualization.Charting.Chart barra2;
        private System.Windows.Forms.DataVisualization.Charting.Chart barra1;
        private Label lbttvoto2;
        private Label label5;
        private Label lbcand2;
        private Label label6;
        private Label lbnomb2;
        private Label label7;
        private Label lbttvoto;
        private Label lbcand;
        private Label lbnombre;
        private Label label4;
        private Label label3;
    }
}