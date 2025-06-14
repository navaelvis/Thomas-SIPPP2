using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosComunicacion
    {
        #region Métodos públicos
        public static bool Insertar(comComunicacion pComunicacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comComunicacion (idProveedor, archivo, observacion, fecha, codigoComunicacion, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pComunicacion.IdProveedor + ", " +
                                                               "'" + pComunicacion.Archivo + "', " +
                                                               "'" + pComunicacion.Observacion + "', " +
                                                               "'" + pComunicacion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pComunicacion.CodigoComunicacion + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pComunicacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pComunicacion.IdProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comComunicacion pComunicacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comComunicacion " +
                                                       "set idProveedor = '" + pComunicacion.IdProveedor + "', " +
                                                           "archivo = '" + pComunicacion.Archivo + "', " +
                                                           "observacion = '" + pComunicacion.Observacion + "', " +
                                                           "fecha = '" + pComunicacion.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "codigoComunicacion '" + pComunicacion.CodigoComunicacion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pComunicacion.Usuario + "' " +
                                                       "where id = " + pComunicacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pComunicacion.IdProveedor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comComunicacion " +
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

        public static comComunicacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comComunicacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comComunicacion _Comunicacion = new comComunicacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["nombreComunicacion"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        Archivo = dr["archivo"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoComunicacion  = dr["codigoComunicacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Comunicacion;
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

        public static comComunicacion BuscarPorCodigo(string pNombreComunicacion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comComunicacion " +
                                                       "where codigoComunicacion = '" + pNombreComunicacion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comComunicacion _Comunicacion = new comComunicacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["nombreComunicacion"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        Archivo = dr["archivo"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoComunicacion = dr["codigoComunicacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Comunicacion;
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

        public static List<comComunicacion> BuscarPorIdProveedor(int pIdProveedor, Conexion pConexion)
        {
            List<comComunicacion> _comunicaciones = new List<comComunicacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comComunicacion " +
                                                       "where idProveedor = " + pIdProveedor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comComunicacion _Comunicacion = new comComunicacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        Archivo = dr["archivo"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoComunicacion = dr["codigoComunicacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _comunicaciones.Add(_Comunicacion);
                }
                return _comunicaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comComunicacion> ObtenerTodos(Conexion pConexion)
        {
            List<comComunicacion> _comunicaciones = new List<comComunicacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comComunicacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comComunicacion _Comunicacion = new comComunicacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["nombreComunicacion"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        Archivo = dr["archivo"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoComunicacion = dr["codigoComunicacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _comunicaciones.Add(_Comunicacion);
                }
                return _comunicaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}