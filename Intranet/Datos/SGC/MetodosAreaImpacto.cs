using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosAreaImpacto
    {
        #region Métodos públicos
        public static bool Insertar(sgcAreaImpacto pAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcAreaImpacto (codigoAreaImpacto, descripcion, activa, aplicaAcciones, aplicaMejoras, aplicaPNC, Calidad, SHA, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pAreaImpacto.CodigoAreaImpacto + "', " +
                                                               "'" + pAreaImpacto.Descripcion + "', " +
                                                               "" + (pAreaImpacto.Activa ? 1 : 0) + ", " +
                                                               "" + (pAreaImpacto.AplicaAcciones ? 1 : 0) + ", " +
                                                               "" + (pAreaImpacto.AplicaMejoras ? 1 : 0) + ", " +
                                                               "" + (pAreaImpacto.AplicaPNC ? 1 : 0) + ", " +
                                                               "" + (pAreaImpacto.Calidad ? 1 : 0) + ", " +
                                                               "" + (pAreaImpacto.SHA ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAreaImpacto.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAreaImpacto.CodigoAreaImpacto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcAreaImpacto pAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcAreaImpacto " +
                                                       "set codigoAreaImpacto = '" + pAreaImpacto.CodigoAreaImpacto + "', " +
                                                           "descripcion = '" + pAreaImpacto.Descripcion + "', " +
                                                           "activa = " + (pAreaImpacto.Activa ? 1 : 0) + ", " +
                                                           "aplicaAcciones = " + (pAreaImpacto.AplicaAcciones ? 1 : 0) + ", " +
                                                           "aplicaMejoras = " + (pAreaImpacto.AplicaMejoras ? 1 : 0) + ", " +
                                                           "aplicaPNC = " + (pAreaImpacto.AplicaPNC ? 1 : 0) + ", " +
                                                           "calidad = " + (pAreaImpacto.Calidad ? 1 : 0) + ", " +
                                                           "sha = " + (pAreaImpacto.SHA ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAreaImpacto.Usuario + "' " +
                                                       "where id = " + pAreaImpacto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAreaImpacto.CodigoAreaImpacto, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcAreaImpacto " +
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

        public static sgcAreaImpacto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAreaImpacto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAreaImpacto _AreaImpacto = new sgcAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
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
                    return _AreaImpacto;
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

        public static sgcAreaImpacto BuscarPorCodigo(string pCodigoAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAreaImpacto " +
                                                       "where codigoAreaImpacto = '" + pCodigoAreaImpacto + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAreaImpacto _AreaImpacto = new sgcAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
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
                    return _AreaImpacto;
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

        public static List<sgcAreaImpacto> ObtenerTodos(Conexion pConexion)
        {
            List<sgcAreaImpacto> _almacens = new List<sgcAreaImpacto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAreaImpacto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcAreaImpacto _AreaImpacto = new sgcAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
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
                    _almacens.Add(_AreaImpacto);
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