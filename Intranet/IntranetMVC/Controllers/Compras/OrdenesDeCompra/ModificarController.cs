using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.OrdenDeCompra;
using Transversal.DTOs.Compras;
using Transversal.DTOs.General;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class ModificarController : Controller
    {
        public IActionResult Index()
        {
            comOrdenDeCompraViewModel ordenDeCompraViewModel = new comOrdenDeCompraViewModel
            {
                AlicuotaDeIVA = 16,
                Solicitantes = Utilidades.ConsumirServiciosWebAPI<List<DTOUsuario>>(@"http://localhost/ServiciosWebAPI/General/genUsuario/ObtenerTodos", "application/json").Select(usu => new Tuple<string, string>(usu.UserName, usu.Nombre)).ToList()
            };

            return View("~/Views/Compras/OrdenesDeCompra/Modificar.cshtml", ordenDeCompraViewModel);
        }

        [Route("Compras/OrdenesDeCompra/Modificar/BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden/{numeroDeOrdenDeCompra}")]
        public JsonResult BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden(string numeroDeOrdenDeCompra)
        {
            DTOOrdenDeCompra ordenDeCompra = Utilidades.ConsumirServiciosWebAPI<DTOOrdenDeCompra>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden/" + numeroDeOrdenDeCompra, "application/json");

            return Json(ordenDeCompra);
        }
    }
}