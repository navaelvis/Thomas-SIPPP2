using System.Collections.Generic;
using Aplicacion.RRHH;
using Dominio.RRHH;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTest.Applicacion.RRHH
{
    [TestClass]
    public class ServicioRRHHTrabajadorTest
    {
        [TestMethod]
        public void ObtenerTodos()
        {
            List<rrhhTrabajador> trabajadores = ServicioRRHHTrabajador.ObtenerTodos();

            Assert.AreNotEqual(0, trabajadores.Count);
        }
    }
}
