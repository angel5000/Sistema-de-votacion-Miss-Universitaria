using CapaDatos;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ProyectoGrupo2
{
    public partial class SubirFoto : Form
    {
        GestorCandidatas mg;
        bool subida = false;
        string ruta;
        string r1 = string.Empty, r2 = string.Empty, r3 = string.Empty, r4 = string.Empty;
        int Idalbum;
        FrmGestor fgt2;
        Image imagenOriginal;
        public SubirFoto(int idalbum, GestorCandidatas gc, FrmGestor fgt)
        {
            InitializeComponent();
            Idalbum = idalbum;
            mg = gc;
            fgt2 = fgt;
            imagenOriginal = pictureBox1.Image;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;
                r1 = ruta;
                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);


                    pictureBox1.Image = image;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    btrev1.Enabled = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        public void opendialog(PictureBox pic)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {

            if (r1 != string.Empty && r1 != string.Empty && r3 != string.Empty && r4 != string.Empty && CamposVacioscl() == false)
            {
                subirimg();
                MessageBox.Show("Fotos subidas Correctamente");
                fgt2.portada(r4);
                this.Hide();
            }
            else
            {
                MessageBox.Show("Suba todas sus 4 fotos y/o registre sus titulos y descripciones");

            }



        }

        private bool CamposVacioscl()
        {
            return panel1.Controls.OfType<TextBox>().Any(textBox => string.IsNullOrEmpty(textBox.Text));
        }


        public void subirimg()
        {


            mg.subirfoto(Idalbum, tituft1.Text, descft1.Text, tituft2.Text, descft2.Text, tituft3.Text,
                descft3.Text, tituft4.Text, descft4.Text, r1, r2, r3, r4);
          
            subida = true;
            mg.Albumlleno(Idalbum, subida);
        }
        public bool subid()
        {
            return subida;
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;
                r2 = ruta;
                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);


                    pictureBox2.Image = image;
                    pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                    btrev2.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;
                r3 = ruta;
                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);

                    pictureBox3.Image = image;
                    pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                    btrev3.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Todos los archivos|*.*";


            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {

                ruta = openFileDialog.FileName;
                r4 = ruta;
                try
                {

                    System.Drawing.Bitmap image = new System.Drawing.Bitmap(ruta);


                    pictureBox4.Image = image;
                    pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
                    btrev4.Enabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btrev1_Click(object sender, EventArgs e)
        {
            r1 = string.Empty;
            pictureBox1.Image = imagenOriginal;
            btrev1.Enabled = false;
        }

        private void btrev2_Click(object sender, EventArgs e)
        {
            r2 = string.Empty;
            pictureBox2.Image = imagenOriginal;
            btrev2.Enabled = false;
        }

        private void btrev3_Click(object sender, EventArgs e)
        {
            r3 = string.Empty;
            pictureBox3.Image = imagenOriginal;
            btrev3.Enabled = false;
        }

        private void btrev4_Click(object sender, EventArgs e)
        {
            r4 = string.Empty;
            pictureBox4.Image = imagenOriginal;
            btrev4.Enabled = false;
        }

        private void btcancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
