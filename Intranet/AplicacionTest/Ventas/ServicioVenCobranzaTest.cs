using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.Ventas;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public partial class ServicioVenCobranzaTest
    {
        [TestMethod]
        public void ObtenerEstadoDeCobranzaTest()
        {
            var estadoDeCobranza = ServicioVenCobranza.ObtenerEstadoDeCobranza(2020, 7);
            Assert.IsFalse(0 == estadoDeCobranza.Detalle.Count);
        }
    }
}
