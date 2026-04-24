namespace CapaDatos
{
    public class Usuario
    {
        string nombres, apellidos,email,genero;
        int id;
        public Usuario()
        {

        }

        public Usuario(int id, string nombres, string apellidos, string email, string genero)
        {

            this.nombres = nombres;
            this.apellidos = apellidos;
            this.email = email;
            this.genero = genero;
            this.id = id;
        }

        public int ID
        {
            get { return id; }
            set { id = value; }

        }
        public string Nombres{
         get {return nombres;} set { nombres = value; }

}
        public string Apellidos
        {
            get { return apellidos; }
            set { apellidos = value; }

        }
        public string Email
        {
            get { return email; }
            set { email= value; }

        }
        public string Genero
        {
            get { return genero; }
            set { genero = value; }

        }
       
    }
}