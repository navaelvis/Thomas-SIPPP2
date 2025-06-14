using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosExistencia
    {
        #region Métodos públicos
        public static bool Insertar(invExistencia pExistencia, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invExistencia (ubicacion, idProducto, idEstibado, completa, cantidad, numeroDeLote, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pExistencia.Ubicacion + "', " +
                                                               "" + pExistencia.IdProducto.ToString() + ", " +
                                                               "" + pExistencia.IdEstibado.ToString() + ", " +
                                                               "" + (pExistencia.Completa ? "1" : "0") + ", " +
                                                               "" + pExistencia.Cantidad.ToString() + ", " +
                                                               "'" + pExistencia.NumeroDeLote + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pExistencia.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pExistencia.Id, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Actualizar(invExistencia pExistencia, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invExistencia " +
                                                       "set ubicacion = '" + pExistencia.Ubicacion + "', " +
                                                               "idProducto = " + pExistencia.IdProducto.ToString() + ", " +
                                                               "idEstibado = " + pExistencia.IdEstibado.ToString() + ", " +
                                                               "completa = " + (pExistencia.Completa ? "1" : "0") + ", " +
                                                               "cantidad = " + pExistencia.Cantidad.ToString() + ", " +
                                                               "NumeroDeLote = '" + pExistencia.NumeroDeLote + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pExistencia.Usuario + "' " +
                                                       "where id = " + pExistencia.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pExistencia.Id, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invExistencia " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static invExistencia Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invExistencia " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invExistencia _Existencia = new invExistencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdEstibado = int.Parse(dr["IdEstibado"].ToString()),
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Cantidad = int.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Existencia;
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

        public static List<invExistencia> BuscarPorIdProducto(int pIdProducto, Conexion pConexion)
        {
            List<invExistencia> _almacens = new List<invExistencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invExistencia " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invExistencia _Existencia = new invExistencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdEstibado = int.Parse(dr["IdEstibado"].ToString()),
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Cantidad = int.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Existencia);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static invExistencia BuscarPorUbicacion(string pUbicacion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invExistencia " +
                                                       "where ubicacion = '" + pUbicacion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invExistencia _Existencia = new invExistencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdEstibado = int.Parse(dr["IdEstibado"].ToString()),
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Cantidad = int.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Existencia;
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

        public static List<invExistencia> ObtenerTodos(Conexion pConexion)
        {
            List<invExistencia> _almacens = new List<invExistencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invExistencia", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invExistencia _Existencia = new invExistencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdEstibado = int.Parse(dr["IdEstibado"].ToString()),
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Cantidad = int.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Existencia);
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