using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndiceGlobalHistorico
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndiceGlobalHistorico pIndiceGlobalHistorico, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndiceGlobalHistorico (Periodo, Valor) " +
                                                               "values ('" + pIndiceGlobalHistorico.Periodo + "', " +
                                                               "" + pIndiceGlobalHistorico.Valor.ToString().Replace(',', '.') + ")", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndiceGlobalHistorico.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndiceGlobalHistorico pIndiceGlobalHistorico, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndiceGlobalHistorico " +
                                                       "set Periodo = '" + pIndiceGlobalHistorico.Periodo + "', " +
                                                           "Valor = " + pIndiceGlobalHistorico.Valor.ToString().Replace(',', '.') + " " +
                                                       "where id = " + pIndiceGlobalHistorico.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndiceGlobalHistorico.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndiceGlobalHistorico " +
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

        public static sgcIndiceGlobalHistorico Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndiceGlobalHistorico " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndiceGlobalHistorico _IndiceGlobalHistorico = new sgcIndiceGlobalHistorico();
                    MapearCampos(dr, out _IndiceGlobalHistorico);
                    
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _IndiceGlobalHistorico;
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

        public static sgcIndiceGlobalHistorico BuscarPorPeriodo(string pPeriodo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndiceGlobalHistorico " +
                                                       "where periodo = '" + pPeriodo + "' ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndiceGlobalHistorico _IndiceGlobalHistorico = new sgcIndiceGlobalHistorico();
                    MapearCampos(dr, out _IndiceGlobalHistorico);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _IndiceGlobalHistorico;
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

        public static List<sgcIndiceGlobalHistorico> BuscarPorAno(int pAno, Conexion pConexion)
{
            List<sgcIndiceGlobalHistorico> _almacens = new List<sgcIndiceGlobalHistorico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndiceGlobalHistorico " +
                                                            "where periodo like '%" + pAno + "' ", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndiceGlobalHistorico _IndiceGlobalHistorico = new sgcIndiceGlobalHistorico();
                    MapearCampos(dr, out _IndiceGlobalHistorico);
                    _almacens.Add(_IndiceGlobalHistorico);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcIndiceGlobalHistorico> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndiceGlobalHistorico> _almacens = new List<sgcIndiceGlobalHistorico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndiceGlobalHistorico", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndiceGlobalHistorico _IndiceGlobalHistorico = new sgcIndiceGlobalHistorico();
                    MapearCampos(dr, out _IndiceGlobalHistorico);
                    _almacens.Add(_IndiceGlobalHistorico);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndiceGlobalHistorico pIndiceGlobalHistorico)
        {
            pIndiceGlobalHistorico = new sgcIndiceGlobalHistorico
            {
                Id = int.Parse(pDr["id"].ToString()),
                Periodo = pDr["Periodo"].ToString(),
                Valor = decimal.Parse(pDr["Valor"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndiceGlobalHistorico pIndiceGlobalHistorico)
        {
            pIndiceGlobalHistorico = new sgcIndiceGlobalHistorico
            {
                Id = int.Parse(pDr["id"].ToString()),
                Periodo = pDr["Periodo"].ToString(),
                Valor = decimal.Parse(pDr["Valor"].ToString())
            };
        }
        #endregion
    }
}