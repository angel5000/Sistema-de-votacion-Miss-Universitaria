using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
   public class GestorEstudiante:Usuario
    {
        Managedata mg = new Managedata();
        GestorCandidatas gc2;


        public GestorEstudiante()
        {

           
        }


        public GestorEstudiante(GestorCandidatas gc)
        {

            gc2 = gc;
        }

        int matricula; string nombres; string apellidos; string usuario; string contrasena; string genero; char estado;
            string email; string perfil;
        public GestorEstudiante(int matricula, string nombres, string apellidos, string usuario, string contrasena, string genero, char estado,
            string email, string perfil):base(matricula,nombres,apellidos,email,genero)
        {
            this.matricula = matricula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.usuario = usuario;
            this.contrasena = contrasena;
            this.genero = genero;
            this.estado = estado;
            this.email = email;
            this.perfil = perfil;

        }
       


        public int MatriculaEst
        {
            get { return matricula; }
            set { matricula = value; }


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
       
        public char Estado
        {
            get { return estado; }
            set { estado = value; }

        }

        public string Perfil
        {
            get { return perfil; }
            set { perfil = value; }

        }

        int Matri;
        public void RegistrarEstudiante(int matricula,string nombres, string apellidos, string usuario, string contrasena,
           string email, string perfil, string estado, string genero)
        {


     mg.RegistrarEstudiante(matricula,nombres, apellidos, usuario, contrasena, email,  perfil, estado, genero);


        }
       
        public List<GestorEstudiante> ConsultarEstudiante()
        {
            string  matricula; string nombres=""; string apellidos; string usuario; string contrasena; string genero; string estado;
            string email; string perfil;
            List<GestorEstudiante> datos = new List<GestorEstudiante>();
            DataTable dt = mg.ConsultarEstudiante();
            GestorEstudiante gt;
            foreach (DataRow filas in dt.Rows)
            {
                matricula = filas["Matricula"].ToString();
                nombres = filas["Nombres"].ToString();
                usuario = filas["Username"].ToString();
                contrasena = filas["Constrasena"].ToString();
                apellidos = filas["Apellidos"].ToString();
                email = filas["Mail"].ToString();
              estado = filas["Estado"].ToString();
                genero = filas["Genero"].ToString();
                perfil = filas["Perfil"].ToString();

                datos.Add(gt = new GestorEstudiante(Convert.ToInt32(matricula), nombres, apellidos, usuario, contrasena, genero, Convert.ToChar(estado), email, perfil));
  
            }

            return datos;

        }

       public void ModificarEstudianteadm()
        {


            mg.ModificarEstudianteadm(matricula,base.Nombres,base.Apellidos,usuario,contrasena,base.Email,estado,base.Genero);
        
        }


        public void EliminarEstudianteadm(int matricula)
        {
            mg.EliminarEstudianteadm(matricula);
            
        }

            public void VotarReinaFotogenia(int candidataID, int matriculaEstudiante)
        {

            mg.VotarReinaFotogenia(candidataID,matriculaEstudiante);

        }
       

        public int  getmatricula(string usuario)
        {
            return   mg.GetMatricula(usuario);
            
            }
       public string GetNombresEstudiante(int matricula)
        {

            return mg.GetNombresEstudiante(matricula);
        }
      
        public int idusuario(int id)
        {
            
            Matri = id;

            return id;
            
        }
        public int Matricula()
        {
            return gc2.dusuario();
        }

       

        public bool VerificarVotoFCMF(int matricula)
        {
            return mg.VerificarVotoFCMF(matricula);
        }
        public bool VerificarVotoMissFotogeia(int matricula)
        {
            return mg.VerificarVotoMissFotogeia(matricula);
        }
        public string nombrecandi()
        {
            return mg.nombrecandi();
        }
        public string apecand()
        {
            return mg.apecand();
        }
        public string CandidaturaCAND()
        {
            return mg.CandidaturaCAND();
        }
        public void ComentarFoto(int candidataID, int matriculaEst, int fotoID, string comentario)
        {
            mg.ComentarFoto(candidataID, matriculaEst, fotoID, comentario);
        }
        public void VotarReinaFCMF(int candidataID, int matriculaEstudiante)
        {
            mg.VotarReinaFCMF(candidataID,matriculaEstudiante);
        }

            public int GENEMatriculas()
        {
            int[] matriculas = GenerateRandomMatriculas(5);
            int matri = 0;
            
            foreach (int matricula in matriculas)
            {
              matri= matricula;
            }

            return matri;
        }


        public static int[] GenerateRandomMatriculas(int count)
        {
            Random random = new Random();
            int[] matriculas = new int[count];

            for (int i = 0; i < count; i++)
            {
                matriculas[i] = random.Next(100000000, 857455855); // Genera un número de 10 dígitos
            }

            return matriculas;
        }

        public string Exito()
        {
            return mg.Exito();
        }

        public string Error()
        {
            return mg.erro();
        }



    }
}
