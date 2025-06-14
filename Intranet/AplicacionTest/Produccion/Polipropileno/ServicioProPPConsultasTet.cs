using Aplicacion.Produccion.Polipropileno;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.Operaciones.Polipropileno.Consultas;

namespace AplicacionTest.Produccion.Polipropileno
{
    [TestClass]
    public class ServicioProPPConsultasTet
    {
        [TestMethod]
        public void GenerarIndicadoresDeGestionDePPTest()
        {
            DTOIndicadoresDeGestionDePP indicadores = ServicioProPPConsultas.GenerarIndicadoresDeGestionDePP(DateTime.Parse("31-01-2020"));

            Assert.IsNotNull(indicadores);
        }
    }
}
