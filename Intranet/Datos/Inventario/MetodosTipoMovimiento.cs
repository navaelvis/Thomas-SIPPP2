using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTipoMovimiento
    {
        #region Métodos públicos
        public static bool Insertar(invTipoMovimiento pTipoMovimiento, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTipoMovimiento (codigoTipoMovimiento, descripcion, `entrada/salida`, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pTipoMovimiento.CodigoTipoMovimiento + "', " +
                                                               "'" + pTipoMovimiento.Descripcion + "', " +
                                                               "" + (pTipoMovimiento.EntradaSalida ? "1" : "0") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTipoMovimiento.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoMovimiento.CodigoTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invTipoMovimiento pTipoMovimiento, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTipoMovimiento " +
                                                       "set codigoTipoMovimiento = '" + pTipoMovimiento.CodigoTipoMovimiento + "', " +
                                                           "descripcion = '" + pTipoMovimiento.Descripcion + "', " +
                                                           "`entrada/salida` = " + (pTipoMovimiento.EntradaSalida ? "1" : "0") + ", " + 
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTipoMovimiento.Usuario + "' " +
                                                       "where id = " + pTipoMovimiento.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoMovimiento.CodigoTipoMovimiento, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invTipoMovimiento " +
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

        public static invTipoMovimiento Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTipoMovimiento " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTipoMovimiento _TipoMovimiento = new invTipoMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMovimiento = dr["codigoTipoMovimiento"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        EntradaSalida = dr["entrada/salida"].ToString() == "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoMovimiento;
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

        public static invTipoMovimiento BuscarPorCodigo(string pCodigoTipoMovimiento, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTipoMovimiento " +
                                                       "where codigoTipoMovimiento = '" + pCodigoTipoMovimiento + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTipoMovimiento _TipoMovimiento = new invTipoMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMovimiento = dr["codigoTipoMovimiento"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        EntradaSalida = dr["entrada/salida"].ToString() == "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoMovimiento;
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

        public static List<invTipoMovimiento> ObtenerTodos(Conexion pConexion)
        {
            List<invTipoMovimiento> _movimientos = new List<invTipoMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTipoMovimiento", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTipoMovimiento _TipoMovimiento = new invTipoMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMovimiento = dr["codigoTipoMovimiento"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        EntradaSalida = dr["entrada/salida"].ToString() == "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_TipoMovimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}