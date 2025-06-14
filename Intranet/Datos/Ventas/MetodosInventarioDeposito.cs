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
    /// Descripción breve de MetodosInventarioDeposito
    /// </summary>
    public partial class MetodosInventarioDeposito
    {
        #region Métodos públicos
        public static List<venInventarioDeposito> ObtenerExistenciaEnDeposito(Conexion pConexion)
        {
            List<venInventarioDeposito> _existencias = new List<venInventarioDeposito>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tinvadep", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venInventarioDeposito _existencia = new venInventarioDeposito
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        CodiDepo = dr["codiDepo"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                    };
                    _existencias.Add(_existencia);
                }
                return _existencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}