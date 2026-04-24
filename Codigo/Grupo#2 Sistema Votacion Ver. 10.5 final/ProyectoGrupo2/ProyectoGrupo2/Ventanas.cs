using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoGrupo2
{
    public class Ventanas
    {
        Form ventana=null,Estventana=null, Estventana2 = null;
        public void ventanas(Form ventana)
        {


            this.ventana = ventana;

        }
        public void ventanaEst(Form ventana)
        {


            Estventana = ventana;

        }
        public void ventanaEst2(Form ventana)
        {


            Estventana2 = ventana;

        }
        public void cerrarventanas()
        {
            if (ventana != null )
            {
                ventana.Close();
               
            }
            if ( Estventana != null )
            {
                
                Estventana.Close();
             
            }
            if ( Estventana2 != null)
            {
                
                Estventana2.Close();
            }
        }
    }
}
