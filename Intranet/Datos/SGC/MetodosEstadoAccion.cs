using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosEstadoAccion
    {
        #region Métodos públicos
        public static bool Insertar(sgcEstadoAccion pEstadoAccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcEstadoAccion (codigoEstadoAccion, descripcion, calidad, sha, activa, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pEstadoAccion.CodigoEstadoAccion + "', " +
                                                               "'" + pEstadoAccion.Descripcion + "', " +
                                                               "" + (pEstadoAccion.Calidad ? 1 : 0) + ", " +
                                                               "" + (pEstadoAccion.SHA ? 1 : 0) + ", " +
                                                               "" + (pEstadoAccion.Activa ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pEstadoAccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEstadoAccion.CodigoEstadoAccion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcEstadoAccion pEstadoAccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcEstadoAccion " +
                                                       "set codigoEstadoAccion = '" + pEstadoAccion.CodigoEstadoAccion + "', " +
                                                           "descripcion = '" + pEstadoAccion.Descripcion + "', " +
                                                           "calidad = " + (pEstadoAccion.Calidad ? 1 : 0) + ", " +
                                                           "sha = " + (pEstadoAccion.SHA ? 1 : 0) + ", " +
                                                           "Activa = " + (pEstadoAccion.Activa ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pEstadoAccion.Usuario + "' " +
                                                       "where id = " + pEstadoAccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEstadoAccion.CodigoEstadoAccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcEstadoAccion " +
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

        public static sgcEstadoAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcEstadoAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcEstadoAccion _EstadoAccion = new sgcEstadoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoEstadoAccion = dr["codigoEstadoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        Activa = dr["Activa"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _EstadoAccion;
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

        public static sgcEstadoAccion BuscarPorCodigo(string pCodigoEstadoAccion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcEstadoAccion " +
                                                       "where codigoEstadoAccion = '" + pCodigoEstadoAccion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcEstadoAccion _EstadoAccion = new sgcEstadoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoEstadoAccion = dr["codigoEstadoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        Activa = dr["Activa"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _EstadoAccion;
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

        public static List<sgcEstadoAccion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcEstadoAccion> _almacens = new List<sgcEstadoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcEstadoAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcEstadoAccion _EstadoAccion = new sgcEstadoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoEstadoAccion = dr["codigoEstadoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        Activa = dr["Activa"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_EstadoAccion);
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