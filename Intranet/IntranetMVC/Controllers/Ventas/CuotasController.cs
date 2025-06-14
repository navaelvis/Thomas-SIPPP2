using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Dominio.Ventas;
using Microsoft.AspNetCore.Mvc;
using Modelo.Ventas;
using Transversal.DTOs.General;
using Transversal.DTOs.Ventas;
using Transversal.Enums;

namespace IntranetMVC.Controllers.Ventas
{
    public class CuotasController : Controller
    {
        [Route("Ventas/Cuotas/Categorias")]
        public IActionResult Index()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Today;

            return View("~/Views/Ventas/Cuotas/CuotasPorCategorias.cshtml", InicializaViewModel(hoy));
        }

        [Route("Ventas/Cuotas/FacturasPorMes/{ano}/{mes}")]
        public JsonResult FacturasPorMesRuta(int ano, int mes)
        {
            List<DTOCajasPorCategoria> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOCajasPorCategoria>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/BuscarFacturasPorMes/" + ano + "/" + mes, "application/json");

            return Json(resultadoDeserializado);
        }

        [Route("Ventas/Cuotas/FacturasPorMesRuta/{ano}/{mes}/{ruta}")]
        public JsonResult FacturasPorMesRuta(int ano, int mes, string ruta)
        {
            List<DTOCajasPorCategoria> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOCajasPorCategoria>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/BuscarFacturasPorMesRuta/" + ano + "/" + mes + "/" + ruta, "application/json");

            return Json(resultadoDeserializado);
        }

        [Route("Ventas/Cuotas/Rutas")]
        public IActionResult CuotasPorRutas()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Today;

            return View("~/Views/Ventas/Cuotas/CuotasPorRutas.cshtml", InicializaViewModel(hoy));
        }

        [Route("Ventas/Cuotas/CuotasPorRutas/{ano}/{mes}/{ruta}")]
        public JsonResult CuotasPorRutas(int ano, int mes, string ruta)
        {
            List<DTOResultadoCuotasPorRuta> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOResultadoCuotasPorRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/ObtenerResultadoCuotasPorRuta/" + ano + "/" + mes + "/" + ruta, "application/json");

            return Json(resultadoDeserializado);
        }

        [Route("Ventas/Cuotas/CuotasPorRutas/{ano}/{mes}")]
        public JsonResult CuotasPorRutas(int ano, int mes)
        {
            List<DTOResultadoCuotasPorRuta> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOResultadoCuotasPorRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/ObtenerResultadoCuotasTodasRutas/" + ano + "/" + mes, "application/json");

            return Json(resultadoDeserializado);
        }

        private venCuotasPorCategoriasViewModel InicializaViewModel(DateTime hoy)
        {
            venCuotasPorCategoriasViewModel cuotasPorCategoria = new venCuotasPorCategoriasViewModel();
            cuotasPorCategoria.Ano = hoy.Year;
            cuotasPorCategoria.Mes = ((Mes)(100 + hoy.Month)).ToString();

            List<venUsuarioRuta> rutasParaUsuario = new List<venUsuarioRuta>();

            if (User.Identity.Name == null)
                rutasParaUsuario = Utilidades.ConsumirServiciosWebAPI<List<venUsuarioRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venRuta/ObtenerTodos", "application/json");
            else
                rutasParaUsuario = Utilidades.ConsumirServiciosWebAPI<List<venUsuarioRuta>>(@"http://localhost/ServiciosWebAPI/Ventas/venRuta/BuscarRutasParaUsuario/" + User.Identity.Name.Split(@"\").ElementAt(1), "application/json");

            cuotasPorCategoria.Rutas = rutasParaUsuario.Select(rut => rut.CodigoRuta.Trim()).ToList();
            return cuotasPorCategoria;
        }

        [Route("Ventas/Cuotas/ResumenDeResultado")]
        public IActionResult ResumenDeResultado()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Now;

            List<DTOResumenDeResultado> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOResumenDeResultado>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/ObtenerResumenDeResultado/" + hoy.Year + "/" + hoy.Month, "application/json");
            resultadoDeserializado.Sort(new ComparadorDeResumenDeResultado());

            DTODiasHabilesPorMes diasHabiles = Utilidades.ConsumirServiciosWebAPI<DTODiasHabilesPorMes>(@"http://localhost/ServiciosWebAPI/General/genCalendario/ObtenerDiasHabilesVsTranscurridos/" + hoy.Year + "/" + hoy.Month, "application/json");

            var resumenDeResultado = new venResumenDeResultadoViewModel
            {
                Ano = hoy.Year,
                Mes = ((Mes)(100 + hoy.Month)).ToString(),
                DiasHabiles = diasHabiles.Habiles,
                DiasTranscurridos = diasHabiles.Transcurridos,
                TotalCuota = resultadoDeserializado.Sum(res => res.Cuota),
                TotalCumplimiento = resultadoDeserializado.Sum(res => res.Cumplimiento),
                Resultado = resultadoDeserializado
            };

            return View("~/Views/Ventas/Cuotas/ResumenDeResultado.cshtml", resumenDeResultado);
        }

        [Route("Ventas/Cuotas/ResumenDeResultadoPost")]
        [HttpPost]
        public IActionResult ResumenDeResultadoPost([Bind("ano")] int ano, [Bind("mes")] int mes)
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "venCuotas");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime fecha = new DateTime(ano, mes, 1);

            List<DTOResumenDeResultado> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOResumenDeResultado>>(@"http://localhost/ServiciosWebAPI/Ventas/venFactura/ObtenerResumenDeResultado/" + fecha.Year + "/" + fecha.Month, "application/json");
            resultadoDeserializado.Sort(new ComparadorDeResumenDeResultado());

            DTODiasHabilesPorMes diasHabiles = Utilidades.ConsumirServiciosWebAPI<DTODiasHabilesPorMes>(@"http://localhost/ServiciosWebAPI/General/genCalendario/ObtenerDiasHabilesVsTranscurridos/" + fecha.Year + "/" + fecha.Month, "application/json");

            var resumenDeResultado = new venResumenDeResultadoViewModel
            {
                Ano = fecha.Year,
                Mes = ((Mes)(100 + fecha.Month)).ToString(),
                DiasHabiles = diasHabiles.Habiles,
                DiasTranscurridos = diasHabiles.Transcurridos,
                TotalCuota = resultadoDeserializado.Sum(res => res.Cuota),
                TotalCumplimiento = resultadoDeserializado.Sum(res => res.Cumplimiento),
                Resultado = resultadoDeserializado
            };

            return View("~/Views/Ventas/Cuotas/ResumenDeResultado.cshtml", resumenDeResultado);
        }
    }

    class ComparadorDeResumenDeResultado : IComparer<DTOResumenDeResultado>
    {
        public int Compare(DTOResumenDeResultado x, DTOResumenDeResultado y)
        {
            if (x.Cuota == 0)
                return 1;
            if (y.Cuota == 0)
                return -1;
            else if ((x.Cumplimiento / (decimal)x.Cuota) < (y.Cumplimiento / (decimal)y.Cuota))
                return 1;
            else
                return -1;
        }
    }
}