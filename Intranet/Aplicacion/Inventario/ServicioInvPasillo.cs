using Datos.Inventario;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Inventario;

namespace Aplicacion.Inventario
{
    public partial class ServicioInvPasillo
    {
        public static List<DTOPasillo> ObtenerTodos()
        {
            return MetodosPasillo.ObtenerTodos()
                .Select(pas => new DTOPasillo { CodigoDePasillo = pas.CodigoDePasillo })
                .ToList();
        }
    }
}
