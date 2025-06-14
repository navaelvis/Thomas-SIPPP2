using Datos.Ventas;
using Dominio.Ventas;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosTest.Ventas
{
    [TestFixture]
    public class MetodosFacturaTest
    {
        [Test]
        public void BuscarPorAnoTest()
        {
            List<venFactura> _facturasMes = MetodosFactura.BuscarPorMesConDetalles(2020, 11);

            var sum = _facturasMes.Sum(fac => fac.Detalles.Sum(det => det.Cajas));

            Assert.That(0 < _facturasMes.Count);
        }
    }
}
