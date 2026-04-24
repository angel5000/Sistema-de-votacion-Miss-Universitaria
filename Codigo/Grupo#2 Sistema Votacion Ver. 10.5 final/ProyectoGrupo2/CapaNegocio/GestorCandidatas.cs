using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
namespace CapaNegocio
{
    public class GestorCandidatas:Usuario
    {
        Managedata md = new Managedata();


        string nombres,apellidos, pasatiem, habilidades, intereses, estudios, candidatura, aspiracionf, email,ruta,
            usuario,contrasena,genero;
        int id;
        public GestorCandidatas() 
        {

        }

            public GestorCandidatas(int id, string nombres, string apellidos,string usuario,string contrasena, string pasatiem, string habilidades, string intereses, string estudios, string candidatura, string aspiracionf, string email,string ruta) : base(id,nombres, apellidos,email,"Femenino")
        {
            this.pasatiem = pasatiem;
            this.habilidades = habilidades;
            this.intereses = intereses;
            this.estudios = estudios;
            this.candidatura = candidatura;
            this.aspiracionf = aspiracionf;
            this.email = email;
            this.ruta = ruta;
            this.id = id;
            this.usuario = usuario;
            this.contrasena = contrasena;
        }
        public int IdCandidata
        {
            get { return id; }
            set { id = value; }


        }
       
       
        public string Usuario
        {
            get { return usuario; }
            set { usuario = value; }


        }
        public string Contrasena
        {
            get { return contrasena; }
            set { contrasena = value; }


        }
        public string Pasatiempo
        {
            get { return pasatiem; }
            set { pasatiem = value; }


        }
        public string Habilidades
        {
            get { return habilidades; }
            set { habilidades = value; }


        }
        public string Intereses
        {
            get { return intereses; }
            set { intereses = value; }


        }
        public string Estudios
        {
            get { return estudios; }
            set { estudios = value; }


        }
        public string Candidatura
        {
            get { return candidatura; }
            set { candidatura = value; }


        }
        public string Aspiraciones
        {
            get { return aspiracionf; }
            set { aspiracionf = value; }


        }
        public string Email
        {
            get { return email; }
            set { email = value; }

        }
        public string Ruta
        {
            get { return ruta; }
            set { ruta = value; }

        }


        public void Inscribircandidata( )
        {

            md.Inscribircandidata( id,ruta, estudios, pasatiem,
           habilidades,  intereses, aspiracionf, candidatura);

        }

        public void confirmarinscripcion(int candidataID, bool inscribir)
        {
            md.confirmarinscripcion(candidataID,inscribir);
        }

            public List<GestorCandidatas> Mostrardatos(int idcan)
        {
            string id,nombres,usr,contr,apellidos, pasatiem, habilidades, intereses, estudios, candidatura, aspiracionf, email,ruta;
          
            List<GestorCandidatas> datos = new List<GestorCandidatas>();
            DataTable dt = md.consultarCandidata(idcan);
            GestorCandidatas gt;
            foreach (DataRow filas in dt.Rows)
            {
                id = filas["ID"].ToString();
                nombres = filas["Nombres"].ToString();
               usr = filas["Usuario"].ToString();
                contr= filas["Contrasena"].ToString();
                apellidos = filas["Apellidos"].ToString();
               pasatiem = filas["Pasatiempos"].ToString();
                habilidades = filas["Habilidades"].ToString();
               estudios = filas["InformacionAcademica"].ToString();
                intereses = filas["Intereses"].ToString();
                candidatura = filas["Candidatura"].ToString();
                aspiracionf = filas["AspiracionesFuturas"].ToString();
               email = filas["Mail"].ToString();
                ruta = filas["Foto"].ToString();

                datos.Add(gt = new GestorCandidatas(Convert.ToInt32(id), nombres, apellidos,usr,contrasena, pasatiem, habilidades, intereses, estudios, candidatura, aspiracionf, email,ruta));
            }

            return datos;

        }
        public List<GestorCandidatas> ConsultarCanidatasADM()
        {
            string id, nombres, usr, contr, apellidos, pasatiem, habilidades, intereses, estudios, candidatura, aspiracionf, email, ruta;

            List<GestorCandidatas> datos = new List<GestorCandidatas>();
            DataTable dt = md.ConsultarCandidataADM();
            GestorCandidatas gt;
            foreach (DataRow filas in dt.Rows)
            {
                id = filas["ID"].ToString();
                nombres = filas["Nombres"].ToString();
                usr = filas["Usuario"].ToString();
                contr = filas["Contrasena"].ToString();
                apellidos = filas["Apellidos"].ToString();
                pasatiem = filas["Pasatiempos"].ToString();
                habilidades = filas["Habilidades"].ToString();
                estudios = filas["InformacionAcademica"].ToString();
                intereses = filas["Intereses"].ToString();
                candidatura = filas["Candidatura"].ToString();
                aspiracionf = filas["AspiracionesFuturas"].ToString();
                email = filas["Mail"].ToString();
                ruta = filas["Foto"].ToString();

                datos.Add(gt = new GestorCandidatas(Convert.ToInt32(id), nombres, apellidos, usr, contr, pasatiem, habilidades, intereses, estudios, candidatura, aspiracionf, email, ruta));
            }

            return datos;

        }
        public void ModificarCandidataADM()
        {

            md.ModificarCandidataADM(id,base.Nombres,base.Apellidos,estudios,pasatiem,habilidades,intereses,aspiracionf,email,candidatura);
        }

        public void EliminarCandidataADM(int Album, int id)
        {
            md.EliminarCandidataADM(Album,id);
        }



            public byte[] fotopf()
        {
            return md.fotopf();
        }


        public SqlConnection cerrarconex()
        {
            return md.cerrarconex();
        }

           
            public void registCandidatas(string perfil)
        
            {

                md.RegistrarCandidata(base.Nombres , base.Apellidos, usuario,contrasena,email,perfil);

            }


            public string Error()
        {
            return md.erro();
        }
        public string Perfil()
        {
            return md.Perfil();
        }
        public string Exito()
        {
            return md.Exito();
        }
       
        public void subirfoto(int id, string titulo1, string descrip1,
            string titulo2, string descrip2, string titulo3, string descrip3,
            string titulo4, string descrip4,
            string ruta1, string ruta2, string ruta3, string ruta4)
        {
            md.subirfoto( id,  titulo1,  descrip1,titulo2,  descrip2,  titulo3,descrip3,titulo4,  descrip4,
             ruta1, ruta2, ruta3,  ruta4);
        }
        public void albumdata(int id, string titulo, string descripcion, bool confotos)
        {
            md.albumdata(id, titulo, descripcion, confotos);
        }
        public void Albumlleno(int candidataID, bool confotos)
        {
            md.Albumlleno(candidataID, confotos);
        }
        public bool VerificarAlbumD(int candidataID)
        {
            return md.VerificarAlbumD(candidataID);
        }


        public void Iniciarsesion(string usuario, string contraseña, bool sesion)
        {
            md.Iniciarsesion(usuario, contraseña,sesion);
        }
        public string user()
        {
            return md.user();
        }
        public string pass()
        {
            return md.pass();
        }
        public bool sesion()
        {
            return md.sesion();
        }
        public byte[] CargarPortada(int albumid)
        {
         
      return md.CargarPortada(albumid);
           
        }

        public void EliminarFotos(int albumid, int id)
        {
           md.EliminarFotos(albumid,id);
        }

        public List<Tuple<int, string, string, int, int, string, string>> Vercomentario(int candidataID)
        {
            return md.Vercomentario(candidataID);
        }

        public void ModificarCandidata(int idCandidata, string nombres, string apellidos,  string informacionAcademica, string pasatiempos,
           string habilidades, string intereses, string aspiracionf)
        {

            md.ModificarCandidata(idCandidata,  nombres,  apellidos,   informacionAcademica,  pasatiempos,
            habilidades,  intereses,  aspiracionf);
        }


        public void Modificarfotoperfil(int idCandidata, string foto)
        {
            md.Modificarfotoperfil(idCandidata,foto);
        }

       

        public int dusuario()
        {
            return md.idusuario();

        }
      
      
     
        public int ContarAlbum()
        {
            return md.ContarDatosEnGaleria();
        }
    

        public int idalbum(int candidataID)
        {
            return md.idalbum(candidataID);
        }
        public SqlConnection conexion()
        {
            return md.conexion();
        }

        public bool inscrito(int candidataID)
        {
            return md.inscrito(candidataID);
        }

    }
}
