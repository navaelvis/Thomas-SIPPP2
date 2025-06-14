using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosUsuarioProceso
    {
        #region Métodos públicos
        public static bool Insertar(sgcUsuarioProceso pUsuarioProceso, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcUsuarioProceso (userName, idProceso, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pUsuarioProceso.UserName + "', " +
                                                               "" + pUsuarioProceso.IdProceso + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pUsuarioProceso.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pUsuarioProceso.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcUsuarioProceso pUsuarioProceso, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcUsuarioProceso " +
                                                       "set userName = '" + pUsuarioProceso.UserName + "', " +
                                                           "idProceso = " + pUsuarioProceso.IdProceso + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pUsuarioProceso.Usuario + "' " +
                                                       "where id = " + pUsuarioProceso.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pUsuarioProceso.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcUsuarioProceso " +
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

        public static bool BorrarPorUserName(string pUserName, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcUsuarioProceso " +
                                                       "where userName = '" + pUserName + "'", pConexion.ConexionZupla);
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

        public static sgcUsuarioProceso Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcUsuarioProceso " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcUsuarioProceso _UsuarioProceso = new sgcUsuarioProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        UserName = dr["userName"].ToString(),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _UsuarioProceso;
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

        public static List<sgcUsuarioProceso> BuscarPorUserName(string pUserName, Conexion pConexion)
        {
            List<sgcUsuarioProceso> _almacens = new List<sgcUsuarioProceso>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcUsuarioProceso " +
                "where userName = '" + pUserName + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcUsuarioProceso _UsuarioProceso = new sgcUsuarioProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        UserName = dr["userName"].ToString(),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_UsuarioProceso);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcUsuarioProceso> ObtenerTodos(Conexion pConexion)
        {
            List<sgcUsuarioProceso> _almacens = new List<sgcUsuarioProceso>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcUsuarioProceso", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcUsuarioProceso _UsuarioProceso = new sgcUsuarioProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        UserName = dr["userName"].ToString(),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_UsuarioProceso);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}