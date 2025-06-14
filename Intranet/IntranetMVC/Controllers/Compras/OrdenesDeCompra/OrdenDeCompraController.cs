using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Compras;
using Transversal.DTOs.General;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class OrdenDeCompraController : Controller
    {
        [Route("Compras/OrdenesDeCompra/OrdenDeCompra/BuscarDetalleDeOrdenDeCompra/{idOrdenDeCompra?}")]
        public JsonResult BuscarDetalleDeOrdenDeCompra(int idOrdenDeCompra)
        {
            DTOOrdenDeCompraParaAprobar detalleDeOrdenDeCompra = Utilidades.ConsumirServiciosWebAPI<DTOOrdenDeCompraParaAprobar>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/BuscarDetalleDeOrdenDeCompra/" + idOrdenDeCompra, "application/json");

            return Json(detalleDeOrdenDeCompra);
        }

        [Route("Compras/OrdenesDeCompra/OrdenDeCompra/AprobarOrdenDeCompra/{idOrdenDeCompra}/{usuario}")]
        public bool AprobarOrdenDeCompra(int idOrdenDeCompra, string usuario)
        {
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "ComAprobarOrdenCompra");

            if (!autorizacion.Modificar)
                return false;

            return (Utilidades.ConsumirServiciosWebAPI<bool>(@"http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/AprobarOrdenDeCompra/" + idOrdenDeCompra.ToString() + "-" + usuario, "application/json"));
        }
    }
}