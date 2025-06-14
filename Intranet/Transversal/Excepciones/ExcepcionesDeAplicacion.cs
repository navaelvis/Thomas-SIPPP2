using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;

namespace Transversal.Excepciones
{
    public static class ExcepcionesDeAplicacion
    {
        public static Exception UsuarioNoTienePermisosParaEstaAccion()
        {
            throw new Exception(Recursos.UsuarioNoTienePermisosParaEstaAccion);
        }
    }
}
