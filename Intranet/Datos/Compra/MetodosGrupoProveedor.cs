using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Compras
{
    public partial class MetodosGrupoProveedor
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comGrupoProveedor pGrupoProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comGrupoProveedor (codigoGrupoProveedor, descripcion, fechaCreacion, usuario) " +
                                                       "values ('" + pGrupoProveedor.CodigoGrupoProveedor + "', " +
                                                               "'" + pGrupoProveedor.Descripcion + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pGrupoProveedor.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pGrupoProveedor.CodigoGrupoProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comGrupoProveedor pGrupoProveedor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comGrupoProveedor " +
                                                       "set codigoGrupoProveedor = '" + pGrupoProveedor.CodigoGrupoProveedor + "', " +
                                                           "descripcion = '" + pGrupoProveedor.Descripcion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pGrupoProveedor.Usuario + "' " +
                                                       "where id = " + pGrupoProveedor.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pGrupoProveedor.CodigoGrupoProveedor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comGrupoProveedor " +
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

        public static comGrupoProveedor Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comGrupoProveedor " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comGrupoProveedor _GrupoProveedor = new comGrupoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoGrupoProveedor = dr["codigoGrupoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _GrupoProveedor;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static comGrupoProveedor Buscar(int pId)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comGrupoProveedor " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comGrupoProveedor _GrupoProveedor = new comGrupoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoGrupoProveedor = dr["codigoGrupoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _GrupoProveedor;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<comGrupoProveedor> ObtenerTodos()
        {
            List<comGrupoProveedor> _GruposProveedor = new List<comGrupoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comGrupoProveedor", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comGrupoProveedor _GrupoProveedor = new comGrupoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoGrupoProveedor = dr["codigoGrupoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _GruposProveedor.Add(_GrupoProveedor);
                }
                return _GruposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comGrupoProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comGrupoProveedor> _GruposProveedor = new List<comGrupoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comGrupoProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comGrupoProveedor _GrupoProveedor = new comGrupoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoGrupoProveedor = dr["codigoGrupoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _GruposProveedor.Add(_GrupoProveedor);
                }
                return _GruposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}