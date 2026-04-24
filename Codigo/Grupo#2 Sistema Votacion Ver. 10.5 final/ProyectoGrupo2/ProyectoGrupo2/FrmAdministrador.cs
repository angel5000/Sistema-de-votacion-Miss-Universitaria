using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoGrupo2
{
    public partial class FrmAdministrador : Form
    {
        FrmResultado fr2;
        public FrmAdministrador(FrmResultado fr)
        {
            InitializeComponent();
            fr2 = fr;
        }

        private void estudiantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form fr = new FrmAdmEstudiantes(this);

            fr.MdiParent = this;
            fr.BringToFront();
            fr.Show();
        }

        private void candidatasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form fr = new FrmAmdCandidatas();

            fr.MdiParent = this;
            fr.BringToFront();
            fr.Show();
        }

        private void FrmAdministrador_Load(object sender, EventArgs e)
        {

        }

        private void mostrarResultadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fr2.mostrarvotos();
        }
    }
}
