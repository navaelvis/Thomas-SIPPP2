using Dominio.SHA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SHA
{
    public partial class MetodosAreaImpacto
    {
        #region Métodos públicos
        public static bool Insertar(shaAreaImpacto pAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into shaAreaImpacto (codigoAreaImpacto, descripcion, activa, abreviado, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pAreaImpacto.CodigoAreaImpacto + "', " +
                                                               "'" + pAreaImpacto.Descripcion + "', " +
                                                               "" + (pAreaImpacto.Activa ? 1 : 0) + ", " +
                                                               "'" + pAreaImpacto.Abreviado + "', " +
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

        public static bool Actualizar(shaAreaImpacto pAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update shaAreaImpacto " +
                                                       "set codigoAreaImpacto = '" + pAreaImpacto.CodigoAreaImpacto + "', " +
                                                           "descripcion = '" + pAreaImpacto.Descripcion + "', " +
                                                           "activa = " + (pAreaImpacto.Activa ? 1 : 0) + ", " +
                                                           "Abreviado = '" + pAreaImpacto.Abreviado + "', " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from shaAreaImpacto " +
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

        public static shaAreaImpacto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAreaImpacto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAreaImpacto _AreaImpacto = new shaAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        Abreviado = dr["Abreviado"].ToString(),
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

        public static shaAreaImpacto BuscarPorCodigo(string pCodigoAreaImpacto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAreaImpacto " +
                                                       "where codigoAreaImpacto = '" + pCodigoAreaImpacto + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAreaImpacto _AreaImpacto = new shaAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        Abreviado = dr["Abreviado"].ToString(),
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

        public static List<shaAreaImpacto> ObtenerTodos(Conexion pConexion)
        {
            List<shaAreaImpacto> _almacens = new List<shaAreaImpacto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaAreaImpacto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    shaAreaImpacto _AreaImpacto = new shaAreaImpacto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAreaImpacto = dr["codigoAreaImpacto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activa = dr["activa"].ToString() == "True" ? true : false,
                        Abreviado = dr["Abreviado"].ToString(),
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