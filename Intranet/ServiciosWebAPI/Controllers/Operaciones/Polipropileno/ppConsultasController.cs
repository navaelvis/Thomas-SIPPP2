using System;
using Aplicacion.Produccion.Polipropileno;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Operaciones.Polipropileno.Consultas;

namespace ServiciosWebAPI.Controllers.Operaciones.Polipropileno
{
    [Route("Operaciones/Polipropileno/[controller]/[action]")]
    [ApiController]
    public partial class ppConsultasController : ControllerBase
    {
        [HttpGet("{fecha}")]
        public DTOIndicadoresDeGestionDePP ObtenerIndicadoresDeGestionDePP(string fecha)
        {
            DateTime fechaSeleccionada = DateTime.Parse(fecha);
            
            return ServicioProPPConsultas.GenerarIndicadoresDeGestionDePP(fechaSeleccionada);
        }
    }
}