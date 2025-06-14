using System.Collections.Generic;
using Aplicacion.Ventas;
using Dominio.Ventas;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Ventas;

namespace ServiciosWebAPI.Controllers.Ventas
{
    [Route("Ventas/[controller]/[action]")]
    [ApiController]
    public class venFacturaController : ControllerBase
    {
        [HttpGet("{ano}/{mes}")]
        public List<DTOCajasPorCategoria> BuscarFacturasPorMes(int ano, int mes)
        {
            return ServicioVenFactura.BuscarFacturasPorMes(ano, mes);
        }

        [HttpGet("{ano}/{mes}/{ruta}")]
        public DTOCajasPorCategoria BuscarFacturasPorMesRuta(int ano, int mes, string ruta)
        {
            return ServicioVenFactura.BuscarFacturasPorMesRuta(ano, mes, ruta);
        }

        [HttpGet("{ano}/{mes}")]
        public List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasTodasRutas(int ano, int mes)
        {
            return ServicioVenFactura.ObtenerResultadoCuotasTodasRutas(ano, mes);
        }

        [HttpGet("{ano}/{mes}/{ruta}")]
        public List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasTodasRutasConCotizaciones(int ano, int mes, string ruta)
        {
            return ServicioVenFactura.ObtenerResultadoCuotasParaRutasConCotizaciones(ano, mes, ruta);
        }

        [HttpGet("{ano}/{mes}/{ruta}")]
        public List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasPorRuta(int ano, int mes, string ruta)
        {
            //List<DTOResultadoCuotasPorRuta> x1 = new List<DTOResultadoCuotasPorRuta>();

            //if (Request.Headers.ContainsKey("zuplero"))
            //    foreach (var item in Request.Headers)
            //    {
            //        x1.Add(new DTOResultadoCuotasPorRuta { Producto = item.Key });
            //    }
            //return x1;

            return ServicioVenFactura.ObtenerResultadoCuotasPorRuta(ano, mes, ruta);
        }

        [HttpGet("{ano}/{mes}")]
        public List<DTOResumenDeResultado> ObtenerResumenDeResultado(int ano, int mes)
        {
            return ServicioVenFactura.ObtenerResumenDeResultado(ano, mes);
        }
    }
}
