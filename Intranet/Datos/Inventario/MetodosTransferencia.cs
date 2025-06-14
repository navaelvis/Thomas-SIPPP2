using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTransferencia
    {
        #region Métodos públicos
        public static bool Insertar(invTransferencia pTransferencia, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTransferencia (idAlmacenOrigen, idAlmacenDestino, " +
                                                                                  "aprobado, fecha, observacion, usuarioqueaprueba, " +
                                                                                  "codigoTransferencia, fechaCreacion, usuario) " +
                                                       "values (" + pTransferencia.IdAlmacenOrigen + ", " +
                                                               "" + pTransferencia.IdAlmacenDestino + ", " +
                                                               "" + (pTransferencia.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pTransferencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pTransferencia.Observacion + "', " +
                                                               "'" + pTransferencia.UsuarioQueAprueba + "', " +
                                                               "'" + pTransferencia.CodigoTransferencia + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTransferencia.Usuario + "')", pConexion.ConexionZupla);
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTransferencia.CodigoTransferencia, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invTransferencia pTransferencia, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTransferencia " +
                                                       "set idAlmacenOrigen = " + pTransferencia.IdAlmacenOrigen + ", " +
                                                               "idAlmacenDestino = " + pTransferencia.IdAlmacenDestino + ", " +
                                                               "aprobado = " + (pTransferencia.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pTransferencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pTransferencia.Observacion + "', " +
                                                               "codigoTransferencia = '" + pTransferencia.CodigoTransferencia + "', " +
                                                               "usuarioQueAprueba = '" + pTransferencia.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTransferencia.Usuario + "' " +
                                                       "where id = " + pTransferencia.Id, pConexion.ConexionZupla);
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
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTransferencia.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invTransferencia " +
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
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Aprobar(invTransferencia pTransferencia, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTransferencia " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pTransferencia.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTransferencia.Usuario + "' " +
                                                       "where id = " + pTransferencia.Id, pConexion.ConexionZupla);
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
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTransferencia.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invTransferencia Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTransferencia " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Transferencia;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invTransferencia BuscarPorCodigo(string pCodigoTransferencia, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTransferencia " +
                                                       "where codigoTransferencia = '" + pCodigoTransferencia + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Transferencia;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<invTransferencia> BuscarAprobados(Conexion pConexion)
        {
            List<invTransferencia> _ajustes = new List<invTransferencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferencia " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Transferencia);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTransferencia> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invTransferencia> _ajustes = new List<invTransferencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferencia " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Transferencia);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTransferencia> BuscarSinAprobar(Conexion pConexion)
        {
            List<invTransferencia> _ajustes = new List<invTransferencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferencia " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Transferencia);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTransferencia> ObtenerTodos(Conexion pConexion)
        {
            List<invTransferencia> _ajustes = new List<invTransferencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferencia", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTransferencia _Transferencia = new invTransferencia
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["idAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["idAlmacenDestino"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoTransferencia = dr["codigoTransferencia"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Transferencia);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}