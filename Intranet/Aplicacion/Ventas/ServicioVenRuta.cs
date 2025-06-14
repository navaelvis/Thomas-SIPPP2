using Datos.Ventas;
using Dominio.Ventas;
using System.Collections.Generic;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenRuta
    {
        public static List<venRuta> ObtenerTodos()
        {
            return MetodosRuta.ObtenerTodos();
        }

        public static List<venUsuarioRuta> BuscarRutasParaUsuario(string usuario)
        {
            return MetodosUsuarioRuta.BuscarPorUsuario(usuario);
        }
    }
}
