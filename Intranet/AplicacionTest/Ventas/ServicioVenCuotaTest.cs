using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public class ServicioVenCuotaTest
    {
        [TestMethod]
        public void ActualizarCuotaTest()
        {
            Assert.IsTrue(ServicioVenCuota.ActualizarCuota(2020, 9, "05", "000P-5", 5, 5));

        }
    }
}
