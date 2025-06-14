using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplicacion.Ventas;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Ventas;

namespace ServiciosWebAPI.Controllers.Ventas
{
    [Route("Ventas/[controller]/[action]")]
    [ApiController]
    public partial class venCobranzaController : ControllerBase
    {
        [HttpGet("{ano}/{mes}")]
        public DTOEstadoDeCobranza ObtenerEstadoDeCobranza(int ano, int mes)
        {
            return ServicioVenCobranza.ObtenerEstadoDeCobranza(ano, mes);
        }
    }
}
