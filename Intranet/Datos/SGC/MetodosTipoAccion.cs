using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosTipoAccion
    {
        #region Métodos públicos
        public static bool Insertar(sgcTipoAccion pTipoAccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcTipoAccion (codigoTipoAccion, descripcion, activo, calidad, sha, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pTipoAccion.CodigoTipoAccion + "', " +
                                                               "'" + pTipoAccion.Descripcion + "', " +
                                                               "" + (pTipoAccion.Activo ? 1 : 0) + ", " +
                                                               "" + (pTipoAccion.Calidad ? 1 : 0) + ", " +
                                                               "" + (pTipoAccion.SHA ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTipoAccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoAccion.CodigoTipoAccion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcTipoAccion pTipoAccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcTipoAccion " +
                                                       "set codigoTipoAccion = '" + pTipoAccion.CodigoTipoAccion + "', " +
                                                           "descripcion = '" + pTipoAccion.Descripcion + "', " +
                                                           "activo = " + (pTipoAccion.Activo ? 1 : 0) + ", " +
                                                           "calidad = " + (pTipoAccion.Calidad ? 1 : 0) + ", " +
                                                           "sha = " + (pTipoAccion.SHA ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTipoAccion.Usuario + "' " +
                                                       "where id = " + pTipoAccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoAccion.CodigoTipoAccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcTipoAccion " +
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

        public static sgcTipoAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcTipoAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcTipoAccion _TipoAccion = new sgcTipoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoAccion = dr["codigoTipoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        Calidad = dr["calidad"].ToString() == "True" ? true : false,
                        SHA = dr["sha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoAccion;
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

        public static sgcTipoAccion BuscarPorCodigo(string pCodigoTipoAccion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcTipoAccion " +
                                                       "where codigoTipoAccion = '" + pCodigoTipoAccion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcTipoAccion _TipoAccion = new sgcTipoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoAccion = dr["codigoTipoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        Calidad = dr["calidad"].ToString() == "True" ? true : false,
                        SHA = dr["sha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoAccion;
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

        public static List<sgcTipoAccion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcTipoAccion> _almacens = new List<sgcTipoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcTipoAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcTipoAccion _TipoAccion = new sgcTipoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoAccion = dr["codigoTipoAccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        Calidad = dr["calidad"].ToString() == "True" ? true : false,
                        SHA = dr["sha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_TipoAccion);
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