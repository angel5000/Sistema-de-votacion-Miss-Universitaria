using CapaNegocio;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ProyectoGrupo2
{
    public partial class FrmAmdCandidatas : Form
    {
        GestorCandidatas gc = new GestorCandidatas();
        public FrmAmdCandidatas()
        {
            InitializeComponent();
        }

        private void FrmAmdCandidatas_Load(object sender, EventArgs e)
        {
            bteliminar.Enabled = false;
            btmodificar.Enabled = false;
            btguardar.Enabled = false;
            mostrarlista();
        }

        public void mostrarlista()
        {
            datacand.DataSource = gc.ConsultarCanidatasADM();
        }

        private void datacand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < datacand.Rows.Count)
            {
                DataGridViewRow fila = datacand.Rows[e.RowIndex];


                txtid.Text = fila.Cells["ID"].Value.ToString();
                txtnomb.Text = fila.Cells["Nombres"].Value.ToString();
                txtuser.Text = fila.Cells["Usuario"].Value.ToString();
                txtcontra.Text = fila.Cells["Contrasena"].Value.ToString();
                txtape.Text = fila.Cells["Apellidos"].Value.ToString();
                txtpasti.Text = fila.Cells["Pasatiempo"].Value.ToString();
                txthabili.Text = fila.Cells["Habilidades"].Value.ToString();
                txtestudi.Text = fila.Cells["Estudios"].Value.ToString();
                txtintere.Text = fila.Cells["Intereses"].Value.ToString();
                txtcand.Text = fila.Cells["Candidatura"].Value.ToString();
                textrichaspi.Text = fila.Cells["Aspiraciones"].Value.ToString();
                txtmail.Text = fila.Cells["Email"].Value.ToString();


                btmodificar.Enabled = true;
                bteliminar.Enabled = true;

            }
        }

        private void btnuevo_Click(object sender, EventArgs e)
        {
            datacand.ClearSelection();
            limpiarcampos();
        }
        public void limpiarcampos()
        {
            foreach (TextBox textBox in groupBox2.Controls.OfType<TextBox>())
            {
                textBox.Text = string.Empty;
            }
        }

        private void btmodificar_Click(object sender, EventArgs e)
        {
            gc.IdCandidata = Convert.ToInt32(txtid.Text);
            gc.Nombres = txtnomb.Text;
            gc.Apellidos = txtape.Text;
            gc.Usuario = txtuser.Text;
            gc.Contrasena = txtcontra.Text;
            gc.Aspiraciones = textrichaspi.Text;
            gc.Habilidades = txthabili.Text;
            gc.Intereses = txtintere.Text;
            gc.Email = txtmail.Text;
            gc.Estudios = txtestudi.Text;
            gc.Candidatura = txtcand.Text;
            gc.Pasatiempo = txtpasti.Text;
            gc.ModificarCandidataADM();
            MessageBox.Show(gc.Exito() + gc.Error());
            mostrarlista();
            limpiarcampos();
        }

        private void bteliminar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Deseas Eliminar este estudiante?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {

                gc.EliminarCandidataADM(gc.idalbum(Convert.ToInt32(txtid.Text)), Convert.ToInt32(txtid.Text));
                MessageBox.Show(gc.Exito());
                mostrarlista();
                if (gc.Error() != "")
                {
                    MessageBox.Show(gc.Error());
                }

                limpiarcampos();
            }
            else if (result == DialogResult.Cancel)
            {
                mostrarlista();
            }




            limpiarcampos();
        }

        private void btguardar_Click(object sender, EventArgs e)
        {

        }
    }
}
