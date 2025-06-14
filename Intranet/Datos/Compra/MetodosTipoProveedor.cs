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
    public partial class MetodosTipoProveedor
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comTipoProveedor pTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comTipoProveedor (codigoTipoProveedor, descripcion, idGrupoProveedor, fechaCreacion, usuario) " +
                                                       "values ('" + pTipoProveedor.CodigoTipoProveedor + "', " +
                                                               "'" + pTipoProveedor.Descripcion + "', " +
                                                               "" + (pTipoProveedor.IdGrupoProveedor.HasValue ? pTipoProveedor.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTipoProveedor.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoProveedor.CodigoTipoProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comTipoProveedor pTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comTipoProveedor " +
                                                       "set codigoTipoProveedor = '" + pTipoProveedor.CodigoTipoProveedor + "', " +
                                                           "descripcion = '" + pTipoProveedor.Descripcion + "', " +
                                                           "idGrupoProveedor = " + (pTipoProveedor.IdGrupoProveedor.HasValue ? pTipoProveedor.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTipoProveedor.Usuario + "' " +
                                                       "where id = " + pTipoProveedor.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoProveedor.CodigoTipoProveedor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comTipoProveedor " +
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

        public static comTipoProveedor Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comTipoProveedor " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comTipoProveedor _TipoProveedor = new comTipoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoTipoProveedor = dr["codigoTipoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdGrupoProveedor = dr["idGrupoProveedor"].ToString() != "" ? int.Parse(dr["idGrupoProveedor"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoProveedor;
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

        public static List<comTipoProveedor> ObtenerTodos()
        {
            List<comTipoProveedor> _TiposProveedor = new List<comTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comTipoProveedor", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comTipoProveedor _TipoProveedor = new comTipoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoTipoProveedor = dr["codigoTipoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdGrupoProveedor = dr["idGrupoProveedor"].ToString() != "" ? int.Parse(dr["idGrupoProveedor"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_TipoProveedor);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comTipoProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comTipoProveedor> _TiposProveedor = new List<comTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comTipoProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comTipoProveedor _TipoProveedor = new comTipoProveedor
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoTipoProveedor = dr["codigoTipoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdGrupoProveedor = dr["idGrupoProveedor"].ToString() != "" ? int.Parse(dr["idGrupoProveedor"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_TipoProveedor);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}