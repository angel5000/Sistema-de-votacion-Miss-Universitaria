using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoGrupo2
{
    public partial class Principal : Form
    {
        bool ventanaabre = false, vent2;
        //  Form mifomr = new Login();
        GestorCandidatas gc = new GestorCandidatas();
        GestorEstudiante ge;
        public bool isLoginFormOpen = false;

        FrmRegistro rg;
        FrmGestor gt;
        FrmResultado frt;
        Login lg; Form mifomr;
        Ventanas vt = new Ventanas();
        public Principal()

        {

            InitializeComponent();

            cerrarSesionToolStripMenuItem.Visible = false;
            frt = new FrmResultado();
            ge = new GestorEstudiante(gc);
        }

        private void principalToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void candidatasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //  FrmGestor gt = new FrmGestor();
            if (gc.Perfil().Equals("Estudiante") || gc.Perfil().Equals("Administrador"))
            {
                MessageBox.Show("Perfil no autorizado");
            }
            if (gc.Perfil().Equals(""))
            {
                MessageBox.Show("Ingrese sus credenciales");
            }
            if (gc.Perfil().Equals("Gestor"))
            {

                Form miform = new FrmGestor(gc, paneletiq, barra, vt);
                miform.MdiParent = this;
                miform.BringToFront();
                miform.Show();

            }

        }

        private void Principal_Load(object sender, EventArgs e)
        {
            paneletiq.Hide();
            rg = new FrmRegistro(gc, ge, barra, paneletiq, lbnombusuario, vt, cerrarSesionToolStripMenuItem, lbrol);
            mifomr = new Login(rg, gc, lbnombusuario, paneletiq, barra, ge, vt, cerrarSesionToolStripMenuItem, lbrol);

            mifomr.MdiParent = this;
            mifomr.BringToFront();
            mifomr.Show();

        }

        private void estudianteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            // FramPortafolio p = new FramPortafolio();
            //   p.Show();


            if (gc.Perfil().Equals("Gestor") || gc.Perfil().Equals("Administrador"))
            {
                MessageBox.Show("Perfil no autorizado");
            }
            if (gc.Perfil().Equals(""))
            {
                MessageBox.Show("Ingrese sus credenciales");
            }
            if (gc.Perfil().Equals("Estudiante"))
            {



                Form frv = new FrmVotacion(ge, vt, paneletiq);

                frv.MdiParent = this;
                frv.BringToFront();
                frv.Show();
                // paneletiq.Hide();
                paneletiq.BringToFront();
            }


        }


        private void administradorToolStripMenuItem_Click(object sender, EventArgs e)
        {



            if (gc.Perfil().Equals("Gestor") || gc.Perfil().Equals("Estudiante"))
            {
                MessageBox.Show("Perfil no autorizado");
            }
            if (gc.Perfil().Equals("Administrador"))
            {

                FrmAdministrador fr = new FrmAdministrador(frt);
                fr.ShowDialog();
            }
            if (gc.Perfil().Equals(""))
            {
                MessageBox.Show("Ingrese sus credenciales");
            }
        }

        private void gestorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void resultadosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frt.ShowDialog();
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gc.Iniciarsesion(gc.user(), gc.pass(), false);
            MessageBox.Show("Sesion Cerrada");
            vt.cerrarventanas();
            Form mifomr = new Login(rg, gc, lbnombusuario, paneletiq, barra, ge, vt, cerrarSesionToolStripMenuItem, lbrol);
            mifomr.MdiParent = this;
            mifomr.BringToFront();
            mifomr.Show();
            cerrarSesionToolStripMenuItem.Visible = false;
            paneletiq.Hide();
            lbnombusuario.Text = "";
        }

        private void Principal_MdiChildActivate(object sender, EventArgs e)
        {

        }
    }
}
