using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public class ServicioVenRutaTest
    {
        [TestMethod]
        public void ObtenerTodosTest()
        {
            var rutas = ServicioVenRuta.ObtenerTodos();
            Assert.AreNotEqual(rutas.Count, 0);
        }

        [TestMethod]
        public void BuscarRutasParaUsuario()
        {
            var rutas = ServicioVenRuta.BuscarRutasParaUsuario("atovar");
            Assert.AreNotEqual(rutas.Count, 0);
        }
    }
}
