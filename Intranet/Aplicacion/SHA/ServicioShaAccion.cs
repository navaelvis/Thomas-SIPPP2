using Datos;
using Datos.Produccion;
using Datos.SHA;
using Dominio.Produccion;
using Dominio.SHA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Aplicacion.SHA
{
    /// <summary>
    /// Descripción breve de ServicioShaAccion
    /// </summary>
    public partial class ServicioShaAccion
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<shaAccionSHA> FiltrarAccionesSHA(int pIdProceso, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion)
        {
            return MetodosAccionSHA.BuscarConFiltros(pIdProceso, pIdTipoAccion, pIdEstadoAccion, pIdViaDeteccion, conZupla);
        }

        public static List<shaAccionSHA> FiltrarAccionesSHA(List<int> pIdsProcesos, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion)
        {
            return MetodosAccionSHA.BuscarConFiltros(pIdsProcesos, pIdTipoAccion, pIdEstadoAccion, pIdViaDeteccion, conZupla);
        }

        public static bool CerrarAccionPorNumeroDeReporte(string pNumeroDeReporte, string pResponsableDeCierre)
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            _accion.IdEstadoAccion = 2;
            _accion.FechaCierre = DateTime.Now;

            return MetodosAccionSHA.Actualizar(_accion, conZupla);
        }

        public static bool EnDesarrolloAccionPorNumeroDeReporte(string pNumeroDeReporte, string pResponsableDeCierre)
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            _accion.IdEstadoAccion = 4;
            _accion.FechaEnDesarrollo = DateTime.Now;

            return MetodosAccionSHA.Actualizar(_accion, conZupla);
        }

        public static bool PausarAccionPorNumeroDeReporte(string pNumeroDeReporte)
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(pNumeroDeReporte, conZupla);

            if (_accion.IdTipoAccion != 3)
                throw new Exception(Recursos.SoloSePuedePausarLasAccionesDeMejora);

            _accion.IdEstadoAccion = 3;

            return MetodosAccionSHA.Actualizar(_accion, conZupla);
        }

        public static bool DesestimarAccion(string pNumeroDeAccion)
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(pNumeroDeAccion, conZupla);

            _accion.IdEstadoAccion = 5;

            return MetodosAccionSHA.Actualizar(_accion, conZupla);
        }

        public static bool ReabrirAccion(string pNumeroDeAccion)
        {
            shaAccionSHA _accion = MetodosAccionSHA.BuscarPorNumeroReporte(pNumeroDeAccion, conZupla);

            _accion.IdEstadoAccion = 1;

            return MetodosAccionSHA.Actualizar(_accion, conZupla);
        }
    }
}