using Aplicacion.SGC;
using Dominio.SGC;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Transversal.DTOs.SGC;

namespace ServiciosWebAPI.Controllers.SGC
{
    [Route("SGC/[controller]/[action]")]
    [ApiController]
    public class sgcProcesoController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<DTOProceso> ObtenerTodos()
        {

            foreach (sgcProceso proceso in ServicioSgcProceso.ObtenerTodos())
            {
                yield return new DTOProceso
                {
                    Id = proceso.Id,
                    Codigo = proceso.CodigoProceso
                };
            }
        }
    }
}
