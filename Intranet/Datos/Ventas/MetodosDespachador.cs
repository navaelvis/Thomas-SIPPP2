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
    /// Descripción breve de MetodosDespachador
    /// </summary>
    public partial class MetodosDespachador
    {
        #region Métodos públicos
        public static List<venDespachador> BuscarPorNombre(string pDespachador, Conexion pConexion)
        {
            List<venDespachador> _Despachadors = new List<venDespachador>();
            
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nombDesp = '" + pDespachador + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venDespachador _Despachador = new venDespachador
                    {
                        CodiDesp = dr["CodiDesp"].ToString(),
                        NombDesp = dr["NombDesp"].ToString()
                    };
                    _Despachadors.Add(_Despachador);
                }

                return _Despachadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venDespachador> BuscarPorCodigoDeDespachador(string pCodigoDeDespachador, Conexion pConexion)
        {
            List<venDespachador> _Despachadors = new List<venDespachador>();

            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where codiDesp = '" + pCodigoDeDespachador + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venDespachador _Despachador = new venDespachador
                    {
                        CodiDesp = dr["CodiDesp"].ToString(),
                        NombDesp = dr["NombDesp"].ToString()
                    };
                    _Despachadors.Add(_Despachador);
                }

                return _Despachadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venDespachador> ObtenerTodos(Conexion pConexion)
        {
            List<venDespachador> _Despachadors = new List<venDespachador>();

            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tdesp", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venDespachador _Despachador = new venDespachador
                    {
                        CodiDesp = dr["CodiDesp"].ToString(),
                        NombDesp = dr["NombDesp"].ToString()
                    };
                    _Despachadors.Add(_Despachador);
                }

                return _Despachadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}