using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Compras;

namespace IntranetMVC.Controllers.Compras
{
    public class ProveedorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("Compras/Proveedor/ObtenerTodos")]
        public JsonResult ObtenerTodos()
        {
            List<DTOProveedorParaOrdenDeCompra> proveedores = Utilidades.ConsumirServiciosWebAPI<List<DTOProveedorParaOrdenDeCompra>>(@"http://localhost/ServiciosWebAPI/Compras/comProveedor/ObtenerTodos", "application/json");

            return Json(proveedores);
        }
    }
}