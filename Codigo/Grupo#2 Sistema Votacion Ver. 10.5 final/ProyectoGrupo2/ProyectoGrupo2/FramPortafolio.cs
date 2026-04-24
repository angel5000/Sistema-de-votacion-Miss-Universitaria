using CapaDatos;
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
    public partial class FramPortafolio : Form
    {
        int idcand = 0;
        GestorCandidatas gc;
        GestorEstudiante ge = new GestorEstudiante();
        PictureBox pb, pb2;
        Panel p1;
        string ruta = "";
        Label lbtitulo, lbdescrip;
        TextBox txttitu, txtdescrip;
        int idalbum = 0;
        Form album;

        string usr = "";

        public FramPortafolio(int id, GestorEstudiante gst, Ventanas vt, GestorCandidatas gtc)
        {
            InitializeComponent();
            idcand = id;

            gc = gtc;
            ge = gst;
            etiqvoto.Hide();
            vt.ventanaEst2(this);

        }

        private void FramPortafolio_Load(object sender, EventArgs e)
        {

            mostrarportafolio();
            mostrarvoto();
            cagalbum();
            // MessageBox.Show(ge.(ge.matricula()) + "" + ge.matricula());



        }

        public void mostrarvoto()
        {
            if (ge.VerificarVotoMissFotogeia(ge.Matricula()) == true && lbcandida.Text == "Miss Fotogenia" || ge.VerificarVotoFCMF(ge.Matricula()) == true && lbcandida.Text == "Reina FCMF")
            {
                btVotar.Enabled = false;
                lbtituvoto.Show();
                etiqvoto.Show();
                if (lbcandida.Text == "Miss Fotogenia")
                {
                    etiqvoto.Text = ge.nombrecandi() + " " + ge.apecand() + " " + ge.CandidaturaCAND();
                }
                else
                {
                    etiqvoto.Text = ge.nombrecandi() + " " + ge.apecand() + " " + ge.CandidaturaCAND();
                }

                //etiqvoto.TextAlign = ContentAlignment.MiddleCenter;
                btVotar.Text = "Voto realizado";
            }
            else
            {
                btVotar.Enabled = true;
                etiqvoto.Hide();
                lbtituvoto.Hide();
            }

        }

        public void mostrarportafolio()
        {
            barra.Value = 25;
            List<GestorCandidatas> candidatas = gc.Mostrardatos(idcand);

            if (candidatas.Count > 0)
            {
                barra.Value = 50;
                GestorCandidatas primeraCandidata = candidatas[0];

                lbnombre.Text = primeraCandidata.Nombres;
                lbape.Text = primeraCandidata.Apellidos;
                lbpastp.Text = primeraCandidata.Pasatiempo;
                lbhbl.Text = primeraCandidata.Habilidades;
                lbinter.Text = primeraCandidata.Intereses;
                lbestudi.Text = primeraCandidata.Estudios;
                lbcandida.Text = primeraCandidata.Candidatura;
                richaspft.Text = primeraCandidata.Aspiraciones;
                lbcandida.Text = primeraCandidata.Candidatura;
                barra.Value = 75;
                Image imagen = null;
                if (gc.fotopf() != null && gc.fotopf().Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(gc.fotopf()))
                    {
                        imagen = Image.FromStream(ms);
                    }
                }
                pictureBox1.Image = imagen;
                barra.Value = 100;
            }
            barra.Value = 0;
        }

        public void Listaralbum(string titulo, string descrip, int idalb)
        {
            barra.Value = 25;
            p1 = new Panel();
            Label l1 = new Label();
            ////////

            Label lbtit = new Label();
            lbtit.Text = "Titulo: ";
            lbtit.Size = new Size(55, 23);
            lbtit.Location = new Point(6, 5);
            Label lbdes = new Label();
            lbdes.Text = "Descripcion: ";
            lbdes.Size = new Size(90, 60);
            lbdes.Location = new Point(7, 215);
            barra.Value = 35;
            lbtitulo = new Label();
            lbtitulo.Text = titulo;
            lbtitulo.Size = new Size(55, 25);
            lbtitulo.Location = new Point(50, 4);
            lbdescrip = new Label();
            lbdescrip.Text = descrip;
            lbdescrip.Size = new Size(80, 25);
            lbdescrip.Location = new Point(85, 214);
            p1.Controls.Add(lbtitulo);
            p1.Controls.Add(lbdescrip);
            p1.Controls.Add(lbtit);
            p1.Controls.Add(lbdes);
            barra.Value = 60;
            ////////
            pb = new PictureBox();
            p1.Location = new Point(5, 50);
            p1.Size = new Size(305, 280);
            p1.BorderStyle = BorderStyle.FixedSingle;
            p1.BackColor = Color.Olive;
            l1.Text = "Nombre candidata";
            l1.Size = new Size(110, 35);
            l1.Location = new Point(8, 190);
            p1.Controls.Add(l1);
            barra.Value = 70;

            pb.Tag = idalb;

            pb.Location = new Point(8, 30);
            pb.Size = new Size(270, 160);
            pb.BackColor = Color.WhiteSmoke;
            pb.Image = Properties.Resources.agregar;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Click += pb1_Click;
            p1.Controls.Add(pb);
            barra.Value = 80;
            flowLayoutPanel2.Controls.Add(p1);

        }
        private void pb1_Click(object sender, EventArgs e)
        {

            pb = sender as PictureBox;

            idalbum = Convert.ToInt32(pb.Tag);

            limpiar();

            mostrarimag();
            btatras.Enabled = true;

        }


        public void limpiar()
        {
            flowLayoutPanel2.Controls.Clear();
        }

        public void cagalbum()
        {
            List<Tuple<int, string, string>> albumes = new List<Tuple<int, string, string>>();
            int idalb = 0;
            string tituloalb = "";
            string descripcionalb = "";

            try
            {
                barra.Value = 25;

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarGaleria";
                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = idcand;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            idalb = reader.GetInt32(0);
                            tituloalb = reader.GetString(1);
                            descripcionalb = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);

                            albumes.Add(Tuple.Create(idalb, tituloalb, descripcionalb));

                        }
                        barra.Value = 50;
                    }

                    else
                    {
                        Console.WriteLine("No se encontraron registros para la candidata con ID: ");
                    }
                }
                cmd.ExecuteNonQuery();

                // cx.cerrarconexion();
                gc.cerrarconex();
                barra.Value = 75;
                foreach (var album in albumes)
                {

                    idalb = album.Item1;
                    tituloalb = album.Item2;
                    descripcionalb = album.Item3;

                    Listaralbum(tituloalb, descripcionalb, idalb);

                    using (MemoryStream ms = new MemoryStream(gc.CargarPortada(idalb)))
                    {
                        Image image = Image.FromStream(ms);
                        pb.Image = image;
                        pb.SizeMode = PictureBoxSizeMode.Zoom;
                        barra.Value = 85;

                        ms.Close();

                        barra.Value = 90;
                    }

                }
                barra.Value = 100;



            }

            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

            barra.Value = 0;
        }
        public void mostrarimag()
        {
            string id = "";
            byte[] imageBytes;
            List<Tuple<string, string, string, byte[]>> fotos = new List<Tuple<string, string, string, byte[]>>();
            try
            {
                barra.Value = 25;
                string titulo = "", descripcion = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarFotos";

                cmd.Parameters.AddWithValue("@albumID", pb.Tag);


                SqlDataReader reader = cmd.ExecuteReader();

                barra.Value = 35;

                while (reader.Read())
                {
                    imageBytes = (byte[])reader["Foto"];
                    id = reader["ID"].ToString();
                    titulo = reader["Titulo"].ToString();
                    descripcion = reader["Descripcion"].ToString();
                    fotos.Add(Tuple.Create(id, titulo, descripcion, imageBytes));

                    barra.Value = 50;
                }

                foreach (var foto in fotos)
                {

                    id = foto.Item1;
                    titulo = foto.Item2;
                    descripcion = foto.Item3;
                    imageBytes = foto.Item4;


                    p1 = new Panel();
                    pb2 = new PictureBox();
                    p1.Location = new Point(5, 50);
                    p1.Size = new Size(305, 230);
                    p1.BorderStyle = BorderStyle.FixedSingle;
                    p1.BackColor = Color.Olive;
                    pb2.Location = new Point(8, 30);
                    pb2.Size = new Size(260, 165);
                    pb2.BackColor = Color.WhiteSmoke;
                    pb2.SizeMode = PictureBoxSizeMode.Zoom;
                    barra.Value = 55;

                    Label lbtit = new Label();
                    lbtit.Text = "Titulo: ";
                    lbtit.Size = new Size(55, 23);
                    lbtit.Location = new Point(6, 5);
                    Label lbdes = new Label();
                    lbdes.Text = "Descripcion: ";
                    lbdes.Size = new Size(90, 45);
                    lbdes.Location = new Point(7, 200);

                    lbtitulo = new Label();
                    lbtitulo.Text = titulo;
                    lbtitulo.Size = new Size(55, 25);
                    lbtitulo.Location = new Point(50, 5);
                    pb2.Tag = Convert.ToInt32(id);

                    lbdescrip = new Label();
                    lbdescrip.Text = descripcion;
                    lbdescrip.Size = new Size(75, 20);
                    lbdescrip.Location = new Point(85, 198);
                    barra.Value = 70;


                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        barra.Value = 75;
                        Image image = Image.FromStream(ms);

                        pb2.Image = image;

                        p1.Controls.Add(lbtitulo);
                        p1.Controls.Add(lbdescrip);
                        p1.Controls.Add(lbtit);
                        p1.Controls.Add(lbdes);

                        pb2.Click += pb2_Click;

                        p1.Controls.Add(pb2);
                        barra.Value = 80;
                        flowLayoutPanel2.Controls.Add(p1);


                    }
                    barra.Value = 85;
                }
                gc.cerrarconex();
                barra.Value = 100;
            }


            catch (Exception ex)
            {

                MessageBox.Show("Error al cargar la imagen desde la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            barra.Value = 0;
        }
        private void pb2_Click(object sender, EventArgs e)
        {


            pb2 = sender as PictureBox;
            if (pb2 != null && pb2.Image != null)
            {

                FrmFotoComenta fc = new FrmFotoComenta(pb2.Image, ge.Matricula(), Convert.ToInt32(pb2.Tag.ToString()), idcand);
                fc.ShowDialog();


            }

        }

        private void btatras_Click(object sender, EventArgs e)
        {
            limpiar();

            cagalbum();
            btatras.Enabled = false;
        }

        private void btVotar_Click(object sender, EventArgs e)
        {
            barra.Value = 70;
            if (lbcandida.Text == "Miss Fotogenia")
            {
                barra.Value = 80;
                ge.VotarReinaFotogenia(idcand, ge.Matricula());
                barra.Value = 90;
                btVotar.Enabled = false;
                MessageBox.Show("Voto realizado");
                barra.Value = 95;
                btVotar.Text = "Voto realizado";
                barra.Value = 100;
            }

            if (lbcandida.Text == "Reina FCMF")
            {
                ge.VotarReinaFCMF(idcand, ge.Matricula());
                btVotar.Enabled = false;
                MessageBox.Show("Voto realizado");
                btVotar.Text = "Voto realizado";
                barra.Value = 95;

                barra.Value = 100;
            }
            mostrarvoto();
            barra.Value = 0;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
