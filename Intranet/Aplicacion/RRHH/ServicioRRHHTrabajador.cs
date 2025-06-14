using Datos;
using Datos.RRHH;
using Dominio.RRHH;
using System.Collections.Generic;
using Transversal.Enums;

namespace Aplicacion.RRHH
{
    public partial class ServicioRRHHTrabajador
    {
        public static List<rrhhTrabajador> ObtenerTodos()
        {
            return MetodosTrabajador.ObtenerTodos();
        }
    }
}
