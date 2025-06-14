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
    /// Descripción breve de MetodosCobro
    /// </summary>
    public partial class MetodosCobro
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venCobro> ObtenerTodosParaRutasDeCobranza(Conexion pConexion)
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc " +
                "where trim(codiruta) in ('03', '04', '05', '07', '09', '13', '15', '16', '17')", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel =  _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }

                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerRutasDeCobranzaParaMes(int pAno, int pMes, Conexion pConexion)
        {
            DateTime _primerDia = new DateTime(pAno, pMes, 1);
            DateTime _ultimoDia = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc " +
                "where trim(codiruta) in ('01', '02', '03', '04', '05', '06', '07', '09', '13', '15', '16', '17', '18', '19', '20') and " +
                      //"(fcancel between '" + _primerDia.ToString("yyyy-MM-dd") + "' and '" + _ultimoDia.ToString("yyyy-MM-dd") + "' or fcancel is null or fcancel = 0)", pConexion.ConexionVentor);
                      "(fcancel = 0 or fcancel between '" + _primerDia.ToString("yyyy-MM-dd") + "' and '" + _ultimoDia.ToString("yyyy-MM-dd") + "')", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    //DateTime? _fCancel = null;
                    //DateTime _fecha = new DateTime(2000, 1, 1);
                    //DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    //DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    //DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    //venCobro _factura = new venCobro
                    //{
                    //    TipoDocu = dr["tipoDocu"].ToString(),
                    //    NumeDocu = dr["numeDocu"].ToString(),
                    //    Monto = decimal.Parse(dr["monto"].ToString()),
                    //    Abonos = decimal.Parse(dr["abonos"].ToString()),
                    //    FCancel = dr["fcancel"].ToString().Length > 0 && dr["fcancel"].ToString().Substring(0, 10) != "00/00/0000" ? DateTime.Parse(dr["fcancel"].ToString().Substring(0, 10)) : (DateTime?)null,
                    //    TipoAfec = dr["tipoAfec"].ToString(),
                    //    NumeAfec = dr["numeAfec"].ToString(),
                    //    CodiClie = dr["codiClie"].ToString(),
                    //    CodiRuta = dr["codiRuta"].ToString(),
                    //    Fecha = _fecha,
                    //    FechaCGS = _fechaCGS
                    //};
                    //_cobros.Add(_factura);
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);
                    if (dr["numedocu"].ToString().Contains("000071849"))
                    {

                    }
                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }

                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerRutasDeCobranzaEntreFechas(DateTime pFechaInicio, DateTime pFechaFin)
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc " +
                "where trim(codiruta) in ('01', '02', '03', '04', '05', '06', '07', '09', '13', '15', '16', '17', '18', '19', '20') and " +
                      "(fcancel = 0 or fcancel between '" + pFechaInicio.ToString("yyyy-MM-dd") + "' and '" + pFechaFin.ToString("yyyy-MM-dd") + "')", _conexion.ConexionVentor);

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);
                    if (dr["numedocu"].ToString().Contains("000071849"))
                    {

                    }
                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }

                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerRutasDeCobranzaEntreFechasParaRuta(DateTime pFechaInicio, DateTime pFechaFin, string ruta)
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc " +
                "where trim(codiruta) in ('" + ruta + "') and " +
                      "(fcancel = 0 or fcancel between '" + pFechaInicio.ToString("yyyy-MM-dd") + "' and '" + pFechaFin.ToString("yyyy-MM-dd") + "')", _conexion.ConexionVentor);

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);
                    if (dr["numedocu"].ToString().Contains("000071849"))
                    {

                    }
                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }

                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerRutasDeCobranzaEntreFechas(DateTime pFechaInicio, DateTime pFechaFin, Conexion pConexion)
        {
            //DateTime _primerDia = new DateTime(pAno, pMes, 1);
            //DateTime _ultimoDia = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc " +
                "where trim(codiruta) in ('01', '02', '03', '04', '05', '06', '07', '09', '13', '15', '16', '17', '18', '19', '20') and " +
                      "(fcancel = 0 or fcancel between '" + pFechaInicio.ToString("yyyy-MM-dd") + "' and '" + pFechaFin.ToString("yyyy-MM-dd") + "')", pConexion.ConexionVentor);
                      //"(fcancel = 0 or fcancel between '" + _primerDia.ToString("yyyy-MM-dd") + "' and '" + _ultimoDia.ToString("yyyy-MM-dd") + "')", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);
                    if (dr["numedocu"].ToString().Contains("000071849"))
                    {

                    }
                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }

                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerTodosConPendientePoCobro(Conexion pConexion)
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc where monto - abonos <> 0", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }
                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerTodos()
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    //DateTime? _fCancel = null;
                    //DateTime _fecha = new DateTime(2000, 1, 1);
                    //DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    //DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    //DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    //venCobro _factura = new venCobro
                    //{
                    //    TipoDocu = dr["tipoDocu"].ToString(),
                    //    NumeDocu = dr["numeDocu"].ToString(),
                    //    Monto = decimal.Parse(dr["monto"].ToString()),
                    //    Abonos = decimal.Parse(dr["abonos"].ToString()),
                    //    FCancel = dr["fcancel"].ToString().Length > 0 && dr["fcancel"].ToString().Substring(0, 10) != "00/00/0000" ? DateTime.Parse(dr["fcancel"].ToString().Substring(0, 10)) : (DateTime?)null,
                    //    TipoAfec = dr["tipoAfec"].ToString(),
                    //    NumeAfec = dr["numeAfec"].ToString(),
                    //    CodiClie = dr["codiClie"].ToString(),
                    //    CodiRuta = dr["codiRuta"].ToString(),
                    //    Fecha = _fecha,
                    //    FechaCGS = _fechaCGS
                    //};
                    //_cobros.Add(_factura);
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }
                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCobro> ObtenerTodos(Conexion pConexion)
        {
            List<venCobro> _cobros = new List<venCobro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpcc", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    //DateTime? _fCancel = null;
                    //DateTime _fecha = new DateTime(2000, 1, 1);
                    //DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    //DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    //DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    //venCobro _factura = new venCobro
                    //{
                    //    TipoDocu = dr["tipoDocu"].ToString(),
                    //    NumeDocu = dr["numeDocu"].ToString(),
                    //    Monto = decimal.Parse(dr["monto"].ToString()),
                    //    Abonos = decimal.Parse(dr["abonos"].ToString()),
                    //    FCancel = dr["fcancel"].ToString().Length > 0 && dr["fcancel"].ToString().Substring(0, 10) != "00/00/0000" ? DateTime.Parse(dr["fcancel"].ToString().Substring(0, 10)) : (DateTime?)null,
                    //    TipoAfec = dr["tipoAfec"].ToString(),
                    //    NumeAfec = dr["numeAfec"].ToString(),
                    //    CodiClie = dr["codiClie"].ToString(),
                    //    CodiRuta = dr["codiRuta"].ToString(),
                    //    Fecha = _fecha,
                    //    FechaCGS = _fechaCGS
                    //};
                    //_cobros.Add(_factura);
                    DateTime _fCancel = new DateTime(2000, 1, 1);
                    DateTime _fecha = new DateTime(2000, 1, 1);
                    DateTime _fechaCGS = new DateTime(2000, 1, 1);

                    DateTime.TryParse(dr["fcancel"].ToString().Length > 0 ? dr["fcancel"].ToString().Substring(0, 10) : null, out _fCancel);
                    DateTime.TryParse(dr["fecha"].ToString().Length > 0 ? dr["fecha"].ToString().Substring(0, 10) : null, out _fecha);
                    DateTime.TryParse(dr["fechaCGS"].ToString().Length > 0 ? dr["fechaCGS"].ToString().Substring(0, 10) : null, out _fechaCGS);

                    venCobro _factura = new venCobro
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        Monto = decimal.Parse(dr["monto"].ToString()),
                        Abonos = decimal.Parse(dr["abonos"].ToString()),
                        FCancel = _fCancel,
                        TipoAfec = dr["tipoAfec"].ToString(),
                        NumeAfec = dr["numeAfec"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Fecha = _fecha,
                        FechaCGS = _fechaCGS
                    };
                    _cobros.Add(_factura);
                }
                return _cobros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}