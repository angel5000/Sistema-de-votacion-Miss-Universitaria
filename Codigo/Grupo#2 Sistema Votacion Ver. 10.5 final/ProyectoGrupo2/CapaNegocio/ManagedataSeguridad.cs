using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace CapaNegocio
{
    public class ManagedataSeguridad
    {
        Conexion cx = new Conexion();
        string error ="";
      
        public ManagedataSeguridad()
        {

        }


        public int  verificarEstudiante(string usuario)
        {
            int existe = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VerificarEstudiante";
               cmd.Parameters.AddWithValue("@Username", usuario);

                existe = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.ExecuteNonQuery();
                cx.cerrarconexion();

            }
            catch (Exception ex)
            {
                error = ex.Message;

            }



            return existe;


        }


        public int verificarCandidata(string usuario)
        {
            int existe = 0;
            try
            {

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cx.abrirconexion();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "VerificarCandidata";
                cmd.Parameters.AddWithValue("@Usuario", usuario);

                existe = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.ExecuteNonQuery();
                cx.cerrarconexion();

            }
            catch (Exception ex)
            {
                error = "Usuario ya existe";

            }



            return existe;


        }






    }
}
