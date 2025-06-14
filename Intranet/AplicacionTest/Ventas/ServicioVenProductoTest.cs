using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public class ServicioVenProductoTest
    {
        [TestMethod]
        public void ObtenerTodosTest()
        {
            var productos = ServicioVenProducto.ObtenerProductos();
            Assert.AreNotEqual(0, productos.Count);
        }
    }
}
