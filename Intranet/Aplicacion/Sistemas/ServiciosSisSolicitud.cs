using Datos;
using Datos.Sistemas;
using Dominio.Sistemas;
using System.Collections.Generic;
using Transversal.Enums;

namespace Aplicacion.Sistemas
{
    public partial class ServiciosSisSolicitud
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<sisSolicitud> ObtenerTodos()
        {
            try
            {
                return MetodosSolicitud.ObtenerTodos(conZupla);
            }
            catch
            {
                return null;
            }
        }

        public static bool CrearActulizarSolicitud(sisSolicitud pSolicitud)
        {
            if (pSolicitud.Id == 0)
                return MetodosSolicitud.Insertar(pSolicitud, conZupla);
            else
                return MetodosSolicitud.Actualizar(pSolicitud, conZupla);
        }

        public static sisSolicitud BuscarPorId(int pId)
        {
            return MetodosSolicitud.Buscar(pId);
        }
    }
}