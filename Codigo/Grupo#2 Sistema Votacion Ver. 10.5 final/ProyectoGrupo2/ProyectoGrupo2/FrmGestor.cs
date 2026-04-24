using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CapaDatos;
using CapaNegocio;
using DataVisualization.core;
using static System.Net.Mime.MediaTypeNames;

namespace ProyectoGrupo2
{
    public partial class FrmGestor : Form
    {
        PictureBox pb, pb2;
        Panel p1;
        string ruta = "";
        Label lbtitulo, lbdescrip;
        TextBox txttitu, txtdescrip;
        GestorCandidatas gc2;
        SubirFoto sf;
        int idalbum = 0;
        Form album;
        bool nuevo = false;
        FrmGestor fgt;
        ProgressBar barra;
        System.Drawing.Image imagen;
        System.Drawing.Image imagepf;

        public FrmGestor(GestorCandidatas gc, Panel etiq, ProgressBar bar, Ventanas vt)
        {
            InitializeComponent();
            gc2 = gc;
            fgt = this;
            etiq.Hide();
            barra = bar;
            vt.ventanas(this);

            imagepf = pictureBox1.Image;
        }


        private void FrmGestor_Load(object sender, EventArgs e)
        {
            btatras.Enabled = false;
            barra.Value = 50;

            inscrito();
            cargarperfildatos();
            barra.Value = 0;
            flowLayoutPanel1.Controls.Clear();

            desactivarcampos();
            if (gc2.sesion() == false)
            {
                this.Close();
            }
        }
       public void inscrito()
        {
            if (gc2.inscrito(gc2.dusuario()) == true)
            {
                tabControl1.TabPages.Remove(tabPage1);
                panel4.Controls.Clear();
                barra.Value = 75;
                if (gc2.ContarAlbum() >= 1)
                {
                    nuevo = false;

                    cargalbum();
                    barra.Value = 100;
                }
            }
            else
            {
                tabControl1.TabPages.Remove(tabPage2);
                tabControl1.TabPages.Remove(tabPage3);
                tabControl1.TabPages.Remove(tabPage4);

            }
        }

        public void desactivarcampos()
        {
            txtnomb.Enabled = false;
            txtape.Enabled = false;
            txtpasat.Enabled = false;
            txthabi.Enabled = false;
            txtinter.Enabled = false;
            txtstudi.Enabled = false;
            txtcand.Enabled = false;
            richaspft.Enabled = false;
            txtmail.Enabled = false;
            txtcand.Enabled = false;
            btguarda.Hide();
            pbperfil.Click -= pbperfil_Click;
            btcancelar.Hide();
        }

        
        public void Listaralbum(string titulo, string descrip, int idalb)
        {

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

            pb.Tag = idalb;
           
            pb.Location = new Point(8, 30);
            pb.Size = new Size(270, 160);
            pb.BackColor = Color.WhiteSmoke;
            pb.Image = Properties.Resources.agregar;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Click += pb1_Click;
            p1.Controls.Add(pb);
            panel4.Controls.Add(p1);

        }
      
        
        public void cargalbum()
        {
          
            List<Tuple<int, string, string>> albumes = new List<Tuple<int, string, string>>();
            int idalb = 0;
            string tituloalb = "";
            string descripcionalb = "";

            try
            {
                barra.Value = 25;

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = gc2.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarGaleria";
                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = gc2.dusuario();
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
                            barra.Value = 50;
                        }


                    }

                    else
                    {
                        Console.WriteLine("No se encontraron registros para la candidata con ID: ");
                    }

                }



                foreach (var album in albumes)
                {

                    idalb = album.Item1;
                    tituloalb = album.Item2;
                    descripcionalb = album.Item3;

                    Listaralbum(tituloalb, descripcionalb, idalb);


                    using (MemoryStream ms = new MemoryStream(gc2.CargarPortada(idalb)))
                    {

                        System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                        pb.Image = image;
                        pb.SizeMode = PictureBoxSizeMode.Zoom;
                        barra.Value = 85;

                        ms.Close();

                    }


                }
                barra.Value = 100;

                gc2.cerrarconex();

            }
            catch (System.ArgumentNullException)
            {

            }
            catch (Exception ex)
            {


                MessageBox.Show(ex.Message);

            }

            barra.Value = 0;
        }

        public void mostrarimag()
        {

            try
            {
                barra.Value = 25;
                string titulo = "", descripcion = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = gc2.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarFotos";

                cmd.Parameters.AddWithValue("@albumID", pb.Tag);


                SqlDataReader reader = cmd.ExecuteReader();

                List<byte[]> imageBytesList = new List<byte[]>();
                while (reader.Read())
                {
                    byte[] imageBytes = (byte[])reader["Foto"];
                    titulo = reader["Titulo"].ToString();
                    descripcion = reader["Descripcion"].ToString();
                    imageBytesList.Add(imageBytes);
                    barra.Value = 50;
                }


                for (int i = 0; i < imageBytesList.Count; i++)
                {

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


                    lbdescrip = new Label();
                    lbdescrip.Text = descripcion;
                    lbdescrip.Size = new Size(75, 20);
                    lbdescrip.Location = new Point(85, 198);



                    using (MemoryStream ms = new MemoryStream(imageBytesList[i]))
                    {

                        System.Drawing.Image image = System.Drawing.Image.FromStream(ms);

                        pb2.Image = image;

                        p1.Controls.Add(lbtitulo);
                        p1.Controls.Add(lbdescrip);
                        p1.Controls.Add(lbtit);
                        p1.Controls.Add(lbdes);

                        pb2.Click += pb2_Click;

                        p1.Controls.Add(pb2);

                        panel4.Controls.Add(p1);
                        barra.Value = 75;

                    }

                }
                gc2.cerrarconex();
                barra.Value = 100;
            }


            catch (Exception ex)
            {

                MessageBox.Show("Error al cargar la imagen desde la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            barra.Value = 0;
        }

        public void limpiar()
        {
            panel4.Controls.Clear();
        }
        private void pb1_Click(object sender, EventArgs e)
        {

            pb = sender as PictureBox;
            Elialbm.Enabled = true;
            idalbum = Convert.ToInt32(pb.Tag);
            sf = new SubirFoto(idalbum, gc2, fgt);
            if (gc2.VerificarAlbumD(idalbum) == false)
            {
                sf.ShowDialog();

            }
            else
            {
                limpiar();

                mostrarimag();
                btatras.Enabled = true;
            }

        }

        private void pb2_Click(object sender, EventArgs e)
        {


            pb2 = sender as PictureBox;
            if (pb2 != null && pb2.Image != null)
            {

                pictureBox2.Image = new Bitmap(pb2.Image);
                richdescrip.Text = lbdescrip.Text;
                lbtitufoto.Text = lbtitulo.Text;

            }

        }

        private void btatras_Click(object sender, EventArgs e)
        {
            limpiar();
            cargalbum();
        
            btatras.Enabled = false;
            Elialbm.Enabled = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;

                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);


                    pictureBox1.Image = image;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)

        {
           

            if (CamposVacios()==false&&pictureBox1.Image!=imagepf)
            {
                gc2.IdCandidata = gc2.dusuario();
                gc2.Ruta = ruta;
                gc2.Estudios = txtestudi.Text;
                gc2.Pasatiempo = txtpasti.Text;
                gc2.Habilidades = txthabili.Text;
                gc2.Intereses = txtintere.Text;
                gc2.Aspiraciones = textrichaspi.Text;
                gc2.Candidatura = cbcandi.SelectedItem.ToString();

                gc2.Inscribircandidata();
                MessageBox.Show(gc2.Exito());

                gc2.confirmarinscripcion(gc2.dusuario(), true);

                tabControl1.TabPages.Add(tabPage2);
                tabControl1.TabPages.Add(tabPage3);
                tabControl1.TabPages.Add(tabPage4);
                tabControl1.TabPages.Remove(tabPage1);
                
            }
            if (CamposVacios() == true || pictureBox1.Image == imagepf)
            {
                MessageBox.Show("Llene los campos y/o foto de perfil");
            }
           
            inscrito();
         
            cargarperfildatos();
            flowLayoutPanel1.Controls.Clear();
            barra.Value = 0;
          

            desactivarcampos();
        }

        private bool CamposVacios()
        {
            return groupBox1.Controls.OfType<TextBox>()
    .Concat<Control>(groupBox1.Controls.OfType<ComboBox>())
    .Any(control =>
        (control is TextBox textBox && string.IsNullOrEmpty(textBox.Text)) ||
        (control is ComboBox comboBox && comboBox.SelectedItem == null)
    );
        }

        private void btcralbum_Click(object sender, EventArgs e)
        {
            crearAlbum();
        }

        public void crearAlbum()
        {
            album = new Form();
            GroupBox gb1 = new GroupBox();
            gb1.Size = new Size(250, 240);
            gb1.Location = new Point(10, 30);

            Label lbtt = new Label();
            lbtt.Text = "Crear un Album";
            lbtt.Size = new Size(170, 25);
            lbtt.Location = new Point(8, 10);
            lbtt.Font = new Font("Times New Roman", 16, FontStyle.Regular);
            Label lb1 = new Label();
            lb1.Text = "Titulo: ";
            lb1.Size = new Size(55, 25);
            lb1.Location = new Point(6, 30);
            Label lb2 = new Label();
            lb2.Text = "Descripcion: ";
            lb2.Size = new Size(80, 25);
            lb2.Location = new Point(6, 70);

            txttitu = new TextBox();
            txttitu.Size = new Size(120, 35);
            txttitu.Location = new Point(95, 27);
            txtdescrip = new TextBox();
            txtdescrip.Size = new Size(120, 35);
            txtdescrip.Location = new Point(95, 70);

            Button btcrear = new Button();
            btcrear.Text = "Crear";
            btcrear.Size = new Size(70, 30);
            btcrear.Location = new Point(95, 150);
            btcrear.Click += btcrea_Click;
            gb1.Controls.Add(lb1);
            gb1.Controls.Add(lb2);
            gb1.Controls.Add(txttitu);
            gb1.Controls.Add(txtdescrip);
            gb1.Controls.Add(btcrear);
            album.Size = new Size(280, 320);
            album.StartPosition = FormStartPosition.CenterScreen;
            album.Controls.Add(lbtt);
            album.Controls.Add(gb1);
            album.ShowDialog();

        }
        private void btcrea_Click(object sender, EventArgs e)
        {

            gc2.albumdata(gc2.dusuario(), txttitu.Text, txtdescrip.Text, false);
            idalbum = gc2.idalbum(gc2.dusuario());

            Listaralbum(txttitu.Text, txtdescrip.Text, idalbum);

            MessageBox.Show(gc2.Error());
            album.Hide();
        }

        public void portada(string ruta)
        {

            System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);

            pb.Image = image;
            pb.SizeMode = PictureBoxSizeMode.Zoom;

        }

        public void cargarperfildatos()
        {

            List<GestorCandidatas> candidatas = gc2.Mostrardatos(gc2.dusuario());
            System.Drawing.Image imagen = null;
            if (candidatas.Count > 0)
            {
                
                GestorCandidatas primeraCandidata = candidatas[0];
                lbnombusuario.Text = primeraCandidata.Nombres + " " + primeraCandidata.Apellidos;
                txtnomb.Text = primeraCandidata.Nombres;
                txtape.Text = primeraCandidata.Apellidos;
                txtpasat.Text = primeraCandidata.Pasatiempo;
                txthabi.Text = primeraCandidata.Habilidades;
                txtinter.Text = primeraCandidata.Intereses;
                txtstudi.Text = primeraCandidata.Estudios;
                txtcand.Text = primeraCandidata.Candidatura;
                richaspft.Text = primeraCandidata.Aspiraciones;
                lbtitugestor.Text = primeraCandidata.Candidatura;
                txtmail.Text = primeraCandidata.Email;

                if (gc2.fotopf() != null && gc2.fotopf().Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(gc2.fotopf()))
                    {
                        imagen = System.Drawing.Image.FromStream(ms);
                        pbperfil.Image = imagen;
                        pbperfil.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                }

            }

        }

        private void btactucomen_Click(object sender, EventArgs e)
        {
          
            barra.Value = 0;
           flowLayoutPanel1.Controls.Clear();


          
            foreach (var comentario in gc2.Vercomentario(gc2.dusuario()))
                {
               


                string comenta, fecha, nombres; int matricula, idcand, idfoto;

                    matricula = comentario.Item1;
                    string nombre = comentario.Item2;
                    string apellido = comentario.Item3;

                    idcand = comentario.Item4;
                    idfoto = comentario.Item5;
                    comenta = comentario.Item6;
                    fecha = comentario.Item7;
                    nombres = nombre + " " + apellido;

                    Panel panell = new Panel();
                    panell.Size = panel6.Size;
                    panell.Location = panel6.Location;
                    panell.BorderStyle = panel6.BorderStyle;

                    ///////
                    Label lbnomvt1 = new Label();
                    lbnomvt1.Size = new Size(100, 27);
                    lbnomvt1.Location = lbnomvt.Location;
                    lbnomvt1.Text = nombres;

                    Label lbn1 = new Label();
                    lbn1.Size = label1.Size;
                    lbn1.Location = label1.Location;
                    lbn1.Text = label1.Text;

                    Label lbn20 = new Label();
                    lbn20.Size = label20.Size;
                    lbn20.Location = label20.Location;
                    lbn20.Text = label20.Text;

                    Label lbn22 = new Label();
                    lbn22.Size = label22.Size;
                    lbn22.Location = label22.Location;
                    lbn22.Text = label22.Text;

                    Label lbn21 = new Label();
                    lbn21.Size = label21.Size;
                    lbn21.Location = label21.Location;
                    lbn21.Text = label21.Text;


                    /////////////
                    Label lbmatri1 = new Label();
                    lbmatri1.Size = new Size(100, 27);
                    lbmatri1.Location = lbmatri.Location;
                    lbmatri1.Text = Convert.ToString(matricula);
                    Label lbfecha1 = new Label();
                    lbfecha1.Size = new Size(150, 27);
                    lbfecha1.Location = lbfecha.Location;
                    lbfecha1.Text = fecha;


                    barra.Value = 45;

                    RichTextBox richcm = new RichTextBox();
                    richcm.Size = richcomet.Size;
                    richcm.Location = richcomet.Location;
                    richcm.Text = comenta;

                    PictureBox pictureBox2 = new PictureBox();
                    pictureBox2.Size = pbfotcm.Size;
                    pictureBox2.Location = pbfotcm.Location;
                    panell.Controls.Add(lbnomvt1);
                    panell.Controls.Add(lbn1);
                    panell.Controls.Add(lbn1);
                    panell.Controls.Add(lbn1);
                    panell.Controls.Add(lbn20);
                    panell.Controls.Add(lbn22);
                    panell.Controls.Add(lbn21);

                    panell.Controls.Add(lbfecha1);
                    panell.Controls.Add(lbmatri1);
                    panell.Controls.Add(lbfecha1);

                    panell.Controls.Add(richcm);
                    panell.Controls.Add(pictureBox2);
                    flowLayoutPanel1.Controls.Add(panell);
                    fotoscomentadas(idfoto, pictureBox2);
                    barra.Value = 65;

                }
  
            barra.Value = 0;
           
        }


        public void fotoscomentadas(int id, PictureBox pb)
        { 
            try
            {


                barra.Value = 75;
                string titulo = "", descripcion = "";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = gc2.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarFotocomentada";

                cmd.Parameters.AddWithValue("@FotoID", id);



                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        byte[] fotoBytes = (byte[])reader["Foto"];

                        System.Drawing.Image imagen1 = null;
                        using (MemoryStream ms = new MemoryStream(fotoBytes))
                        {
                            imagen1 = System.Drawing.Image.FromStream(ms);

                            pb.Image = imagen1;
                            pb.SizeMode = PictureBoxSizeMode.Zoom;
                            barra.Value = 100;
                        }

                    }
                }
                barra.Value = 0;
                gc2.cerrarconex();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btmodipf_Click(object sender, EventArgs e)
        {

            txtnomb.Enabled = true;
            txtape.Enabled = true;
            txtpasat.Enabled = true;
            txthabi.Enabled = true;
            txtinter.Enabled = true;
            txtstudi.Enabled = true;
            richaspft.Enabled = true;
            richaspft.ReadOnly = false;

            btguarda.Show();
            btcancelar.Show();

            pbperfil.Click += pbperfil_Click;
            btmodipf.Enabled = false;
            pbperfil.BackColor = Color.FromArgb(255, 192, 192);

        }

        private void btguarda_Click(object sender, EventArgs e)
        {


            gc2.ModificarCandidata(gc2.dusuario(), txtnomb.Text, txtape.Text, txtstudi.Text, txtpasat.Text
                , txthabi.Text, txtinter.Text, richaspft.Text);
            desactivarcampos();
            richaspft.ReadOnly = true;
            pbperfil.Click -= pbperfil_Click;
            MessageBox.Show(gc2.Exito());
            btmodipf.Enabled = true;


            cargarperfildatos();
        }

        private void pbperfil_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;

                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);


                    pbperfil.Image = image;
                    gc2.Modificarfotoperfil(gc2.dusuario(), ruta);
                    MessageBox.Show(gc2.Exito());
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btcancelar_Click(object sender, EventArgs e)
        {
            desactivarcampos();
            cargarperfildatos();
            btcancelar.Hide();
            btmodipf.Enabled = true;
            btguarda.Hide();

        }

        private void Elialbm_Click(object sender, EventArgs e) { 
        
            
            gc2.EliminarFotos(idalbum,gc2.dusuario());
           
            Elialbm.Enabled = false;
            limpiar();
            cargalbum();
            btatras.Enabled = false;
        }
    }
}
