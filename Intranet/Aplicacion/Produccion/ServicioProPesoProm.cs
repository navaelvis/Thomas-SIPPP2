using Datos;
using Datos.Produccion;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.Enums;

namespace Aplicacion.Produccion
{
    /// <summary>
    /// Descripción breve de ServicioProPesoProm
    /// </summary>
    public partial class ServicioProPesoProm
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static decimal CalcularPesoPromedioPorJornada(List<int> pIdsProduccion)
        {
            decimal _sumaPesos = 0;
            int _cantidadPesos = 0;
            foreach (int _idProduccion in pIdsProduccion)
            {
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccion(_idProduccion, conZupla);

                if (_pesoProm.Count == 1)
                {
                    if (_pesoProm[0].Pesaje1.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje1.Value; }
                    if (_pesoProm[0].Pesaje2.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje2.Value; }
                    if (_pesoProm[0].Pesaje3.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje3.Value; }
                    if (_pesoProm[0].Pesaje4.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje4.Value; }
                    if (_pesoProm[0].Pesaje5.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje5.Value; }
                    if (_pesoProm[0].Pesaje6.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje6.Value; }
                    if (_pesoProm[0].Pesaje7.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje7.Value; }
                    if (_pesoProm[0].Pesaje8.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje8.Value; }
                    if (_pesoProm[0].Pesaje9.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje9.Value; }
                    if (_pesoProm[0].Pesaje10.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje10.Value; }
                }
                else if (_pesoProm.Count > 1)
                    throw new Exception("proPesoProm duplicado para el id de producción " + _idProduccion.ToString());
            }

            return _cantidadPesos > 0 ? Math.Round(_sumaPesos / _cantidadPesos, 2) : 0;
        }

        public static decimal CalcularPesoPromedioFunparmPorJornada(List<int> pIdsProduccion)
        {
            decimal _sumaPesos = 0;
            int _cantidadPesos = 0;
            foreach (int _idProduccion in pIdsProduccion)
            {
                List<proPesoProm> _pesoProm = MetodosPesoProm.BuscarPorProduccionFunparm(_idProduccion, conZupla);

                if (_pesoProm.Count == 1)
                {
                    if (_pesoProm[0].Pesaje1.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje1.Value; }
                    if (_pesoProm[0].Pesaje2.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje2.Value; }
                    if (_pesoProm[0].Pesaje3.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje3.Value; }
                    if (_pesoProm[0].Pesaje4.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje4.Value; }
                    if (_pesoProm[0].Pesaje5.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje5.Value; }
                    if (_pesoProm[0].Pesaje6.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje6.Value; }
                    if (_pesoProm[0].Pesaje7.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje7.Value; }
                    if (_pesoProm[0].Pesaje8.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje8.Value; }
                    if (_pesoProm[0].Pesaje9.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje9.Value; }
                    if (_pesoProm[0].Pesaje10.HasValue) { _cantidadPesos += 1; _sumaPesos += _pesoProm[0].Pesaje10.Value; }
                }
                else if (_pesoProm.Count > 1)
                    throw new Exception("proPesoProm duplicado para el id de producción " + _idProduccion.ToString());
            }

            return _cantidadPesos > 0 ? Math.Round(_sumaPesos / _cantidadPesos, 2) : 0;
        }
    }
}