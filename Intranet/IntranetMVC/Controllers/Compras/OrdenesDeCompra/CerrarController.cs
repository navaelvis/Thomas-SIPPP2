using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.OrdenDeCompra;
using Transversal.DTOs.Compras;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class CerrarController : Controller
    {
        public IActionResult Index()
        {
            comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();

            List<DTOOrdenDeCompraParaAprobar> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOOrdenDeCompraParaAprobar>>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/ObtenerOrdenesEnProceso", "application/json");
            if (resultadoDeserializado != null)
                ordenesPorAprobar.OrdenesPorAprobar = resultadoDeserializado;
            else
                ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();


            return View("~/Views/Compras/OrdenesDeCompra/Cerrar.cshtml", ordenesPorAprobar);
        }

        [Route("Compras/OrdenesDeCompra/Cerrar/CerrarORden/{id}/{motivoDeCierre}")]
        public IActionResult CerrarOrden(int id, string motivoDeCierre)
        {
            bool resultadoCerrarOrdenDeCompra = Utilidades.ConsumirServiciosWebAPI<bool>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/CerrarOrdenDeCompra" + "/" +
                id + "/" +
                motivoDeCierre + "/" +
                (User.Identity.Name != null ? User.Identity.Name.Substring(6) : "demo"), "application/json");

            comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();

            List<DTOOrdenDeCompraParaAprobar> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOOrdenDeCompraParaAprobar>>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/ObtenerOrdenesEnProceso", "application/json");
            if (resultadoDeserializado != null)
                ordenesPorAprobar.OrdenesPorAprobar = resultadoDeserializado;
            else
                ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();


            return Index();
        }
    }
}