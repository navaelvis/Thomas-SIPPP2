using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.Enums;

namespace Transversal.DTOs.Operaciones.Polipropileno.Consultas
{
    public partial class DTOIndicadoresDeGestionDePP
    {
        public int Ano { get; set; }
        public int Mes { get; set; }
        public string FechaProgramadasAl { get; set; }
        public int ProgramadasAlMes { get; set; }
        public int ProgramadasAl { get; set; }
        public int ProducidasAl { get; set; }
        public decimal Eficacia { get; set; }
        public int Saldo { get; set; }
        public decimal PromedioDeCajasPorDia { get; set; }
        public decimal PromedioDeEmpacadoresPorDia { get; set; }
        public decimal PromedioDeCajasPorDiaPorEmpacadoras { get; set; }
        public int Bobinas { get; set; }
        public decimal KgTransformados { get; set; }
        public decimal VelocidadPromedioDeLaExtrusora { get; set; }
        public string TiempoDeFabricacionPromedioPorBobina { get; set; }
        public decimal KgTransformadosPorHora { get; set; }
        public decimal MateriaPrimaTransformada { get; set; }
        public decimal PesoPromedioPorCaja { get; set; }
        public int Empacadores { get; set; }
        public int Operadores { get; set; }
    }
}
