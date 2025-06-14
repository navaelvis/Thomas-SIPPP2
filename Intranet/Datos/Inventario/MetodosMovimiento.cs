using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosMovimiento
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invMovimiento pMovimiento, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMovimiento (idTipoMovimiento, idAlmacen, idArticulo, ubicacion, cantidad, costoUnitario, codigoMovimiento, " +
                                                                                  "aprobado, fecha, observacion, idLote, usuarioqueaprueba, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pMovimiento.IdTipoMovimiento + ", " +
                                                               "" + pMovimiento.IdAlmacen + ", " +
                                                               "" + pMovimiento.IdArticulo + ", " +
                                                               "'" + pMovimiento.Ubicacion + "', " +
                                                               "" + pMovimiento.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "" + pMovimiento.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "'" + pMovimiento.CodigoMovimiento + "', " +
                                                               "" + (pMovimiento.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pMovimiento.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pMovimiento.Observacion + "', " +
                                                               "" + (pMovimiento.IdLote.HasValue ? pMovimiento.IdLote.Value.ToString() : "null") + ", " +
                                                               "'" + pMovimiento.UsuarioQueAprueba + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMovimiento.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMovimiento.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invMovimiento pMovimiento, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimiento " +
                                                       "set idTipoMovimiento = " + pMovimiento.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pMovimiento.IdAlmacen + ", " +
                                                               "idArticulo = " + pMovimiento.IdArticulo + ", " +
                                                               "ubicacion = '" + pMovimiento.Ubicacion + "', " +
                                                               "cantidad = " + pMovimiento.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "costoUnitario = " + pMovimiento.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "aprobado = " + (pMovimiento.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pMovimiento.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pMovimiento.Observacion + "', " +
                                                               "idLote = " + (pMovimiento.IdLote.HasValue ? pMovimiento.IdLote.Value.ToString() : "null") + ", " +
                                                               "usuarioQueAprueba = '" + pMovimiento.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimiento.Usuario + "' " +
                                                       "where id = " + pMovimiento.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimiento.IdTipoMovimiento, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimiento " +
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

        public static bool Aprobar(invMovimiento pMovimiento, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimiento " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pMovimiento.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "usuario = '" + pMovimiento.Usuario + "' " +
                                                       "where id = " + pMovimiento.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimiento.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invMovimiento Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimiento " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Movimiento;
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

        public static invMovimiento BuscarPorCodigo(string pCodigoMovimiento, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimiento " +
                                                       "where codigoMovimiento = '" + pCodigoMovimiento + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _Movimiento;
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

        public static List<invMovimiento> BuscarAprobados(Conexion pConexion)
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> BuscarAprobadosParaArticulo(int pIdArticulo, int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where idArticulo = " + pIdArticulo + " and " +
                      "idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> BuscarAprobadosParaArticulos(List<int> pIdsArticulos, Conexion pConexion)
        {
            if (pIdsArticulos.Count == 0)
                return new List<invMovimiento>();

            string _ids = "";
            foreach (int _id in pIdsArticulos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where idArticulo in " + _ids + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    Debug.WriteLine(dr["id"].ToString());
                    invMovimiento _Movimiento = new invMovimiento();
                    _Movimiento.Id = int.Parse(dr["id"].ToString());
                    _Movimiento.IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString());
                    _Movimiento.IdAlmacen = int.Parse(dr["idAlmacen"].ToString());
                    _Movimiento.IdArticulo = int.Parse(dr["idArticulo"].ToString());
                    _Movimiento.Ubicacion = dr["Ubicacion"].ToString();
                    _Movimiento.Cantidad = decimal.Parse(dr["cantidad"].ToString());
                    _Movimiento.CostoUnitario = double.Parse(dr["costoUnitario"].ToString());
                    _Movimiento.Aprobado = dr["aprobado"].ToString() == "True" ? true : false;
                    _Movimiento.Fecha = DateTime.Parse(dr["fecha"].ToString());
                    _Movimiento.Observacion = dr["observacion"].ToString();
                    _Movimiento.IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null;
                    _Movimiento.UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString();
                    _Movimiento.FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null;
                    _Movimiento.FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null;
                    _Movimiento.Usuario = dr["usuario"].ToString();

                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> BuscarPorIdsMovimiento(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<invMovimiento>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where id in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> BuscarSinAprobar(Conexion pConexion)
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> ObtenerTodos()
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimiento> ObtenerTodos(Conexion pConexion)
        {
            List<invMovimiento> _movimientos = new List<invMovimiento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimiento", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Movimiento);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con Transacción
        public static bool Actualizar(invMovimiento pMovimiento, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimiento " +
                                                       "set idTipoMovimiento = " + pMovimiento.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pMovimiento.IdAlmacen + ", " +
                                                               "idArticulo = " + pMovimiento.IdArticulo + ", " +
                                                               "ubicacion = '" + pMovimiento.Ubicacion + "', " +
                                                               "cantidad = " + pMovimiento.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "costoUnitario = " + pMovimiento.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "aprobado = " + (pMovimiento.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pMovimiento.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pMovimiento.Observacion + "', " +
                                                               "idLote = " + (pMovimiento.IdLote.HasValue ? pMovimiento.IdLote.Value.ToString() : "null") + ", " +
                                                               "usuarioQueAprueba = '" + pMovimiento.UsuarioQueAprueba + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimiento.Usuario + "' " +
                                                       "where id = " + pMovimiento.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimiento.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimiento " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, pId, ex.Message));
            }
            return false;
        }

        public static invMovimiento Buscar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimiento " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimiento _Movimiento = new invMovimiento
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Ubicacion = dr["Ubicacion"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _Movimiento;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (!pEnTransaccion && pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}