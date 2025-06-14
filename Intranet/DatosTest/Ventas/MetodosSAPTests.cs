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
    public class MetodosSAPTests
    {
        [Test]
        public void CotizacionesTest()
        {
            List<object> _cotizaciones = MetodosSAP.Cotizaciones();

            //var sum = _cotizaciones

            Assert.Greater(_cotizaciones.Count, 0);
        }
    }
}
