using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosMovimientoBobina
    {
        #region Métodos públicos
        public static bool Actualizar(invMovimientoBobina pMovimientoBobina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoBobina " +
                                                       "set idTipoMovimiento = " + pMovimientoBobina.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pMovimientoBobina.IdAlmacen + ", " +
                                                               "idProducto = " + pMovimientoBobina.IdProducto + ", " +
                                                               "CodigoDeBobina = " + pMovimientoBobina.CodigoDeBobina + ", " +
                                                               "IdTurno = " + (pMovimientoBobina.IdTurno.HasValue ? pMovimientoBobina.IdTurno.Value.ToString() : "null") + ", " +
                                                               "IdPlanta = " + (pMovimientoBobina.IdPlanta.HasValue ? pMovimientoBobina.IdPlanta.Value.ToString() : "null") + ", " +
                                                               "cantidad = " + pMovimientoBobina.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "aprobado = " + (pMovimientoBobina.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pMovimientoBobina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "usuarioQueAprueba = '" + pMovimientoBobina.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoBobina.Usuario + "' " +
                                                       "where id = " + pMovimientoBobina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoBobina.IdTipoMovimiento, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBobina " +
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

        public static bool BorrarPorCodigoTipoDeMovimiento(string pCodigoMovimientoBobina, int pIdTipoDeMovimiento, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBobina " +
                                                       "where codigoDeBobina = '" + pCodigoMovimientoBobina + "' and " +
                                                             "idTipoMovimiento = " + pIdTipoDeMovimiento, pConexion.ConexionZupla);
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

        public static bool BorrarPorFechaTurnoPlantaTipoDeMovimiento(DateTime pFecha, int pIdTurno, int pIdPlanta, int pIdTipoDeMovimiento, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBobina " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idPlanta = " + pIdPlanta + " and " +
                                                             "idTipoMovimiento = " + pIdTipoDeMovimiento, pConexion.ConexionZupla);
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

        public static bool Aprobar(invMovimientoBobina pMovimientoBobina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoBobina " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pMovimientoBobina.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "usuario = '" + pMovimientoBobina.Usuario + "' " +
                                                       "where id = " + pMovimientoBobina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoBobina.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invMovimientoBobina Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBobina " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MovimientoBobina;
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

        public static invMovimientoBobina BuscarPorCodigo(string pCodigoDeBobina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBobina " +
                                                       "where codigoDeBobina = '" + pCodigoDeBobina + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoBobina;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed && !pConexion.EnTransaccion)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.EnTransaccion)
                    pConexion.CancelarTransaccionZupla();

                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invMovimientoBobina BuscarUtilizadaPorCodigo(string pCodigoDeBobina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBobina " +
                                                       "where codigoDeBobina = '" + pCodigoDeBobina + "' and idTipoMovimiento = 17", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoBobina;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed && !pConexion.EnTransaccion)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.EnTransaccion)
                    pConexion.CancelarTransaccionZupla();

                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invMovimientoBobina BuscarPorCodigoTipoDeMovimiento(string pCodigoMovimientoBobina, int pIdTipoDeMovimiento, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBobina " +
                                                       "where codigoDeBobina = '" + pCodigoMovimientoBobina + "' and " +
                                                             "idTipoMovimiento = " + pIdTipoDeMovimiento, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoBobina;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed && !pConexion.EnTransaccion)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.EnTransaccion)
                    pConexion.CancelarTransaccionZupla();

                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarAprobados(Conexion pConexion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarAprobadosParaArticulo(int pIdTipoBobina, int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where idTipoBobina = " + pIdTipoBobina + " and " +
                      "idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarAprobadosParaArticulos(List<int> pIdsArticulos, Conexion pConexion)
        {
            if (pIdsArticulos.Count == 0)
                return new List<invMovimientoBobina>();

            string _ids = "";
            foreach (int _id in pIdsArticulos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where idTipoBobina in " + _ids + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarPorIdsMovimientoBobina(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<invMovimientoBobina>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where id in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> BuscarSinAprobar(Conexion pConexion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBobina> ObtenerTodos(Conexion pConexion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con transacción
        public static bool Insertar(invMovimientoBobina pMovimientoBobina, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMovimientoBobina (idTipoMovimiento, idAlmacen, idProducto, cantidad, " +
                                                                                  "codigoDeBobina, idTurno, idPlanta, " +
                                                                                  "aprobado, fecha, usuarioqueaprueba, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pMovimientoBobina.IdTipoMovimiento + ", " +
                                                               "" + pMovimientoBobina.IdAlmacen + ", " +
                                                               "" + pMovimientoBobina.IdProducto + ", " +
                                                               "" + pMovimientoBobina.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "'" + pMovimientoBobina.CodigoDeBobina + "', " +
                                                               "" + (pMovimientoBobina.IdTurno.HasValue ? pMovimientoBobina.IdTurno.Value.ToString() : "null") + ", " +
                                                               "" + (pMovimientoBobina.IdPlanta.HasValue ? pMovimientoBobina.IdPlanta.Value.ToString() : "null") + ", " +
                                                               "" + (pMovimientoBobina.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pMovimientoBobina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pMovimientoBobina.UsuarioQueAprueba + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMovimientoBobina.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion) pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMovimientoBobina.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static List<invMovimientoBobina> BuscarPorFechaTurnoPlantaTipoDeMovimiento(DateTime pFecha, int pIdTurno, int pIdPlanta, int pIdTipoDeMovimiento, Conexion pConexion, bool pEnTransaccion)
        {
            List<invMovimientoBobina> _movimientos = new List<invMovimientoBobina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBobina " +
                "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                      "idTurno = " + pIdTurno + " and " +
                      "idPlanta = " + pIdPlanta + " and " +
                      "idTipoMovimiento = " + pIdTipoDeMovimiento, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBobina _MovimientoBobina = new invMovimientoBobina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CodigoDeBobina = dr["CodigoDeBobina"].ToString(),
                        IdTurno = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["IdTurno"].ToString() != "" ? int.Parse(dr["IdTurno"].ToString()) : (int?)null,
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoBobina);
                }
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception("aqui " + ex.Message);
            }
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBobina " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                if (pEnTransaccion)
                    comBorrar.Transaction = pConexion.TransaccionZupla;
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
                else
                {
                    pConexion.CancelarTransaccionZupla();
                    pConexion.CerrarTrasaccionZupla();
                    return false;
                }
            }
            catch (Exception ex)
            {
                pConexion.CancelarTransaccionZupla();
                pConexion.CerrarTrasaccionZupla();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
        }

        public static bool BorrarPorIdsMovimientoBobina(List<int> pIds, Conexion pConexion, bool pEnTransaccion)
        {
            if (pIds.Count == 0)
                return false;

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBobina " +
                                                       "where id in " + _ids, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                if (pEnTransaccion)
                    comBorrar.Transaction = pConexion.TransaccionZupla;
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, "", ex.Message));
            }
            return false;
        }
        #endregion
    }
}