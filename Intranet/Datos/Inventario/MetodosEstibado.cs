using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosEstibado
    {
        #region Métodos públicos
        public static bool Insertar(invEstibado pEstibado, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invEstibado (codigoDeEstibado, descripcion, idProducto, idPresentacion, cajasPorEstiba, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pEstibado.CodigoDeEstibado + "', " +
                                                               "'" + pEstibado.Descripcion + "', " +
                                                               "" + pEstibado.IdProducto.ToString() + ", " +
                                                               "" + (pEstibado.IdPresentacion.HasValue ? pEstibado.IdPresentacion.Value.ToString() : "null") + ", " +
                                                               "" + pEstibado.CajasPorEstiba.ToString() + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pEstibado.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEstibado.CodigoDeEstibado, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invEstibado pEstibado, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invEstibado " +
                                                       "set codigoDeEstibado = '" + pEstibado.CodigoDeEstibado + "', " +
                                                           "descripcion = '" + pEstibado.Descripcion + "', " +
                                                           "idProducto = " + "" + pEstibado.IdProducto.ToString()  + ", " +
                                                           "idPresentacion = " + "" + (pEstibado.IdPresentacion.HasValue ? pEstibado.IdPresentacion.Value.ToString() : "null") + ", " +
                                                           "cajasPorEstiba = " + pEstibado.CajasPorEstiba.ToString() + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pEstibado.Usuario + "' " +
                                                       "where id = " + pEstibado.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEstibado.CodigoDeEstibado, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invEstibado " +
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

        public static invEstibado Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invEstibado " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invEstibado _Estibado = new invEstibado
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDeEstibado = dr["codigoDeEstibado"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdPresentacion = dr["idPresentacion"].ToString() != "" ? int.Parse(dr["idPresentacion"].ToString()) : (int?)null,
                        CajasPorEstiba = int.Parse(dr["CajasPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Estibado;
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

        public static invEstibado BuscarPorProducto(int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invEstibado " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invEstibado _Estibado = new invEstibado
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDeEstibado = dr["codigoDeEstibado"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdPresentacion = dr["idPresentacion"].ToString() != "" ? int.Parse(dr["idPresentacion"].ToString()) : (int?)null,
                        CajasPorEstiba = int.Parse(dr["CajasPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Estibado;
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

        public static invEstibado BuscarPorProductoPresentacion(int pIdProducto, int pIdPresentacion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invEstibado " +
                                                       "where idProducto = " + pIdProducto + " and idPresentacion = " + pIdPresentacion, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invEstibado _Estibado = new invEstibado
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDeEstibado = dr["codigoDeEstibado"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdPresentacion = dr["idPresentacion"].ToString() != "" ? int.Parse(dr["idPresentacion"].ToString()) : (int?)null,
                        CajasPorEstiba = int.Parse(dr["CajasPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Estibado;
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

        public static List<invEstibado> ObtenerTodos(Conexion pConexion)
        {
            List<invEstibado> _almacens = new List<invEstibado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invEstibado", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invEstibado _Estibado = new invEstibado
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDeEstibado = dr["codigoDeEstibado"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdPresentacion = dr["idPresentacion"].ToString() != "" ? int.Parse(dr["idPresentacion"].ToString()) : (int?)null,
                        CajasPorEstiba = int.Parse(dr["CajasPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Estibado);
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