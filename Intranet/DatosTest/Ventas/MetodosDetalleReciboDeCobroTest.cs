using Datos.Ventas;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosTest.Ventas
{
    [TestFixture]
    public class MetodosDetalleReciboDeCobroTest
    {
        [Test]
        public void ObtenerTodosTest()
        {
            var x = MetodosDetalleReciboCobro.ObtenerTodos();
            Assert.IsNotNull(x);
        }
    }
}
