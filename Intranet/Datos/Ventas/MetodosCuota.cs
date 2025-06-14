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
    /// Descripción breve de MetodosCuota
    /// </summary>
    public partial class MetodosCuota
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(int ano, int mes, string ruta, string codiProd, int cuotaDeVolumen, int cuotaDeActivacion)
        {
            MySqlCommand comAgregar = new MySqlCommand($"insert into venCuotas (codiRuta, codiProd, mes, cuotaProducto, cuotaActivacion) VALUES ('{ruta}', '{codiProd.Trim()}', '{ano}/{mes}/1', {cuotaDeVolumen}, {cuotaDeActivacion})", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, codiProd, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(int ano, int mes, string ruta, string codiProd, int cuotaDeVolumen, int cuotaDeActivacion)
        {
            MySqlCommand comActualizar = new MySqlCommand($"update venCuotas set cuotaProducto = {cuotaDeVolumen}, cuotaActivacion = {cuotaDeActivacion} where codiProd = '{codiProd}' and codiRuta = '{ruta}' and year(mes) = {ano} and month(mes) = {mes}", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, codiProd, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static venCuota Buscar(string pCodigo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from truta " +
                                                       "where codiruta = '" + pCodigo +"'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venCuota _ruta = new venCuota
                    {
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ruta;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<venCuota> BuscarParaMesRuta(int pAno, int pMes, string ruta)
        {
            List<venCuota> _rutas = new List<venCuota>();
            MySqlDataAdapter da = new MySqlDataAdapter("select codiruta, codiprod, cuotaProducto, cuotaActivacion from vencuotas " +
                                                       "where codiruta = '" + ruta + "' and mes between '" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-01' and " +
                                                                         "'" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-" + DateTime.DaysInMonth(pAno, pMes) + "' group by codiprod", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCuota _ruta = new venCuota
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        CuotaProducto = int.Parse(dr["cuotaProducto"].ToString()),
                        CuotaActivacion = int.Parse(dr["cuotaActivacion"].ToString())
                    };
                    _rutas.Add(_ruta);
                }
                return _rutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCuota> BuscarParaMes(int pAno, int pMes)
        {
            List<venCuota> _rutas = new List<venCuota>();
            MySqlDataAdapter da = new MySqlDataAdapter("select codiRuta, codiprod, sum(cuotaProducto) as volumen, sum(cuotaActivacion) as activacion from vencuotas where mes between '" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-01' and '" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-" + DateTime.DaysInMonth(pAno, pMes)  + "' group by codiruta, codiprod", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCuota _ruta = new venCuota
                    {
                        CodiRuta = dr["codiRuta"].ToString(),
                        CodiProd = dr["codiProd"].ToString(),
                        CuotaProducto = int.Parse(dr["volumen"].ToString()),
                        CuotaActivacion = int.Parse(dr["activacion"].ToString())
                    };
                    _rutas.Add(_ruta);
                }
                return _rutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCuota> BuscarParaMes(int pAno, int pMes, Conexion pConexion)
        {
            List<venCuota> _rutas = new List<venCuota>();
            MySqlDataAdapter da = new MySqlDataAdapter("select codiprod, sum(cuotaProducto) as volumen, sum(cuotaActivacion) as activacion from vencuotas " +
                                                       "where mes between '" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-01' and " +
                                                                         "'" + pAno + "-" + pMes.ToString().PadLeft(2, '0') + "-" + DateTime.DaysInMonth(pAno, pMes) + "' group by codiprod", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCuota _ruta = new venCuota
                    {
                        CodiProd = dr["codiProd"].ToString(),
                        CuotaProducto = int.Parse(dr["volumen"].ToString()),
                        CuotaActivacion = int.Parse(dr["activacion"].ToString())
                    };
                    _rutas.Add(_ruta);
                }
                return _rutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCuota> ObtenerTodos(Conexion pConexion)
        {
            List<venCuota> _rutas = new List<venCuota>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.truta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCuota _ruta = new venCuota
                    {
                    };
                    _rutas.Add(_ruta);
                }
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