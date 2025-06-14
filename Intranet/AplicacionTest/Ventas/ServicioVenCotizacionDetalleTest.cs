using Aplicacion.Ventas;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionTest.Ventas
{
    [TestClass]
    public class ServicioVenCotizacionDetalleTest
    {
        [TestMethod]
        public void ObtenerCotizacionesDetallesParaMesTest()
        {
            var resp = ServicioVenCotizacionDetalle.ObtenerCotizacionesDetallesParaMes(2020, 1);
        }

        [TestMethod]
        public void ObtenerCotizacionesDetallesParaMesRutaTest()
        {
            var resp = ServicioVenCotizacionDetalle.ObtenerCotizacionesDetallesParaMesRuta(2020, 1, "16");
        }
    }
}
