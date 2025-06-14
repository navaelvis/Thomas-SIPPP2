using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosAjusteMateriaPrima
    {
        #region Métodos públicos
        public static bool Insertar(invAjusteMateriaPrima pAjusteMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invAjusteMateriaPrima (idTipoMovimiento, idAlmacen, " +
                                                                                  "aprobado, fecha, observacion, usuarioqueaprueba, " +
                                                                                  "codigoAjusteMateriaPrima, fechaCreacion, usuario) " +
                                                       "values (" + pAjusteMateriaPrima.IdTipoMovimiento + ", " +
                                                               "" + pAjusteMateriaPrima.IdAlmacen + ", " +
                                                               "" + (pAjusteMateriaPrima.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pAjusteMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pAjusteMateriaPrima.Observacion + "', " +
                                                               "'" + pAjusteMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "'" + pAjusteMateriaPrima.CodigoAjusteMateriaPrima + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAjusteMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAjusteMateriaPrima.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invAjusteMateriaPrima pAjusteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invAjusteMateriaPrima " +
                                                       "set idTipoMovimiento = " + pAjusteMateriaPrima.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pAjusteMateriaPrima.IdAlmacen + ", " +
                                                               "aprobado = " + (pAjusteMateriaPrima.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pAjusteMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pAjusteMateriaPrima.Observacion + "', " +
                                                               "codigoAjusteMateriaPrima = '" + pAjusteMateriaPrima.CodigoAjusteMateriaPrima + "', " +
                                                               "usuarioQueAprueba = '" + pAjusteMateriaPrima.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAjusteMateriaPrima.Usuario + "' " +
                                                       "where id = " + pAjusteMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAjusteMateriaPrima.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invAjusteMateriaPrima " +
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

        public static bool Aprobar(invAjusteMateriaPrima pAjusteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invAjusteMateriaPrima " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pAjusteMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAjusteMateriaPrima.Usuario + "' " +
                                                       "where id = " + pAjusteMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAjusteMateriaPrima.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invAjusteMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAjusteMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _AjusteMateriaPrima;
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

        public static invAjusteMateriaPrima BuscarPorCodigo(string pCodigoAjusteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invAjusteMateriaPrima " +
                                                       "where codigoAjusteMateriaPrima = '" + pCodigoAjusteMateriaPrima + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _AjusteMateriaPrima;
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

        public static List<invAjusteMateriaPrima> BuscarAprobados(Conexion pConexion)
        {
            List<invAjusteMateriaPrima> _ajustes = new List<invAjusteMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrima " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_AjusteMateriaPrima);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjusteMateriaPrima> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invAjusteMateriaPrima> _ajustes = new List<invAjusteMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrima " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_AjusteMateriaPrima);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjusteMateriaPrima> BuscarSinAprobar(Conexion pConexion)
        {
            List<invAjusteMateriaPrima> _ajustes = new List<invAjusteMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrima " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_AjusteMateriaPrima);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjusteMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invAjusteMateriaPrima> _ajustes = new List<invAjusteMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrima _AjusteMateriaPrima = new invAjusteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        CodigoAjusteMateriaPrima = dr["codigoAjusteMateriaPrima"].ToString(),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_AjusteMateriaPrima);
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