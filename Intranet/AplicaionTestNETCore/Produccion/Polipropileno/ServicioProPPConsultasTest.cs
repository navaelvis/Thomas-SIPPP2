using AplicacionNETCore.Produccion.Polipropileno;
using NUnit.Framework;
using System;
using Transversal.DTOs.Operaciones.Polipropileno.Consultas;

namespace AplicaionTestNETCore.Produccion.Polipropileno
{
    [TestFixture]
    public class ServicioProPPConsultasTet
    {
        [Test]
        public void GenerarIndicadoresDeGestionDePPTest()
        {
            DTOIndicadoresDeGestionDePP indicadores = ServicioProPPConsultas.GenerarIndicadoresDeGestionDePP(DateTime.Parse("31-01-2020"));

            Assert.IsNotNull(indicadores);
        }
    }
}
