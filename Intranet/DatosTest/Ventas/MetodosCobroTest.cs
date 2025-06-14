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
    public class MetodosCobroTest
    {
        [Test]
        public void ObtenerRutasDeCobranzaEntreFechasTest()
        {
            var cobro = MetodosCobro.ObtenerRutasDeCobranzaEntreFechas(new DateTime(2020, 7, 2), new DateTime(2020, 8, 1));
            Assert.That(0 < cobro.Count);
        }
    }
}
