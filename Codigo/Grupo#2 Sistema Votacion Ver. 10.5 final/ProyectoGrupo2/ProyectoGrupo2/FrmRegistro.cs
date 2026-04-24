using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoGrupo2
{
    public partial class FrmRegistro : Form
    {
       
        GestorCandidatas gc2; string perfil = string.Empty;
        ModuloSeguridad ms = new ModuloSeguridad();
        GestorEstudiante gest;
        Login lg;
        ProgressBar barra;
        Panel pl; Label lb;
        Ventanas vt2;
        ToolStripMenuItem sesionfuera;
        Label lbrol;
        public FrmRegistro( GestorCandidatas gc, GestorEstudiante ge, ProgressBar bar,
            Panel p1, Label l1, Ventanas vt, ToolStripMenuItem sesion,Label rol)
        {
            InitializeComponent();
            gc2 = gc;
            gest = ge;
            barra = bar;
            pl = p1;
            lb = l1;
            vt2 = vt;
            sesionfuera = sesion;
            lbrol = rol;
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            
            cbgenero.SelectedIndex = 0;
            groupBox1.Hide();
            cbgenero.Hide();
            label8.Hide();
            lg = new Login( this, gc2, lb, pl, barra, gest, vt2, sesionfuera,lbrol);
        }
        public void cerrar()
        {

            this.Hide();

        }


        private void FrmRegistro_FormClosing(object sender, FormClosingEventArgs e)
        {
          
        }

        
        public void login()
        {

            lg.MdiParent = this.MdiParent;
            lg.Show();

        }
        private void button1_Click(object sender, EventArgs e)
        {

            barra.Value = 50;
            if (CamposVacios() == true && perfil == string.Empty)
            {
                MessageBox.Show("Ingrese sus datos completos");
            }
            if (CamposVacios() == false && perfil == "Gestor" && ms.verificarCandidata(txtuser.Text) == 0)
            {
                gc2.Nombres = txtnomb.Text;
                gc2.Apellidos = txtape.Text;
                gc2.Usuario = txtuser.Text;
                gc2.Contrasena = txtcontra.Text;
                gc2.Email = txtmail.Text;
                barra.Value = 75;
                if (ms.verificarCandidata(txtuser.Text) == 1|| ms.verificarEstudiante(txtuser.Text) == 1)
                {
                    MessageBox.Show("Nombre de Usuario ya Registrado");

                }
                else
                {
                    gc2.registCandidatas(cbperfil.SelectedItem.ToString());


                    MessageBox.Show("Proceda a iniciar sesion con su usuario registrado");
                    login();
                    barra.Value = 100;
                    this.Hide();
                }
            }
            if (CamposVacios() == false && perfil == "Estudiante" && ms.verificarEstudiante(txtuser.Text) == 0)
            {
                if (ms.verificarEstudiante(txtuser.Text) == 1|| ms.verificarCandidata(txtuser.Text) == 1)
                {
                    MessageBox.Show("Nombre de Usuario ya Registrado");

                }
                else
                {


                    gest.RegistrarEstudiante(gest.GENEMatriculas(), txtnomb.Text, txtape.Text, txtuser.Text, txtcontra.Text,
                        txtmail.Text, perfil, "A", cbgenero.SelectedItem.ToString());

                    MessageBox.Show("Proceda a iniciar sesion con su usuario registrado");
                    foreach (TextBox textBox in groupBox1.Controls.OfType<TextBox>())
                    {
                        textBox.Text = string.Empty;
                    }
                    login();
                    this.Hide();
                }
            }

            limpiarcampos();
            cbperfil.SelectedIndex = -1;
            barra.Value = 0;

        }
        private bool CamposVacios()
        {
            return groupBox1.Controls.OfType<TextBox>().Any(textBox => string.IsNullOrEmpty(textBox.Text));
        }
        public void limpiarcampos()
        {
            foreach (TextBox textBox in groupBox1.Controls.OfType<TextBox>())
            {
                textBox.Text = string.Empty;
            }
        }
        private void cbperfil_SelectedIndexChanged(object sender, EventArgs e)
        {
            perfil = cbperfil.SelectedItem.ToString();
            if (cbperfil.SelectedIndex == 0)
            {
                groupBox1.Show();
                label8.Show();
                cbgenero.Show();
            }
            if (cbperfil.SelectedIndex == 1)
            {
                groupBox1.Show();
                cbgenero.Hide();
                label8.Hide();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            login();
        }
    }
}
