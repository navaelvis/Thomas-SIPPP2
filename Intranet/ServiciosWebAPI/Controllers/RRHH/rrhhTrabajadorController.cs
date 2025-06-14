using Datos.RRHH;
using Dominio.RRHH;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ServiciosWebAPI.Controllers.RRHH
{
    [Route("RRHH/[controller]/[action]")]
    [ApiController]
    public partial class rrhhTrabajadorController : ControllerBase
    {
        [HttpGet]
        public List<rrhhTrabajador> ObtenerTrabajadoresActivos()
        {
            return MetodosTrabajador.ObtenerTrabajadoresActivos();
        }
    }
}