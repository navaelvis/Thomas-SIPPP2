using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Transversal.Enums;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosRuta
    /// </summary>
    public partial class MetodosRuta
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static venRuta Buscar(string pCodigo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from truta " +
                                                       "where codiruta = '" + pCodigo + "'", pConexion.ConexionVentor);
            try
            {
                if (pConexion.ConexionVentor.State != ConnectionState.Open)
                    pConexion.ConexionVentor.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venRuta _ruta = new venRuta
                    {
                        CodigoRuta = dr["codiruta"].ToString(),
                        CodigoSupervisor = dr["codisupe"].ToString(),
                        NombreVendedor = dr["nombvend"].ToString(),
                        Televend = dr["Televend"].ToString(),
                        Email = dr["direvend"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionVentor.Close();
                    return _ruta;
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

        public static List<venRuta> ObtenerTodos()
        {
            List<venRuta> _rutas = new List<venRuta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.truta", _conexion.ConexionVentor);
            
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                foreach (DataRow dr in dt.Rows)
                {
                    venRuta _ruta = new venRuta
                    {
                        CodigoRuta = dr["codiruta"].ToString(),
                        CodigoSupervisor = dr["codisupe"].ToString(),
                        NombreVendedor = dr["nombvend"].ToString(),
                        Televend = dr["Televend"].ToString(),
                        Email = dr["direvend"].ToString()
                    };
                    _rutas.Add(_ruta);
                }
                
                if (_conexion.ConexionVentor.State != ConnectionState.Closed)
                    _conexion.ConexionVentor.Close();
                return _rutas;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venRuta> ObtenerTodos(Conexion pConexion)
        {
            List<venRuta> _rutas = new List<venRuta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.truta", pConexion.ConexionVentor);
            //*MySqlCommand com = new MySqlCommand("select * from ventoradm001.truta", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                //pConexion.ConexionVentor.Open();
                //MySqlDataReader dr = com.ExecuteReader();
                //while(dr.Read())
                foreach(DataRow dr in dt.Rows)
                {
                    venRuta _ruta = new venRuta
                    {
                        CodigoRuta = dr["codiruta"].ToString(),
                        CodigoSupervisor = dr["codisupe"].ToString(),
                        NombreVendedor = dr["nombvend"].ToString(),
                        Televend = dr["Televend"].ToString(),
                        Email = dr["direvend"].ToString()
                    };
                    _rutas.Add(_ruta);
                }
                //dr.Close();
                if (pConexion.ConexionVentor.State != ConnectionState.Closed)
                    pConexion.ConexionVentor.Close();
                return _rutas;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}