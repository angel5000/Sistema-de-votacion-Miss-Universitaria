using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoGrupo2
{
    public partial class FrmVotacion : Form
    {
        GestorCandidatas gtc = new GestorCandidatas();
        GestorEstudiante gts = new GestorEstudiante();
        Button btporta1;

        string candidatura;
        Ventanas vt2;
        Panel pl2;
        public FrmVotacion(GestorEstudiante ge, Ventanas vt, Panel pl)
        {
            InitializeComponent();
            gts = ge;
            cbcandid.SelectedIndex = 0;
            vt2 = vt;
            vt2.ventanaEst(this);
            pl2 = pl;
            // gtc = gc;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmVotacion_Load(object sender, EventArgs e)
        {
            resumcandi(cbcandid.SelectedItem.ToString());

        }

        public void resumcandi(string Candidatura)
        {
            flowLayoutPanel1.Controls.Clear();


            string nombres;
            string apellidos;
            string informacionAcademica, intereses, candidatura, aspiraciones;
            byte[] foto; int id = 0;
            try
            {


                SqlCommand cmd = new SqlCommand();

                //  SqlDataAdapter adapter;
                cmd.Connection = gtc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarCandidatas";
                cmd.Parameters.AddWithValue("@candidatura", Candidatura);
                cmd.ExecuteNonQuery();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        id = (int)reader["ID"];
                        nombres = reader["Nombres"].ToString();
                        apellidos = reader["Apellidos"].ToString();
                        intereses = reader["Intereses"].ToString();
                        candidatura = reader["Candidatura"].ToString();
                        aspiraciones = reader["AspiracionesFuturas"].ToString();
                        foto = (byte[])reader["Foto"];
                        informacionAcademica = reader["InformacionAcademica"].ToString();

                        Panel panell = new Panel();

                        panell.Size = panel1.Size;
                        panell.Location = panel1.Location;
                        panell.BorderStyle = panel1.BorderStyle;

                        btporta1 = new Button();
                        btporta1.Size = btporta.Size;
                        btporta1.Location = btporta.Location;
                        btporta1.Text = btporta.Text;
                        btporta1.Click += btporta1_Click;
                        btporta1.Tag = id;
                        ///////
                        Label lbnomb1 = new Label();
                        lbnomb1.Size = new Size(100, 26);
                        lbnomb1.Location = lbnomb.Location;
                        lbnomb1.Text = nombres + " " + apellidos;
                        Label lbn1 = new Label();
                        lbn1.Size = label2.Size;
                        lbn1.Location = label2.Location;
                        lbn1.Text = label2.Text;



                        ////////
                        Label lbinter1 = new Label();
                        lbinter1.Size = new Size(100, 26);
                        lbinter1.Location = lbinter.Location;
                        lbinter1.Text = intereses;
                        Label lbn2 = new Label();
                        lbn2.Size = label4.Size;
                        lbn2.Location = label4.Location;
                        lbn2.Text = label4.Text;

                        /////////////
                        Label lbaspir1 = new Label();
                        lbaspir1.Size = new Size(100, 26);
                        lbaspir1.Location = lbaspir.Location;
                        lbaspir1.Text = aspiraciones;
                        Label lbn3 = new Label();
                        lbn3.Size = label5.Size;
                        lbn3.Location = label5.Location;
                        lbn3.Text = label5.Text;

                        ///////////////
                        Label lbcandi1 = new Label();
                        lbcandi1.Size = new Size(100, 26);
                        lbcandi1.Location = lbcandi.Location;
                        lbcandi1.Text = candidatura;

                        Label lbn4 = new Label();
                        lbn4.Size = label3.Size;
                        lbn4.Location = label3.Location;
                        lbn4.Text = label3.Text;

                        //////////
                        PictureBox pictureBox2 = new PictureBox();
                        pictureBox2.Size = pictureBox1.Size;
                        pictureBox2.Location = pictureBox1.Location;


                        Image imagen = null;

                        using (MemoryStream ms = new MemoryStream(foto))
                        {
                            imagen = Image.FromStream(ms);
                            pictureBox2.Image = imagen;
                            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                        }

                        // MessageBox.Show(aspiraciones);
                        panell.Controls.Add(btporta1);
                        panell.Controls.Add(lbn1);
                        panell.Controls.Add(lbn2);
                        panell.Controls.Add(lbn3);
                        panell.Controls.Add(lbn4);
                        panell.Controls.Add(lbnomb1);
                        panell.Controls.Add(lbinter1);
                        panell.Controls.Add(lbaspir1);
                        panell.Controls.Add(lbcandi1);
                        panell.Controls.Add(pictureBox2);
                        flowLayoutPanel1.Controls.Add(panell);

                    }
                    reader.Close();
                }
                gtc.cerrarconex();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // error = ex.Message;

            }


        }
        private void btporta1_Click(object sender, EventArgs e)
        {
            btporta1 = sender as Button;
            int id = Convert.ToInt32(btporta1.Tag);

            FramPortafolio port = new FramPortafolio(id, gts, vt2, gtc);
            port.MdiParent = this.MdiParent;
            port.Show();



        }



        private void cbcandid_SelectedIndexChanged(object sender, EventArgs e)
        {

            resumcandi(cbcandid.SelectedItem.ToString());
        }

        private void FrmVotacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            pl2.Show();
        }

        private void btporta_Click(object sender, EventArgs e)
        {

        }
    }
}
