using System.Collections.Generic;
using Aplicacion.Ventas;
using Dominio.Ventas;
using Microsoft.AspNetCore.Mvc;

namespace ServiciosWebAPI.Controllers.Ventas
{
    [Route("Ventas/[controller]/[action]")]
    [ApiController]
    public class venRutaController : ControllerBase
    {
        [HttpGet]
        public List<venRuta> ObtenerTodos()
        {
            return ServicioVenRuta.ObtenerTodos();
        }

        [HttpGet("{usuario}")]
        public List<venUsuarioRuta> BuscarRutasParaUsuario(string usuario)
        {
            return ServicioVenRuta.BuscarRutasParaUsuario(usuario);
        }
    }
}
