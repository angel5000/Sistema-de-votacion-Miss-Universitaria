using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.ComponentModel;
using static System.Net.Mime.MediaTypeNames;
using System.Reflection.PortableExecutable;

namespace CapaDatos
{
    public class Managedata
    {

        Conexion cx = new Conexion();
        string error = "", exito = "", Rol = "", msj = string.Empty;
        string titulo = "", descripcion = "", tituloalb = "", descripcionalb = "",
            nombrecand = "", apellidcand = "", candidatur = "", usera, contr;
        int idalb = 0, idUsuario, albumID, cantfotos = 0;
        bool sesi = false;
        byte[] datosBinarios;



        /*///////////////////////INICIO SESION///////////////////////////*/
        public void Iniciarsesion(string usuario, string contraseña, bool sesion)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "IniciarSesion";
                cmd.Parameters.AddWithValue("@iniciarSesion", sesion);
                cmd.Parameters.Add("@usuario", SqlDbType.NVarChar, 50).Value = usuario;
                cmd.Parameters.Add("@contrasena", SqlDbType.NVarChar, 20).Value = contraseña;
                usera = usuario;
                contr = contraseña;
                sesi = sesion;
                cmd.Parameters.Add(new SqlParameter("@rol", SqlDbType.NVarChar, 50)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@mensaje", SqlDbType.NVarChar, 100)).Direction = ParameterDirection.Output;
                cmd.Parameters.Add(new SqlParameter("@idUsuario", SqlDbType.Int)).Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                Rol = cmd.Parameters["@rol"].Value.ToString();
                msj = cmd.Parameters["@mensaje"].Value.ToString();
                idUsuario = Convert.ToInt32(cmd.Parameters["@idUsuario"].Value.ToString());

                if (msj == string.Empty)
                {
                    exito = "Exito al iniciar sesion";
                    error = "";
                }
                else
                {

                    error = msj;


                }

                cx.cerrarconexion();

            }
            catch (Exception ex)
            {
                error = msj;

            }

        }
        public string user()
        {
            return usera;
        }
        public string pass()
        {
            return contr;
        }
        public bool sesion()
        {
            return sesi;
        }
        /*////////////////////////////////////////////////////////////////*/

        /*/////////////////////ESTUDIANTE//////////////////////*/
        public void RegistrarEstudiante(int matricula, string nombres, string apellidos, string usuario, string contrasena,
            string email, string perfil, string estado, string genero)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "RegistrarEstudiante";

                cmd.Parameters.AddWithValue("@Matricula", Convert.ToString(matricula));
                cmd.Parameters.AddWithValue("@Nombres", nombres);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                cmd.Parameters.AddWithValue("@Username", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                cmd.Parameters.AddWithValue("@Mail", email);
                cmd.Parameters.AddWithValue("@Perfil", perfil);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@Genero", genero);

                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
        }
        public DataTable ConsultarEstudiante()
        {
            DataTable dataTable = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarEstudiantes";
                SqlDataAdapter dataAdapter;
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(dataTable);

                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
            return dataTable;
        }
        /*////////////////////////////////////////////////////////////////*/


        /*///////////////////CANDIDATAS GESTOR////////////////////////////*/

        public void RegistrarCandidata(string nombres, string apellidos, string usuario, string contrasena,
           string email, string perfil)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "IngresarCandidata";
                cmd.Parameters.AddWithValue("@Nombres", nombres);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                cmd.Parameters.AddWithValue("@Mail", email);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                cmd.Parameters.AddWithValue("@Rol", perfil);


                cmd.ExecuteNonQuery();
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
        }


        public void ModificarCandidata(int idCandidata, string nombres, string apellidos, string informacionAcademica, string pasatiempos,
           string habilidades, string intereses, string aspiracionf)
        {

            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ModificarCandidata";

                cmd.Parameters.AddWithValue("@CandidataID", idCandidata);
                cmd.Parameters.AddWithValue("@Nombres", nombres);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);

                cmd.Parameters.AddWithValue("@InformacionAcademica", informacionAcademica);
                cmd.Parameters.AddWithValue("@Pasatiempos", pasatiempos);
                cmd.Parameters.AddWithValue("@Habilidades", habilidades);
                cmd.Parameters.AddWithValue("@Intereses", intereses);
                cmd.Parameters.AddWithValue("@AspiracionesFuturas", aspiracionf);
                cmd.ExecuteNonQuery();
                exito = "Datos Modificados Exitosamente";


                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }

        public void Modificarfotoperfil(int idCandidata, string foto)
        {
            byte[] imagen = File.ReadAllBytes(foto);
            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "CambiarfotoPerfil";

                cmd.Parameters.AddWithValue("@CandidataID", idCandidata);


                cmd.Parameters.AddWithValue("@Foto", imagen);




                cmd.ExecuteNonQuery();
                exito = "Foto Actualizada";


                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }

        

        public void subirfoto(int id, string titulo1, string descrip1,
          string titulo2, string descrip2, string titulo3, string descrip3,
          string titulo4, string descrip4,
          string ruta1, string ruta2, string ruta3, string ruta4)
        {
            try
            {


                byte[] image1 = File.ReadAllBytes(ruta1);
                byte[] image2 = File.ReadAllBytes(ruta2);
                byte[] image3 = File.ReadAllBytes(ruta3);
                byte[] image4 = File.ReadAllBytes(ruta4);


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertarFotos";
                cmd.Parameters.AddWithValue("@albid", id);


                cmd.Parameters.AddWithValue("@titu1", titulo1);
                cmd.Parameters.AddWithValue("@descrip1", descrip1);
                cmd.Parameters.AddWithValue("@Imagen1", image1);

                cmd.Parameters.AddWithValue("@titu2", titulo2);
                cmd.Parameters.AddWithValue("@descrip2", descrip2);
                cmd.Parameters.AddWithValue("@Imagen2", image2);


                cmd.Parameters.AddWithValue("@titu3", titulo3);
                cmd.Parameters.AddWithValue("@descrip3", descrip3);
                cmd.Parameters.AddWithValue("@Imagen3", image3);


                cmd.Parameters.AddWithValue("@titu4", titulo4);
                cmd.Parameters.AddWithValue("@descrip4", descrip4);
                cmd.Parameters.AddWithValue("@Imagen4", image4);
                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;


            }
        }



        public void albumdata(int id, string titulo, string descripcion, bool confotos)
        {
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertarGaleria";
                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = id;
                cmd.Parameters.AddWithValue("@titulo", SqlDbType.NVarChar).Value = titulo;
                cmd.Parameters.AddWithValue("@descripcion", SqlDbType.NVarChar).Value = descripcion;
                SqlParameter outputParam = new SqlParameter("@albumID", SqlDbType.Int);
                outputParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outputParam);
                cmd.Parameters.AddWithValue("@confotos", SqlDbType.Bit).Value = confotos;
                cmd.ExecuteNonQuery();
                exito = "Album creado";

                albumID = Convert.ToInt32(cmd.Parameters["@albumID"].Value);
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;
              

            }
        }
        public void Albumlleno(int candidataID, bool confotos)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ingresaralbumlleno";

                cmd.Parameters.AddWithValue("@albumID", candidataID);
                cmd.Parameters.AddWithValue("@confotos", confotos);

                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
        }
        public bool VerificarAlbumD(int albumID)
        {
            try
            {
                bool confotos = false;

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "albumlleno";

                cmd.Parameters.AddWithValue("@albumID", albumID);

                SqlParameter outputParam = new SqlParameter("@confotos", SqlDbType.Bit);
                outputParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(outputParam);

                cmd.ExecuteNonQuery();


                confotos = (bool)cmd.Parameters["@confotos"].Value;

                cx.cerrarconexion();
                error = "";

                return confotos;
            }
            catch (Exception ex)
            {
                error = ex.Message;

                return false;
            }
        }



        public int Cargaralbum(int id)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarGaleria";
                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = id;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            idalb = reader.GetInt32(0);
                            tituloalb = reader.GetString(1);
                            descripcionalb = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);


                        }
                    }
                    else
                    {
                        Console.WriteLine("No se encontraron registros para la candidata con ID: " + id);
                    }
                    reader.Close();
                }
                cmd.ExecuteNonQuery();

                exito = "Album creado";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;


            }
            return idalb;
        }

        public int ContarDatosEnGaleria()
        {
            try
            {
                int cantidadDeDatos;

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ContarDatosEnGaleria";

                cantidadDeDatos = Convert.ToInt32(cmd.ExecuteScalar());

                cx.cerrarconexion();
                error = "";
                return cantidadDeDatos;
            }
            catch (Exception ex)
            {

                return -1;
            }
        }


        public int idalbum(int candidataID)
        {

            int album = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarAlbumID";

                SqlParameter candidataIDParam = new SqlParameter("@candidataID", SqlDbType.Int);
                candidataIDParam.Value = candidataID; // Aquí asignas el valor del CandidataID que deseas buscar
                cmd.Parameters.Add(candidataIDParam);

                SqlParameter albumIDParam = new SqlParameter("@albumID", SqlDbType.Int);
                albumIDParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(albumIDParam);

                cmd.ExecuteNonQuery();

                album = Convert.ToInt32(cmd.Parameters["@albumID"].Value);
                error = "";
                cx.cerrarconexion();
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return album;
        }

        public bool inscrito(int candidataID)
        {
            bool inscrito = false;
            try
            {


                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarInscripcion";

                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = candidataID;


                cmd.Parameters.Add("@inscripcion", SqlDbType.Bit).Direction = ParameterDirection.Output;


                cmd.ExecuteNonQuery();

                inscrito = Convert.ToBoolean(cmd.Parameters["@inscripcion"].Value);
                error = "";
                cx.cerrarconexion();
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            return inscrito;
        }
        public void confirmarinscripcion(int candidataID, bool inscribir)
        {

            try
            {


                SqlCommand cmd = new SqlCommand();

                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertarInscripcion";

                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = candidataID;
                cmd.Parameters.Add("@inscripcion", SqlDbType.Bit).Value = inscribir;


                cmd.ExecuteNonQuery();
                error = "";
                cx.cerrarconexion();


            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

        }

        public DataTable consultarCandidata(int id)
        {
            DataTable dataTable = new DataTable();
            try
            {


                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter dataAdapter;
                //  SqlDataAdapter adapter;
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarPerfilCandidata";
                cmd.Parameters.Add("@candidataID", SqlDbType.Int).Value = id;
                dataAdapter = new SqlDataAdapter(cmd);

                dataAdapter.Fill(dataTable);
                cmd.ExecuteNonQuery();
                datosBinarios = (byte[])dataTable.Rows[0]["Foto"];


                cx.cerrarconexion();
                error = "";

            }
            catch (Exception ex)
            {
                error = ex.Message + ex.InnerException + ex.TargetSite + ex.StackTrace;
            }
            return dataTable;
        }

        public void Inscribircandidata(int idCandidata, string foto, string informacionAcademica, string pasatiempos,
           string habilidades, string intereses, string aspiracionf, string candidatura
           )
        {

            try
            {

                byte[] fotopf = File.ReadAllBytes(foto);
                SqlCommand cmd = new SqlCommand();

                //  SqlDataAdapter adapter;
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InscribirCandidata";
                cmd.Parameters.Add("@idCandidata", SqlDbType.Int).Value = idCandidata;
                cmd.Parameters.Add("@foto", SqlDbType.VarBinary).Value = fotopf;
                cmd.Parameters.Add("@informacionAcademica", SqlDbType.NVarChar, -1).Value = informacionAcademica;
                cmd.Parameters.Add("@pasatiempos", SqlDbType.NVarChar, -1).Value = pasatiempos;
                cmd.Parameters.Add("@habilidades", SqlDbType.NVarChar, -1).Value = habilidades;
                cmd.Parameters.Add("@intereses", SqlDbType.NVarChar, -1).Value = intereses;
                cmd.Parameters.Add("@aspiracionesFuturas", SqlDbType.NVarChar, -1).Value = aspiracionf;
                cmd.Parameters.Add("@candidatura", SqlDbType.NVarChar, 50).Value = candidatura;

                cmd.ExecuteNonQuery();

                exito = "Candidata Inscrita";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

        }


        public byte[] CargarPortada(int albumID)
        {
            byte[] foto = null;

            try
            {


                SqlCommand cmd = new SqlCommand();

                //  SqlDataAdapter adapter;
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "CargarPortada";
                cmd.Parameters.Add("@albumID", SqlDbType.Int).Value = albumID;
                cmd.Parameters.Add("@foto", SqlDbType.VarBinary, -1).Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();


                foto = (byte[])cmd.Parameters["@foto"].Value;



                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
            return foto;
        }
        /*////////////////////////////////////////////////////////////////*/


        /*/////////////////////////ESTUDIANTE GESTOR///////////////////////////////////////*/

        public void VotarReinaFotogenia(int candidataID, int matriculaEstudiante)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();

         
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VotarReinaFotogenica";
                cmd.Parameters.AddWithValue("@MatriculaEstudiante", matriculaEstudiante);
                cmd.Parameters.AddWithValue("@CandidataID", candidataID);
                cmd.ExecuteNonQuery();

                exito = "Voto realizado";

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }
        public void VotarReinaFCMF(int candidataID, int matriculaEstudiante)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VotarReinaFCMF";
                cmd.Parameters.AddWithValue("@MatriculaEstudiante", matriculaEstudiante);
                cmd.Parameters.AddWithValue("@CandidataID", candidataID);
                cmd.ExecuteNonQuery();

                exito = "Voto realizado";
                cx.cerrarconexion();
                error = "";

            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }
        public int GetMatricula(string usuario)
        {

            int matricula = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();

                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ObtenerMatricula";
                cmd.Parameters.AddWithValue("@Username", usuario);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    matricula = Convert.ToInt32(result);

                }
                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";

            }
            catch (Exception ex)
            {
                error = ex.Message;

            }

            return matricula;
        }
        public string GetNombresEstudiante(int matricula)
        {

            string Nombres = "";
            try
            {

                SqlCommand cmd = new SqlCommand();

                
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "NombresEstudiante";

                cmd.Parameters.AddWithValue("@Matricula", matricula);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string nombres = reader["Nombres"].ToString();
                        string apellidos = reader["Apellidos"].ToString();

                        Nombres = nombres + " " + apellidos;
                    }
                    cmd.ExecuteNonQuery();

                    reader.Close();


                }
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }

            return Nombres;
        }


        public bool VerificarVotoFCMF(int matricula)
        {


            bool voto = false;
            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VerificarVotoMissFCMF";

                cmd.Parameters.AddWithValue("@MatriculaEstudiante", matricula);
                SqlParameter existeParam = new SqlParameter("@Existe", SqlDbType.Bit);
                existeParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(existeParam);
                SqlParameter Nombres = new SqlParameter("@NombreCandidata", SqlDbType.NVarChar, 100);
                Nombres.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Nombres);

                SqlParameter Apellidos = new SqlParameter("@ApellidoCandidata", SqlDbType.VarChar, 100);
                Apellidos.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Apellidos);

                SqlParameter Candidatura = new SqlParameter("@CandidaturaCandidata", SqlDbType.NVarChar, 50);
                Candidatura.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Candidatura);


                cmd.ExecuteNonQuery();

                voto = (bool)cmd.Parameters["@Existe"].Value;
                if (voto == true)
                {
                    nombrecand = Nombres.Value.ToString();
                    apellidcand = Apellidos.Value.ToString();
                    candidatur = Candidatura.Value.ToString();
                }




                cx.cerrarconexion();
                error = "";

            }
            catch (Exception ex)
            {
                error = ex.Message;

            }

            return voto;
        }


        public bool VerificarVotoMissFotogeia(int matricula)
        {

            bool voto = false;
            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VerificarVotoMissFotogenia";

                cmd.Parameters.AddWithValue("@MatriculaEstudiante", matricula);
                SqlParameter existeParam = new SqlParameter("@Existe", SqlDbType.Bit);
                existeParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(existeParam);
                SqlParameter Nombres = new SqlParameter("@NombreCandidata", SqlDbType.NVarChar, 100);
                Nombres.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Nombres);

                SqlParameter Apellidos = new SqlParameter("@ApellidoCandidata", SqlDbType.VarChar, 100);
                Apellidos.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Apellidos);

                SqlParameter Candidatura = new SqlParameter("@CandidaturaCandidata", SqlDbType.NVarChar, 50);
                Candidatura.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(Candidatura);


                cmd.ExecuteNonQuery();

                voto = (bool)cmd.Parameters["@Existe"].Value;
                if (voto == true)
                {
                    nombrecand = Nombres.Value.ToString();
                    apellidcand = Apellidos.Value.ToString();
                    candidatur = Candidatura.Value.ToString();
                }




                cx.cerrarconexion();

                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }

            return voto;
        }


        public void ComentarFoto(int candidataID, int matriculaEst, int fotoID, string comentario)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertarComentario";

                cmd.Parameters.AddWithValue("@MatriculaEst", matriculaEst);
                cmd.Parameters.AddWithValue("@CandidataID", candidataID);
                cmd.Parameters.AddWithValue("@FotoID", fotoID);
                cmd.Parameters.AddWithValue("@Comentario", comentario);
                cmd.ExecuteNonQuery();



                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }
        public List<Tuple<int, string, string, int, int, string, string>> Vercomentario(int candidataID)
        {
            List<Tuple<int, string, string, int, int, string, string>> comentarios =
                new List<Tuple<int, string, string, int, int, string, string>>();

            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarComentarios";

                cmd.Parameters.AddWithValue("@CandidataID", candidataID);


                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {

                        int MatriculaEst = (int)reader["MatriculaEst"];
                        string Nombres = reader["Nombres"].ToString();
                        string Apellidos = reader["Apellidos"].ToString();
                        int CandidataID = (int)reader["CandidataID"];
                        int FotoID = (int)reader["FotoID"];
                        string ComentarioTexto = reader["Comentario"].ToString();
                        string FechaCreacion = (string)reader["FechaCreacion"].ToString();

                        comentarios.Add(Tuple.Create(MatriculaEst, Nombres, Apellidos,
                            candidataID, FotoID, ComentarioTexto, FechaCreacion));

                    }
                    reader.Close();
                }
                cmd.ExecuteNonQuery();
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }

            return comentarios;

        }

        public void EliminarFotos(int Album, int id)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "EliminarFotos";

                cmd.Parameters.AddWithValue("@AlbumID", Album);
                cmd.Parameters.AddWithValue("@CandidataID", id);
                cmd.ExecuteNonQuery();
                exito = "Fotos y album Borradas Correctamente";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }

        /*////////////////////////////////////////////////////////////////*/



        /*/////////////////////////Administrador///////////////////////////////////////*/
        public void ModificarEstudianteadm(int matricula, string nombres, string apellidos, string usuario, string contrasena,
          string email, char estado, string genero)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ModificarEstudianteAdm";

                cmd.Parameters.AddWithValue("@matricula_id", Convert.ToString(matricula));
                cmd.Parameters.AddWithValue("@nombres", nombres);
                cmd.Parameters.AddWithValue("@apellidos", apellidos);
                cmd.Parameters.AddWithValue("@username", usuario);
                cmd.Parameters.AddWithValue("@contrasena", contrasena);
                cmd.Parameters.AddWithValue("@mail", email);

                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@genero", genero);

                cmd.ExecuteNonQuery();
                exito = "Datos modificados Correctamente";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
        }

        public void EliminarEstudianteadm(int matricula)
        {
            try
            {


                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "EliminarEstudianteAdm";

                cmd.Parameters.AddWithValue("@matricula", Convert.ToString(matricula));
               
                cmd.ExecuteNonQuery();
                exito = "Estudiante eliminado correctamente";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
        }


        public DataTable ConsultarCandidataADM()
        {
            DataTable dataTable = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ConsultarCandidatasADM";
                SqlDataAdapter dataAdapter;
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(dataTable);

                cmd.ExecuteNonQuery();

                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }
            return dataTable;
        }


        
        public void ModificarCandidataADM(int idCandidata, string nombres, string apellidos, string informacionAcademica, string pasatiempos,
         string habilidades, string intereses, string aspiracionf,string email,string candidatura)
        {

            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ModificarCandidataADM";

                cmd.Parameters.AddWithValue("@CandidataID", idCandidata);
                cmd.Parameters.AddWithValue("@Nombres", nombres);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Candidatura", candidatura);

                cmd.Parameters.AddWithValue("@InformacionAcademica", informacionAcademica);
                cmd.Parameters.AddWithValue("@Pasatiempos", pasatiempos);
                cmd.Parameters.AddWithValue("@Habilidades", habilidades);
                cmd.Parameters.AddWithValue("@Intereses", intereses);
                cmd.Parameters.AddWithValue("@AspiracionesFuturas", aspiracionf);
                cmd.ExecuteNonQuery();
                exito = "Datos Modificados Exitosamente";


                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }
        public void EliminarCandidataADM(int Album, int id)
        {


            try
            {

                SqlCommand cmd = new SqlCommand();


                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "EliminarCandidataADM";

                cmd.Parameters.AddWithValue("@AlbumID", Album);
                cmd.Parameters.AddWithValue("@CandidataID", id);
                cmd.ExecuteNonQuery();
                exito = "Usuario Eliminado correctamente";
                cx.cerrarconexion();
                error = "";
            }
            catch (Exception ex)
            {
                error = ex.Message;

            }


        }

        /*/////////////////////////e///////////////////////////////////////*/



        /*/////////////////////////otroa////////////////////////////////////*/

        public SqlConnection conexion()
        {
            return cx.abrirconexion();
        }

        public string nombrecandi()
        {
            return nombrecand;
        }
        public string apecand()
        {
            return apellidcand;
        }
        public string CandidaturaCAND()
        {
            return candidatur;
        }

        public SqlConnection cerrarconex() { 
        
            return cx.cerrarconexion();
        }

        public byte[] fotopf()
        {
            return datosBinarios;
        }

        public int idalbbumcand()
        {
            return albumID;
        }
        public string titualb()
        {
            return tituloalb;
        }
        public string descripalb()
        {
            return descripcionalb;
        }


        public string erro()
        {
            return error;
        }
        public string Exito()
        {
            return exito;
        }
        public string Perfil()
        {
            return Rol;
        }
        public int idusuario ()
        {
            return idUsuario;
        }
        /*////////////////////////////////////////////////////////////////*/
    }
}
