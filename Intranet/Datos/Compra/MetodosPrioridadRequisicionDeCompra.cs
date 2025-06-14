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
    public partial class MetodosPrioridadRequisicionDeCompra
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comPrioridadRequisicionDeCompra pPrioridadRequisicion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comPrioridadRequisicionDeCompra (codigoDePrioridad, descripcion, fechaCreacion, usuario) " +
                                                       "values ('" + pPrioridadRequisicion.CodigoDePrioridad + "', " +
                                                               "'" + pPrioridadRequisicion.Descripcion + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pPrioridadRequisicion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPrioridadRequisicion.CodigoDePrioridad, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comPrioridadRequisicionDeCompra pPrioridadRequisicion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comPrioridadRequisicionDeCompra " +
                                                       "set CodigoDePrioridad = '" + pPrioridadRequisicion.CodigoDePrioridad + "', " +
                                                           "descripcion = '" + pPrioridadRequisicion.Descripcion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pPrioridadRequisicion.Usuario + "' " +
                                                       "where id = " + pPrioridadRequisicion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPrioridadRequisicion.CodigoDePrioridad, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comPrioridadRequisicionDeCompra " +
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

        public static comPrioridadRequisicionDeCompra Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comPrioridadRequisicionDeCompra " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comPrioridadRequisicionDeCompra _PrioridadRequisicion = new comPrioridadRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoDePrioridad = dr["CodigoDePrioridad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PrioridadRequisicion;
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

        public static comPrioridadRequisicionDeCompra BuscarPorCodigo(string pCodigoPrioridadRequisicion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comPrioridadRequisicionDeCompra " +
                                                       "where codigoDePrioridad = '" + pCodigoPrioridadRequisicion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comPrioridadRequisicionDeCompra _PrioridadRequisicion = new comPrioridadRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoDePrioridad = dr["CodigoDePrioridad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PrioridadRequisicion;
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

        public static List<comPrioridadRequisicionDeCompra> ObtenerTodos()
        {
            List<comPrioridadRequisicionDeCompra> _TiposProveedor = new List<comPrioridadRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comPrioridadRequisicionDeCompra", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comPrioridadRequisicionDeCompra _PrioridadRequisicion = new comPrioridadRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoDePrioridad = dr["CodigoDePrioridad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_PrioridadRequisicion);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [Obsolete("Use la verison sin parametro")]
        public static List<comPrioridadRequisicionDeCompra> ObtenerTodos(Conexion pConexion)
        {
            List<comPrioridadRequisicionDeCompra> _TiposProveedor = new List<comPrioridadRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comPrioridadRequisicionDeCompra", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comPrioridadRequisicionDeCompra _PrioridadRequisicion = new comPrioridadRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoDePrioridad = dr["CodigoDePrioridad"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_PrioridadRequisicion);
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