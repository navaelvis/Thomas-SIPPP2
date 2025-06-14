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
    /// Descripción breve de MetodosFactura
    /// </summary>
    public partial class MetodosFactura
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venFactura> BuscarPorMesSinRuta(int pAno, int pMes, Conexion pConexion)
        {
            //string _temp = pConexion.ConexionVentor.ConnectionString;
            //List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            //pConexion.ConexionVentor.ConnectionString = _temp;
            List<venFactura> _facturas = new List<venFactura>();
            
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "year(fecha) = " + pAno + " and month(fecha) = " + pMes + "", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString().Trim(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        //Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorMes(pAno, pMes, pConexion);
                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), pConexion);
                //_facturas.ForEach(fac => fac.Detalles.AddRange(_facturasDetalles.Where(facDet => facDet.NumeDocu == fac.NumeDocu)));
                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorMes(int pAno, int pMes)
        {
            DateTime fechaDesde = new DateTime(pAno, pMes, 1);
            DateTime fechaHasta = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));

            List<venRuta> _rutas = MetodosRuta.ObtenerTodos();
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa where nula = 0 and ventoradm001.tfachisa.fecha between '" + fechaDesde.ToString("yyyy-MM-dd") + "' and '" + fechaHasta.ToString("yyyy-MM-dd") + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), _conexion);
                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorMesRuta(pAno, pMes, pRuta);

                //foreach (venFactura _factura in _facturas)
                //    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();
              
                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorMesConDetalles(int pAno, int pMes)
        {
            DateTime fechaDesde = new DateTime(pAno, pMes, 1);
            DateTime fechaHasta = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));

            List<venRuta> _rutas = MetodosRuta.ObtenerTodos();
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa where nula = 0 and ventoradm001.tfachisa.fecha between '" + fechaDesde.ToString("yyyy-MM-dd") + "' and '" + fechaHasta.ToString("yyyy-MM-dd") + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), _conexion);

                foreach (venFactura _factura in _facturas)
                    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();

                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorMesRuta(int pAno, int pMes, string pRuta)
        {
            DateTime fechaDesde = new DateTime(pAno, pMes, 1);
            DateTime fechaHasta = new DateTime(pAno, pMes, DateTime.DaysInMonth(pAno, pMes));

            List<venRuta> _rutas = MetodosRuta.ObtenerTodos();
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa where nula = 0 and ventoradm001.tfachisa.fecha between '" + fechaDesde.ToString("yyyy-MM-dd") + "' and '" + fechaHasta.ToString("yyyy-MM-dd") + "' and ventoradm001.tfachisa.codiRuta = '" + pRuta + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), _conexion);
                //List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorMesRuta(pAno, pMes, pRuta);

                //foreach (venFactura _factura in _facturas)
                //    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();

                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorMesRuta(int pAno, int pMes, string pRuta, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "year(ventoradm001.tfachisa.fecha) = " + pAno + " and month(ventoradm001.tfachisa.fecha) = " + pMes + " and ventoradm001.tfachisa.codiRuta = '" + pRuta + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), pConexion);

                foreach (venFactura _factura in _facturas)
                {
                    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();
                }
                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorAno(int pAno, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "year(ventoradm001.tfachisa.fecha) = " + pAno + "", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), pConexion);

                foreach (venFactura _factura in _facturas)
                {
                    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();
                }
                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorAno(int pAno)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(_conexion);
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "year(ventoradm001.tfachisa.fecha) = " + pAno + "", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _facturas.Add(_factura);
                }

                List<venFacturaDetalle> _facturasDetalles = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), _conexion);

                foreach (venFactura _factura in _facturas)
                {
                    _factura.Detalles = _facturasDetalles.Where(det => det.NumeDocu == _factura.NumeDocu).ToList();
                }
                return _facturas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static venFactura BuscarPorNumeDocuRuta(string pNumeDocu, string pRuta, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            venFactura _factura = new venFactura();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "ventoradm001.tfachisa.numedocu = '" + pNumeDocu + "' and ventoradm001.tfachisa.codiRuta = '" + pRuta + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    if (!_rutas.Any(rut => rut.CodigoRuta == dr["codiRuta"].ToString()))
                    {

                    }
                    venFactura _fac = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        //Detalles = _facturasDetalles.Where(det => det.NumeDocu == dr["numeDocu"].ToString()).ToList()
                    };
                    _factura = _fac;
                }
                _factura.Detalles = MetodosFacturaDetalle.BuscarPorNumeDocu(_factura.NumeDocu, pConexion);

                return _factura;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venFactura> BuscarPorNumeGuia(string pNumeGuia, Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa " +
                "where nula = 0 and " +
                      "ventoradm001.tfachisa.numeguia = '" + pNumeGuia + "'", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString().Trim()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        NumeGuia = dr["numeGuia"].ToString(),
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

        public static List<venFactura> ObtenerTodos(Conexion pConexion)
        {
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(pConexion);
            List<venFactura> _facturas = new List<venFactura>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tfachisa", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venFactura _factura = new venFactura
                    {
                        TipoDocu = dr["tipoDocu"].ToString(),
                        NumeDocu = dr["numeDocu"].ToString(),
                        CodiClie = dr["codiClie"].ToString(),
                        NumeFact = dr["numeFact"].ToString(),
                        //CodiRuta = dr["codiRuta"].ToString(),
                        Ruta = _rutas.Where(rut => rut.CodigoRuta == dr["codiRuta"].ToString()).First(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString())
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