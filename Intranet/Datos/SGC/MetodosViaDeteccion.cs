using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosViaDeteccion
    {
        #region Métodos públicos
        public static bool Insertar(sgcViaDeteccion pViaDeteccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcViaDeteccion (codigoViaDeteccion, descripcion, activa, aplicaAcciones, aplicaMejoras, aplicaPNC, calidad, sha, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pViaDeteccion.CodigoViaDeteccion + "', " +
                                                               "'" + pViaDeteccion.Descripcion + "', " +
                                                               "" + (pViaDeteccion.Activa ? 1 : 0) + ", " +
                                                               "" + (pViaDeteccion.AplicaAcciones ? 1 : 0) + ", " +
                                                               "" + (pViaDeteccion.AplicaMejoras ? 1 : 0) + ", " +
                                                               "" + (pViaDeteccion.AplicaPNC ? 1 : 0) + ", " +
                                                               "" + (pViaDeteccion.Calidad ? 1 : 0) + ", " +
                                                               "" + (pViaDeteccion.SHA ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pViaDeteccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pViaDeteccion.CodigoViaDeteccion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcViaDeteccion pViaDeteccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcViaDeteccion " +
                                                       "set codigoViaDeteccion = '" + pViaDeteccion.CodigoViaDeteccion + "', " +
                                                           "descripcion = '" + pViaDeteccion.Descripcion + "', " +
                                                           "activa = " + (pViaDeteccion.Activa ? 1 : 0) + ", " +
                                                           "aplicaAcciones = " + (pViaDeteccion.AplicaAcciones ? 1 : 0) + ", " +
                                                           "aplicaMejoras = " + (pViaDeteccion.AplicaMejoras ? 1 : 0) + ", " +
                                                           "aplicaPNC = " + (pViaDeteccion.AplicaPNC ? 1 : 0) + ", " +
                                                           "Calidad = " + (pViaDeteccion.Calidad ? 1 : 0) + ", " +
                                                           "SHA = " + (pViaDeteccion.SHA ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pViaDeteccion.Usuario + "' " +
                                                       "where id = " + pViaDeteccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pViaDeteccion.CodigoViaDeteccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcViaDeteccion " +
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

        public static sgcViaDeteccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcViaDeteccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcViaDeteccion _ViaDeteccion = new sgcViaDeteccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoViaDeteccion = dr["codigoViaDeteccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        AplicaAcciones = dr["aplicaAcciones"].ToString() == "True" ? true : false,
                        AplicaMejoras = dr["aplicaMejoras"].ToString() == "True" ? true : false,
                        AplicaPNC = dr["aplicaPNC"].ToString() == "True" ? true : false,
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ViaDeteccion;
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

        public static sgcViaDeteccion BuscarPorCodigo(string pCodigoViaDeteccion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcViaDeteccion " +
                                                       "where codigoViaDeteccion = '" + pCodigoViaDeteccion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcViaDeteccion _ViaDeteccion = new sgcViaDeteccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoViaDeteccion = dr["codigoViaDeteccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        AplicaAcciones = dr["aplicaAcciones"].ToString() == "True" ? true : false,
                        AplicaMejoras = dr["aplicaMejoras"].ToString() == "True" ? true : false,
                        AplicaPNC = dr["aplicaPNC"].ToString() == "True" ? true : false,
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ViaDeteccion;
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

        public static List<sgcViaDeteccion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcViaDeteccion> _almacens = new List<sgcViaDeteccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcViaDeteccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcViaDeteccion _ViaDeteccion = new sgcViaDeteccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoViaDeteccion = dr["codigoViaDeteccion"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        AplicaAcciones = dr["aplicaAcciones"].ToString() == "True" ? true : false,
                        AplicaMejoras = dr["aplicaMejoras"].ToString() == "True" ? true : false,
                        AplicaPNC = dr["aplicaPNC"].ToString() == "True" ? true : false,
                        Calidad = dr["Calidad"].ToString() == "True" ? true : false,
                        SHA = dr["SHA"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ViaDeteccion);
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