using Dominio.Administracion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;

namespace Datos.Administracion
{
    public partial class MetodosCuenta
    {
        #region Métodos públicos
        public static int Insertar(admCuenta pCuenta, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("select admCuenta_insertar " +
                                                       " (" + pCuenta.IdBanco + ", " +
                                                         "" + pCuenta.NumeroDeCuenta + "', " +
                                                               "'" + pCuenta.TipoDeCuenta + "');", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return i;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCuenta.NumeroDeCuenta, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return 0;
        }

        public static bool Actualizar(admCuenta pCuenta, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update admCuenta " +
                                                       "set NumeroDeCuenta = '" + pCuenta.NumeroDeCuenta + "', " +
                                                           "TipoDeCuenta = '" + pCuenta.TipoDeCuenta + "' " +
                                                       "where id = " + pCuenta.Id + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCuenta.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from admCuenta " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static admCuenta Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from admBanco " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    admCuenta _cuenta = new admCuenta();
                    MapearCampos(dr, out _cuenta);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _cuenta;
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

        public static List<admCuenta> BuscarPorIdBanco(int pIdBanco, Conexion pConexion)
        {
            List<admCuenta> _cuentas = new List<admCuenta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from admCuenta " +
                "where idBanco = " + pIdBanco + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    admCuenta _cuenta = new admCuenta();
                    MapearCampos(dr, out _cuenta);
                    _cuentas.Add(_cuenta);
                }
                return _cuentas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<admCuenta> ObtenerTodos(Conexion pConexion)
        {
            List<admCuenta> _cuentas = new List<admCuenta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from admCuenta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    admCuenta _cuenta = new admCuenta();
                    MapearCampos(dr, out _cuenta);
                    _cuentas.Add(_cuenta);
                }
                return _cuentas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out admCuenta pEvaluacion)
        {
            pEvaluacion = new admCuenta
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdBanco = int.Parse(pDr["IdBanco"].ToString()),
                NumeroDeCuenta = pDr["NumeroDeCuenta"].ToString(),
                TipoDeCuenta = pDr["TipoDeCuenta"].ToString(),
            };
        }

        private static void MapearCampos(DataRow pDr, out admCuenta pEvaluacion)
        {
            pEvaluacion = new admCuenta
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdBanco = int.Parse(pDr["IdBanco"].ToString()),
                NumeroDeCuenta = pDr["NumeroDeCuenta"].ToString(),
                TipoDeCuenta = pDr["TipoDeCuenta"].ToString(),
            };
        }
        #endregion
    }
}
