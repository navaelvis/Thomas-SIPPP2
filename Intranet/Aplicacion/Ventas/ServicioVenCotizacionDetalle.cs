using Datos.Ventas;
using Dominio.Ventas;
using System.Collections.Generic;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenCotizacionDetalle
    {
        public static List<venCotizacionDetalle> ObtenerCotizacionesDetallesParaMes(int ano, int mes)
        {
            return MetodosCotizacionDetalle.ObtenerCotizacionesDetallesParaMes(ano, mes);
        }

        public static List<venCotizacionDetalle> ObtenerCotizacionesDetallesParaMesRuta(int ano, int mes, string ruta)
        {
            return MetodosCotizacionDetalle.ObtenerCotizacionesDetallesParaMesRuta(ano, mes, ruta);
        }
    }
}
