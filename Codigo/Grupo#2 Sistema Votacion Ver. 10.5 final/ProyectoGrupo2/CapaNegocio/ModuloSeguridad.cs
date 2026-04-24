using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{

    public class ModuloSeguridad
    {
        ManagedataSeguridad mg = new ManagedataSeguridad();

        public int verificarEstudiante(string usuario)
        {

            return mg.verificarEstudiante(usuario);

        }
        public int verificarCandidata(string usuario)
        {
            return mg.verificarCandidata(usuario);
        }

       
    }
}
