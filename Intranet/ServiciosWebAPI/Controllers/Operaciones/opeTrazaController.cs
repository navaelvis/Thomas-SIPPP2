using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Operaciones;
using System.Text.Json;

namespace ServiciosWebAPI.Controllers.Operaciones
{
    [ApiController]
    [Route("Operaciones/[controller]/[action]")]
    public class opeTrazaController : Controller
    {
        [HttpGet("{planta}/{color}/{selloDeTrazabilidad}")]
        public DTOTraza Trazar(string planta, string color, string selloDeTrazabilidad)
        {
            return Aplicacion.Operaciones.ServicioProTrazabilidad.Trazar(planta, color, selloDeTrazabilidad);
        }
    }
}
