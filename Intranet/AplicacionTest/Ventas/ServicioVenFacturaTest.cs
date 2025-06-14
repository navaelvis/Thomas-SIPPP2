using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Reflection;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public class ServicioVenFacturaTest
    {
        [TestMethod]
        public void BuscarCajasPorMesTest()
        {
            var facturas = ServicioVenFactura.ObtenerResumenDeResultado(2020, 7);
            Assert.IsNotNull(facturas);
        }

        [TestMethod]
        public void BuscarCajasPorMesRutaTest()
        {
            var facturas = ServicioVenFactura.BuscarFacturasPorMesRuta(2021, 7, "03");

            Assert.IsNotNull(facturas);
        }

        [TestMethod]
        public void ObtenerResultadoCuotasTodasRutasTest()
        {
            var resultadoCuotas = ServicioVenFactura.ObtenerResultadoCuotasTodasRutas(2020, 1);
            var sumaResultado = resultadoCuotas.Sum(res => res.CuotaVolumen);
            Assert.AreEqual(10000, sumaResultado);
        }

        [TestMethod]
        public void ObtenerResultadoCuotasPorRutaTest()
        {
            var resultadoCuotas = ServicioVenFactura.ObtenerResultadoCuotasPorRuta(2021, 7, "todas");
            var sumaResultado = resultadoCuotas.Where(res => res.Producto.Contains("127SS")).Sum(res => res.ResultadoVolumen);
            
            Assert.AreEqual(317, sumaResultado);
        }

        [TestMethod]
        public void ObtenerResumenDeResultadoTest()
        {
            var resultado = ServicioVenFactura.ObtenerResumenDeResultado(2021, 3);
            var sumaRuta20 = resultado.Where(res => res.Ruta.Contains("20")).ToList();

            Assert.IsTrue(sumaRuta20.Count > 0);
        }

        [TestMethod]
        public void ObtenerResultadoCuotasParaRutasConCotizaciones()
        {
            var resultadoCuotas = ServicioVenFactura.ObtenerResultadoCuotasParaRutasConCotizaciones(2021, 7, "03");

            Assert.IsTrue(resultadoCuotas.Count > 0);
        }
    }
}
