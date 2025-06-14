using Aplicacion.General;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AplicacionTest.General
{
    [TestClass]
    public class ServicioGenCalendarioTest
    {
        [TestMethod]
        public void CalcularDiasHabilesVsTranscurridosPorMesTest()
        {
            var dias = ServicioGenCalendario.CalcularDiasHabilesVsTranscurridosPorMes(new DateTime(2020, 7, 1));
            Assert.AreEqual(22, dias.Habiles);
            Assert.AreEqual(22, dias.Transcurridos);
        }
    }
}
