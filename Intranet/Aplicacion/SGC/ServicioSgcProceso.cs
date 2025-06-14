using Datos.SGC;
using Dominio.SGC;
using System.Collections.Generic;

namespace Aplicacion.SGC
{
    /// <summary>
    /// Descripción breve de ServicioSgcProceso
    /// </summary>
    public partial class ServicioSgcProceso
    {
        //private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static IEnumerable<sgcProceso> ObtenerTodos()
        {
            return MetodosProceso.ObtenerTodos();
        }
    }
}