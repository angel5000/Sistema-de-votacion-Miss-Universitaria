using CapaNegocio;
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
    public partial class FrmFotoComenta : Form
    {
        Image img;
        GestorEstudiante gest = new GestorEstudiante();
        int matricula2 , fotoid2,  idcan2;
        public FrmFotoComenta(Image imagen, int matricula, int fotoid, int idcan)
        {
            InitializeComponent();
            img = imagen;
            matricula2 = matricula; fotoid2 = fotoid;  idcan2=idcan;
        }

        private void FrmFotoComenta_Load(object sender, EventArgs e)
        {

            pictureBox1.Image = img;

        }

        private void btcomentar_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text != "")
            {
                gest.ComentarFoto(idcan2, matricula2, fotoid2, richTextBox1.Text);
                richTextBox1.Text = "";

                MessageBox.Show("Comentario Agregado");
                this.Hide();
            }
            else
            {
                MessageBox.Show("Ingrese un comentario");
            }

           
        }
    }
}
