using System.Collections.Generic;
using System.Linq;
using Aplicacion.Ventas;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Ventas;

namespace ServiciosWebAPI.Controllers.Ventas
{
    [Route("Ventas/[controller]/[action]")]
    [ApiController]
    public class venCuotaController : ControllerBase
    {
        [HttpGet("{ano}/{mes}/{ruta}")]
        public List<DTOCuota> ObtenerCuotasParaMes(int ano, int mes, string ruta)
        {
            return ServicioVenCuota.ObtenerCuotasParaMes(ano, mes, ruta)
                .Select(cuo => new DTOCuota
                {
                    Codigo = cuo.CodiProd.Trim(),
                    Volumen = cuo.CuotaProducto,
                    Activacion = cuo.CuotaActivacion
                }).ToList();
        }

        [HttpGet("{ano}/{mes}/{ruta}/{producto}/{cuotaDeVolumen}")]
        public bool ActualizarCuotaDeVolumen(int ano, int mes, string ruta, string producto, int cuotaDeVolumen)
        {
            producto = producto.Replace('=', '/');

            return ServicioVenCuota.ActualizarCuota(ano, mes, ruta, producto, cuotaDeVolumen, (int?)null);
        }

        [HttpGet("{ano}/{mes}/{ruta}/{producto}/{cuotaDeActivacion}")]
        public bool ActualizarCuotaDeActivacion(int ano, int mes, string ruta, string producto, int cuotaDeActivacion)
        {
            producto = producto.Replace('=', '/');

            return ServicioVenCuota.ActualizarCuota(ano, mes, ruta, producto, (int?)null, cuotaDeActivacion);
        }
    }
}
