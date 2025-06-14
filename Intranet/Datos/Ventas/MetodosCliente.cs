using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosCliente
    /// </summary>
    public partial class MetodosCliente
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venCliente> BuscarClientesPorRuta(string codiRuta)
        {
            MySqlDataAdapter daClienteRutas = new MySqlDataAdapter("select * from ventoradm001.tcpcarut " +
                "where trim(codiRuta) = '" + codiRuta.PadLeft(2, '0') + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                DataTable dtClienteRutas = new DataTable();
                daClienteRutas.Fill(dtClienteRutas);

                List<string> codisClie = new List<string>();
                foreach (DataRow dr in dtClienteRutas.Rows)
                {
                    codisClie.Add(dr["codiClie"].ToString());
                }

                List<venCliente> clientes = BuscarPorCodisClie(codisClie);

                foreach (DataRow dr in dt.Rows)
                {
                    venCliente cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };
                }

                return clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCliente> BuscarPorCodisClie(List<string> codisClie)
        {
            StringBuilder lista = new StringBuilder();
            foreach (string codi in codisClie)
            {
                if (lista.Length > 0)
                    lista.Append(", " + codi.Trim());
                else
                    lista.Append(codi.Trim());
            }

            MySqlDataAdapter daClienteRuta = new MySqlDataAdapter("select * from ventoradm001.tcpca " +
                "where trim(codiClie) in (" + lista.ToString() + ")", _conexion.ConexionVentor);
            try
            {
                List<venCliente> clientes = new List<venCliente>();

                DataTable dt = new DataTable();
                daClienteRuta.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    venCliente cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };

                    clientes.Add(cliente);
                }

                return clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCliente> BuscarPorRuta(string codiRuta, Conexion pConexion)
        {
            List<venCliente> _clientes = new List<venCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpca", _conexion.ConexionVentor);
            MySqlDataAdapter daClienteRutas = new MySqlDataAdapter("select * from ventoradm001.tcpcarut " +
                "where trim(codiRuta) = '" + codiRuta + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                DataTable dtClienteRutas = new DataTable();
                da.Fill(dt);
                daClienteRutas.Fill(dtClienteRutas);
                foreach (DataRow dr in dt.Rows)
                {
                    venCliente _cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };

                    foreach (DataRow drClienteRutas in dtClienteRutas.Rows)
                    {
                        if (drClienteRutas[0].ToString().Trim() == _cliente.CodigoCliente)
                        {
                            _cliente.Rutas.Add(MetodosRuta.Buscar(codiRuta, _conexion));
                            _clientes.Add(_cliente);
                        }
                    }
                }

                return _clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCliente> ObtenerTodosConDiasCredito(Conexion pConexion)
        {
            List<venCliente> _clientes = new List<venCliente>();
            //MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpca", pConexion.ConexionVentor);
            //MySqlDataAdapter daClienteRutas = new MySqlDataAdapter("select * from ventoradm001.tcpcarut", pConexion.ConexionVentor);
            MySqlDataAdapter da = new MySqlDataAdapter("select tcpca.tipoClie, tcpca.nombClie, tcpca.codiclie, tcpca.codiGcli, tcpca.codiEsta, tcpcarut.codiRuta, tcpcarut.diasCred, tcpca.email1, tcpca.email2 from tcpca inner join (select codiRuta, diascred, codiclie from tcpcarut) as tcpcarut on tcpca.codiclie = tcpcarut.codiclie", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                //DataTable dtClienteRutas = new DataTable();
                da.Fill(dt);
                //daClienteRutas.Fill(dtClienteRutas);
                foreach (DataRow dr in dt.Rows)
                {
                    //int _diasCredito = 0;
                    //foreach (DataRow _linea in dtClienteRutas.Rows)
                    //{
                    //    try
                    //    {
                    //        if (int.Parse(dr["codiRuta"].ToString()) == int.Parse(_linea["codiRuta"].ToString()))
                    //        {
                    //            _diasCredito = int.Parse(_linea["diasCred"].ToString());
                    //            dtClienteRutas.Rows.Remove(_linea);
                    //            break;
                    //        }
                    //    }
                    //    catch
                    //    { }
                    //}

                    venCliente _cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        DiasCred = int.Parse(dr["diasCred"].ToString()),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };
                    _clientes.Add(_cliente);
                }
                return _clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public static List<venCliente> ObtenerTodos()
        {
            List<venCliente> _clientes = new List<venCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpca", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCliente _cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };
                    _clientes.Add(_cliente);
                }
                return _clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCliente> ObtenerTodos(Conexion pConexion)
        {
            List<venCliente> _clientes = new List<venCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tcpca", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCliente _cliente = new venCliente
                    {
                        TipoClie = dr["tipoClie"].ToString(),
                        NombreCliente = dr["nombClie"].ToString(),
                        CodigoCliente = dr["codiClie"].ToString().Trim(),
                        CodigoRuta = dr["codiRuta"].ToString(),
                        CodiGcli = dr["codiGcli"].ToString(),
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        Email1 = dr["email1"].ToString(),
                        Email2 = dr["email2"].ToString()
                    };
                    _clientes.Add(_cliente);
                }
                return _clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}