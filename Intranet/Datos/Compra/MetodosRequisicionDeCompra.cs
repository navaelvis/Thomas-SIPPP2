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
    public partial class MetodosRequisicionDeCompra
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comRequisicionDeCompra pRequisicion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comRequisicionDeCompra (fecha, idProceso, idPrioridad, solicitante, uso, aprobado, cancelado, completa, correlativo, codigoRequisicionDeCompra, fechaCreacion, usuario) " +
                                                       "values ('" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pRequisicion.IdProceso + ", " +
                                                               "" + pRequisicion.IdPrioridad + ", " +
                                                               "'" + pRequisicion.Solicitante + "', " +
                                                               "'" + pRequisicion.Uso + "', " +
                                                               "" + (pRequisicion.Aprobado ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.Cancelado ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.Completa ? "1" : "0") + ", " +
                                                               "" + pRequisicion.Correlativo + ", " +
                                                               "'" + pRequisicion.CodigoRequisicionDeCompra + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRequisicion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicion.Uso, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Insertar(comRequisicionDeCompra pRequisicion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comRequisicionDeCompra (fecha, idProceso, idPrioridad, solicitante, uso, aprobado, cancelado, completa, correlativo, codigoRequisicionDeCompra, fechaCreacion, usuario) " +
                                                       "values ('" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pRequisicion.IdProceso + ", " +
                                                               "" + pRequisicion.IdPrioridad + ", " +
                                                               "'" + pRequisicion.Solicitante + "', " +
                                                               "'" + pRequisicion.Uso + "', " +
                                                               "" + (pRequisicion.Aprobado ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.Cancelado ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.Completa ? "1" : "0") + ", " +
                                                               "" + pRequisicion.Correlativo + ", " +
                                                               "'" + pRequisicion.CodigoRequisicionDeCompra + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRequisicion.Usuario + "')", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicion.Uso, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comRequisicionDeCompra pRequisicion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comRequisicionDeCompra " +
                                                       "set Fecha = '" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "IdProceso = " + pRequisicion.IdProceso + ", " +
                                                               "IdPrioridad = " + pRequisicion.IdPrioridad + ", " +
                                                               "Solicitante = '" + pRequisicion.Solicitante + "', " +
                                                               "Uso = '" + pRequisicion.Uso + "', " +
                                                               "Aprobado = " + (pRequisicion.Aprobado ? "1" : "0") + ", " +
                                                               "Cancelado = " + (pRequisicion.Cancelado ? "1" : "0") + ", " +
                                                               "Completa = " + (pRequisicion.Completa ? "1" : "0") + ", " +
                                                               "Correlativo = " + pRequisicion.Correlativo + ", " +
                                                               "CodigoRequisicionDeCompra = '" + pRequisicion.CodigoRequisicionDeCompra + "', " +
                                                           "usuario = '" + pRequisicion.Usuario + "' " +
                                                       "where id = " + pRequisicion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicion.Uso, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comRequisicionDeCompra pRequisicion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comRequisicionDeCompra " +
                                                       "set Fecha = '" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "IdProceso = " + pRequisicion.IdProceso + ", " +
                                                               "IdPrioridad = " + pRequisicion.IdPrioridad + ", " +
                                                               "Solicitante = '" + pRequisicion.Solicitante + "', " +
                                                               "Uso = '" + pRequisicion.Uso + "', " +
                                                               "Aprobado = " + (pRequisicion.Aprobado ? "1" : "0") + ", " +
                                                               "Cancelado = " + (pRequisicion.Cancelado ? "1" : "0") + ", " +
                                                               "Completa = " + (pRequisicion.Completa ? "1" : "0") + ", " +
                                                               "Correlativo = " + pRequisicion.Correlativo + ", " +
                                                               "CodigoRequisicionDeCompra = '" + pRequisicion.CodigoRequisicionDeCompra + "', " +
                                                           "usuario = '" + pRequisicion.Usuario + "' " +
                                                       "where id = " + pRequisicion.Id, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicion.Uso, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comRequisicionDeCompra " +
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

        public static bool Aprobar(string pIdRequisicionDeCompra, string pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comRequisicionDeCompra " +
                                                       "set aprobado = 1, " +
                                                           "usuario = '" + pUsuario + "' " +
                                                       "where id = " + pIdRequisicionDeCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdRequisicionDeCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static int BuscarCorrelativoSiguiente(Conexion pConexion)
        {
            MySqlCommand comEliminarOrden = new MySqlCommand("select max(correlativo) from comRequisicionDeCompra ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                return (int)comEliminarOrden.ExecuteScalar() + 1;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, 0, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
        }

        public static comRequisicionDeCompra BuscarPorCodigoRequisicionDeCompra(string pCodigoRequisicionDeCompra, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comRequisicionDeCompra " +
                                                       "where codigoRequisicionDeCompra = '" + pCodigoRequisicionDeCompra + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static comRequisicionDeCompra BuscarPorCorrelativo(string pCorrelativo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comRequisicionDeCompra " +
                                                       "where correlativo = " + pCorrelativo + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static comRequisicionDeCompra Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comRequisicionDeCompra " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static List<comRequisicionDeCompra> BuscarRequisicionesPorAprobar(Conexion pConexion)
        {
            List<comRequisicionDeCompra> _ordenesCompra = new List<comRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompra " +
                "where aprobado = 0 and completa = 1 and cancelado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ordenesCompra.Add(_Requisicion);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public static List<comRequisicionDeCompra> BuscarRequisicionesEnProceso()
        {
            List<comRequisicionDeCompra> _ordenesCompra = new List<comRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompra " +
                "where aprobado = 1 and completa = 0 and cancelado = 0", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ordenesCompra.Add(_Requisicion);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comRequisicionDeCompra> ObtenerTodos()
        {
            List<comRequisicionDeCompra> _TiposProveedor = new List<comRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompra", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_Requisicion);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comRequisicionDeCompra> ObtenerTodos(Conexion pConexion)
        {
            List<comRequisicionDeCompra> _TiposProveedor = new List<comRequisicionDeCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompra", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompra _Requisicion = new comRequisicionDeCompra
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        IdProceso = Int32.Parse(dr["IdProceso"].ToString()),
                        IdPrioridad = Int32.Parse(dr["IdPrioridad"].ToString()),
                        Solicitante = dr["Solicitante"].ToString(),
                        Uso = dr["Uso"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Cancelado = dr["Cancelado"].ToString() == "True" ? true : false,
                        Completa = dr["Completa"].ToString() == "True" ? true : false,
                        Correlativo = Int32.Parse(dr["Correlativo"].ToString()),
                        CodigoRequisicionDeCompra = dr["CodigoRequisicionDeCompra"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TiposProveedor.Add(_Requisicion);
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