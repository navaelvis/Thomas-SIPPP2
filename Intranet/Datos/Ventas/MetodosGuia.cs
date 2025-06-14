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
    /// Descripción breve de MetodosGuia
    /// </summary>
    public partial class MetodosGuia
    {
        #region Métodos públicos
        public static List<venGuia> BuscarPorNumeGuia(string pNumeGuia, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venGuia> _facturas = new List<venGuia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tguia " +
                "where numeguia = '" + pNumeGuia + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venGuia _factura = new venGuia
                    {
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        NumeGuia = dr["numeGuia"].ToString(),
                        Choferes = dr["choferes"].ToString()
                    };
                    _facturas.Add(_factura);
                }

                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venGuia> BuscarPorRangoDeFecha(DateTime pDesde, DateTime pHasta, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venGuia> _facturas = new List<venGuia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tguia where fecha between '"
                + pDesde.ToString("yyyy-MM-dd") + "' and '" + pHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venGuia _factura = new venGuia
                    {
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        NumeGuia = dr["numeGuia"].ToString(),
                        Choferes = dr["choferes"].ToString()
                    };
                    _facturas.Add(_factura);
                }

                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venGuia> ObtenerTodos(Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venGuia> _facturas = new List<venGuia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tguia", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venGuia _factura = new venGuia
                    {
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        NumeGuia = dr["numeGuia"].ToString(),
                        Choferes = dr["choferes"].ToString()
                    };
                    _facturas.Add(_factura);
                }

                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}