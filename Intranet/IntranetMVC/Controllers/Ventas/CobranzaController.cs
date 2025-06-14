using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.General;
using Transversal.DTOs.Ventas;
using Transversal.Enums;

namespace IntranetMVC.Controllers.Ventas
{
    //[Route("Ventas/[controller]")]
    [Route("Ventas/Cobranza")]
    public class CobranzaController : Controller
    {
        public IActionResult Index()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Now;

            var estadoDeCobranza = Utilidades.ConsumirServiciosWebAPI<DTOEstadoDeCobranza>(@"http://localhost/ServiciosWebAPI/Ventas/venCobranza/ObtenerEstadoDeCobranza/" + hoy.Year + "/" + hoy.Month, "application/json");

            estadoDeCobranza.Rutas = Utilidades.ObtenerRutasParaUsuario(User.Identity.Name);
            estadoDeCobranza.Resumen = estadoDeCobranza.Resumen.Where(res => estadoDeCobranza.Rutas.Contains(res.Ruta)).ToList();
            estadoDeCobranza.Detalle = estadoDeCobranza.Detalle.Where(det => estadoDeCobranza.Rutas.Contains(det.Ruta)).ToList();
            estadoDeCobranza.EsMovil = Utilidades.EsDispositivoMovil(Request.Headers["User-Agent"]);

            return View("~/Views/Ventas/Cobranza/Cobranza.cshtml", estadoDeCobranza);
        }

        [HttpPost]
        public IActionResult Index([Bind("ano")] int ano, [Bind("mes")] int mes)
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            var estadoDeCobranza = Utilidades.ConsumirServiciosWebAPI<DTOEstadoDeCobranza>(@"http://localhost/ServiciosWebAPI/Ventas/venCobranza/ObtenerEstadoDeCobranza/" + ano + "/" + mes, "application/json");

            estadoDeCobranza.Rutas = Utilidades.ObtenerRutasParaUsuario(User.Identity.Name);
            estadoDeCobranza.Resumen = estadoDeCobranza.Resumen.Where(res => estadoDeCobranza.Rutas.Contains(res.Ruta)).ToList();
            estadoDeCobranza.Detalle = estadoDeCobranza.Detalle.Where(det => estadoDeCobranza.Rutas.Contains(det.Ruta)).ToList();
            estadoDeCobranza.EsMovil = Utilidades.EsDispositivoMovil(Request.Headers["User-Agent"]);

            return View("~/Views/Ventas/Cobranza/Cobranza.cshtml", estadoDeCobranza);
        }
    }
}
