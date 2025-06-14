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
    /// Descripción breve de MetodosMovimiento
    /// </summary>
    public partial class MetodosMovimiento
    {
        #region Métodos públicos
        public static venMovimiento Buscar(string pCodigo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from truta " +
                                                       "where codiruta = '" + pCodigo +"'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venMovimiento _ruta = new venMovimiento
                    {
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ruta;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<venMovimiento> ObtenerTodosMes(string pMes, string pAno, Conexion pConexion)
        {
            List<venMovimiento> _movimientos = new List<venMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tinvb" + pMes + pAno, pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venMovimiento _movimiento = new venMovimiento
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        TipoMovi = dr["tipoMovi"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        FechaMovimiento = DateTime.Parse(dr["fecha"].ToString())
                    };
                    _movimientos.Add(_movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}