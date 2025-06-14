using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTest
{
    [TestClass]
    public class UnitTest
    {
        public static void Main()
        {
            DateTime fechaDesde = new DateTime(2021, 8, 1);
            try
            {
                Servicios.Operaciones.Produccion _servicio1 = new Servicios.Operaciones.Produccion();
                Servicios.Operaciones.Poliestireno.Laminacion _servicioPS = new Servicios.Operaciones.Poliestireno.Laminacion();

                //var resultado = _servicio1.ValidarDatosDeSupervisorDePP("28/07/2021", "T1", "supervisorDePP");
                var x2 = "";

                for (int dia = 0; dia < 14; dia++)
                {
                    DateTime fechaActual = fechaDesde.AddDays(dia);
                    if (fechaActual.DayOfWeek == DayOfWeek.Saturday && fechaActual.DayOfWeek == DayOfWeek.Sunday)
                        continue;
                    try
                    {
                        var x1 = _servicio1.ValidarDatosDeSupervisorDePP(fechaActual.ToShortDateString(), "T1", "supervisorDePP");
                        //var x2 = _servicio1.ValidarDatosDeSupervisorDePP(fechaActual.ToShortDateString(), "T2", "supervisorDePP");
                    }
                    catch (Exception ex)
                    {

                    }
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        [TestMethod]
        public static void ListaDeSolicitudesPorTrabajadorTest()
        {
            
        }
    }
}
