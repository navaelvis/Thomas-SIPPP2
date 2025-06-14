using Aplicacion.Requisicions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionTest.Compras
{
    [TestClass]
    public class ServicioComRequisicionTest
    {
        [TestMethod]
        public void BuscarRequisicionesEnProcesoTest()
        {
            var respuesta = ServicioComRequisicion.BuscarRequisicionesEnProceso();

            Assert.IsTrue(respuesta.Count > 0);
        }
    }
}
