using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Conexion
/// </summary>
public class Conexion
{
    private MySqlConnection _conexionMySqlVentor = new MySqlConnection();
    private MySqlConnection _conexionMySqlZupla = new MySqlConnection();
    private string _cadenaConexion;
    private TipoBaseDatos _tipoBD;

    /// <summary>
    /// Constuctor.
    /// </summary>
    /// <param name="pCadenaConexion">Cadena de conexión especificando los parametros necesarios para conectar la base de dados.</param>
    /// <param name="pTipoBD">Especifica el tipo de base de datos a conectar.</param>
    public Conexion(string pCadenaConexion, TipoBaseDatos pTipoBD)
    {
        _cadenaConexion = pCadenaConexion;
        _tipoBD = pTipoBD;
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            _conexionMySqlVentor.ConnectionString = _cadenaConexion;
            _conexionMySqlZupla.ConnectionString = "Server=intranet;Database=zupla;Uid=ESTACIONES;Pwd=T3mp3ratur3;";
        }
    }

    /// <summary>
    /// Abre la conexión a la base de datos.
    /// </summary>
    public void AbrirConexion()
    {
        privadoAbrirConexion();
    }

    /// <summary>
    /// Cierra la conexión a la base de datos.
    /// </summary>
    public void CerrarConexion()
    {
        privadoCerrarConexion();
    }

    /// <summary>
    /// Devuelve los registros de una tabla especificada.
    /// </summary>
    /// <param name="pNombreTabla">Indica el nombre de la tabla a consultar.</param>
    /// <param name="campos">Indica la lista de campos a consultar, si se indica '*' el resultado devuelve todos los campos de la tabla.</param>
    /// <returns>DataTable</returns>
    public DataTable ObtenerTabla(string pNombreTabla, string[] campos)
    {
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select ", _conexionMySqlVentor);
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

    /// <summary>
    /// Obtiene la lista de productos en VENTOR
    /// </summary>
    /// <returns></returns>
    public DataTable ObtenerProductos()
    {
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select codiProd, descProd, '0' as cuotaProducto, '0' as cuotaActivacion, codisubg from tinva " +
                                                            "where not codiprod in ('DESECH', '0T-123', 'T-16 B')", _conexionMySqlVentor);
            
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
                                                            "where codiprod in ('0107SS', '0127SS', '0147SS', '0167SS', '0227SS', 'Z9CITO', '0Z-127')", _conexionMySqlVentor);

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
            comCuotasActualizacion.Connection = _conexionMySqlVentor;
            
            try
            {
                _conexionMySqlVentor.Open();
                _conexionMySqlVentor.ChangeDatabase("zupla");
                comCuotasActualizacion.CommandText = string.Format("update cuotas " +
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
            }
            catch (Exception ex)
            {
                _conexionMySqlVentor.ChangeDatabase("ventoradm001");
                _conexionMySqlVentor.Close();
                
                throw new Exception("Carga fallida. {" + ex.Message + "}.");
            }
            finally
            {
                
            }

            _conexionMySqlVentor.ChangeDatabase("ventoradm001");
            _conexionMySqlVentor.Close();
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
                                                               "month(mes) = " + pMes, _conexionMySqlZupla);

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            return tbl;
        }
        throw new Exception();
    }

    /// <summary>
    /// Obtiene las rutas configuradas en VENTOR.
    /// </summary>
    /// <returns></returns>
    public DataTable ObtenerRutas()
    {
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select codiruta, codisupe, nombvend from truta", _conexionMySqlVentor);

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            return tbl;
        }
        throw new Exception();
    }

    /// <summary>
    /// Obtiene los subgrupos configurados en VENTOR.
    /// </summary>
    /// <returns></returns>
    public DataTable ObtenerSubGrupos()
    {
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select codisubg, descsubg from tprof", _conexionMySqlVentor);

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            return tbl;
        }
        throw new Exception();
    }

    /// <summary>
    /// Obtiene los supervisores configurados en VENTOR.
    /// </summary>
    /// <returns></returns>
    public DataTable ObtenerSupervisores()
    {
        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select codisupe, nombsupe from tsupa", _conexionMySqlVentor);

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
           "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
           "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case ventoradm001.tfachisb.tipodocu when 'DV' then ventoradm001.tfachisb.cajas * (-1) when 'PE' then 0 else ventoradm001.tfachisb.cajas end) as cajas " +
                 "from ventoradm001.tfachisb where ventoradm001.tfachisb.numedocu <> '000062716' group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + pAno + "' and mes = '" + pMes + "' and codiruta = '" + pCodigoRuta + "') as ventas " +
           "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _conexionMySqlVentor);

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
    public DataTable ObtenerVentasPorRutasPorMes(string[] pCodigosRuta, string pAno, string pMes)
    {
        string rutas = "";
        foreach (string ruta in pCodigosRuta)
        {
            rutas += "'" + ruta + "', ";
        }

        rutas = rutas.Remove(rutas.Length - 2);

        if (_tipoBD == TipoBaseDatos.MySql)
        {
            MySqlDataAdapter da = new MySqlDataAdapter(
           "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
           "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case ventoradm001.tfachisb.tipodocu when 'DV' then ventoradm001.tfachisb.cajas * (-1) when 'PE' then 0 else ventoradm001.tfachisb.cajas end) as cajas " +
                 "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + pAno + "' and mes = '" + pMes + "' and codiruta in (" + rutas + ")) as ventas " +
           "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _conexionMySqlVentor);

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
            "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", _conexionMySqlVentor);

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
           "GROUP BY codiProd", _conexionMySqlVentor);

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
                                                           "nula = 0", _conexionMySqlVentor);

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
            MySqlDataAdapter da = new MySqlDataAdapter("select codiclie, nombclie, codizona from tcpca", _conexionMySqlVentor);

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
            MySqlDataAdapter da = new MySqlDataAdapter("select numepedi, codiclie, fecha from tfacpeda where numepedi = '" + pFactura + "'", _conexionMySqlVentor);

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
            MySqlDataAdapter da = new MySqlDataAdapter("select numeguia, fecha from tguia where numeguia = '" + pNumeroGuia + "'", _conexionMySqlVentor);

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
                                                                    "where numedocu = '" + pFactura + "' and numeguia = '" + pNumeroGuia + "'", _conexionMySqlVentor);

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
            MySqlDataAdapter da = new MySqlDataAdapter("select codiruta, codiprod, cuotaproducto, mid(mes, 6, 2) as mes, mid(mes, 1, 4) as ano from cuotas " +
                                                              "where month(mes) in (" + pTrimestre + ") and " +
                                                                    "year(mes) = '" + pAno + "'", _conexionMySqlZupla);

            DataTable tbl = new DataTable();
            da.Fill(tbl);
            return tbl;
        }
        throw new Exception();
    }

    #region Private methods

    /// <summary>
    /// Abre la conexión a la base de datos.
    /// </summary>
    private void privadoAbrirConexion()
    {
        if (_conexionMySqlVentor.State == ConnectionState.Closed)
            _conexionMySqlVentor.Open();
    }

    /// <summary>
    /// Cierra la conexión a la base de datos.
    /// </summary>
    private void privadoCerrarConexion()
    {
        if (_conexionMySqlVentor.State != ConnectionState.Closed)
            _conexionMySqlVentor.Close();
    }

    #endregion
}