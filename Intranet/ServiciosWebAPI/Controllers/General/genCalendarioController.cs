using System;
using Aplicacion.General;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.General;

namespace ServiciosWebAPI.Controllers.General
{
    [Route("General/[controller]/[action]")]
    [ApiController]
    public class genCalendarioController : ControllerBase
    {
        [HttpGet("{ano}/{mes}")]
        public DTODiasHabilesPorMes ObtenerDiasHabilesVsTranscurridos(int ano, int mes)
        {
            return ServicioGenCalendario.CalcularDiasHabilesVsTranscurridosPorMes(new DateTime(ano, mes, 1));
        }
    }
}