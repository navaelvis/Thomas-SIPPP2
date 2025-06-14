using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosAlmacen
    {
        #region Métodos públicos
        public static bool Insertar(invAlmacen pAlmacen, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invAlmacen (codigoAlmacen, descripcion, idTipoAlmacen, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pAlmacen.CodigoAlmacen + "', " +
                                                               "'" + pAlmacen.Descripcion + "', " +
                                                               "" + (pAlmacen.IdTipoAlmacen.HasValue ? pAlmacen.IdTipoAlmacen.Value.ToString() : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAlmacen.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAlmacen.CodigoAlmacen, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invAlmacen pAlmacen, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invAlmacen " +
                                                       "set codigoAlmacen = '" + pAlmacen.CodigoAlmacen + "', " +
                                                           "descripcion = '" + pAlmacen.Descripcion + "', " +
                                                           "idTipoAlmacen = " + (pAlmacen.IdTipoAlmacen.HasValue ? pAlmacen.IdTipoAlmacen.Value.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAlmacen.Usuario + "' " +
                                                       "where id = " + pAlmacen.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAlmacen.CodigoAlmacen, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invAlmacen " +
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

        public static invAlmacen Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAlmacen " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAlmacen _Almacen = new invAlmacen
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAlmacen = dr["codigoAlmacen"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoAlmacen = dr["idTipoAlmacen"].ToString() != "" ? int.Parse(dr["idTipoAlmacen"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Almacen;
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

        public static invAlmacen BuscarPorCodigo(string pCodigoAlmacen, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAlmacen " +
                                                       "where codigoAlmacen = '" + pCodigoAlmacen + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAlmacen _Almacen = new invAlmacen
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAlmacen = dr["codigoAlmacen"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoAlmacen = dr["idTipoAlmacen"].ToString() != "" ? int.Parse(dr["idTipoAlmacen"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Almacen;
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

        public static List<invAlmacen> BuscarPorTipoAlmacen(int pIdTipoAlmacen, Conexion pConexion)
        {
            List<invAlmacen> _almacens = new List<invAlmacen>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAlmacen " +
                "where idTipoAlmacen = " + pIdTipoAlmacen + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAlmacen _Almacen = new invAlmacen
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAlmacen = dr["codigoAlmacen"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoAlmacen = dr["idTipoAlmacen"].ToString() != "" ? int.Parse(dr["idTipoAlmacen"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Almacen);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAlmacen> ObtenerTodos(Conexion pConexion)
        {
            List<invAlmacen> _almacens = new List<invAlmacen>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAlmacen", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAlmacen _Almacen = new invAlmacen
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAlmacen = dr["codigoAlmacen"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoAlmacen = dr["idTipoAlmacen"].ToString() != "" ? int.Parse(dr["idTipoAlmacen"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Almacen);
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