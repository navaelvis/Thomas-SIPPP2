using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Modelo.Compras.OrdenDeCompra;
using Newtonsoft.Json;
using Transversal.DTOs.Compras;
using Transversal.DTOs.General;

namespace IntranetMVC.Controllers.Compras.OrdenesDeCompra
{
    public class CrearOrdenDeCompraController : Controller
    {
        public IActionResult Index()
        {
            comOrdenDeCompraViewModel ordenDeCompraViewModel = new comOrdenDeCompraViewModel
            {
                AlicuotaDeIVA = 16,
                Solicitantes = Utilidades.ConsumirServiciosWebAPI<List<DTOUsuario>>(@"http://localhost/ServiciosWebAPI/General/genUsuario/ObtenerTodos", "application/json").Select(usu => new Tuple<string, string>(usu.UserName, usu.Nombre)).ToList()
            };

            return View("~/Views/Compras/OrdenesDeCompra/CrearOrdenDeCompra.cshtml", ordenDeCompraViewModel);
        }

        [HttpPost]
        public string Crear([FromBody] string jsonOrdenDeCompra)
        {
            //comOrdenDeCompraViewModel oc = JsonConvert.DeserializeObject<comOrdenDeCompraViewModel>(jsonOrdenDeCompra);
            DTOOrdenDeCompra oc = JsonConvert.DeserializeObject<DTOOrdenDeCompra>(jsonOrdenDeCompra);

            oc.Usuario = User?.Identity.Name == null ? "" : User.Identity.Name.Split('\\').ElementAt(1);

            var resultado = Utilidades.PostearEnServiciosWebAPIString(
                "http://localhost/ServiciosWebAPI/Compras/comOrdenDeCompra/CrearOrdenDeCompra",
                "application/json",
                JsonConvert.SerializeObject(oc)
                );

            return resultado;
        }
    }
}