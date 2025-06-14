using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosTipoProductoNoConforme
    {
        #region Métodos públicos
        public static bool Insertar(sgcTipoProductoNoConforme pTipoProductoNoConforme, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcTipoProductoNoConforme (codigoTipoProductoNoConforme, descripcion, activo, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pTipoProductoNoConforme.CodigoTipoProductoNoConforme + "', " +
                                                               "'" + pTipoProductoNoConforme.Descripcion + "', " +
                                                               "" + (pTipoProductoNoConforme.Activo ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTipoProductoNoConforme.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoProductoNoConforme.CodigoTipoProductoNoConforme, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcTipoProductoNoConforme pTipoProductoNoConforme, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcTipoProductoNoConforme " +
                                                       "set codigoTipoProductoNoConforme = '" + pTipoProductoNoConforme.CodigoTipoProductoNoConforme + "', " +
                                                           "descripcion = '" + pTipoProductoNoConforme.Descripcion + "', " +
                                                           "activo = " + (pTipoProductoNoConforme.Activo ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTipoProductoNoConforme.Usuario + "' " +
                                                       "where id = " + pTipoProductoNoConforme.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoProductoNoConforme.CodigoTipoProductoNoConforme, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcTipoProductoNoConforme " +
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

        public static sgcTipoProductoNoConforme Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcTipoProductoNoConforme " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcTipoProductoNoConforme _TipoProductoNoConforme = new sgcTipoProductoNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoProductoNoConforme = dr["codigoTipoProductoNoConforme"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoProductoNoConforme;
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

        public static sgcTipoProductoNoConforme BuscarPorCodigo(string pCodigoTipoProductoNoConforme, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcTipoProductoNoConforme " +
                                                       "where codigoTipoProductoNoConforme = '" + pCodigoTipoProductoNoConforme + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcTipoProductoNoConforme _TipoProductoNoConforme = new sgcTipoProductoNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoProductoNoConforme = dr["codigoTipoProductoNoConforme"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoProductoNoConforme;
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

        public static List<sgcTipoProductoNoConforme> ObtenerTodos(Conexion pConexion)
        {
            List<sgcTipoProductoNoConforme> _almacens = new List<sgcTipoProductoNoConforme>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcTipoProductoNoConforme", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcTipoProductoNoConforme _TipoProductoNoConforme = new sgcTipoProductoNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoProductoNoConforme = dr["codigoTipoProductoNoConforme"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_TipoProductoNoConforme);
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