using System;
using Aplicacion.Compras;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AplicacionTest.Compras
{
    [TestClass]
    public class ServicioComCompraTest
    {
        [TestMethod]
        public void BuscarDetalleDeOrdenDeCompraPorNumeroDeOrdenTest()
        {
            var ordenCompra = ServicioComCompra.BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden("010171");
            Assert.IsNotNull(ordenCompra);
        }
    }
}
