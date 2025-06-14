using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Inventario;

namespace IntranetMVC.Controllers.Inventario
{
    public class ArticuloController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("Inventario/Articulo/BuscarArticulosPorCoincidencia/{criterio}")]
        public JsonResult BuscarArticulosPorCoincidencia(string criterio)
        {
            List<DTOArticuloParaOrdenDeCompra> respuesta = Utilidades.ConsumirServiciosWebAPI<List<DTOArticuloParaOrdenDeCompra>>(@"http://localhost/ServiciosWebAPI/Inventario/invArticulo/BuscarArticulosPorCoincidencia/" + criterio, "application/json");

            return Json(respuesta);
        }

        [Route("Inventario/Articulo/ObtenerTodosParaOrdenDeCompra")]
        public JsonResult ObtenerTodosParaOrdenDeCompra()
        {
            List<DTOArticuloParaOrdenDeCompra> articulos = Utilidades.ConsumirServiciosWebAPI<List<DTOArticuloParaOrdenDeCompra>>(@"http://localhost/ServiciosWebAPI/Inventario/invArticulo/ObtenerTodosParaOrdenDeCompra", "application/json");

            return Json(articulos);
        }
    }
}