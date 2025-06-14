using Aplicacion.Requisicions;
using Dominio.Compras;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Compras;

namespace ServiciosWebAPI.Controllers.Compras
{
    [Route("Compras/[controller]/[action]")]
    [ApiController]
    public class comRequisicionDeCompraController : ControllerBase
    {
        [HttpPost]
        public IActionResult GenerarActualizarRequisicionDeCompra([FromBody] DTORequisicionDeCompra requisicion)
        {
            if (ServicioComRequisicion.GenerarActualizarRequisicion(
                requisicion))
                return Ok(true);
            else
                return StatusCode(500);
        }

        [HttpGet]
        public List<DTORequisicionDeCompra> RequisicionesDeCompraEnProceso()
        {
            List<comRequisicionDeCompra> requisicionesEnProceso = ServicioComRequisicion.BuscarRequisicionesEnProceso();

            return requisicionesEnProceso.Select(req => new DTORequisicionDeCompra
            {
                Id = req.Id,
                Fecha = req.Fecha,
                Solicitante = req.Solicitante,
                Uso = req.Uso
            }).ToList();
        }

        [HttpGet]
        public IEnumerable<DTOPrioridadDeRequicision> ObtenerPrioridadesDeRequisicion()
        {
            List<DTOPrioridadDeRequicision> _prioridades = new List<DTOPrioridadDeRequicision>();

            foreach (comPrioridadRequisicionDeCompra prioridad in ServicioComRequisicion.ObtenerPrioridad())
            {
                yield return new DTOPrioridadDeRequicision
                {
                    Id = prioridad.Id,
                    Codigo = prioridad.CodigoDePrioridad
                };
            }
        }
    }
}
