namespace ProyectoGrupo2
{
    partial class FrmAdministrador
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
            menuStrip1 = new MenuStrip();
            coToolStripMenuItem = new ToolStripMenuItem();
            estudiantesToolStripMenuItem = new ToolStripMenuItem();
            candidatasToolStripMenuItem = new ToolStripMenuItem();
            eventoToolStripMenuItem = new ToolStripMenuItem();
            mostrarResultadosToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { coToolStripMenuItem, eventoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1045, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // coToolStripMenuItem
            // 
            coToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { estudiantesToolStripMenuItem, candidatasToolStripMenuItem });
            coToolStripMenuItem.Name = "coToolStripMenuItem";
            coToolStripMenuItem.Size = new Size(64, 20);
            coToolStripMenuItem.Text = "Usuarios";
            // 
            // estudiantesToolStripMenuItem
            // 
            estudiantesToolStripMenuItem.Name = "estudiantesToolStripMenuItem";
            estudiantesToolStripMenuItem.Size = new Size(134, 22);
            estudiantesToolStripMenuItem.Text = "Estudiantes";
            estudiantesToolStripMenuItem.Click += estudiantesToolStripMenuItem_Click;
            // 
            // candidatasToolStripMenuItem
            // 
            candidatasToolStripMenuItem.Name = "candidatasToolStripMenuItem";
            candidatasToolStripMenuItem.Size = new Size(134, 22);
            candidatasToolStripMenuItem.Text = "Candidatas";
            candidatasToolStripMenuItem.Click += candidatasToolStripMenuItem_Click;
            // 
            // eventoToolStripMenuItem
            // 
            eventoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mostrarResultadosToolStripMenuItem });
            eventoToolStripMenuItem.Name = "eventoToolStripMenuItem";
            eventoToolStripMenuItem.Size = new Size(55, 20);
            eventoToolStripMenuItem.Text = "Evento";
            // 
            // mostrarResultadosToolStripMenuItem
            // 
            mostrarResultadosToolStripMenuItem.Name = "mostrarResultadosToolStripMenuItem";
            mostrarResultadosToolStripMenuItem.Size = new Size(180, 22);
            mostrarResultadosToolStripMenuItem.Text = "Mostrar Resultados";
            mostrarResultadosToolStripMenuItem.Click += mostrarResultadosToolStripMenuItem_Click;
            // 
            // FrmAdministrador
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1045, 556);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmAdministrador";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmAdministrador";
            Load += FrmAdministrador_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem coToolStripMenuItem;
        private ToolStripMenuItem estudiantesToolStripMenuItem;
        private ToolStripMenuItem candidatasToolStripMenuItem;
        private ToolStripMenuItem eventoToolStripMenuItem;
        private ToolStripMenuItem mostrarResultadosToolStripMenuItem;
    }
}