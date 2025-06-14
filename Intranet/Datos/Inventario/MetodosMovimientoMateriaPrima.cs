using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosMovimientoMateriaPrima
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Actualizar(invMovimientoMateriaPrima pMovimientoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoMateriaPrima " +
                                                       "set idTipoMovimiento = " + pMovimientoMateriaPrima.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pMovimientoMateriaPrima.IdAlmacen + ", " +
                                                               "idTipoMateriaPrima = " + pMovimientoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                               "estibas = " + pMovimientoMateriaPrima.Estibas.ToString().Replace(',', '.') + ", " +
                                                               "cubigbag = " + pMovimientoMateriaPrima.Cubigbag.ToString().Replace(',', '.') + ", " +
                                                               "sacos = " + pMovimientoMateriaPrima.Sacos.ToString().Replace(',', '.') + ", " +
                                                               "cantidad = " + pMovimientoMateriaPrima.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "costoUnitario = " + pMovimientoMateriaPrima.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "aprobado = " + (pMovimientoMateriaPrima.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pMovimientoMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pMovimientoMateriaPrima.Observacion + "', " +
                                                               "idLote = " + (pMovimientoMateriaPrima.IdLote.HasValue ? pMovimientoMateriaPrima.IdLote.Value.ToString() : "null") + ", " +
                                                               "usuarioQueAprueba = '" + pMovimientoMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "referencia = '" + pMovimientoMateriaPrima.Referencia + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pMovimientoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoMateriaPrima.IdTipoMovimiento, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoMateriaPrima " +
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

        public static bool Aprobar(invMovimientoMateriaPrima pMovimientoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoMateriaPrima " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pMovimientoMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "usuario = '" + pMovimientoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pMovimientoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoMateriaPrima.IdTipoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invMovimientoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MovimientoMateriaPrima;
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

        public static invMovimientoMateriaPrima BuscarPorCodigo(string pCodigoMovimientoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoMateriaPrima " +
                                                       "where codigoMovimientoMateriaPrima = '" + pCodigoMovimientoMateriaPrima + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoMateriaPrima;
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

        public static List<invMovimientoMateriaPrima> BuscarAprobados(Conexion pConexion)
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> BuscarAprobadosParaArticulo(int pIdTipoMateriaPrima, int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where idTipoMateriaPrima = " + pIdTipoMateriaPrima + " and " +
                      "idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> BuscarAprobadosParaArticulos(List<int> pIdsArticulos, Conexion pConexion)
        {
            if (pIdsArticulos.Count == 0)
                return new List<invMovimientoMateriaPrima>();

            string _ids = "";
            foreach (int _id in pIdsArticulos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where idTipoMateriaPrima in " + _ids + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> BuscarPorIdsMovimientoMateriaPrima(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<invMovimientoMateriaPrima>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where id in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> BuscarSinAprobar(Conexion pConexion)
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> ObtenerTodos()
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invMovimientoMateriaPrima> _movimientos = new List<invMovimientoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_MovimientoMateriaPrima);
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
        public static bool Insertar(invMovimientoMateriaPrima pMovimientoMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMovimientoMateriaPrima (idTipoMovimiento, idAlmacen, idTipoMateriaPrima, estibas, cubigbag, sacos, cantidad, costoUnitario, codigoMovimientoMateriaPrima, " +
                                                                                  "aprobado, fecha, observacion, idLote, usuarioqueaprueba, referencia, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pMovimientoMateriaPrima.IdTipoMovimiento + ", " +
                                                               "" + pMovimientoMateriaPrima.IdAlmacen + ", " +
                                                               "" + pMovimientoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                               "" + pMovimientoMateriaPrima.Estibas.ToString().Replace(',', '.') + ", " +
                                                               "" + pMovimientoMateriaPrima.Cubigbag.ToString().Replace(',', '.') + ", " +
                                                               "" + pMovimientoMateriaPrima.Sacos.ToString().Replace(',', '.') + ", " +
                                                               "" + pMovimientoMateriaPrima.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "" + pMovimientoMateriaPrima.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "'" + pMovimientoMateriaPrima.CodigoMovimientoMateriaPrima + "', " +
                                                               "" + (pMovimientoMateriaPrima.Aprobado ? "1" : "0") + ", " +
                                                               "'" + pMovimientoMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pMovimientoMateriaPrima.Observacion + "', " +
                                                               "" + (pMovimientoMateriaPrima.IdLote.HasValue ? pMovimientoMateriaPrima.IdLote.Value.ToString() : "null") + ", " +
                                                               "'" + pMovimientoMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "'" + pMovimientoMateriaPrima.Referencia + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMovimientoMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMovimientoMateriaPrima.IdTipoMovimiento, ex.Message));
            }
            return false;
        }

        public static bool Actualizar(invMovimientoMateriaPrima pMovimientoMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoMateriaPrima " +
                                                       "set idTipoMovimiento = " + pMovimientoMateriaPrima.IdTipoMovimiento + ", " +
                                                               "idAlmacen = " + pMovimientoMateriaPrima.IdAlmacen + ", " +
                                                               "idTipoMateriaPrima = " + pMovimientoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                               "estibas = " + pMovimientoMateriaPrima.Estibas.ToString().Replace(',', '.') + ", " +
                                                               "cubigbag = " + pMovimientoMateriaPrima.Cubigbag.ToString().Replace(',', '.') + ", " +
                                                               "sacos = " + pMovimientoMateriaPrima.Sacos.ToString().Replace(',', '.') + ", " +
                                                               "cantidad = " + pMovimientoMateriaPrima.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "costoUnitario = " + pMovimientoMateriaPrima.CostoUnitario.ToString().Replace(',', '.') + ", " +
                                                               "aprobado = " + (pMovimientoMateriaPrima.Aprobado ? "1" : "0") + ", " +
                                                               "fecha = '" + pMovimientoMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "observacion = '" + pMovimientoMateriaPrima.Observacion + "', " +
                                                               "idLote = " + (pMovimientoMateriaPrima.IdLote.HasValue ? pMovimientoMateriaPrima.IdLote.Value.ToString() : "null") + ", " +
                                                               "usuarioQueAprueba = '" + pMovimientoMateriaPrima.UsuarioQueAprueba + "', " +
                                                               "Referencia = '" + pMovimientoMateriaPrima.Referencia + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pMovimientoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoMateriaPrima.IdTipoMovimiento, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoMateriaPrima " +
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
                throw new Exception(string.Format(Recursos.ImposibleEliminar, pId, ex.Message));
            }
            return false;
        }

        public static invMovimientoMateriaPrima Buscar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoMateriaPrima;
                }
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

        public static invMovimientoMateriaPrima BuscarPorCodigo(string pCodigoMovimientoMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoMateriaPrima " +
                                                       "where codigoMovimientoMateriaPrima = '" + pCodigoMovimientoMateriaPrima + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoMateriaPrima _MovimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTipoMovimiento = int.Parse(dr["idTipoMovimiento"].ToString()),
                        IdAlmacen = int.Parse(dr["idAlmacen"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Cubigbag = decimal.Parse(dr["Cubigbag"].ToString()),
                        Sacos = decimal.Parse(dr["Sacos"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        CostoUnitario = double.Parse(dr["costoUnitario"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Observacion = dr["observacion"].ToString(),
                        Referencia = dr["Referencia"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoMateriaPrima;
                }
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
        #endregion
    }
}