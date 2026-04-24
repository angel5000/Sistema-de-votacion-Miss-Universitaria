using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class Conexion
    {
        private SqlConnection conx = new SqlConnection("Server=DESKTOP-BUQ5QOC; Database=PRYBD; Integrated Security=true; TrustServerCertificate=True");


        public SqlConnection abrirconexion()
        {
            if (conx.State == ConnectionState.Closed) conx.Open(); return conx;


        }

        public SqlConnection cerrarconexion()
        {
            if (conx.State == ConnectionState.Open) { conx.Close(); }
            return conx;


        }




    }
}
