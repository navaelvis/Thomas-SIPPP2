using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Transversal.Utilidades;

namespace UnitTest
{
    [TestClass]
    public class TransversalUnitTest
    {
        [TestMethod]
        public void EnviarCorreoDeCobroTest()
        {
            bool enviado = Utilidades.EnviarCorreoDeCrobro(
                "Cliente de prueba", "enava@zupla.com.ve", "", "99999999", "15/10/2019", "999.999.999,99", "15/10/2019",
                "Este es un comentario de prueba.", "[Representante]", "+99-999-999.99.99", "rtorrealba@zupla.com.ve");

            Assert.IsTrue(enviado);
        }

        [TestMethod]
        public void EnviarCorreoDeOrdenDeCompraNuevaTest()
        {
            bool enviado = Utilidades.EnviarCorreoDeOrdenDeCompraNueva(
                "enava@zupla.com.ve", "999999", "999999", "Solicitante de prueba", "Proveedor de pruebna", "9.999.999.999,99",
                "Observación de prueba");

            Assert.IsTrue(enviado);
        }
    }
}
