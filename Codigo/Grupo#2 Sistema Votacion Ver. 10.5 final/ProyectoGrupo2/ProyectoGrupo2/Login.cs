using CapaNegocio;
using System;

namespace ProyectoGrupo2
{
    public partial class Login : Form
    {
        bool ventan = false; FrmRegistro rg2;
        GestorCandidatas gc2;
        Label lbnomuser;
        Panel paneletiq;
        ProgressBar barra;
        GestorEstudiante ge2;
        FrmVotacion fv;
        public string usuario = "", contra = "";
        Ventanas vt2;
        ToolStripMenuItem sesionfuera;
        Label lbrol;
        public Login(FrmRegistro rg, GestorCandidatas gc, Label lbnomb, Panel etiq,
            ProgressBar bar, GestorEstudiante ge, Ventanas vt, ToolStripMenuItem sesion, Label rol)
        {


            InitializeComponent();

            rg2 = rg;
            gc2 = gc;
            lbnomuser = lbnomb;
            paneletiq = etiq;
            barra = bar;
            ge2 = ge;
            vt2 = vt;
            sesionfuera = sesion;
            paneletiq.AutoSize = true;
            lbrol = rol;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            abrir();
            this.Hide();



        }
        public void abrir()
        {
            rg2.MdiParent = this.MdiParent;
            rg2.Show();
        }
        public void cerrar()
        {
            rg2.MdiParent = this.MdiParent;
            rg2.Hide();
        }



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
        }


        private void label5_Click(object sender, EventArgs e)
        {
        }


        private void Login_Load(object sender, EventArgs e)
        {

            fv = new FrmVotacion(ge2, vt2, paneletiq);
        }

        private void btsesion_Click(object sender, EventArgs e)
        {

            barra.Value = 50;
            ge2.idusuario(gc2.dusuario());
            usuario = txtusua.Text;
            contra = txtcontra.Text;
            gc2.Iniciarsesion(txtusua.Text, txtcontra.Text, true);
            barra.Value = 75;
            if (gc2.Perfil() != "")
            {

                barra.Value = 100;
                MessageBox.Show(gc2.Exito());


                barra.Value = 0;

                if (gc2.Perfil() == "Gestor")
                {
                    List<GestorCandidatas> candidatas = gc2.Mostrardatos(gc2.dusuario());

                    if (candidatas.Count > 0)
                    {

                        paneletiq.Show();

                        GestorCandidatas primeraCandidata = candidatas[0];
                        lbnomuser.Text = primeraCandidata.Nombres + " " + primeraCandidata.Apellidos;
                        lbrol.Text = gc2.Perfil();
                        sesionfuera.Visible = true;
                        this.Hide();
                    }
                }
                if (gc2.Perfil() == "Estudiante")
                {
                    paneletiq.Show();

                    if (ge2.getmatricula(txtusua.Text) != 0)
                    {

                        lbnomuser.Text = ge2.GetNombresEstudiante(gc2.dusuario());
                    }
                    sesionfuera.Visible = true;
                    lbrol.Text = gc2.Perfil();
                    this.Hide();
                }
                if (gc2.Perfil() == "Administrador")
                {

                    paneletiq.Show();

                    lbnomuser.Text = "Administrador1";
                    lbrol.Text = gc2.Perfil();
                    sesionfuera.Visible = true;
                    this.Hide();
                }


            }
            else
            {
                MessageBox.Show(gc2.Error());

                barra.Value = 0;
            }

            txtusua.Text = "";
            txtcontra.Text = "";

        }
    }
}