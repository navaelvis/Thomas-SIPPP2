using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosAjuste
    {
        #region Métodos públicos
        public static bool Insertar(invAjuste pAjuste, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invAjuste (idTipoMovimiento, idAlmacen, " +
                                                                                  "aprobado, fecha, observacion, usuarioqueaprueba, " +
                                                                                  "codigoAjuste, fechaCreacion, usuario) " +
                                                       "values (" + pAjuste.IdTipoMovimiento + ", " +
                                                               "" + pAjuste.IdAlmacen + ", " +
                                                               "" + (pAjuste.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pAjuste.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pAjuste.Observacion + "', " +
                                                               "'" + pAjuste.UsuarioQueAprueba + "', " +
                                                               "'" + pAjuste.CodigoAjuste + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAjuste.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAjuste.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invAjuste pAjuste, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invAjuste " +
                                                       "set idTipoMovimiento = " + pAjuste.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pAjuste.IdAlmacen + ", " +
                                                               "aprobado = " + (pAjuste.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pAjuste.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pAjuste.Observacion + "', " +
                                                               "codigoAjuste = '" + pAjuste.CodigoAjuste + "', " +
                                                               "usuarioQueAprueba = '" + pAjuste.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAjuste.Usuario + "' " +
                                                       "where id = " + pAjuste.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAjuste.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invAjuste " +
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

        public static bool Aprobar(invAjuste pAjuste, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invAjuste " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pAjuste.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAjuste.Usuario + "' " +
                                                       "where id = " + pAjuste.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAjuste.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invAjuste Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAjuste " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Ajuste;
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

        public static invAjuste BuscarPorCodigo(string pCodigoAjuste, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAjuste " +
                                                       "where codigoAjuste = '" + pCodigoAjuste + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Ajuste;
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

        public static List<invAjuste> BuscarAprobados(Conexion pConexion)
        {
            List<invAjuste> _ajustes = new List<invAjuste>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjuste " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Ajuste);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjuste> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invAjuste> _ajustes = new List<invAjuste>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjuste " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Ajuste);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjuste> BuscarSinAprobar(Conexion pConexion)
        {
            List<invAjuste> _ajustes = new List<invAjuste>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjuste " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Ajuste);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjuste> ObtenerTodos(Conexion pConexion)
        {
            List<invAjuste> _ajustes = new List<invAjuste>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjuste", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAjuste _Ajuste = new invAjuste
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjuste = dr["codigoAjuste"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Ajuste);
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