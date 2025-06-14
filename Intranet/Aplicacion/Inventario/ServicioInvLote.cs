using Datos;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using Transversal.Enums;

namespace Aplicacion.Inventario
{
    /// <summary>
    /// Descripción breve de ServicioInvLote
    /// </summary>
    public partial class ServicioInvLote
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        private static Conexion conSysman = new Conexion(TipoBaseDatos.Access);

        public static bool ExisteNumeroLote(string pNumeroLote, bool pEnTransaccion)
        {
            invLote _lote = MetodosLote.BuscarPorNumero(pNumeroLote, conZupla, pEnTransaccion);
            if (_lote != null)
                return true;
            else
                return false;
        }

        public static bool ExisteNumeroLote(string pNumeroLote)
        {
            invLote _lote = MetodosLote.BuscarPorNumero(pNumeroLote, conZupla);
            if (_lote != null)
                return true;
            else
                return false;
        }

        public static bool CrearLote(string pNumeroLote, string pUsuario)
        {
            invLote _lote = new invLote
            {
                NumeroLote = pNumeroLote,
                Usuario = pUsuario
            };
            return MetodosLote.Insertar(_lote, conZupla);
        }
    }
}