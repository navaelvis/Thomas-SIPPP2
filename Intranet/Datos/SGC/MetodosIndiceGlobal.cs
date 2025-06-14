using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndiceGlobal
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndiceGlobal pIndiceGlobal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndiceGlobal (IdIndicador, Peso, FechaDeVigencia) " +
                                                       "values (" + pIndiceGlobal.IdIndicador + ", " +
                                                               "" + (pIndiceGlobal.Peso.HasValue ? pIndiceGlobal.Peso.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "'" + pIndiceGlobal.FechaDeVigencia.ToString("yyyy-MM-dd") + "')", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndiceGlobal.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndiceGlobal pIndiceGlobal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndiceGlobal " +
                                                       "set IdIndicador = " + pIndiceGlobal.IdIndicador + ", " +
                                                               "Peso = " + (pIndiceGlobal.Peso.HasValue ? pIndiceGlobal.Peso.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "FechaDeVigencia = '" + pIndiceGlobal.FechaDeVigencia.ToString("yyyy-MM-dd") + "' " +
                                                       "where id = " + pIndiceGlobal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndiceGlobal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndiceGlobal " +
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

        public static sgcIndiceGlobal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndiceGlobal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndiceGlobal _IndiceGlobal = new sgcIndiceGlobal();
                    MapearCampos(dr, out _IndiceGlobal);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _IndiceGlobal;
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

        public static List<sgcIndiceGlobal> BuscarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            List<sgcIndiceGlobal> _parametros = new List<sgcIndiceGlobal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndiceGlobal " +
                                                       "where idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndiceGlobal _IndiceGlobal = new sgcIndiceGlobal();
                    MapearCampos(dr, out _IndiceGlobal);

                    _parametros.Add(_IndiceGlobal);
                }
                return _parametros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcIndiceGlobal> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndiceGlobal> _parametros = new List<sgcIndiceGlobal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndiceGlobal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndiceGlobal _IndiceGlobal = new sgcIndiceGlobal();
                    MapearCampos(dr, out _IndiceGlobal);
                    
                    _parametros.Add(_IndiceGlobal);
                }
                return _parametros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndiceGlobal pIndiceGlobal) 
        {
            pIndiceGlobal = new sgcIndiceGlobal
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                Peso = pDr["Peso"].ToString() != "" ? decimal.Parse(pDr["Peso"].ToString()) : (decimal?)null,
                FechaDeVigencia = DateTime.Parse(pDr["FechaDeVigencia"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndiceGlobal pIndiceGlobal) 
        {
            pIndiceGlobal = new sgcIndiceGlobal
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                Peso = pDr["Peso"].ToString() != "" ? decimal.Parse(pDr["Peso"].ToString()) : (decimal?)null,
                FechaDeVigencia = DateTime.Parse(pDr["FechaDeVigencia"].ToString())
            };
        }
        #endregion
    }
}