using Aplicacion.Compras;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AplicacionTest.Compra.Proveedor
{
    [TestClass]
    public class ServicioComProveedorTest
    {
        [TestMethod]
        public void ObtenerTodosParaOrdenDeCompraTest()
        {
            var proveedoresParaOc = ServicioComProveedor.ObtenerTodosParaOrdenDeCompra();
            Assert.AreNotEqual(proveedoresParaOc.Count, 0);
        }
    }
}
