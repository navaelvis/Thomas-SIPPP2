using System;
using Microsoft.AspNetCore.Mvc;
using Modelo.Operaciones.Polipropileno.Consultas;
using Transversal.DTOs.General;
using Transversal.DTOs.Operaciones.Polipropileno.Consultas;
using static IntranetMVC.Utilidades;

namespace IntranetMVC.Controllers.Operaciones.Polipropileno
{
    [Route("Operaciones/Polipropileno/[controller]")]
    public class ConsultasController : Controller
    {
        public IActionResult Index()
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "ConsultaPP");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Now;

            DTOIndicadoresDeGestionDePP indicadores = Utilidades.ConsumirServiciosWebAPI<DTOIndicadoresDeGestionDePP>(@"http://localhost/ServiciosWebAPI/Operaciones/Polipropileno/ppConsultas/ObtenerIndicadoresDeGestionDePP/" + hoy.ToString("dd-MM-yyyy"), "application/json");

            opeIndicadoresDeGestionPPViewModel indicadoresDeGestionDePPViewModel = new opeIndicadoresDeGestionPPViewModel
            {
                Ano = hoy.Year,
                Mes = ((Mes)hoy.Month).ToString(),
                ProgramadasAlMes = string.Format("{0:n0}", indicadores.ProgramadasAlMes),
                FechaProgramadasAl = indicadores.FechaProgramadasAl,
                ProgramadasAl = string.Format("{0:n0}", indicadores.ProgramadasAl),
                ProducidasAl = string.Format("{0:n0}", indicadores.ProducidasAl),
                Eficacia = string.Format("{0:p2}", indicadores.Eficacia),
                Saldo = string.Format("{0:n0}", indicadores.Saldo),
                PromedioDeCajasPorDia = string.Format("{0:n2}", indicadores.PromedioDeCajasPorDia),
                PromedioDeEmpacadoresPorDia = string.Format("{0:n2}", indicadores.PromedioDeEmpacadoresPorDia),
                PromedioDeCajasPorDiaPorEmpacadoras = string.Format("{0:n2}", indicadores.PromedioDeCajasPorDiaPorEmpacadoras),
                Bobinas = string.Format("{0:n0}", indicadores.Bobinas),
                KgTransformados = string.Format("{0:n2}", indicadores.KgTransformados),
                VelocidadPromedioDeLaExtrusora = string.Format("{0:n2}", indicadores.VelocidadPromedioDeLaExtrusora),
                TiempoDeFabricacionPromedioPorBobina = string.Format("{0:n2}", indicadores.TiempoDeFabricacionPromedioPorBobina),
                KgTransformadosPorHora = string.Format("{0:n2}", indicadores.KgTransformadosPorHora),
                MateriaPrimaTransformada = string.Format("{0:n2}", indicadores.MateriaPrimaTransformada),
                PesoPromedioPorCaja = string.Format("{0:n2}", indicadores.PesoPromedioPorCaja),
                Empacadores = string.Format("{0:n0}", indicadores.Empacadores),
                Operadores = string.Format("{0:n0}", indicadores.Operadores),
            };

            return View("~/Views/Operaciones/Polipropileno/Consultas/IndicadoresDeGestionDePP.cshtml", indicadoresDeGestionDePPViewModel);
        }

        //[HttpPost("{fecha}")]
        [HttpPost]
        public IActionResult Index(string fecha)
        {
            string usuario = User.Identity.Name != null ? User.Identity.Name.Substring(6) : "enava";
            DTOAutorizacion autorizacion = Utilidades.ObtenerAutorizacion(usuario, "ConsultaPP");

            if (!autorizacion.Leer)
                return View("~/Views/Intranet/AccesoDenegado.cshtml");

            DateTime hoy = DateTime.Parse(fecha);

            DTOIndicadoresDeGestionDePP indicadores = Utilidades.ConsumirServiciosWebAPI<DTOIndicadoresDeGestionDePP>(@"http://localhost/ServiciosWebAPI/Operaciones/Polipropileno/ppConsultas/ObtenerIndicadoresDeGestionDePP/" + hoy.ToString("dd-MM-yyyy"), "application/json");

            opeIndicadoresDeGestionPPViewModel indicadoresDeGestionDePPViewModel = new opeIndicadoresDeGestionPPViewModel
            {
                Ano = hoy.Year,
                Mes = ((Mes)hoy.Month).ToString(),
                ProgramadasAlMes = string.Format("{0:n0}", indicadores.ProgramadasAlMes),
                FechaProgramadasAl = indicadores.FechaProgramadasAl,
                ProgramadasAl = string.Format("{0:n0}", indicadores.ProgramadasAl),
                ProducidasAl = string.Format("{0:n0}", indicadores.ProducidasAl),
                Eficacia = string.Format("{0:p2}", indicadores.Eficacia),
                Saldo = string.Format("{0:n0}", indicadores.Saldo),
                PromedioDeCajasPorDia = string.Format("{0:n2}", indicadores.PromedioDeCajasPorDia),
                PromedioDeEmpacadoresPorDia = string.Format("{0:n2}", indicadores.PromedioDeEmpacadoresPorDia),
                PromedioDeCajasPorDiaPorEmpacadoras = string.Format("{0:n2}", indicadores.PromedioDeCajasPorDiaPorEmpacadoras),
                Bobinas = string.Format("{0:n0}", indicadores.Bobinas),
                KgTransformados = string.Format("{0:n2}", indicadores.KgTransformados),
                VelocidadPromedioDeLaExtrusora = string.Format("{0:n2}", indicadores.VelocidadPromedioDeLaExtrusora),
                TiempoDeFabricacionPromedioPorBobina = string.Format("{0:n2}", indicadores.TiempoDeFabricacionPromedioPorBobina),
                KgTransformadosPorHora = string.Format("{0:n2}", indicadores.KgTransformadosPorHora),
                MateriaPrimaTransformada = string.Format("{0:n2}", indicadores.MateriaPrimaTransformada),
                PesoPromedioPorCaja = string.Format("{0:n2}", indicadores.PesoPromedioPorCaja),
                Empacadores = string.Format("{0:n0}", indicadores.Empacadores),
                Operadores = string.Format("{0:n0}", indicadores.Operadores),
            };

            return View("~/Views/Operaciones/Polipropileno/Consultas/IndicadoresDeGestionDePP.cshtml", indicadoresDeGestionDePPViewModel);
        }
    }
}