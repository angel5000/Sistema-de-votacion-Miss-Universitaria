namespace ProyectoGrupo2
{
    partial class Principal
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
            principalToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            estudianteToolStripMenuItem = new ToolStripMenuItem();
            administradorToolStripMenuItem = new ToolStripMenuItem();
            gestorToolStripMenuItem = new ToolStripMenuItem();
            candidatasToolStripMenuItem = new ToolStripMenuItem();
            resultadosToolStripMenuItem = new ToolStripMenuItem();
            cerrarSesionToolStripMenuItem = new ToolStripMenuItem();
            paneletiq = new Panel();
            lbrol = new Label();
            lbnombusuario = new Label();
            label5 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            barra = new ProgressBar();
            menuStrip1.SuspendLayout();
            paneletiq.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(255, 225, 250);
            menuStrip1.Items.AddRange(new ToolStripItem[] { principalToolStripMenuItem, usuariosToolStripMenuItem, gestorToolStripMenuItem, resultadosToolStripMenuItem, cerrarSesionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(896, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // principalToolStripMenuItem
            // 
            principalToolStripMenuItem.Name = "principalToolStripMenuItem";
            principalToolStripMenuItem.Size = new Size(65, 20);
            principalToolStripMenuItem.Text = "Principal";
            principalToolStripMenuItem.Click += principalToolStripMenuItem_Click;
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { estudianteToolStripMenuItem, administradorToolStripMenuItem });
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(64, 20);
            usuariosToolStripMenuItem.Text = "Usuarios";
            // 
            // estudianteToolStripMenuItem
            // 
            estudianteToolStripMenuItem.Name = "estudianteToolStripMenuItem";
            estudianteToolStripMenuItem.Size = new Size(150, 22);
            estudianteToolStripMenuItem.Text = "Estudiante";
            estudianteToolStripMenuItem.Click += estudianteToolStripMenuItem_Click;
            // 
            // administradorToolStripMenuItem
            // 
            administradorToolStripMenuItem.Name = "administradorToolStripMenuItem";
            administradorToolStripMenuItem.Size = new Size(150, 22);
            administradorToolStripMenuItem.Text = "Administrador";
            administradorToolStripMenuItem.Click += administradorToolStripMenuItem_Click;
            // 
            // gestorToolStripMenuItem
            // 
            gestorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { candidatasToolStripMenuItem });
            gestorToolStripMenuItem.Name = "gestorToolStripMenuItem";
            gestorToolStripMenuItem.Size = new Size(53, 20);
            gestorToolStripMenuItem.Text = "Gestor";
            gestorToolStripMenuItem.Click += gestorToolStripMenuItem_Click;
            // 
            // candidatasToolStripMenuItem
            // 
            candidatasToolStripMenuItem.Name = "candidatasToolStripMenuItem";
            candidatasToolStripMenuItem.Size = new Size(133, 22);
            candidatasToolStripMenuItem.Text = "Candidatas";
            candidatasToolStripMenuItem.Click += candidatasToolStripMenuItem_Click;
            // 
            // resultadosToolStripMenuItem
            // 
            resultadosToolStripMenuItem.Name = "resultadosToolStripMenuItem";
            resultadosToolStripMenuItem.Size = new Size(76, 20);
            resultadosToolStripMenuItem.Text = "Resultados";
            resultadosToolStripMenuItem.Click += resultadosToolStripMenuItem_Click;
            // 
            // cerrarSesionToolStripMenuItem
            // 
            cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            cerrarSesionToolStripMenuItem.Size = new Size(88, 20);
            cerrarSesionToolStripMenuItem.Text = "Cerrar Sesion";
            cerrarSesionToolStripMenuItem.Click += cerrarSesionToolStripMenuItem_Click;
            // 
            // paneletiq
            // 
            paneletiq.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            paneletiq.AutoSize = true;
            paneletiq.BackColor = Color.FromArgb(255, 225, 250);
            paneletiq.Controls.Add(lbrol);
            paneletiq.Controls.Add(lbnombusuario);
            paneletiq.Controls.Add(label5);
            paneletiq.Location = new Point(0, 24);
            paneletiq.Name = "paneletiq";
            paneletiq.Size = new Size(896, 20);
            paneletiq.TabIndex = 2;
            // 
            // lbrol
            // 
            lbrol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbrol.AutoEllipsis = true;
            lbrol.AutoSize = true;
            lbrol.Location = new Point(137, 5);
            lbrol.Name = "lbrol";
            lbrol.Size = new Size(47, 15);
            lbrol.TabIndex = 21;
            lbrol.Text = "________";
            // 
            // lbnombusuario
            // 
            lbnombusuario.AutoSize = true;
            lbnombusuario.Dock = DockStyle.Right;
            lbnombusuario.Location = new Point(805, 0);
            lbnombusuario.Name = "lbnombusuario";
            lbnombusuario.Size = new Size(91, 15);
            lbnombusuario.TabIndex = 20;
            lbnombusuario.Text = "UsuarioNombre";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoEllipsis = true;
            label5.AutoSize = true;
            label5.Location = new Point(8, 5);
            label5.Name = "label5";
            label5.Size = new Size(113, 15);
            label5.TabIndex = 19;
            label5.Text = "Sistema de Votacion";
            // 
            // barra
            // 
            barra.Dock = DockStyle.Top;
            barra.Location = new Point(0, 24);
            barra.MarqueeAnimationSpeed = 80;
            barra.Name = "barra";
            barra.RightToLeft = RightToLeft.Yes;
            barra.Size = new Size(896, 3);
            barra.Step = 25;
            barra.Style = ProgressBarStyle.Continuous;
            barra.TabIndex = 4;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 495);
            Controls.Add(barra);
            Controls.Add(paneletiq);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Principal";
            Text = "Principal";
            WindowState = FormWindowState.Maximized;
            Load += Principal_Load;
            MdiChildActivate += Principal_MdiChildActivate;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            paneletiq.ResumeLayout(false);
            paneletiq.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem principalToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem estudianteToolStripMenuItem;
        private ToolStripMenuItem administradorToolStripMenuItem;
        private ToolStripMenuItem gestorToolStripMenuItem;
        private ToolStripMenuItem candidatasToolStripMenuItem;
        private Panel paneletiq;
        private Label lbnombusuario;
        private Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ProgressBar barra;
        private ToolStripMenuItem resultadosToolStripMenuItem;
        private ToolStripMenuItem cerrarSesionToolStripMenuItem;
        private Label lbrol;
    }
}