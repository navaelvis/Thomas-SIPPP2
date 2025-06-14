using Datos.Ventas;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenProducto
    {
        public static List<venProducto> ObtenerProductos()
        {
            return MetodosProducto.ObtenerTodos();
        }
    }
}
