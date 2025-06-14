using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosPedido
    /// </summary>
    public partial class MetodosPedido
    {
        #region Métodos públicos
        public static List<venPedido> BuscarPorRangoFecha(DateTime pFechaDesde, DateTime pFechaHasta, Conexion pConexion)
        {
            List<venPedido> _pedidos = new List<venPedido>();
            MySqlDataAdapter da = new MySqlDataAdapter("select numepedi, codiclie, fecha from ventoradm001.tfacpeda " +
                                                       "where fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and " +
                                                                           "'" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            da.SelectCommand.Connection.ConnectionString = "Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;";
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venPedido _pedido = new venPedido
                    {
                        NumeroPedido = dr["numepedi"].ToString(),
                        CodigoCliente = dr["codiclie"].ToString(),
                        FechaPedido = DateTime.Parse(dr["fecha"].ToString())
                    };
                    _pedidos.Add(_pedido);
                }
                return _pedidos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}