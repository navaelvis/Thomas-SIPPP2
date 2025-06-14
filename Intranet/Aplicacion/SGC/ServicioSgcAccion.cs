using Datos;
using Datos.Produccion;
using Datos.SGC;
using Dominio.Produccion;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Aplicacion.SGC
{
    /// <summary>
    /// Descripción breve de ServicioSgcAccion
    /// </summary>
    public partial class ServicioSgcAccion
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<sgcAccion> FiltrarAcciones(int pIdProceso, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion)
        {
            List<sgcAccion> _resultado = MetodosAccion.BuscarConFiltros(pIdProceso, pIdTipoAccion, pIdEstadoAccion, pIdViaDeteccion, conZupla);
            return _resultado;
        }

        public static List<sgcAccion> FiltrarAcciones(int pIdProceso, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, List<string> pAccionesAAplicar)
        {
            List<sgcAccion> _resultado = MetodosAccion.BuscarConFiltros(pIdProceso, pIdTipoAccion, pIdEstadoAccion, pIdViaDeteccion, conZupla);
            if(pAccionesAAplicar.Count > 0)
                _resultado = _resultado.Where(acc => pAccionesAAplicar.Any(x => acc.AccionAplicar.Contains(x))).ToList();
            return _resultado;
        }

        public static List<sgcAccion> FiltrarAcciones(List<int> pIdsProcesos, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, List<string> pAccionesAAplicar)
        {
            List<sgcAccion> _resultado = MetodosAccion.BuscarConFiltros(pIdsProcesos, pIdTipoAccion, pIdEstadoAccion, pIdViaDeteccion, conZupla);
            if (pAccionesAAplicar.Count > 0)
                _resultado = _resultado.Where(acc => pAccionesAAplicar.Any(x => acc.AccionAplicar.Contains(x))).ToList();
            return _resultado;
        }

        public static bool CerrarAccionPorNumeroDeReporte(string pNumeroDeReporte, string pResponsableDeCierre)
        {
            List<sgcUsuarioProceso> _usuariosProcesos = MetodosUsuarioProceso.ObtenerTodos(conZupla);

            sgcAccion _accion = MetodosAccion.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            _accion.IdEstadoAccion = 2;
            _accion.ResponsableDeCierre = pResponsableDeCierre;
            _accion.FechaCierre = DateTime.Now;

            if(_usuariosProcesos.Any(x => x.IdProceso == _accion.IdProceso && x.UserName == pResponsableDeCierre))
                return MetodosAccion.Actualizar(_accion, conZupla);

            return false;
        }

        public static bool PausarAccionPorNumeroDeReporte(string pNumeroDeReporte, string pUsuario)
        {
            List<sgcUsuarioProceso> _usuariosProcesos = MetodosUsuarioProceso.ObtenerTodos(conZupla);

            sgcAccion _accion = MetodosAccion.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            if (_accion.IdTipoAccion != 3)
                throw new Exception(Recursos.SoloSePuedePausarLasAccionesDeMejora);

            _accion.IdEstadoAccion = 3;

            if (_usuariosProcesos.Any(x => x.IdProceso == _accion.IdProceso && x.UserName == pUsuario))
                return MetodosAccion.Actualizar(_accion, conZupla);

            return MetodosAccion.Actualizar(_accion, conZupla);
        }

        public static bool ActivarAccionPorNumeroDeReporte(string pNumeroDeReporte)
        {
            sgcAccion _accion = MetodosAccion.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            if (_accion.IdTipoAccion != 1)
                throw new Exception(Recursos.SoloSePuedePausarLasAccionesDeMejora);

            _accion.IdEstadoAccion = 1;

            return MetodosAccion.Actualizar(_accion, conZupla);
        }
    }
}