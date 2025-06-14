using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.DTOs.Operaciones;
using Transversal.Enums;
using Transversal.Excepciones;

namespace Aplicacion.Produccion
{
    /// <summary>
    /// Descripción breve de ServicioProProduccionParada
    /// </summary>
    public partial class ServicioProProduccionParada
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<DTOParadaParaMantenimiento> ParadasPorMes(DateTime pFechaDesde, DateTime pFechaHasta)
        {
            List<DTOParadaParaMantenimiento> _paradasPorMes = new List<DTOParadaParaMantenimiento>();

            List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
            List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
            List<proCausaParada> _causasDeParada = MetodosCausaParada.ObtenerTodos(conZupla);

            List<proProduccion> _produccionDelMes = MetodosProduccion.BuscarPorRangoFechaPlanta(pFechaDesde, pFechaHasta, 1, conZupla);
            _produccionDelMes.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(pFechaDesde, pFechaHasta, 4, conZupla));
            _produccionDelMes.AddRange(MetodosProduccion.BuscarPorRangoFechaPlanta(pFechaDesde, pFechaHasta, 5, conZupla));

            List<proProduccionParada> _paradas = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(
                _produccionDelMes.Select(pro => pro.Id).ToList(), conZupla);

            foreach (proProduccionParada _parada in _paradas)
            {
                _paradasPorMes.Add(
                    new DTOParadaParaMantenimiento
                    {
                        Planta = _plantas.First(pla => pla.Id == _produccionDelMes.First(pro => pro.Id == _parada.IdProduccion).IdPlanta).Nombre,
                        Fecha = _produccionDelMes.First(pro => pro.Id == _parada.IdProduccion).Fecha,
                        Maquina = _maquinas.First(maq => maq.Id == _produccionDelMes.First(pro => pro.Id == _parada.IdProduccion).IdMaquina).Nombre,
                        CausaParada = _causasDeParada.First(cau => cau.Id == _parada.IdCausaParada).CodigoCausaParada,
                        HoraParada = _parada.HoraParada,
                        TiempoParada = _parada.TiempoParada
                    });
            }

            return _paradasPorMes;
        }
    }
}