using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
namespace ProyectoGrupo2
{
    public partial class FrmAdmEstudiantes : Form
    {
        GestorEstudiante gest = new GestorEstudiante();
        FrmAdministrador fr2;
        string genero = "";
        char estado;
        public FrmAdmEstudiantes(FrmAdministrador fr)
        {
            InitializeComponent();

        }

        private void FrmAdmEstudiantes_Load(object sender, EventArgs e)
        {

            mostrarlista();
            btmodificar.Enabled = false;
            bteliminar.Enabled = false;
            btguardar.Enabled = false;
        }


        public void mostrarlista()
        {
            dataestud.DataSource = gest.ConsultarEstudiante();

        }

        private void dataestud_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataestud.Rows.Count)
            {
                DataGridViewRow fila = dataestud.Rows[e.RowIndex];

                txmatri.Text = fila.Cells["Matricula"].Value.ToString();
                txtnomb.Text = fila.Cells["Nombres"].Value.ToString();
                txtape.Text = fila.Cells["Apellidos"].Value.ToString();
                txtuser.Text = fila.Cells["Usuario"].Value.ToString();
                txtcontra.Text = fila.Cells["Contrasena"].Value.ToString();
                txtmail.Text = fila.Cells["Email"].Value.ToString();
                cbgenero.SelectedItem = fila.Cells["Genero"].Value.ToString();
                estado = Convert.ToChar(fila.Cells["Estado"].Value.ToString());
                if (estado == 'A')
                {
                    chkstd.Checked = true;
                }
                else
                {
                    chkstd.Checked = false;
                }
                btmodificar.Enabled = true;
                bteliminar.Enabled = true;

            }
        }

        private void btnuevo_Click(object sender, EventArgs e)
        {
            dataestud.ClearSelection();
            btguardar.Enabled = true;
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
            gest.MatriculaEst = Convert.ToInt32(txmatri.Text);
            gest.Nombres = txtnomb.Text;
            gest.Apellidos = txtape.Text;
            gest.Usuario = txtuser.Text;
            gest.Contrasena = txtcontra.Text;
            gest.Genero = cbgenero.SelectedItem.ToString();
            gest.Estado = estado;
            gest.Email = txtmail.Text;

            gest.ModificarEstudianteadm();
            mostrarlista();
            MessageBox.Show(gest.Exito() + gest.Error());
            limpiarcampos();
        }

        private void chkstd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkstd.Checked == true)
            {
                estado = 'A';
            }
            else
            {
                estado = 'I';
            }
        }

        private void bteliminar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Deseas Eliminar este estudiante?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                gest.EliminarEstudianteadm(Convert.ToInt32(txmatri.Text));
                mostrarlista();
                MessageBox.Show(gest.Exito());
                if (gest.Error() != "")
                {
                    MessageBox.Show(gest.Error());
                }

                limpiarcampos();
            }
            else if (result == DialogResult.Cancel)
            {
                mostrarlista();
            }



        }

        private void btguardar_Click(object sender, EventArgs e)
        {
            limpiarcampos();
        }
    }
}
