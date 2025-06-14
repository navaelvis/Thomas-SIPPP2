using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosMovimientoBolsaCarton
    {
        #region Métodos públicos
        public static bool Insertar(invMovimientoBolsaCarton pMovimientoBolsaCarton, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMovimientoBolsaCarton (IdAlmacen, IdPasillo, IdNivel, IdPosicion, Ubicacion, IdArticulo, " + 
                                                                                                   "Completa, Cantidad, numeroDeLote, codigoMovimiento, idTipoDeMovimiento, " +
                                                                                                   "fechaCreacion, usuario) " +
                                                       "values (" + pMovimientoBolsaCarton.IdAlmacen + ", " +
                                                               "" + pMovimientoBolsaCarton.IdPasillo + ", " +
                                                               "" + pMovimientoBolsaCarton.IdNivel + ", " +
                                                               "" + pMovimientoBolsaCarton.IdPosicion + ", " +
                                                               "'" + pMovimientoBolsaCarton.Ubicacion + "', " +
                                                               "" + pMovimientoBolsaCarton.IdArticulo + ", " +
                                                               "" + (pMovimientoBolsaCarton.Completa ? "1" : "0") + ", " +
                                                               "" + pMovimientoBolsaCarton.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "'" + pMovimientoBolsaCarton.NumeroDeLote + "', " +
                                                               "'" + pMovimientoBolsaCarton.CodigoMovimiento + "', " +
                                                               "" + pMovimientoBolsaCarton.IdTipoDeMovimiento + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMovimientoBolsaCarton.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMovimientoBolsaCarton.CodigoMovimiento, ex.Message));
            }
            finally
            {
            }
            return false;
        }
        /*
        public static bool Actualizar(invMovimientoBolsaCarton pMovimientoBolsaCarton, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoBolsaCarton " +
                                                       "set IdAlmacen = " + pMovimientoBolsaCarton.IdAlmacen + ", " +
                                                           "IdPasillo = " + pMovimientoBolsaCarton.IdPasillo + ", " +
                                                           "IdNivel = " + pMovimientoBolsaCarton.IdNivel + ", " +
                                                           "IdPosicion = " + pMovimientoBolsaCarton.IdPosicion + ", " +
                                                           "Ubicacion = '" + pMovimientoBolsaCarton.Ubicacion + "', " +
                                                           "IdArticulo = " + pMovimientoBolsaCarton.IdArticulo + ", " +
                                                           "Completa = " + (pMovimientoBolsaCarton.Completa ? "1" : "0") + ", " +
                                                           "Cantidad = " + pMovimientoBolsaCarton.Cantidad.ToString().Replace(',', '.') + ", " +
                                                           "NumeroDeLote = '" + pMovimientoBolsaCarton.NumeroDeLote + "', " +
                                                           "CodigoMovimiento = '" + pMovimientoBolsaCarton.CodigoMovimiento + "', " +
                                                           "IdTipoDeMovimiento = " + pMovimientoBolsaCarton.IdTipoDeMovimiento + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoBolsaCarton.Usuario + "' " +
                                                       "where id = " + pMovimientoBolsaCarton.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoBolsaCarton.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMovimientoBolsaCarton " +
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

        public static bool Aprobar(invMovimientoBolsaCarton pMovimientoBolsaCarton, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMovimientoBolsaCarton " +
                                                       "set aprobado = 1, " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMovimientoBolsaCarton.Usuario + "' " +
                                                       "where id = " + pMovimientoBolsaCarton.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMovimientoBolsaCarton.CodigoMovimiento, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static invMovimientoBolsaCarton Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBolsaCarton " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MovimientoBolsaCarton;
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

        public static invMovimientoBolsaCarton BuscarPorCodigo(string pCodigoMovimientoBolsaCarton, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMovimientoBolsaCarton " +
                                                       "where codigoMovimientoBolsaCarton = '" + pCodigoMovimientoBolsaCarton + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    dr.Close();
                    if (!pConexion.EnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _MovimientoBolsaCarton;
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

        public static List<invMovimientoBolsaCarton> BuscarAprobados(Conexion pConexion)
        {
            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> BuscarAprobadosParaArticulo(int pIdArticulo, int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where idArticulo = " + pIdArticulo + " and " +
                      "idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> BuscarAprobadosParaArticulos(List<int> pIdsArticulos, Conexion pConexion)
        {
            if (pIdsArticulos.Count == 0)
                return new List<invMovimientoBolsaCarton>();

            string _ids = "";
            foreach (int _id in pIdsArticulos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where idArticulo in " + _ids + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> BuscarPorIdsMovimientoBolsaCarton(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<invMovimientoBolsaCarton>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where id in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> BuscarAprobadosParaAlmacen(int pIdAlmacen, Conexion pConexion)
        {
            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where idAlmacen = " + pIdAlmacen + " and " +
                      "aprobado = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> BuscarSinAprobar(Conexion pConexion)
        {
            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton " +
                "where aprobado = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMovimientoBolsaCarton> ObtenerTodos(Conexion pConexion)
        {
            List<invMovimientoBolsaCarton> _movimientos = new List<invMovimientoBolsaCarton>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMovimientoBolsaCarton", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMovimientoBolsaCarton _MovimientoBolsaCarton;
                    MapearCampos(dr, out _MovimientoBolsaCarton);
                    _movimientos.Add(_MovimientoBolsaCarton);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }*/
        #endregion

        #region Métodos privados
        /*private static void MapearCampos(MySqlDataReader pDr, out invMovimientoBolsaCarton pMovimiento)
        {
            pMovimiento = new invMovimientoBolsaCarton
            {
                IdAlmacen = int.Parse(pDr["IdAlmacen"].ToString()),
                IdPasillo = int.Parse(pDr["IdPasillo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                IdPosicion = int.Parse(pDr["IdPosicion"].ToString()),
                Ubicacion = pDr["Ubicacion"].ToString(),
                IdArticulo = int.Parse(pDr["IdArticulo"].ToString()),
                Completa = pDr["Completa"].ToString() == "True" ? true : false,
                Aprobado = pDr["aprobado"].ToString() == "True" ? true : false,
                Cantidad = decimal.Parse(pDr["Cantidad"].ToString()),
                NumeroDeLote = pDr["NumeroDeLote"].ToString(),
                CodigoMovimiento = pDr["CodigoMovimiento"].ToString(),
                IdTipoDeMovimiento = int.Parse(pDr["IdTipoDeMovimiento"].ToString()),
                FechaCreacion = pDr["FechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["FechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["FechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["FechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["Usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out invMovimientoBolsaCarton pMovimiento)
        {
            pMovimiento = new invMovimientoBolsaCarton
            {
                IdAlmacen = int.Parse(pDr["IdAlmacen"].ToString()),
                IdPasillo = int.Parse(pDr["IdPasillo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                IdPosicion = int.Parse(pDr["IdPosicion"].ToString()),
                Ubicacion = pDr["Ubicacion"].ToString(),
                IdArticulo = int.Parse(pDr["IdArticulo"].ToString()),
                Completa = pDr["Completa"].ToString() == "True" ? true : false,
                Aprobado = pDr["aprobado"].ToString() == "True" ? true : false,
                Cantidad = decimal.Parse(pDr["Cantidad"].ToString()),
                NumeroDeLote = pDr["NumeroDeLote"].ToString(),
                CodigoMovimiento = pDr["CodigoMovimiento"].ToString(),
                IdTipoDeMovimiento = int.Parse(pDr["IdTipoDeMovimiento"].ToString()),
                FechaCreacion = pDr["FechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["FechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["FechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["FechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["Usuario"].ToString()
            };
        }*/
        #endregion
    }
}