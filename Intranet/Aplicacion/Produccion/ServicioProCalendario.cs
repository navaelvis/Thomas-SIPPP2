using Datos;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.DTOs.General;
using Transversal.Enums;

namespace Aplicacion.Produccion
{
    /// <summary>
    /// Descripción breve de ServicioProCalendario
    /// </summary>
    public partial class ServicioProCalendario
    {
        //private static Conexion conZupla = new Conexion("Server=172.16.5.243;Database=zupla;Uid=ESTACIONES;Pwd=123;", TipoBaseDatos.MySql);
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static decimal CalcularSemanasTrabajadas(string pAno, int pMes)
        {
            DateTime _inicioMes = new DateTime(Int32.Parse(pAno), pMes, 1);
            DateTime _ultimoMes = _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1);
            int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;

            CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
            
            return (_diasSemana1 > 0 ? 1 : 0) +
                   (_diasSemana2 > 0 ? 1 : 0) +
                   (_diasSemana3 > 0 ? 1 : 0) +
                   (_diasSemana4 > 0 ? 1 : 0) +
                   (_diasSemana5 > 0 ? 1 : 0);
        }

        public static void CalcularDiasHabilesPorSemana(DateTime pInicioMes, ref int _diasSemama1, ref int _diasSemama2, ref int _diasSemama3, ref int _diasSemama4, ref int _diasSemama5)
        {
            //DateTime _ultimoMes = DateTime.Now;
            DateTime _ultimoMes = pInicioMes.AddDays(DateTime.DaysInMonth(pInicioMes.Year, pInicioMes.Month) - 1);
            if (pInicioMes.DayOfWeek <= DayOfWeek.Monday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
                _diasSemama1 = 5;
            else
                _diasSemama1 = 6 - (int)pInicioMes.DayOfWeek;
            if (_ultimoMes.DayOfWeek < DayOfWeek.Monday)
                _diasSemama5 = 0;
            else if (_ultimoMes.DayOfWeek > DayOfWeek.Friday)
                _diasSemama5 = 5;
            else
                _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
            if (pInicioMes.DayOfWeek == DayOfWeek.Sunday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
            {
                if (_ultimoMes.Day >= 30)
                {
                    _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
                }
                else
                    _diasSemama5 = 0;
            }
            if (pInicioMes.DayOfWeek == DayOfWeek.Friday && _ultimoMes.Day == 31)
                _diasSemama5 = 5;

            if (pInicioMes.Year == 2014 && pInicioMes.Month == 8)
                _diasSemama5 = 5;

            DateTime _ultSemana1 = pInicioMes.DayOfWeek == DayOfWeek.Saturday ? pInicioMes.AddDays(2 + _diasSemama1 - 1) : (pInicioMes.DayOfWeek == DayOfWeek.Sunday ? pInicioMes.AddDays(_diasSemama1) : pInicioMes.AddDays(_diasSemama1 - 1));
            DateTime _ultSemana2 = _ultSemana1.AddDays(2 + _diasSemama2);
            DateTime _ultSemana3 = _ultSemana2.AddDays(2 + _diasSemama3);
            DateTime _ultSemana4 = _ultSemana3.AddDays(2 + _diasSemama4);
            DateTime _ultSemana5 = _ultSemana4.AddDays(2 + _diasSemama5);
            List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == pInicioMes.Year).OrderByDescending(cal => cal.Fecha).ToList();
            foreach (proCalendario _cal in _calendario)
            {
                if (pInicioMes.Month == _cal.Fecha.Month)
                {
                    if (_ultSemana1.CompareTo(_cal.Fecha) >= 0)
                    {
                        _diasSemama1 -= 1;
                    }
                    else if (_ultSemana2.CompareTo(_cal.Fecha) >= 0)
                    {
                        _diasSemama2 -= 1;
                    }
                    else if (_ultSemana3.CompareTo(_cal.Fecha) >= 0)
                    {
                        _diasSemama3 -= 1;
                    }
                    else if (_ultSemana4.CompareTo(_cal.Fecha) >= 0)
                    {
                        _diasSemama4 -= 1;
                    }
                    else if (_ultSemana5.CompareTo(_cal.Fecha) >= 0)
                    {
                        _diasSemama5 -= 1;
                    }
                }
            }
        }
    }
}