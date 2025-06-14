using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.OrdenDeCompra;
using Transversal.DTOs.Compras;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class ConsultarController : Controller
    {
        public IActionResult Index()
        {
            comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();

            List<DTOOrdenDeCompraParaAprobar> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOOrdenDeCompraParaAprobar>>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/OrdenesDeCompraParaConsulta", "application/json");
            if (resultadoDeserializado != null)
                ordenesPorAprobar.OrdenesPorAprobar = resultadoDeserializado;
            else
                ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();


            return View("~/Views/Compras/OrdenesDeCompra/Consultar.cshtml", ordenesPorAprobar);
        }

        [Route("Compras/OrdenesDeCompra/Consultar/BuscarOrdenesDeCompraPorCoincidencia/{fecha}/{numeroDeOrden}/{proveedor}")]
        public JsonResult BuscarOrdenesDeCompraPorCoincidencia(string fecha, string numeroDeOrden, string proveedor)
        {
            comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();

            List<DTOOrdenDeCompraParaAprobar> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOOrdenDeCompraParaAprobar>>($"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/BuscarOrdenesDeCompraPorCoincidencia/{fecha}/{numeroDeOrden}/{proveedor}", "application/json");
            if (resultadoDeserializado != null)
                ordenesPorAprobar.OrdenesPorAprobar = resultadoDeserializado;
            else
                ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();

            return Json(ordenesPorAprobar);
        }
    }
}