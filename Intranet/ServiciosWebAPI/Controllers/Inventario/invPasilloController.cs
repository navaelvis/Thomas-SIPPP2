using Aplicacion.Inventario;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Transversal.DTOs.Inventario;

namespace ServiciosWebAPI.Controllers.Inventario
{
    [Route("Inventario/[controller]/[action]")]
    [ApiController]
    public class invPasilloController : Controller
    {
        public List<DTOPasillo> ObtenerTodos()
        {
            return ServicioInvPasillo.ObtenerTodos();
        }
    }
}
