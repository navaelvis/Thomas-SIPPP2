using Aplicacion.General;
using Dominio.General;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionTest.General
{
    [TestClass]
    public class ServicioGenUsuarioTest
    {
        [TestMethod]
        public void ObtenerUsuarioTest()
        {
            genUsuario usuario = ServicioGenUsuario.ObtenerUsuario("enava");

            Assert.IsNotNull(usuario);
        }
    }
}
