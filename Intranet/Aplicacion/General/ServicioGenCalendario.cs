using Datos.Produccion;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.DTOs.General;

namespace Aplicacion.General
{
    public partial class ServicioGenCalendario
    {
        public static DTODiasHabilesPorMes CalcularDiasHabilesVsTranscurridosPorMes(DateTime fecha)
        {
            DateTime hoy = DateTime.Now;
            DateTime ultimoDeMes = new DateTime(fecha.Year, fecha.Month, DateTime.DaysInMonth(fecha.Year, fecha.Month));
            List<proCalendario> calendario = MetodosCalendario.ObtenerTodosParaAno(fecha.Year);

            int diasHabiles = 0;
            int diasHabilesTranscurridos = 0;

            for (int dia = 0; dia < ultimoDeMes.Day; dia++)
            {
                DateTime fechaEvaluada = fecha.AddDays(dia);
                if (!(new DayOfWeek[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(fechaEvaluada.DayOfWeek)) &&
                    !calendario.Any(cal => cal.Fecha.CompareTo(fechaEvaluada) == 0))
                {
                    diasHabiles++;
                    if (hoy.CompareTo(fechaEvaluada) > 0)
                        diasHabilesTranscurridos++;
                }
            }

            return new DTODiasHabilesPorMes { Habiles = diasHabiles, Transcurridos = diasHabilesTranscurridos };
        }
    }
}
