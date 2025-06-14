using System.Collections.Generic;
using System.Linq;
using Aplicacion.Sistemas;
using Datos.Sistemas;
using Dominio.Sistemas;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace ServiciosWebAPI.Controllers.Sistemas.Solicitud
{
    [ApiController]
    public partial class sisSolicitudController : ControllerBase
    {
        [HttpGet]
        [Route("Sistemas/sisSolicitud/ObtenerNoCompletadas")]
        public List<sisSolicitud> ObtenerNoCompletadas()
        {
            return MetodosSolicitud.ObtenerNoCerrada().OrderByDescending(sol => sol.FechaDeSolicitud).ToList();
        }

        //[HttpGet("{id}")]
        [HttpGet]
        [Route("Sistemas/sisSolicitud/BuscarPorId/{id}")]
        [EnableCors("IntranetDemo")]
        public sisSolicitud BuscarPorId(int id)
        {
            return MetodosSolicitud.Buscar(id);
        }

        [HttpGet]
        [Route("Sistemas/sisSolicitud/BuscarPorIdTrabajador/{idTrabajador}")]
        public List<sisSolicitud> BuscarPorIdTrabajador(int idTrabajador)
        {
            return MetodosSolicitud.BuscarPorIdTrabajador(idTrabajador);
        }

        [HttpPost()]
        [Route("Sistemas/sisSolicitud/CrearEditarSolicitud")]
        [EnableCors("IntranetDemo")]
        public bool CrearEditarSolicitud([FromBody] sisSolicitud solicitud)
        {
            return ServiciosSisSolicitud.CrearActulizarSolicitud(solicitud);
        }
    }
}