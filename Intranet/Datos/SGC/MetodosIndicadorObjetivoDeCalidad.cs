using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndicadorObjetivoDeCalidad
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndicadorObjetivoDeCalidad pIndicadorObjetivoDeCalidad, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndicadorObjetivoDeCalidad (IdIndicador, IdObjetivoDeCalidad) " +
                                                       "values (" + pIndicadorObjetivoDeCalidad.IdIndicador + ", " +
                                                               "" + pIndicadorObjetivoDeCalidad.IdObjetivoDeCalidad + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndicadorObjetivoDeCalidad.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndicadorObjetivoDeCalidad pIndicadorObjetivoDeCalidad, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndicadorObjetivoDeCalidad " +
                                                       "set IdIndicador = " + pIndicadorObjetivoDeCalidad.IdIndicador + ", " +
                                                               "IdObjetivoDeCalidad = " + pIndicadorObjetivoDeCalidad.IdObjetivoDeCalidad + " " +
                                                       "where id = " + pIndicadorObjetivoDeCalidad.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndicadorObjetivoDeCalidad.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicadorObjetivoDeCalidad " +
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

        public static bool BorrarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicadorObjetivoDeCalidad " +
                                                       "where id > 0 and idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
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

        public static sgcIndicadorObjetivoDeCalidad Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndicadorObjetivoDeCalidad " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndicadorObjetivoDeCalidad _IndicadorParametro = new sgcIndicadorObjetivoDeCalidad();
                    MapearCampos(dr, out _IndicadorParametro);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _IndicadorParametro;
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

        public static List<sgcIndicadorObjetivoDeCalidad> BuscarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            List<sgcIndicadorObjetivoDeCalidad> _parametros = new List<sgcIndicadorObjetivoDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorObjetivoDeCalidad " +
                                                       "where idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndicadorObjetivoDeCalidad _IndicadorParametro = new sgcIndicadorObjetivoDeCalidad();
                    MapearCampos(dr, out _IndicadorParametro);

                    _parametros.Add(_IndicadorParametro);
                }
                return _parametros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcIndicadorObjetivoDeCalidad> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndicadorObjetivoDeCalidad> _parametros = new List<sgcIndicadorObjetivoDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorObjetivoDeCalidad", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndicadorObjetivoDeCalidad _IndicadorParametro = new sgcIndicadorObjetivoDeCalidad();
                    MapearCampos(dr, out _IndicadorParametro);
                    
                    _parametros.Add(_IndicadorParametro);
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
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndicadorObjetivoDeCalidad pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorObjetivoDeCalidad
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                IdObjetivoDeCalidad = int.Parse(pDr["IdObjetivoDeCalidad"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndicadorObjetivoDeCalidad pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorObjetivoDeCalidad
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                IdObjetivoDeCalidad = int.Parse(pDr["IdObjetivoDeCalidad"].ToString())
            };
        }
        #endregion
    }
}