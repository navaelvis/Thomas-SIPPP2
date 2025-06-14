using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.SGC
{
    public partial class MetodosProceso
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(sgcProceso pProceso, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcProceso (codigoProceso, descripcion, abreviado, ordenEnSGC, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pProceso.CodigoProceso + "', " +
                                                               "'" + pProceso.Descripcion + "', " +
                                                               "'" + pProceso.Abreviado + "', " +
                                                               "'" + pProceso.OrdenEnSGC + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pProceso.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProceso.CodigoProceso, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcProceso pProceso, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcProceso " +
                                                       "set codigoProceso = '" + pProceso.CodigoProceso + "', " +
                                                           "descripcion = '" + pProceso.Descripcion + "', " +
                                                           "abreviado = '" + pProceso.Abreviado + "', " +
                                                           "OrdenEnSGC = '" + pProceso.OrdenEnSGC + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProceso.Usuario + "' " +
                                                       "where id = " + pProceso.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProceso.CodigoProceso, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcProceso " +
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

        public static sgcProceso Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcProceso " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcProceso _Proceso = new sgcProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoProceso = dr["codigoProceso"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Abreviado = dr["abreviado"].ToString(),
                        OrdenEnSGC = int.Parse(dr["OrdenEnSGC"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proceso;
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

        public static sgcProceso BuscarPorCodigo(string pCodigoProceso, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcProceso " +
                                                       "where codigoProceso = '" + pCodigoProceso + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcProceso _Proceso = new sgcProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoProceso = dr["codigoProceso"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Abreviado = dr["abreviado"].ToString(),
                        OrdenEnSGC = int.Parse(dr["OrdenEnSGC"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proceso;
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

        public static List<sgcProceso> ObtenerTodos()
        {
            List<sgcProceso> _almacens = new List<sgcProceso>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcProceso", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcProceso _Proceso = new sgcProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoProceso = dr["codigoProceso"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Abreviado = dr["abreviado"].ToString(),
                        OrdenEnSGC = int.Parse(dr["OrdenEnSGC"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Proceso);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [Obsolete("Use la verision sin parametro")]
        public static List<sgcProceso> ObtenerTodos(Conexion pConexion)
        {
            List<sgcProceso> _almacens = new List<sgcProceso>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcProceso", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcProceso _Proceso = new sgcProceso
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoProceso = dr["codigoProceso"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Abreviado = dr["abreviado"].ToString(),
                        OrdenEnSGC = int.Parse(dr["OrdenEnSGC"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Proceso);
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