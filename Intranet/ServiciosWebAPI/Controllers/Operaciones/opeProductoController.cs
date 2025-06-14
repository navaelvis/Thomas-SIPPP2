using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Operaciones;
using System.Collections.Generic;

namespace ServiciosWebAPI.Controllers.Operaciones
{
    [ApiController]
    [Route("Operaciones/[controller]/[action]")]
    public class opeProductoController : Controller
    {
        [HttpGet]
        public List<DTOProducto> ObtenerTodos()
        {
            return Aplicacion.Produccion.ServicioProProduccion.ObtenerTodosLosProductos();
        }
    }
}
