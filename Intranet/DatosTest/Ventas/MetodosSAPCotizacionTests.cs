using Datos.SAP;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace DatosTest.Ventas
{
    [TestFixture]
    public class MetodosSAPCotizacionTests
    {
        [TestCase(2021, 7)]
        public void ObtenerCotizacionesParaMesTest(int ano, int mes)
        {
            var cotizaciones = MetodosSAPCotizacion.ObtenerCotizacionesParaMes(ano, mes);

            Assert.AreEqual(42, cotizaciones.Count);
        }

        [Test]
        public void ObtenerDetallesDeCotizacionesParaDocEntrysTest()
        {
            var cotizaciones = MetodosSAPCotizacion.ObtenerCotizacionesParaMes(2021, 7);
            var detalles = MetodosSAPCotizacion.ObtenerDetallesCotizacionesParaDocEntrys(cotizaciones.Select(cot => cot.DocEntry).ToList());

            Assert.AreEqual(1760, detalles.Sum(det => det.Quantity));
        }
    }
}
