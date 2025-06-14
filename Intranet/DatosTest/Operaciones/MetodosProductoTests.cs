using Datos.Produccion;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosTest.Operaciones
{
    [TestFixture]
    class MetodosProductoTests
    {
        [Test]
        public static void ObtenerTodos()
        {
            var productos = MetodosProducto.ObtenerTodos();
            
            Assert.Greater(productos.Count, 0);
        }
    }
}
