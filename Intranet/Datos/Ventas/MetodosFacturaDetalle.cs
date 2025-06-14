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
    /// Descripción breve de MetodosFacturaDetalleDetalle
    /// </summary>
    public partial class MetodosFacturaDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venFacturaDetalle> BuscarPorMes(int pAno, int pMes, Conexion pConexion)
        {
            DateTime fechaDesde = new DateTime(pAno, pMes, 1);
            DateTime fechaHasta = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));

            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from tfachisb join tfachisa on tfachisb.numedocu = tfachisa.numedocu " +
                "where ventoradm001.tfachisa.fecha between '" + fechaDesde.ToString("yyyy-MM-dd") + "' and '" + fechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        NumeDocu = dr["numeDocu"].ToString(),
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["codiClie"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }

                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFacturaDetalle> BuscarPorMes(int pAno, int pMes, string pRuta, Conexion pConexion)
        {
            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from tfachisb join tfachisa on tfachisb.numedocu = tfachisa.numedocu " +
                "where year(tfachisa.fecha) = " + pAno + " and month(tfachisa.fecha) = " + pMes + " and codiRuta = '" + pRuta + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        NumeDocu = dr["numeDocu"].ToString(),
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["codiClie"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }

                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFacturaDetalle> BuscarPorNumeDocu(string pNumeDocu, Conexion pConexion)
        {
            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisb " +
                "where numeDocu = '" + pNumeDocu + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["codiClie"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }
                
                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFacturaDetalle> BuscarPorNumesDocu(List<string> pNumesDocu)
        {
            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            if (pNumesDocu.Count == 0)
                return _facturaDetalles;

            string _numesDocu = "(";
            foreach (string _numeDocu in pNumesDocu)
            {
                _numesDocu += _numesDocu != "(" ? ", '" + _numeDocu + "'": "'" + _numeDocu + "'";
            }
            _numesDocu += ")";
            
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisb " +
                "where numeDocu in " + _numesDocu + "", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        NumeDocu = dr["numeDocu"].ToString(),
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["cajas"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }

                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFacturaDetalle> BuscarPorNumesDocu(List<string> pNumesDocu, Conexion pConexion)
        {
            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            if (pNumesDocu.Count == 0)
                return _facturaDetalles;

            string _numesDocu = "(";
            foreach (string _numeDocu in pNumesDocu)
            {
                _numesDocu += _numesDocu != "(" ? ", '" + _numeDocu + "'" : "'" + _numeDocu + "'";
            }
            _numesDocu += ")";

            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisb " +
                "where numeDocu in " + _numesDocu + "", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        NumeDocu = dr["numeDocu"].ToString(),
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["cajas"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }

                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFacturaDetalle> BuscarPorMesRuta(int pAno, int pMes, string pRuta)
        {
            List<venFacturaDetalle> _facturaDetalles = new List<venFacturaDetalle>();
            
            DateTime fechaDesde = new DateTime(pAno, pMes, 1);
            DateTime fechaHasta = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));

            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisb " +
                "where fecha between '" + fechaDesde.ToString("yyyy-MM-dd") + "' and '" + fechaHasta.ToString("yyyy-MM-dd") + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFacturaDetalle _detalle = new venFacturaDetalle
                    {
                        NumeDocu = dr["numeDocu"].ToString(),
                        LineNume = int.Parse(dr["lineNume"].ToString()),
                        CodiProd = dr["codiProd"].ToString(),
                        Cajas = int.Parse(dr["cajas"].ToString())
                    };
                    _facturaDetalles.Add(_detalle);
                }

                return _facturaDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}