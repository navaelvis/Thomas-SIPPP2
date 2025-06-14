using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.OrdenDeCompra;
using Transversal.DTOs.Compras;
using Transversal.DTOs.General;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class AprobarController : Controller
    {
        public IActionResult Index()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "ComAprobarOrdenCompra");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();

            List<DTOOrdenDeCompraParaAprobar> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTOOrdenDeCompraParaAprobar>>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/OrdenesDeCompraPorAprobar", "application/json");
            if (resultadoDeserializado != null)
                ordenesPorAprobar.OrdenesPorAprobar = resultadoDeserializado;
            else
                ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();

            //comAprobarViewModel ordenesPorAprobar = new comAprobarViewModel();
            //ordenesPorAprobar.OrdenesPorAprobar = new List<DTOOrdenDeCompraParaAprobar>();

            return View("~/Views/Compras/OrdenesDeCompra/Aprobar.cshtml", ordenesPorAprobar);
        }
    }
}