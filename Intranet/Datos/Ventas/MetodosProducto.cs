using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Transversal.Enums;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosProducto
    /// </summary>
    public partial class MetodosProducto
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static venProducto Buscar(string pCodigo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select codiProd, descProd, codisubg, codiquak from tinva " +
                                                                "where codiprod  = '" + pCodigo + "'", pConexion.ConexionVentor);
            try
            {
                if (pConexion.ConexionVentor.State != ConnectionState.Open)
                    pConexion.ConexionVentor.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venProducto producto = new venProducto
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        DescProd = dr["descProd"].ToString(),
                        CodiSubg = dr["codiSubg"].ToString(),
                        CodiQuak = dr["codiquak"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionVentor.Close();
                    return producto;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionVentor.State != ConnectionState.Closed)
                    pConexion.ConexionVentor.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionVentor.State != ConnectionState.Closed)
                    pConexion.ConexionVentor.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<venProducto> ObtenerTodos()
        {
            List<venProducto> productos = new List<venProducto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select codiProd, descProd, '0' as cuotaProducto, '0' as cuotaActivacion, codisubg, codiquak, cajapale from tinva where not codiprod in ('DESECH', '0T-123', 'T-16 B')", _conexion.ConexionVentor);
            
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                foreach (DataRow dr in dt.Rows)
                {
                    venProducto producto = new venProducto
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        DescProd = dr["descProd"].ToString(),
                        CodiSubg = dr["codiSubg"].ToString(),
                        CodiQuak = dr["codiquak"].ToString(),
                        CajaPale = int.Parse(dr["cajaPale"].ToString())
                    };
                    productos.Add(producto);
                }
                
                if (_conexion.ConexionVentor.State != ConnectionState.Closed)
                    _conexion.ConexionVentor.Close();
                return productos;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}