using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.Requisicion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transversal.DTOs.Compras;
using Transversal.DTOs.General;

namespace IntranetMVC.Controllers.Compras
{
    public class RequisicionController : Controller
    {
        public IActionResult ListarRequisicionesEnProceso()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "ComRequisicionDeCompra");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            comCerrarRequisicionDeCompraViewModel comCerrarRequisicionDeCompraViewModel = new comCerrarRequisicionDeCompraViewModel();

            List<DTORequisicionDeCompra> resultadoDeserializado = Utilidades.ConsumirServiciosWebAPI<List<DTORequisicionDeCompra>>(@"http://localhost/ServiciosWebAPI/Compras/comRequisicionDeCompra/RequisicionesDeCompraEnProceso", "application/json");
            if (resultadoDeserializado != null)
                comCerrarRequisicionDeCompraViewModel.RequisicionesEnProceso = resultadoDeserializado;
            else
                comCerrarRequisicionDeCompraViewModel.RequisicionesEnProceso = new List<DTORequisicionDeCompra>();

            return View("~/Views/Compras/Requisiciones/Cerrar.cshtml", comCerrarRequisicionDeCompraViewModel);
        }

        public IActionResult BuscarRequisicionesEnProceso(comCerrarRequisicionDeCompraViewModel comCerrarRequisicionDeCompraViewModel)
        {


            return View("~/Views/Compras/Requisiciones/Cerrar.cshtml");
        }
    }
}
