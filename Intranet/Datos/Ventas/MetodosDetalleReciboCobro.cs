using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosDetalleReciboCobro
    /// </summary>
    public partial class MetodosDetalleReciboCobro
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venDetalleReciboCobro> ObtenerTodos()
        {
            List<venDetalleReciboCobro> _detalleReciboCobros = new List<venDetalleReciboCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.trechisb " +
                "where tipocobr = '03'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venDetalleReciboCobro _factura = new venDetalleReciboCobro
                    {
                        NumeAfec = dr["numeAfec"].ToString(),
                        TipoAfec = dr["tipoAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        TipoCobr = dr["tipoCobr"].ToString(),
                        FCheque = DateTime.Parse(dr["FCheque"].ToString().Substring(0, 10))
                    };
                    _detalleReciboCobros.Add(_factura);
                }
                return _detalleReciboCobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venDetalleReciboCobro> ObtenerTodos(Conexion pConexion)
        {
            List<venDetalleReciboCobro> _detalleReciboCobros = new List<venDetalleReciboCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.trechisb " +
                "where tipocobr = '03'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venDetalleReciboCobro _factura = new venDetalleReciboCobro
                    {
                        NumeAfec = dr["numeAfec"].ToString(),
                        TipoAfec = dr["tipoAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        TipoCobr = dr["tipoCobr"].ToString(),
                        FCheque = DateTime.Parse(dr["FCheque"].ToString().Substring(0, 10))
                    };
                    _detalleReciboCobros.Add(_factura);
                }
                return _detalleReciboCobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}