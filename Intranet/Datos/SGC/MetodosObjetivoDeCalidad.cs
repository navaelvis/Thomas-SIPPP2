using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosObjetivoDeCalidad
    {
        #region Métodos públicos
        public static bool Insertar(sgcObjetivoDeCalidad pObjetivoDeCalidad, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcObjetivoDeCalidad (codigoObjetivoDeCalidad, descripcion, activo, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pObjetivoDeCalidad.CodigoObjetivoDeCalidad + "', " +
                                                               "'" + pObjetivoDeCalidad.Descripcion + "', " +
                                                               "" + (pObjetivoDeCalidad.Activo ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pObjetivoDeCalidad.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pObjetivoDeCalidad.CodigoObjetivoDeCalidad, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcObjetivoDeCalidad pObjetivoDeCalidad, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcObjetivoDeCalidad " +
                                                       "set codigoObjetivoDeCalidad = '" + pObjetivoDeCalidad.CodigoObjetivoDeCalidad + "', " +
                                                           "descripcion = '" + pObjetivoDeCalidad.Descripcion + "', " +
                                                           "activo = " + (pObjetivoDeCalidad.Activo ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pObjetivoDeCalidad.Usuario + "' " +
                                                       "where id = " + pObjetivoDeCalidad.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pObjetivoDeCalidad.CodigoObjetivoDeCalidad, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcObjetivoDeCalidad " +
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

        public static sgcObjetivoDeCalidad Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcObjetivoDeCalidad " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcObjetivoDeCalidad _ObjetivoDeCalidad = new sgcObjetivoDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoDeCalidad = dr["codigoObjetivoDeCalidad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ObjetivoDeCalidad;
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

        public static sgcObjetivoDeCalidad BuscarPorCodigo(string pCodigoObjetivoDeCalidad, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcObjetivoDeCalidad " +
                                                       "where codigoObjetivoDeCalidad = '" + pCodigoObjetivoDeCalidad + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcObjetivoDeCalidad _ObjetivoDeCalidad = new sgcObjetivoDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoDeCalidad = dr["codigoObjetivoDeCalidad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ObjetivoDeCalidad;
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

        public static List<sgcObjetivoDeCalidad> ObtenerTodos(Conexion pConexion)
        {
            List<sgcObjetivoDeCalidad> _almacens = new List<sgcObjetivoDeCalidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcObjetivoDeCalidad", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcObjetivoDeCalidad _ObjetivoDeCalidad = new sgcObjetivoDeCalidad
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoDeCalidad = dr["codigoObjetivoDeCalidad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ObjetivoDeCalidad);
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