using CapaNegocio;
using GrapeCity.DataVisualization.TypeScript;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace ProyectoGrupo2
{
    public partial class FrmResultado : Form
    {
        GestorCandidatas gc = new GestorCandidatas();

        public FrmResultado()
        {
            InitializeComponent();
            MissFCMF();
            GeneroFCMF();
            MissFotogenia();
            GeneroMissFotogenia();
        }

        private void FrmResultado_Load(object sender, EventArgs e)
        {

           
            
        }
        public void mostrarvotos()
        {
            ContarVotosFotogenia();
            ContarVotosFCMF();
        }
        public void MissFCMF()
        {
            Series serie = new Series("Candidatas");
            serie.ChartType = SeriesChartType.Pie;
            Title chartTitle = new Title();
            chartTitle.Text = "Votos Reina FCMF";
            Grafico1.Titles.Add(chartTitle);
            ////////////////
            Series serie1 = new Series("Genero Votos");
            serie1.ChartType = SeriesChartType.Column;
            Title titulo1 = new Title();
            titulo1.Text = "Votos Generos";
            barra1.Titles.Add(titulo1);

            string nombrecand, apellidcand;
            int cantidadVotos;

            int votosMasculinos = 0;
            int votosFemeninos = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ResultadosMissFCMF";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        nombrecand = reader.GetString(0);
                        apellidcand = reader.GetString(1);
                        cantidadVotos = reader.GetInt32(2);


                        serie.Points.AddXY(nombrecand + "" + apellidcand, cantidadVotos);


                    }

                    Grafico1.Series.Add(serie);


                    gc.cerrarconex();


                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

        }
        public void GeneroFCMF()
        {

            Series serie1 = new Series("Genero Votos");
            serie1.ChartType = SeriesChartType.Column;
            Title titulo1 = new Title();

            int votosMasculinos = 0;
            int votosFemeninos = 0;


            try
            {
                SqlCommand cmd2 = new SqlCommand();
                cmd2.Connection = gc.conexion();
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.CommandText = "ResultadosGeneroMissFCMF";
                using (SqlDataReader reader2 = cmd2.ExecuteReader())
                {

                    while (reader2.Read())
                    {

                        votosMasculinos = reader2.GetInt32(0);
                        votosFemeninos = reader2.GetInt32(1);

                        serie1.Points.AddXY("Masculino", votosMasculinos);
                        serie1.Points.AddXY("Femenino", votosFemeninos);


                    }


                    barra1.Series.Add(serie1);

                    gc.cerrarconex();
                }
            }
            catch (Exception ex)
            {

            }

        }


        public void MissFotogenia()
        {
            Series serie3 = new Series("Candidatas2");
            serie3.ChartType = SeriesChartType.Pie;

            Title chartTitle1 = new Title();
            chartTitle1.Text = "Votos Miss Fotogenia";
            Grafico2.Titles.Add(chartTitle1);
            /////////////////


            string nombrecand, apellidcand;
            int cantidadVotos;

            int votosMasculinos = 0;
            int votosFemeninos = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ResultadosVotacionMissFotogenica";
                using (SqlDataReader reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        nombrecand = reader.GetString(0);
                        apellidcand = reader.GetString(1);
                        cantidadVotos = reader.GetInt32(2);
                        votosMasculinos = reader.GetInt32(3);
                        votosFemeninos = reader.GetInt32(4);

                        serie3.Points.AddXY(nombrecand + "" + apellidcand, cantidadVotos);





                    }
                    Grafico2.Series.Add(serie3);
                    gc.cerrarconex();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }

        }
        public void GeneroMissFotogenia()
        {

            Series serie2 = new Series("Generos");
            serie2.ChartType = SeriesChartType.Column;
            Title titulo2 = new Title();
         
            int votosMasculinos = 0;
            int votosFemeninos = 0;



            try
            {
                SqlCommand cmd2 = new SqlCommand();
                cmd2.Connection = gc.conexion();
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.CommandText = "ResultadosGeneroMissFotogenia";
                using (SqlDataReader reader2 = cmd2.ExecuteReader())
                {

                    while (reader2.Read())
                    {

                        votosMasculinos = reader2.GetInt32(0);
                        votosFemeninos = reader2.GetInt32(1);

                        serie2.Points.AddXY("Masculino", votosMasculinos);
                        serie2.Points.AddXY("Femenino", votosFemeninos);


                    }


                    barra2.Series.Add(serie2);

                    gc.cerrarconex();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public void ContarVotosFotogenia()
        {
            int candidataID = 0, totalvotos = 0;

            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "TotalVotosMissFotogenica";

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        candidataID = Convert.ToInt32(reader["CandidataID"]);
                        totalvotos = Convert.ToInt32(reader["VotosMissFotogenica"]);




                    }
                }
                cmd.ExecuteNonQuery();
                List<GestorCandidatas> candidatas = gc.Mostrardatos(candidataID);
                if (candidatas.Count > 0)
                {

                    GestorCandidatas primeraCandidata = candidatas[0];
                    lbnombre.Text = primeraCandidata.Nombres + " " + primeraCandidata.Apellidos;

                    lbcand.Text = primeraCandidata.Candidatura;

                }


                lbttvoto.Text = Convert.ToString(totalvotos);

                gc.cerrarconex();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }


        }
        public void ContarVotosFCMF()
        {
            int candidataID = 0, totalvotos = 0;

            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = gc.conexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "TotalVotosMissFCMF";

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        candidataID = Convert.ToInt32(reader["CandidataID"]);
                        totalvotos = Convert.ToInt32(reader["VotosMissFCMF"]);




                    }
                }
                cmd.ExecuteNonQuery();
                List<GestorCandidatas> candidatas = gc.Mostrardatos(candidataID);
                if (candidatas.Count > 0)
                {

                    GestorCandidatas primeraCandidata = candidatas[0];
                    lbnomb2.Text = primeraCandidata.Nombres + " " + primeraCandidata.Apellidos;

                    lbcand2.Text = primeraCandidata.Candidatura;

                }


                lbttvoto2.Text = Convert.ToString(totalvotos);

                gc.cerrarconex();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }


        }


    }
}
