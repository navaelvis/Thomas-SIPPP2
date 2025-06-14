using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosMovimientoProductoTerminado
    {
        #region Métodos públicos
        public static bool Insertar(invMovimientoProductoTerminado pMovimientoProductoTerminado, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMovimientoProductoTerminado (IdAlmacen, IdPasillo, IdNivel, IdPosicion, Ubicacion, IdProducto, " + 
                                                                                                   "IdEstibado, Completa, Cantidad, numeroDeLote, codigoMovimiento, idTipoDeMovimiento, " +
                                                                                                   "fechaCreacion, usuario) " +
                                                       "values (" + pMovimientoProductoTerminado.IdAlmacen + ", " +
                                                               "" + pMovimientoProductoTerminado.IdPasillo + ", " +
                                                               "" + pMovimientoProductoTerminado.IdNivel + ", " +
                                                               "" + pMovimientoProductoTerminado.IdPosicion + ", " +
                                                               "'" + pMovimientoProductoTerminado.Ubicacion + "', " +
                                                               "" + pMovimientoProductoTerminado.IdProducto + ", " +
                                                               "" + pMovimientoProductoTerminado.IdEstibado + ", " +
                                                               "" + (pMovimientoProductoTerminado.Completa ? "1" : "0") + ", " +
                                                               "" + pMovimientoProductoTerminado.Cantidad + ", " +
                                                               "'" + pMovimientoProductoTerminado.NumeroDeLote + "', " +
                                                               "'" + pMovimientoProductoTerminado.CodigoMovimiento + "', " +
                                                               "" + pMovimientoProductoTerminado.IdTipoDeMovimiento + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMovimientoProductoTerminado.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMovimientoProductoTerminado.CodigoMovimiento, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Actualizar(invMovimientoProductoTerminado pMovimientoProductoTerminado, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoProductoTerminado " +
                                                       "set IdAlmacen = " + pMovimientoProductoTerminado.IdAlmacen + ", " +
                                                           "IdPasillo = " + pMovimientoProductoTerminado.IdPasillo + ", " +
                                                           "IdNivel = " + pMovimientoProductoTerminado.IdNivel + ", " +
                                                           "IdPosicion = " + pMovimientoProductoTerminado.IdPosicion + ", " +
                                                           "Ubicacion = '" + pMovimientoProductoTerminado.Ubicacion + "', " +
                                                           "IdProducto = " + pMovimientoProductoTerminado.IdProducto + ", " +
                                                           "IdEstibado = " + pMovimientoProductoTerminado.IdEstibado + ", " +
                                                           "Completa = " + (pMovimientoProductoTerminado.Completa ? "1" : "0") + ", " +
                                                           "Cantidad = " + pMovimientoProductoTerminado.Cantidad + ", " +
                                                           "NumeroDeLote = '" + pMovimientoProductoTerminado.NumeroDeLote + "', " +
                                                           "CodigoMovimiento = '" + pMovimientoProductoTerminado.CodigoMovimiento + "', " +
                                                           "IdTipoDeMovimiento = " + pMovimientoProductoTerminado.IdTipoDeMovimiento + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoProductoTerminado.Usuario + "' " +
                                                       "where id = " + pMovimientoProductoTerminado.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoProductoTerminado.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoProductoTerminado " +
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

        public static bool Aprobar(invMovimientoProductoTerminado pMovimientoProductoTerminado, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoProductoTerminado " +
                                                       "set aprobado = 1, " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoProductoTerminado.Usuario + "' " +
                                                       "where id = " + pMovimientoProductoTerminado.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoProductoTerminado.CodigoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invMovimientoProductoTerminado Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoProductoTerminado " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MovimientoProductoTerminado;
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

        public static invMovimientoProductoTerminado BuscarPorCodigo(string pCodigoMovimientoProductoTerminado, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoProductoTerminado " +
                                                       "where codigoMovimientoProductoTerminado = '" + pCodigoMovimientoProductoTerminado + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoProductoTerminado;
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

        public static List<invMovimientoProductoTerminado> BuscarAprobados(Conexion pConexion)
        {
            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> BuscarAprobadosParaArticulo(int pIdArticulo, int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where idArticulo = " + pIdArticulo + " and " +
                      "idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> BuscarAprobadosParaArticulos(List<int> pIdsArticulos, Conexion pConexion)
        {
            if (pIdsArticulos.Count == 0)
                return new List<invMovimientoProductoTerminado>();

            string _ids = "";
            foreach (int _id in pIdsArticulos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where idArticulo in " + _ids + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> BuscarPorIdsMovimientoProductoTerminado(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<invMovimientoProductoTerminado>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where id in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> BuscarSinAprobar(Conexion pConexion)
        {
            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoProductoTerminado> ObtenerTodos(Conexion pConexion)
        {
            List<invMovimientoProductoTerminado> _movimientos = new List<invMovimientoProductoTerminado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoProductoTerminado", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMovimientoProductoTerminado _MovimientoProductoTerminado;
                    MapearCampos(dr, out _MovimientoProductoTerminado);
                    _movimientos.Add(_MovimientoProductoTerminado);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out invMovimientoProductoTerminado pMovimiento)
        {
            pMovimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = int.Parse(pDr["IdAlmacen"].ToString()),
                IdPasillo = int.Parse(pDr["IdPasillo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                IdPosicion = int.Parse(pDr["IdPosicion"].ToString()),
                Ubicacion = pDr["Ubicacion"].ToString(),
                IdProducto = int.Parse(pDr["IdProducto"].ToString()),
                IdEstibado = int.Parse(pDr["IdEstibado"].ToString()),
                Completa = pDr["Completa"].ToString() == "True" ? true : false,
                Aprobado = pDr["aprobado"].ToString() == "True" ? true : false,
                Cantidad = int.Parse(pDr["Cantidad"].ToString()),
                NumeroDeLote = pDr["NumeroDeLote"].ToString(),
                CodigoMovimiento = pDr["CodigoMovimiento"].ToString(),
                IdTipoDeMovimiento = int.Parse(pDr["IdTipoDeMovimiento"].ToString()),
                FechaCreacion = pDr["FechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["FechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["FechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["FechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["Usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out invMovimientoProductoTerminado pMovimiento)
        {
            pMovimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = int.Parse(pDr["IdAlmacen"].ToString()),
                IdPasillo = int.Parse(pDr["IdPasillo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                IdPosicion = int.Parse(pDr["IdPosicion"].ToString()),
                Ubicacion = pDr["Ubicacion"].ToString(),
                IdProducto = int.Parse(pDr["IdProducto"].ToString()),
                IdEstibado = int.Parse(pDr["IdEstibado"].ToString()),
                Completa = pDr["Completa"].ToString() == "True" ? true : false,
                Aprobado = pDr["aprobado"].ToString() == "True" ? true : false,
                Cantidad = int.Parse(pDr["Cantidad"].ToString()),
                NumeroDeLote = pDr["NumeroDeLote"].ToString(),
                CodigoMovimiento = pDr["CodigoMovimiento"].ToString(),
                IdTipoDeMovimiento = int.Parse(pDr["IdTipoDeMovimiento"].ToString()),
                FechaCreacion = pDr["FechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["FechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["FechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["FechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["Usuario"].ToString()
            };
        }
        #endregion
    }
}