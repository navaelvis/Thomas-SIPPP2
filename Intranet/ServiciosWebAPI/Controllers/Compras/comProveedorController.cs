using System.Collections.Generic;
using Aplicacion.Compras;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Compras;

namespace ServiciosWebAPI.Controllers.Compras
{
    [Route("Compras/[controller]/[action]")]
    [ApiController]
    public class comProveedorController : ControllerBase
    {
        [HttpGet]
        public List<DTOProveedorParaOrdenDeCompra> ObtenerTodos()
        {
            return ServicioComProveedor.ObtenerTodosParaOrdenDeCompra();
        }
    }
}