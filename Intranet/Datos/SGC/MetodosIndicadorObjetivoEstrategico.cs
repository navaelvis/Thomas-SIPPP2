using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndicadorObjetivoEstrategico
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndicadorObjetivoEstrategico pIndicadorObjetivoEstrategico, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndicadorObjetivoEstrategico (IdIndicador, IdObjetivoEstrategico) " +
                                                       "values (" + pIndicadorObjetivoEstrategico.IdIndicador + ", " +
                                                               "" + pIndicadorObjetivoEstrategico.IdObjetivoEstrategico + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndicadorObjetivoEstrategico.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndicadorObjetivoEstrategico pIndicadorObjetivoEstrategico, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndicadorObjetivoEstrategico " +
                                                       "set IdIndicador = " + pIndicadorObjetivoEstrategico.IdIndicador + ", " +
                                                               "IdObjetivoEstrategico = " + pIndicadorObjetivoEstrategico.IdObjetivoEstrategico + " " +
                                                       "where id = " + pIndicadorObjetivoEstrategico.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndicadorObjetivoEstrategico.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicadorObjetivoEstrategico " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicadorObjetivoEstrategico " +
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

        public static sgcIndicadorObjetivoEstrategico Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndicadorObjetivoEstrategico " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndicadorObjetivoEstrategico _IndicadorParametro = new sgcIndicadorObjetivoEstrategico();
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

        public static List<sgcIndicadorObjetivoEstrategico> BuscarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            List<sgcIndicadorObjetivoEstrategico> _parametros = new List<sgcIndicadorObjetivoEstrategico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorObjetivoEstrategico " +
                                                       "where idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndicadorObjetivoEstrategico _IndicadorParametro = new sgcIndicadorObjetivoEstrategico();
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

        public static List<sgcIndicadorObjetivoEstrategico> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndicadorObjetivoEstrategico> _parametros = new List<sgcIndicadorObjetivoEstrategico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorObjetivoEstrategico", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndicadorObjetivoEstrategico _IndicadorParametro = new sgcIndicadorObjetivoEstrategico();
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
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndicadorObjetivoEstrategico pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorObjetivoEstrategico
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                IdObjetivoEstrategico = int.Parse(pDr["IdObjetivoEstrategico"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndicadorObjetivoEstrategico pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorObjetivoEstrategico
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                IdObjetivoEstrategico = int.Parse(pDr["IdObjetivoEstrategico"].ToString())
            };
        }
        #endregion
    }
}