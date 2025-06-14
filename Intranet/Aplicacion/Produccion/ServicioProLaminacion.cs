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
    /// Descripción breve de ServicioProLaminacion
    /// </summary>
    public partial class ServicioProLaminacion
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static decimal CalcularPesoBobinaPP(decimal pDiametroBobina, decimal pAnchoBobina)
        {
            decimal _expEmbobinador = (decimal)((7.0 / 2) * (7.0 / 2));
            decimal _expBobina = (pDiametroBobina / 2) * (pDiametroBobina / 2);

            decimal _volumenEmbobinador = (decimal)3.14 * _expEmbobinador * pAnchoBobina;
            decimal _volumenBobina = (decimal)3.14 * _expBobina * pAnchoBobina;

            var res = (_volumenBobina - _volumenEmbobinador) * (decimal)0.00095;
            return Math.Round(res, 2);
        }

        public static List<proProduccionBobinasDetalle> BuscarDetalleDeProduccionDeBobinaPorFecha(
            DateTime pFecha, int idPlanta)
        {
            List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla)
                .Where(lam => lam.IdPlanta == idPlanta).ToList();
            List<proProduccionBobinas> _laminaciones = MetodosProduccionBobinas.BuscarPorFecha(pFecha, conZupla)
                .Where(lam => _laminadoras.Select(x => x.Id).Contains(lam.IdLaminadora)).ToList();

            return MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(
                _laminaciones.Select(lam => lam.Id).ToList(), conZupla);
        }
    }
}