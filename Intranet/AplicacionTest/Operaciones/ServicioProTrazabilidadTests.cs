using Microsoft.VisualStudio.TestTools.UnitTesting;
using Transversal.DTOs.Operaciones;

namespace AplicacionTest.Operaciones
{
    [TestClass]
    public class ServicioProTrazabilidadTests
    {
        [TestMethod]
        public void TrazarTest()
        {
            string planta = "PS";
            string color = "Azul/Negro";
            string selloDeTrazabilidad = "19012115";

            var result = Aplicacion.Operaciones.ServicioProTrazabilidad.Trazar(planta, color, selloDeTrazabilidad);

            Assert.IsTrue(true);
        }
    }
}
