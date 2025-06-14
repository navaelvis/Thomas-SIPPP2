using Dominio.RRHH;
using Dominio.Sistemas;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Modelo.Sistemas;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace IntranetMVC.Controllers.Sistemas.Formularios
{
    public class SolicitudDeDesarrolloController : Controller
    {
        private string info = "";

        public IActionResult Index()
        {
            sisSolicitudViewModel solicitudViewModel = new sisSolicitudViewModel();

            InicializarModelo(solicitudViewModel);

            solicitudViewModel.Admin = User.Identity.Name == null || new string[] { "enava", "epedraja", "eapedraja" }.Contains(User.Identity.Name.Split(@"\").ElementAt(1));
            solicitudViewModel.Info = info;

            return View("~/Views/Sistemas/Formularios/SolicitudDeDesarrollo.cshtml", solicitudViewModel);
        }

        [Route("Sistemas/Formularios/SolicitudDeDesarrollo/Index/{info}")]
        public IActionResult Index(string info)
        {
            sisSolicitudViewModel solicitudViewModel = new sisSolicitudViewModel();

            InicializarModelo(solicitudViewModel);

            solicitudViewModel.Admin = User.Identity.Name == null || new string[] { "enava", "epedraja", "eapedraja" }.Contains(User.Identity.Name.Split(@"\").ElementAt(1));

            solicitudViewModel.Info = info;

            return View("~/Views/Sistemas/Formularios/SolicitudDeDesarrollo.cshtml", solicitudViewModel);
        }

        [HttpPost]
        public IActionResult Index([Bind("Id", "IdTrabajador", "Solicitante", "FechaDeSolicitud", "Referencia", "Descripcion", "Observacion", "FechaInicio", "FechaFin")] sisSolicitud solicitud)
        {
            solicitud.Usuario = User?.Identity.Name == null ? "" : User.Identity.Name.Split('\\').ElementAt(1);

            if (Utilidades.PostearEnServiciosWebAPI(
                "http://localhost/ServiciosWebAPI/Sistemas/sisSolicitud/CrearEditarSolicitud",
                "application/json",
                JsonConvert.SerializeObject(solicitud)
                ))
            {
                info = "Registro procesado con éxito.";
            }
            else
            {
                info = "Error: hubo problemas al procesar el resgistro, verifique la información y vuelva a intentar.";
            }

            sisSolicitudViewModel solicitudViewModel = new sisSolicitudViewModel();

            InicializarModelo(solicitudViewModel);

            solicitudViewModel.Admin = User.Identity.Name == null || new string[] { "enava", "epedraja", "eapedraja" }.Contains(User.Identity.Name.Split(@"\").ElementAt(1));
            solicitudViewModel.Info = info;

            return View("~/Views/Sistemas/Formularios/SolicitudDeDesarrollo.cshtml", solicitudViewModel);
        }

        public IActionResult IndexConModelo(sisSolicitudViewModel solicitudViewModel)
        {
            InicializarModelo(solicitudViewModel);
            return View("~/Views/Sistemas/Formularios/SolicitudDeDesarrollo.cshtml", solicitudViewModel);
        }

        private void InicializarModelo(sisSolicitudViewModel solicitudViewModel)
        {
            List<rrhhTrabajador> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<rrhhTrabajador>>(@"http://localhost/ServiciosWebAPI/RRHH/rrhhTrabajador/ObtenerTrabajadoresActivos", "application/json");
            if (resultadoDeserializado != null)
                solicitudViewModel.Trabajadores = resultadoDeserializado.OrderBy(tra => tra.Nombre).ToList();

            List<sisSolicitud> resultadoDeserializado2 = Utilidades.ConsumirServiciosWebAPI<List<sisSolicitud>>(@"http://localhost/ServiciosWebAPI/Sistemas/sisSolicitud/ObtenerNoCompletadas", "application/json");
            if (resultadoDeserializado2 != null)
                solicitudViewModel.Solicitudes = resultadoDeserializado2.OrderBy(tra => tra.FechaDeSolicitud).ToList();
        }

        [Route("Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudes/{noCompletadas}/{idTrabajador}")]
        public IActionResult ListaDeSolicitudes(bool noCompletadas, int idTrabajador)
        {
            List<sisSolicitud> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<sisSolicitud>>(@"http://localhost/ServiciosWebAPI/Sistemas/sisSolicitud/ObtenerNoCompletadas/", "application/json");

            if (idTrabajador > 0)
                resultadoDeserializado = resultadoDeserializado.Where(sol => sol.IdTrabajador == idTrabajador).ToList();
            if (noCompletadas)
                resultadoDeserializado = resultadoDeserializado.Where(sol => sol.Estado != "Completada").ToList();

            return PartialView("~/Views/Sistemas/Formularios/ListaDeSolicitudes.cshtml", resultadoDeserializado.OrderBy(tra => tra.FechaDeSolicitud).ToList());
        }

        [Route("Sistemas/Formularios/SolicitudDeDesarrollo/ListaDeSolicitudesOrdenadasPorFechaDeInicio/{noCompletadas}/{idTrabajador}")]
        public IActionResult ListaDeSolicitudesOrdenadasPorFechaDeInicio(bool noCompletadas, int idTrabajador)
        {
            List<sisSolicitud> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<sisSolicitud>>(@"http://localhost/ServiciosWebAPI/Sistemas/sisSolicitud/ObtenerNoCompletadas/", "application/json");

            if (idTrabajador > 0)
                resultadoDeserializado = resultadoDeserializado.Where(sol => sol.IdTrabajador == idTrabajador).ToList();

            var res = resultadoDeserializado.Where(sol => noCompletadas ? sol.Estado != "Completada" : true);
            var res1 = res.Where(sol => !sol.FechaInicio.HasValue).ToList();
            var res2 = res.Where(sol => sol.FechaInicio.HasValue).OrderBy(sol => sol.FechaInicio).ToList();
            var res3 = res2;
            res3.AddRange(res1);

            return PartialView("~/Views/Sistemas/Formularios/ListaDeSolicitudes.cshtml", res3);
        }

        [Route("Sistemas/Formularios/SolicitudDeDesarrollo/BuscarDetalleDeSolicitud/{idSolicitud}")]
        public JsonResult BuscarDetalleDeSolicitud(int idSolicitud)
        {
            sisSolicitud resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<sisSolicitud>(@"http://localhost/ServiciosWebAPI/Sistemas/sisSolicitud/BuscarPorId/" + idSolicitud, "application/json");

            return Json(resultadoDeserializado);
        }
    }
}