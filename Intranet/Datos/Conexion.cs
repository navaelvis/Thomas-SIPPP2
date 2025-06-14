using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using Dominio.RRHH;
using System.Data.OleDb;
using Transversal.Enums;
using Transversal.App_GlobalResources;

namespace Datos
{
    /// <summary>
    /// Descripción breve de Conexion
    /// </summary>
    public partial class Conexion
    {
        private MySqlConnection _pConexionexionMySqlVentor = new MySqlConnection();
        private MySqlConnection _pConexionexionMySqlZupla = new MySqlConnection();
        private OleDbConnection _pConexionexionSysman = new OleDbConnection();
        private MySqlTransaction _trasaccionZupla;
        private TipoBaseDatos _tipoBD;

        
        #region Constructors
        /// <summary>
        /// Constuctor.
        /// </summary>
        /// <param name="pTipoBD">Especifica el tipo de base de datos a pConexionectar.</param>
        public Conexion(TipoBaseDatos pTipoBD)
        {
            _tipoBD = pTipoBD;
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                _pConexionexionMySqlVentor.ConnectionString = "Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;password=123;Allow Zero DateTime=true;";
                _pConexionexionMySqlZupla.ConnectionString = "Server=172.16.5.135;Database=zupla;Uid=ESTACIONES;password=T3mp3ratur3;";
            }
            else if (_tipoBD == TipoBaseDatos.Access)
            {
                //_pConexionexionSysman.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=B:\\SYSman Base de datos\\SysMan_V7.smn";
                _pConexionexionSysman.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\\\\dc\\sysman$\\SYSman Base de datos\\SysMan_V7.smn";
            }
        }
        #endregion

        #region Campos públicos
        public bool EnTransaccion
        {
            get { return _trasaccionZupla != null ? true : false; }
        }
        public MySqlTransaction TransaccionZupla
        {
            get { return _trasaccionZupla; }
        }
        public MySqlConnection ConexionZupla
        {
            get { return _pConexionexionMySqlZupla; }
        }
        public MySqlConnection ConexionVentor
        {
            get { return _pConexionexionMySqlVentor; }
        }
        #endregion

        #region Métodos públicos
        #region Abrir y cerrar pConexionexión
        /// <summary>
        /// Abre la pConexionexión a la base de datos.
        /// </summary>
        public void AbrirConexion()
        {
            privadoAbrirConexion();
        }

        /// <summary>
        /// Cierra la pConexionexión a la base de datos.
        /// </summary>
        public void CerrarConexion()
        {
            privadoCerrarConexion();
        }
        #endregion
        #region Transaccion
        public bool IniciarTransaccionZupla()
        {
            if (_pConexionexionMySqlZupla.State != ConnectionState.Open)
                _pConexionexionMySqlZupla.Open();
            _trasaccionZupla = _pConexionexionMySqlZupla.BeginTransaction();
            return true;
        }

        public void CerrarTrasaccionZupla()
        {
            _trasaccionZupla.Commit();
            _trasaccionZupla.Connection.Close();
        }

        public void CancelarTransaccionZupla()
        {
            _trasaccionZupla.Rollback();
        }
        #endregion
        #region General
        /// <summary>
        /// Devuelve los registros de una tabla especificada.
        /// </summary>
        /// <param name="pNombreTabla">Indica el nombre de la tabla a pConexionsultar.</param>
        /// <param name="campos">Indica la lista de campos a pConexionsultar, si se indica '*' el resultado devuelve todos los campos de la tabla.</param>
        /// <returns>DataTable</returns>
        public DataTable ObtenerTabla(string pNombreTabla, string[] campos)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select ", _pConexionexionMySqlVentor);
                if (campos.Count() == 1 && campos[0] == "*")
                {
                    da.SelectCommand.CommandText = "select * from " + pNombreTabla;
                }
                else
                {
                    foreach (string campo in campos)
                    {
                        da.SelectCommand.CommandText += campo + ", ";
                    }
                    da.SelectCommand.CommandText = da.SelectCommand.CommandText.Remove(da.SelectCommand.CommandText.Length - 2);
                    da.SelectCommand.CommandText += " from " + pNombreTabla;
                }

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }
        #endregion
        #region Ventas
        /// <summary>
        /// Obtiene la lista de productos en VENTOR
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerProductos()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codiProd, descProd, '0' as cuotaProducto, '0' as cuotaActivacion, codisubg, codiquak from tinva " +
                                                                "where not codiprod in ('DESECH', '0T-123', 'T-16 B')", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene la lista de productos en VENTOR
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerProductosParaReporteTrimestral()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codiprod, descprod from tinva " +
                                                                "where codiprod in ('0107SS', '0127SS', '0147SS', '0167SS', '0227SS', 'Z9CITO', '0Z-127')", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Actualiza las cuotas.
        /// </summary>
        /// <param name="pSQLCommandText"></param>
        public void CargarCuotas(string pCuotaVolumen, string pCuotaActivacion, string pCodigoProducto, string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlCommand comCuotasActualizacion = new MySqlCommand();
                comCuotasActualizacion.Connection = _pConexionexionMySqlZupla;

                try
                {
                    _pConexionexionMySqlZupla.Open();
                    _pConexionexionMySqlZupla.ChangeDatabase("zupla");
                    comCuotasActualizacion.CommandText = string.Format("update venCuotas " +
                                                "set cuotaProducto = {0}, " +
                                                    "cuotaActivacion = {1} " +
                                                "where codiProd = '{2}' and codiRuta = '{3}' and year(mes) = {4} and month(mes) = {5}",
                                                pCuotaVolumen,
                                                pCuotaActivacion,
                                                pCodigoProducto,
                                                pCodigoRuta,
                                                pAno,
                                                pMes);
                    int res = comCuotasActualizacion.ExecuteNonQuery();
                    if (res == 0)
                    {
                        comCuotasActualizacion.CommandText = string.Format("insert into venCuotas (codiRuta, codiProd, mes, cuotaProducto, cuotaActivacion) VALUES ('{0}', '{1}', '{2}', {3}, {4})",
                                                 pCodigoRuta,
                                                 pCodigoProducto,
                                                 pAno + "-" + pMes + "-" + DateTime.Today.Day.ToString(),
                                                 pCuotaVolumen,
                                                 pCuotaActivacion);
                        res = comCuotasActualizacion.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    _pConexionexionMySqlZupla.ChangeDatabase("ventoradm001");
                    _pConexionexionMySqlZupla.Close();

                    throw new Exception("Carga fallida. {" + ex.Message + "}.");
                }
                finally
                {

                }

                //_pConexionexionMySqlZupla.ChangeDatabase("ventoradm001");
                _pConexionexionMySqlZupla.Close();
            }
        }

        /// <summary>
        /// Obtiene las cuotas establecidas.
        /// </summary>
        /// <param name="pCodigoRuta"></param>
        /// <param name="pAno"></param>
        /// <param name="pMes"></param>
        /// <returns></returns>
        public DataTable ObtenerCuotasPorRutaPorMes(string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select * from venCuotas " +
                                                             "where codiRuta = '" + pCodigoRuta + "' and " +
                                                                   "year(mes) = " + pAno + " and " +
                                                                   "month(mes) = " + pMes, _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las rutas pConexionfiguradas en VENTOR.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerRutas()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codiruta, codisupe, nombvend from truta", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los subgrupos pConexionfigurados en VENTOR.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerSubGrupos()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codisubg, descsubg from tprof", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los supervisores pConexionfigurados en VENTOR.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerSupervisores()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codisupe, nombsupe from tsupa", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las ventas para una ruta y mes especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerVentasPorRutaPorMes(string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               //"select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
               //"from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case ventoradm001.tfachisb.tipodocu when 'DV' then ventoradm001.tfachisb.cajas * (-1) when 'PE' then 0 else ventoradm001.tfachisb.cajas end) as cajas " +
               //      "from ventoradm001.tfachisb where ventoradm001.tfachisb.numedocu <> '000062716' group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + pAno + "' and mes = '" + pMes + "' and codiruta = '" + pCodigoRuta + "') as ventas " +
               //"inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
               "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case ventoradm001.tfachisb.tipodocu when 'DV' then ventoradm001.tfachisb.cajas * (-1) when 'PE' then 0 else ventoradm001.tfachisb.cajas end) as cajas " +
                     "from ventoradm001.tfachisb where ventoradm001.tfachisb.numedocu not in " +
                        "('000054464', '000062716', '000016587', '000016588', '000016597') " +
                     "group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + pAno + "' and mes = '" + pMes + "' and codiruta = '" + pCodigoRuta + "') as ventas " +
               "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        public DataTable ObtenerVentasPorRutaPorMesSinDV(string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
               "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case ventoradm001.tfachisb.tipodocu when 'DV' then ventoradm001.tfachisb.cajas * (0) when 'PE' then 0 else ventoradm001.tfachisb.cajas end) as cajas " +
                     "from ventoradm001.tfachisb where ventoradm001.tfachisb.numedocu <> '000062716' " +
                     "group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + pAno + "' and mes = '" + pMes + "' and codiruta = '" + pCodigoRuta + "') as ventas " +
               "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las ventas por productos para el trimestre especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerVentasPorProductosPorTrimestre(string trimestre, string pAno)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
                "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case when ventoradm001.tfachisb.tipodocu = 'DV' then ventoradm001.tfachisb.cajas * (-1) else ventoradm001.tfachisb.cajas end) as cajas " +
                      "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano in (" + pAno + ") and mes in (" + trimestre + ")) as ventas " +
                "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        public DataTable ObtenerVentasPorProductosPorTrimestreSinDV(string trimestre, string pAno)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
                "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case when ventoradm001.tfachisb.tipodocu = 'DV' then ventoradm001.tfachisb.cajas * (0) else ventoradm001.tfachisb.cajas end) as cajas " +
                      "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano in (" + pAno + ") and mes in (" + trimestre + ")) as ventas " +
                "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las ventas por productos para el mes especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerVentasPorProductosPorMes(string mes, string pAno)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
                "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case when ventoradm001.tfachisb.tipodocu = 'DV' then ventoradm001.tfachisb.cajas * (-1) else ventoradm001.tfachisb.cajas end) as cajas " +
                      "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano in (" + pAno + ") and mes in (" + mes + ")) as ventas " +
                "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        public DataTable ObtenerVentasPorProductosPorMesSinDV(string mes, string pAno)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
                "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case when ventoradm001.tfachisb.tipodocu = 'DV' then ventoradm001.tfachisb.cajas * (0) else ventoradm001.tfachisb.cajas end) as cajas " +
                      "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano in (" + pAno + ") and mes in (" + mes + ")) as ventas " +
                "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene la activación para una ruta y mes especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerActivacionPorRutaPorMes(string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (-1) ELSE 1 END) AS Valor FROM tfachisb " +
                                                      "WHERE YEAR(fecha) = '" + pAno + "' AND " +
                                                            "MONTH(fecha) = '" + pMes + "' AND " +
                                                            "codiRuta = '" + pCodigoRuta + "' " +
                                                      "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
               "GROUP BY codiProd", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        public DataTable ObtenerActivacionPorRutaPorMesSinDV(string pCodigoRuta, string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (0) ELSE 1 END) AS Valor FROM tfachisb " +
                                                      "WHERE YEAR(fecha) = '" + pAno + "' AND " +
                                                            "MONTH(fecha) = '" + pMes + "' AND " +
                                                            "codiRuta = '" + pCodigoRuta + "' " +
                                                      "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
               "GROUP BY codiProd", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene la activación para una ruta y mes especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerActivacionPorMes(string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (-1) ELSE 1 END) AS Valor FROM tfachisb " +
                                                      "WHERE YEAR(fecha) = '" + pAno + "' AND " +
                                                            "MONTH(fecha) = '" + pMes + "' " +
                                                      "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
               "GROUP BY codiProd", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        public DataTable ObtenerActivacionPorMesSinDV(string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
               "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (0) ELSE 1 END) AS Valor FROM tfachisb " +
                                                      "WHERE YEAR(fecha) = '" + pAno + "' AND " +
                                                            "MONTH(fecha) = '" + pMes + "' " +
                                                      "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
               "GROUP BY codiProd", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las facturas para el mes especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerFacturaParaMes(string pAno, string pMes)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select numedocu, fecha, numeguia, numepedi, codiruta from tfachisa " +
                                                               "where year(fecha) = " + pAno + " and " +
                                                               "month(fecha) = " + pMes + " and " +
                                                               "tipodocu = 'FA' and " +
                                                               "nula = 0", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los clientes existentes en VENTOR.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerClientesDeVentor()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codiclie, nombclie, codizona from tcpca", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los pedidos para la factura especificada.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerPedidosParaFactura(string pFactura)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select numepedi, codiclie, fecha from tfacpeda where numepedi = '" + pFactura + "'", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene la guia para numero de guia especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerGuia(string pNumeroGuia)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select numeguia, fecha from tguia where numeguia = '" + pNumeroGuia + "'", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene la fecha de garantia de servicio para la factura y guia especificadas.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerGSParaFacturaGuia(string pFactura, string pNumeroGuia)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select numedocu, numeguia, case when day(fechacgs) > 0 then fechacgs end as fechacgs from tcpcc " +
                                                                        "where numedocu = '" + pFactura + "' and numeguia = '" + pNumeroGuia + "'", _pConexionexionMySqlVentor);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene las cuotas para el trimestre especificado.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerCuotasParaTriemestre(string pTrimestre, string pAno)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select codiruta, codiprod, cuotaproducto, mid(mes, 6, 2) as mes, mid(mes, 1, 4) as ano from venCuotas " +
                                                                  "where month(mes) in (" + pTrimestre + ") and " +
                                                                        "year(mes) = '" + pAno + "'", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }
        #endregion
        #region RRHH
        /// <summary>
        /// Obtiene los trabajadores cargados.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerTrabajadores()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhTrabajador order by nombre", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los trabajadores cargados.
        /// </summary>
        /// <returns></returns>
        public List<rrhhTrabajador> ObtenerListaTrabajadores()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                //MySqlDataAdapter da = new MySqlDataAdapter("select id, codigo, nombre, cedula, departamento, cargo, clase, fechaIngreso, idIbix, idHandPunch from trabajador", _pConexionexionMySqlZupla);

                ///DataTable tbl = new DataTable();
                //da.Fill(tbl);
                List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();

                MySqlCommand com = new MySqlCommand("select id, codigo, nombre, cedula, departamento, cargo, clase, fechaIngreso, idIbix, idHandPunch from rrhhTrabajador", _pConexionexionMySqlZupla);
                _pConexionexionMySqlZupla.Open();
                MySqlDataReader dr = com.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr[0].ToString()),
                        Codigo = dr[1].ToString(),
                        Nombre = dr[2].ToString(),
                        Cedula = dr[3].ToString(),
                        Departamento = dr[4].ToString(),
                        Cargo = dr[5].ToString(),
                        Clase = dr[6].ToString(),
                        FechaIngreso = DateTime.Parse(dr[7].ToString()),
                        IdIbix = Int64.Parse(dr[8].ToString()),
                        IdHandPunch = Int64.Parse(dr[9].ToString())
                    };
                    _trabajadores.Add(trabajador);
                }
                if (!dr.IsClosed)
                {
                    dr.Close();
                    _pConexionexionMySqlZupla.Close();
                }
                return _trabajadores;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los chequeos para la fecha especificada.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerChequeosPorFechaDesdeHasta(DateTime pDesde, DateTime pHasta)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoTrabajador, fechaRegistro, horaRegistro, cedula " +
                                                           "from rrhhChequeo " +
                                                           "where fechaRegistro BETWEEN '" + pDesde.Year + "-" + pDesde.Month + "-" + pDesde.Day + "' " +
                                                                               "AND '" + pHasta.Year + "-" + pHasta.Month + "-" + pHasta.Day + "' " +
                                                           "order by codigoTrabajador, fechaRegistro, horaRegistro", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene los departamentos que aparecen en la tabla de trabajadores.
        /// </summary>
        /// <returns></returns>
        public DataTable ObtenerDepartamentos()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select departamento from rrhhTrabajador group by departamento", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene el departamento para el trabajador especificado.
        /// </summary>
        /// <returns></returns>
        public string ObtenerDepartamentoParaTrabajador(string cedula)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select departamento from rrhhTrabajador " +
                                                           "where cedula = '" + cedula + "'" +
                                                           "group by departamento ", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);
                return tbl.Rows.Count > 0 ? tbl.Rows[0][0].ToString() : null;
            }
            throw new Exception();
        }

        /// <summary>
        /// Obtiene el trabajador especificado por la cédula.
        /// </summary>
        /// <returns></returns>
        public rrhhTrabajador ObtenerTrabajador(string cedula)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlDataAdapter da = new MySqlDataAdapter("select id, codigo, cedula, departamento, cargo, clase, fechaIngreso, idIbix, idHandPunch, nombre, activo from rrhhTrabajador " +
                                                           "where id = '" + cedula + "'", _pConexionexionMySqlZupla);

                DataTable tbl = new DataTable();
                da.Fill(tbl);

                rrhhTrabajador trabajador = new rrhhTrabajador();
                if (tbl.Rows.Count > 0)
                {
                    trabajador.id = int.Parse(tbl.Rows[0][0].ToString());
                    trabajador.Codigo = tbl.Rows[0][1].ToString();
                    trabajador.Nombre = tbl.Rows[0][9].ToString();
                    trabajador.Cedula = tbl.Rows[0][2].ToString();
                    trabajador.Departamento = tbl.Rows[0][3].ToString();
                    trabajador.Cargo = tbl.Rows[0][4].ToString();
                    trabajador.Clase = tbl.Rows[0][5].ToString();
                    trabajador.FechaIngreso = DateTime.Parse(tbl.Rows[0][6].ToString());
                    trabajador.IdIbix = tbl.Rows[0][7].ToString() != "" ? Int32.Parse(tbl.Rows[0][7].ToString()) : (long?)null;
                    trabajador.IdHandPunch = tbl.Rows[0][8].ToString() != "" ? Int32.Parse(tbl.Rows[0][8].ToString()) : (long?)null;
                    trabajador.Activo = bool.Parse(tbl.Rows[0][10].ToString());
                };

                return trabajador;
            }
            throw new Exception();
        }

        /// <summary>
        /// Vacía la tabla de trabajadores.
        /// </summary>
        /// <returns></returns>
        public int VaciarTrabajadores()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlCommand com = new MySqlCommand("delete from rrhhTrabajador", _pConexionexionMySqlZupla);
                int i = 0;
                try
                {
                    _pConexionexionMySqlZupla.Open();
                    com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception(Recursos.ErrorVaciandoTrabajadores + " - " + ex.Message);
                }
                finally
                {
                    if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                        _pConexionexionMySqlZupla.Close();
                }
                return i;
            }
            throw new Exception();
        }

        /// <summary>
        /// Inserta un trabajador.
        /// </summary>
        /// <returns></returns>
        public int InsertarTrabajador(string pCodigo, string pNombre, string pCedula, string pDepartamento, string pCargo, string pClase, string pFechaIngreso, int? pIdIbix, int? pIdHandPunch)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlCommand com = new MySqlCommand(string.Format("insert into rrhhTrabajador (codigo, cedula, departamento, cargo, clase, fechaIngreso, idIbix, idHandPunch, nombre) " +
                                                                  "values ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {6}, {7}, '{8}')", pCodigo, pCedula, pDepartamento, pCargo, pClase, pFechaIngreso, pIdIbix.HasValue ? pIdIbix.ToString() : "null", pIdHandPunch.HasValue ? pIdHandPunch.ToString() : "null", pNombre)
                                                    , _pConexionexionMySqlZupla);
                int i = 0;
                try
                {
                    _pConexionexionMySqlZupla.Open();
                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception(Recursos.ErrorInsertandoTrabajador + " - " + ex.Message);
                }
                finally
                {
                    if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                        _pConexionexionMySqlZupla.Close();
                }
                return i;
            }
            throw new Exception();
        }

        /// <summary>
        /// Actualiza un trabajador.
        /// </summary>
        /// <returns></returns>
        public int ActualizarTrabajador(rrhhTrabajador pTrabajador)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlCommand com = new MySqlCommand(string.Format("update rrhhTrabajador set codigo = '{0}', cedula = '{1}', cargo = '{2}', clase = '{3}', idIbix = {4}, idHandPunch = {5}, nombre = '{6}' " +
                                                                  "where id = {7}", pTrabajador.Codigo,
                                                                                          pTrabajador.Cedula,
                                                                                          pTrabajador.Cargo,
                                                                                          pTrabajador.Clase,
                                                                                          pTrabajador.IdIbix.HasValue ? pTrabajador.IdIbix.ToString() : "null",
                                                                                          pTrabajador.IdHandPunch.HasValue ? pTrabajador.IdHandPunch.ToString() : "null",
                                                                                          pTrabajador.Nombre,
                                                                                          pTrabajador.id)
                                                    , _pConexionexionMySqlZupla);
                int i = 0;
                try
                {
                    _pConexionexionMySqlZupla.Open();
                    i = com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception(Recursos.ErrorInsertandoTrabajador + " - " + ex.Message);
                }
                finally
                {
                    if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                        _pConexionexionMySqlZupla.Close();
                }
                return i;
            }
            throw new Exception();
        }

        /// <summary>
        /// Insertar chequeos.
        /// </summary>
        public void InsertarChequeos(List<rrhhChequeo> pChequeos)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                _pConexionexionMySqlZupla.Open();
                MySqlTransaction transaction = _pConexionexionMySqlZupla.BeginTransaction();
                foreach (var chequeo in pChequeos)
                {
                    MySqlCommand com = new MySqlCommand("", _pConexionexionMySqlZupla, transaction);
                    com.CommandText = string.Format("insert into rrhhChequeo (cedula, fechaRegistro, horaRegistro, codigoTrabajador) " +
                                                                     "values ('{0}', '{1}', '{2}', '{3}')", chequeo.Cedula, chequeo.Fecha, chequeo.Hora, chequeo.CodigoTrabajador);
                    try
                    {
                        com.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        if (!ex.Message.Contains("Duplicate entry"))
                        {
                            transaction.Rollback();
                            if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                                _pConexionexionMySqlZupla.Close();
                            throw new Exception(string.Format(Recursos.ErrorInsertandoTrabajador, chequeo.Cedula, chequeo.CodigoTrabajador) + " - " + ex.Message);
                        }
                    }
                }
                transaction.Commit();
                if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                    _pConexionexionMySqlZupla.Close();
            }
        }

        /// <summary>
        /// Insertar departamentos.
        /// </summary>
        public void InsertarDepartamentos(List<rrhhDepartamento> pDepartamentos)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                _pConexionexionMySqlZupla.Open();
                MySqlTransaction transaction = _pConexionexionMySqlZupla.BeginTransaction();
                foreach (var departamento in pDepartamentos)
                {
                    MySqlCommand com = new MySqlCommand("", _pConexionexionMySqlZupla, transaction);
                    com.CommandText = string.Format("insert into rrhhDepartamento (departamento) " +
                                                                     "values ('{0}')", departamento.Nombre);
                    try
                    {
                        com.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        if (!ex.Message.Contains("Duplicate entry"))
                        {
                            transaction.Rollback();
                            if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                                _pConexionexionMySqlZupla.Close();
                            throw new Exception(string.Format(Recursos.ErrorInsertandoDepartamento, departamento.Nombre) + " - " + ex.Message);
                        }
                    }
                }
                transaction.Commit();
                if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                    _pConexionexionMySqlZupla.Close();
            }
        }

        /// <summary>
        /// Insertar departamento.
        /// </summary>
        public void InsertarDepartamento(rrhhDepartamento pDepartamento)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                _pConexionexionMySqlZupla.Open();
                MySqlTransaction transaction = _pConexionexionMySqlZupla.BeginTransaction();
                MySqlCommand com = new MySqlCommand("", _pConexionexionMySqlZupla, transaction);
                com.CommandText = string.Format("insert into rrhhDepartamento (nombre) " +
                                                                 "values ('{0}')", pDepartamento.Nombre);
                try
                {
                    com.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("Duplicate entry"))
                    {
                        transaction.Rollback();
                        if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                            _pConexionexionMySqlZupla.Close();
                        throw new Exception(string.Format(Recursos.ErrorInsertandoTrabajador, pDepartamento.Nombre) + " - " + ex.Message);
                    }
                }
                transaction.Commit();
                if (_pConexionexionMySqlZupla.State != ConnectionState.Closed)
                    _pConexionexionMySqlZupla.Close();
            }
        }

        /// <summary>
        /// Obtiene los departamentos.
        /// </summary>
        /// <returns></returns>
        public List<rrhhDepartamento> ObtenerListaDepartamentos()
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                List<rrhhDepartamento> _departamento = new List<rrhhDepartamento>();

                MySqlCommand com = new MySqlCommand("select id, nombre from rrhhDepartamento", _pConexionexionMySqlZupla);
                _pConexionexionMySqlZupla.Open();
                MySqlDataReader dr = com.ExecuteReader();
                while (dr.Read())
                {
                    rrhhDepartamento departamento = new rrhhDepartamento
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr[1].ToString()
                    };
                    _departamento.Add(departamento);
                }
                if (!dr.IsClosed)
                {
                    dr.Close();
                    _pConexionexionMySqlZupla.Close();
                }
                return _departamento;
            }
            throw new Exception();
        }

        /// <summary>
        /// Elimina el departamento especificado pConexion el id.
        /// </summary>
        /// <param name="pId"></param>
        public void EliminarDepartamento(int pId)
        {
            if (_tipoBD == TipoBaseDatos.MySql)
            {
                MySqlCommand com = new MySqlCommand("delete from rrhhDepartamento " +
                                                    "where id = " + pId, _pConexionexionMySqlZupla);
                _pConexionexionMySqlZupla.Open();
                int i = com.ExecuteNonQuery();

                return;
            }
            throw new Exception();
        }
        #endregion
        #region Sysman
        public DataTable ObtenerMaterialesDesdeSysman()
        {
            DataTable dt = new DataTable { };
            OleDbDataAdapter da = new OleDbDataAdapter("select * from materiales", _pConexionexionSysman);

            da.Fill(dt);

            return dt;
        }
        #endregion
        #endregion

        #region Métodos privados
        /// <summary>
        /// Abre la pConexionexión a la base de datos.
        /// </summary>
        private void privadoAbrirConexion()
        {
            if (_pConexionexionMySqlVentor.State == ConnectionState.Closed)
                _pConexionexionMySqlVentor.Open();
        }

        /// <summary>
        /// Cierra la pConexionexión a la base de datos.
        /// </summary>
        private void privadoCerrarConexion()
        {
            if (_pConexionexionMySqlVentor.State != ConnectionState.Closed)
                _pConexionexionMySqlVentor.Close();
        }

        /// <summary>
        /// Obiene una transacción para la pConexionexión a la base de datos Zupla.
        /// </summary>
        /// <returns></returns>
        private MySqlTransaction ObtenerTransaccionZupla()
        {
            return _pConexionexionMySqlZupla.BeginTransaction();
        }

        /// <summary>
        /// Obiene una transacción para la pConexionexión a la base de datos Ventor.
        /// </summary>
        /// <returns></returns>
        private MySqlTransaction ObtenerTransaccionVentor()
        {
            return _pConexionexionMySqlVentor.BeginTransaction();
        }
        #endregion
    }
}