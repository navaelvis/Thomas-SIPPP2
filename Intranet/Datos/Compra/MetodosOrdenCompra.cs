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
    public partial class MetodosOrdenCompra
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comOrdenCompra pOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comOrdenCompra (idProveedor, codigoOrdenCompra, fecha, solicitante, cerrada, aprobada, aprobacionTecnica, idCondicionPago, numeroOrdenCompra, impresa, idGrupoProveedor, observacion, correlativo, idRequisicion, " +
                                                                                "completa, aprobadoPor, aprobacionTecnicaPor, cancelada, canceladaPor, motivoParaCancelar, cerradoPor, fechaCreacion, fechaCreada, tasaDeCAmbio, numeroDeCotizacion, usuario) " +
                                                       "values (" + pOrdenCompra.IdProveedor + ", " +
                                                               "'" + pOrdenCompra.CodigoOrdenCompra + "', " +
                                                               "'" + pOrdenCompra.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pOrdenCompra.Solictante + "', " +
                                                               "" + (pOrdenCompra.Cerrada ? 1 : 0) + ", " +
                                                               "" + (pOrdenCompra.Aprobada ? 1 : 0) + ", " +
                                                               "" + (pOrdenCompra.AprobacionTecnica ? 1 : 0) + ", " +
                                                               "" + pOrdenCompra.IdCondicionPago + ", " +
                                                               "'" + pOrdenCompra.NumeroOrdenCompra + "', " +
                                                               "" + (pOrdenCompra.Impresa ? 1 : 0) + ", " +
                                                               "" + (pOrdenCompra.IdGrupoProveedor.HasValue ? pOrdenCompra.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                               "'" + pOrdenCompra.Observacion + "', " +
                                                               "" + pOrdenCompra.Correlativo + ", " +
                                                               "" + (pOrdenCompra.IdRequisicion.HasValue ? pOrdenCompra.IdRequisicion.Value.ToString() : "null") + ", " +
                                                               "" + (pOrdenCompra.Completa ? 1 : 0) + ", " +
                                                               "'" + pOrdenCompra.AprobadoPor + "', " +
                                                               "'" + pOrdenCompra.AprobacionTecnicaPor + "', " +
                                                               "" + (pOrdenCompra.Cancelada ? 1 : 0) + ", " +
                                                               "'" + pOrdenCompra.CanceladaPor + "', " +
                                                               "'" + pOrdenCompra.MotivoParaCancelar + "', " +
                                                               "'" + pOrdenCompra.CerradoPor + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                               "" + (pOrdenCompra.TasaDeCambio.HasValue ? pOrdenCompra.TasaDeCambio.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "'" + pOrdenCompra.NumeroDeCotizacion + "', " +
                                                           "'" + pOrdenCompra.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pOrdenCompra.NumeroOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comOrdenCompra pOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set numeroOrdenCompra = '" + pOrdenCompra.NumeroOrdenCompra + "', " +
                                                           "codigoOrdenCompra = '" + pOrdenCompra.CodigoOrdenCompra + "', " +
                                                           "idProveedor = " + pOrdenCompra.IdProveedor + ", " +
                                                           "fecha = '" + pOrdenCompra.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "solicitante = '" + pOrdenCompra.Solictante + "', " +
                                                           "cerrada = " + (pOrdenCompra.Cerrada ? 1 : 0) + ", " +
                                                           "aprobada = " + (pOrdenCompra.Aprobada ? 1 : 0) + ", " +
                                                           "aprobacionTecnica = " + (pOrdenCompra.AprobacionTecnica ? 1 : 0) + ", " +
                                                           "impresa = " + (pOrdenCompra.Impresa ? 1 : 0) + ", " +
                                                           "idGrupoProveedor = " + (pOrdenCompra.IdGrupoProveedor.HasValue ? pOrdenCompra.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                           "observacion = '" + pOrdenCompra.Observacion + "', " +
                                                           "IdRequisicion = " + (pOrdenCompra.IdRequisicion.HasValue ? pOrdenCompra.IdRequisicion.Value.ToString() : "null") + ", " +
                                                           "correlativo = " + pOrdenCompra.Correlativo + ", " +
                                                           "Completa = " + (pOrdenCompra.Completa ? 1 : 0) + ", " +
                                                           "Cancelada = " + (pOrdenCompra.Cancelada ? 1 : 0) + ", " +
                                                           "AprobadoPor = '" + pOrdenCompra.AprobadoPor + "', " +
                                                           "CanceladaPor = '" + pOrdenCompra.CanceladaPor + "', " +
                                                           "MotivoParaCancelar = '" + pOrdenCompra.MotivoParaCancelar + "', " +
                                                           "AprobacionTecnicaPor = '" + pOrdenCompra.AprobacionTecnicaPor + "', " +
                                                           "idCondicionPago = " + pOrdenCompra.IdCondicionPago + ", " +
                                                           "CerradoPor = '" + pOrdenCompra.CerradoPor + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "fechaCreada = '" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                           "tasaDeCambio = " + (pOrdenCompra.TasaDeCambio.HasValue ? pOrdenCompra.TasaDeCambio.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "numeroDeCotizacion = '" + pOrdenCompra.NumeroDeCotizacion + "', " +
                                                           "usuario = '" + pOrdenCompra.Usuario + "' " +
                                                       "where id = " + pOrdenCompra.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pOrdenCompra.NumeroOrdenCompra, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comOrdenCompra " +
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

        public static comOrdenCompra Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static comOrdenCompra Buscar(int pId)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _OrdenCompra;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static bool Aprobar(string pIdOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set aprobada = 1, " +
                                                           "fechaAprobada = '" + DateTime.Today.ToString("yyyy-MM-dd") + "' " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Aprobar(string pIdOrdenCompra, string pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set aprobada = 1, " +
                                                           "fechaAprobada = '" + DateTime.Today.ToString("yyyy-MM-dd") +  "', " +
                                                           "aprobadoPor = '" + pUsuario + "' " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Aprobar(int pIdOrdenCompra, string pUsuario)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set aprobada = 1, " +
                                                           "fechaAprobada = '" + DateTime.Today.ToString("yyyy-MM-dd") + "', " +
                                                           "aprobadoPor = '" + pUsuario + "' " +
                                                       "where id = " + pIdOrdenCompra.ToString() + "", _conexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Cancelar(string pIdOrdenCompra, string pMotivoParaCancelar, string pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set cancelada = 1, " +
                                                           "canceladaPor = '" + pUsuario + "', " +
                                                           "motivoParaCancelar = '" + pMotivoParaCancelar + "' " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool AprobacionTecnica(string pIdOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set aprobacionTecnica = 1 " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool AprobacionTecnica(string pIdOrdenCompra, string pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set aprobacionTecnica = 1 " +
                                                           "aprobacionTecnicaPor = '" + pUsuario + "' " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Cerrar(int idOrdenDeCompra, string motivoDeCierre, string usuario)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set cerrada = 1, " +
                                                           "fechaCerrada = '" + DateTime.Today.ToString("yyyy-MM-dd") + "', " +
                                                           "motivoCierre = '" + motivoDeCierre + "', " +
                                                           "cerradoPor = '" + usuario + "' " +
                                                       "where id = " + idOrdenDeCompra + "", _conexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, idOrdenDeCompra, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Cerrar(string pIdOrdenCompra, string pMotivoCierre, string pUsuario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompra " +
                                                       "set cerrada = 1, " +
                                                           "fechaCerrada = '" + DateTime.Today.ToString("yyyy-MM-dd") + "', " +
                                                           "motivoCierre = '" + pMotivoCierre + "', " +
                                                           "cerradoPor = '" + pUsuario + "' " +
                                                       "where id = " + pIdOrdenCompra + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Eliminar(int pId, Conexion pConexion)
        {
            MySqlCommand comEliminarOrden = new MySqlCommand("delete from comOrdenCompra " +
                                                       "where id = " + pId + "", pConexion.ConexionZupla);
            try
            {
                MetodosOrdenCompraDetalle.BorrarPorIdOrdenCompra(pId, pConexion);
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open(); 
                int i = comEliminarOrden.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool ExisteNumeroOrdenCompra(string pNumeroOrdenCompra, Conexion pConexion)
        {
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                                                       "where numeroOrdenCompra = '" + pNumeroOrdenCompra + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    pConexion.ConexionZupla.Close();
                    return true;
                }
                else
                {
                    pConexion.ConexionZupla.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarPorIds(List<int> pIds, Conexion pConexion)
        {
            if (pIds.Count == 0)
                return new List<comOrdenCompra>();

            string _ids = "";
            foreach (int _id in pIds)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where id in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static comOrdenCompra BuscarPorIdCondicionPago(int pIdCondicionPago, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where idCondicionPago = " + pIdCondicionPago, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static comOrdenCompra BuscarPorIdProveedor(int pIdProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where IdProveedor = " + pIdProveedor, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static comOrdenCompra BuscarPorCodigoOrdenCompra(string pCodigoOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where codigoOrdenCompra = '" + pCodigoOrdenCompra + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static comOrdenCompra BuscarPorNumeroOrdenCompra(string pNumeroOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where numeroOrdenCompra = '" + pNumeroOrdenCompra + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static comOrdenCompra BuscarPorNumeroOrdenCompra(string pNumeroOrdenCompra)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where numeroOrdenCompra = '" + pNumeroOrdenCompra + "'", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _OrdenCompra;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static comOrdenCompra BuscarAprobadaPorNumeroOrdenCompra(string pNumeroOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompra " +
                                                       "where numeroOrdenCompra = '" + pNumeroOrdenCompra + "' and " +
                                                             "aprobada = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompra;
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

        public static List<comOrdenCompra> BuscarOrdenesAbiertasSinAprobar(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where cerrada = 0 and aprobada = 0 and cancelada = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAbiertasSinAprobar()
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where cerrada = 0 and aprobada = 0 and cancelada = 0", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesPorAprobar(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where aprobada = 0 and completa = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAprobadas(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where aprobada = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAprobadasSinCancelar(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where aprobada = 1 and cerrada = 0 and cancelada = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarAprobadasPorFechaNumeroProveedor(DateTime? pFecha, string pNumeroOrdenCompra, string pProveedor, Conexion pConexion)
        {
            List<comProveedor> _proveedores = MetodosProveedor.BuscarCoincidenciasPorNombre(pProveedor, pConexion);

            string parametros = "";
            if (pFecha.HasValue)
                parametros += "fecha = '" + pFecha.Value.ToString("yyyy-MM-dd") + "' ";
            if (pNumeroOrdenCompra != "")
            {
                if (parametros == "")
                    parametros += "numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
                else
                    parametros += "and numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
            }
            if (_proveedores.Count > 0)
            {
                string _ids = "";
                foreach (comProveedor _proveedor in _proveedores)
                {
                    if (_ids == "")
                        _ids += _proveedor.Id.ToString();
                    else
                        _ids += ", " + _proveedor.Id.ToString();
                }

                if (parametros == "")
                    parametros += "idProveedor in (" + _ids + ")";
                else
                    parametros += "and idProveedor in (" + _ids + ")";
            }
                

            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where " + parametros + " and " +
                      "aprobada = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public static List<comOrdenCompra> BuscarAprobadasSinCancelarPorFechaNumeroProveedor(DateTime? pFecha, string pNumeroOrdenCompra, string pProveedor, Conexion pConexion)
        {
            List<comProveedor> _proveedores = MetodosProveedor.BuscarCoincidenciasPorNombre(pProveedor, pConexion);

            string parametros = "";
            if (pFecha.HasValue)
                parametros += "fecha = '" + pFecha.Value.ToString("yyyy-MM-dd") + "' ";
            if (pNumeroOrdenCompra != "")
            {
                if (parametros == "")
                    parametros += "numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
                else
                    parametros += "and numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
            }
            if (_proveedores.Count > 0)
            {
                string _ids = "";
                foreach (comProveedor _proveedor in _proveedores)
                {
                    if (_ids == "")
                        _ids += _proveedor.Id.ToString();
                    else
                        _ids += ", " + _proveedor.Id.ToString();
                }

                if (parametros == "")
                    parametros += "idProveedor in (" + _ids + ")";
                else
                    parametros += "and idProveedor in (" + _ids + ")";
            }


            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where " + parametros + " and " +
                      "aprobada = 1 and cerrada = 0 and cancelada = 0", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAbiertas(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where cerrada = 0 and cancelada = 0 and completa = 1", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAbiertasAprobadas()
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where cerrada = 0 and completa = 1 and aprobada = 1", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAbiertasSinAprobarPorFechaNumeroProveedor(DateTime? pFecha, string pNumeroOrdenCompra, string pProveedor, Conexion pConexion)
        {
            if (!pFecha.HasValue && pNumeroOrdenCompra == "" && pProveedor == "")
                return new List<comOrdenCompra>();

            List<comProveedor> _proveedores = MetodosProveedor.BuscarCoincidenciasPorNombre(pProveedor, pConexion);

            string parametros = "";
            if (pFecha.HasValue)
                parametros += "fecha = '" + pFecha.Value.ToString("yyyy-MM-dd") + "' ";
            if (pNumeroOrdenCompra != "")
            {
                if (parametros == "")
                    parametros += "numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
                else
                    parametros += "and numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
            }
            if (_proveedores.Count > 0)
            {
                string _ids = "";
                foreach (comProveedor _proveedor in _proveedores)
                {
                    if (_ids == "")
                        _ids += _proveedor.Id.ToString();
                    else
                        _ids += ", " + _proveedor.Id.ToString();
                }

                if (parametros == "")
                    parametros += "idProveedor in (" + _ids + ")";
                else
                    parametros += "and idProveedor in (" + _ids + ")";
            }


            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where aprobada = 0 and cancelada = 0 and " + parametros, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesPorFechaNumeroProveedor(DateTime? pFecha, string pNumeroOrdenCompra, string pProveedor, Conexion pConexion)
        {
            if (!pFecha.HasValue && pNumeroOrdenCompra == "" && pProveedor == "")
                return new List<comOrdenCompra>();

            List<comProveedor> _proveedores = MetodosProveedor.BuscarCoincidenciasPorNombre(pProveedor, pConexion);

            string parametros = "";
            if (pFecha.HasValue)
                parametros += "fecha = '" + pFecha.Value.ToString("yyyy-MM-dd") + "' ";
            if (pNumeroOrdenCompra != "")
            {
                if (parametros == "")
                    parametros += "numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
                else
                    parametros += "and numeroOrdenCompra like '%" + pNumeroOrdenCompra + "%' ";
            }
            if (_proveedores.Count > 0)
            {
                string _ids = "";
                foreach (comProveedor _proveedor in _proveedores)
                {
                    if (_ids == "")
                        _ids += _proveedor.Id.ToString();
                    else
                        _ids += ", " + _proveedor.Id.ToString();
                }

                if (parametros == "")
                    parametros += "idProveedor in (" + _ids + ")";
                else
                    parametros += "and idProveedor in (" + _ids + ")";
            }


            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where " + parametros, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> BuscarOrdenesAprobadasPorRangoDeFecha(DateTime pFechaDesde, DateTime pFechaHasta, Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra " +
                "where aprobada = 1 and fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static int BuscarCorrelativoSiguiente(Conexion pConexion)
        {
            MySqlCommand comEliminarOrden = new MySqlCommand("select max(correlativo) from comOrdenCompra ", pConexion.ConexionZupla);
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

        public static List<comOrdenCompra> ObtenerTodos()
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompra> ObtenerTodos(Conexion pConexion)
        {
            List<comOrdenCompra> _ordenesCompra = new List<comOrdenCompra>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompra", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompra _OrdenCompra = new comOrdenCompra();
                    MapearCampos(dr, out _OrdenCompra);
                    _ordenesCompra.Add(_OrdenCompra);
                }
                return _ordenesCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out comOrdenCompra pEvaluacion)
        {
            pEvaluacion = new comOrdenCompra
            {
                Id = Int32.Parse(pDr["id"].ToString()),
                CodigoOrdenCompra = pDr["codigoOrdenCompra"].ToString(),
                IdProveedor = int.Parse(pDr["idProveedor"].ToString()),
                Fecha = DateTime.Parse(pDr["fecha"].ToString()),
                Solictante = pDr["solicitante"].ToString(),
                Cerrada = pDr["cerrada"].ToString() == "True" ? true : false,
                Aprobada = pDr["aprobada"].ToString() == "True" ? true : false,
                Completa = pDr["Completa"].ToString() == "True" ? true : false,
                Cancelada = pDr["Cancelada"].ToString() == "True" ? true : false,
                AprobacionTecnica = pDr["aprobacionTecnica"].ToString() == "True" ? true : false,
                Impresa = pDr["impresa"].ToString() == "True" ? true : false,
                IdGrupoProveedor = pDr["idGrupoProveedor"].ToString() != "" ? int.Parse(pDr["idGrupoProveedor"].ToString()) : (int?)null,
                IdRequisicion = pDr["IdRequisicion"].ToString() != "" ? int.Parse(pDr["IdRequisicion"].ToString()) : (int?)null,
                Observacion = pDr["Observacion"].ToString(),
                AprobadoPor = pDr["AprobadoPor"].ToString(),
                CanceladaPor = pDr["CanceladaPor"].ToString(),
                MotivoParaCancelar = pDr["MotivoParaCancelar"].ToString(),
                AprobacionTecnicaPor = pDr["AprobacionTecnicaPor"].ToString(),
                Correlativo = pDr["Correlativo"].ToString() != "" ? int.Parse(pDr["Correlativo"].ToString()) : 0,
                FechaCreada = DateTime.Parse(pDr["fechaCreada"].ToString()),
                FechaAprobada = pDr["fechaAprobada"].ToString() != "" ? DateTime.Parse(pDr["fechaAprobada"].ToString()) : (DateTime?)null,
                FechaRecibida = pDr["fechaRecibida"].ToString() != "" ? DateTime.Parse(pDr["fechaRecibida"].ToString()) : (DateTime?)null,
                FechaCerrada = pDr["fechaCerrada"].ToString() != "" ? DateTime.Parse(pDr["fechaCerrada"].ToString()) : (DateTime?)null,
                NumeroOrdenCompra = pDr["numeroOrdenCompra"].ToString(),
                IdCondicionPago = int.Parse(pDr["idCondicionPago"].ToString()),
                CerradoPor = pDr["CerradoPor"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                TasaDeCambio = pDr["tasaDeCambio"].ToString() != "" ? decimal.Parse(pDr["tasaDeCambio"].ToString()) : (decimal?)null,
                NumeroDeCotizacion = pDr["NumeroDeCotizacion"].ToString(),
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out comOrdenCompra pEvaluacion)
        {
            pEvaluacion = new comOrdenCompra();

            pEvaluacion.Id = Int32.Parse(pDr["id"].ToString());
            pEvaluacion.CodigoOrdenCompra = pDr["codigoOrdenCompra"].ToString();
            pEvaluacion.IdProveedor = int.Parse(pDr["idProveedor"].ToString());
            pEvaluacion.Fecha = DateTime.Parse(pDr["fecha"].ToString());
            pEvaluacion.Solictante = pDr["solicitante"].ToString();
            pEvaluacion.Cerrada = pDr["cerrada"].ToString() == "True" ? true : false;
            pEvaluacion.Aprobada = pDr["aprobada"].ToString() == "True" ? true : false;
            pEvaluacion.Completa = pDr["Completa"].ToString() == "True" ? true : false;
            pEvaluacion.Cancelada = pDr["Cancelada"].ToString() == "True" ? true : false;
            pEvaluacion.AprobacionTecnica = pDr["aprobacionTecnica"].ToString() == "True" ? true : false;
            pEvaluacion.Impresa = pDr["impresa"].ToString() == "True" ? true : false;
            pEvaluacion.IdGrupoProveedor = pDr["idGrupoProveedor"].ToString() != "" ? int.Parse(pDr["idGrupoProveedor"].ToString()) : (int?)null;
            pEvaluacion.IdRequisicion = pDr["IdRequisicion"].ToString() != "" ? int.Parse(pDr["IdRequisicion"].ToString()) : (int?)null;
            pEvaluacion.Observacion = pDr["Observacion"].ToString();
            pEvaluacion.AprobadoPor = pDr["AprobadoPor"].ToString();
            pEvaluacion.CanceladaPor = pDr["CanceladaPor"].ToString();
            pEvaluacion.MotivoParaCancelar = pDr["MotivoParaCancelar"].ToString();
            pEvaluacion.AprobacionTecnicaPor = pDr["AprobacionTecnicaPor"].ToString();
            pEvaluacion.Correlativo = pDr["Correlativo"].ToString() != "" ? int.Parse(pDr["Correlativo"].ToString()) : 0;
            pEvaluacion.FechaCreada = DateTime.Parse(pDr["fechaCreada"].ToString());
            pEvaluacion.FechaAprobada = pDr["fechaAprobada"].ToString() != "" ? DateTime.Parse(pDr["fechaAprobada"].ToString()) : (DateTime?)null;
            pEvaluacion.FechaRecibida = pDr["fechaRecibida"].ToString() != "" ? DateTime.Parse(pDr["fechaRecibida"].ToString()) : (DateTime?)null;
            pEvaluacion.FechaCerrada = pDr["fechaCerrada"].ToString() != "" ? DateTime.Parse(pDr["fechaCerrada"].ToString()) : (DateTime?)null;
            pEvaluacion.NumeroOrdenCompra = pDr["numeroOrdenCompra"].ToString();
            pEvaluacion.IdCondicionPago = int.Parse(pDr["idCondicionPago"].ToString());
            pEvaluacion.CerradoPor = pDr["CerradoPor"].ToString();
            pEvaluacion.FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null;
            pEvaluacion.FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null;
            pEvaluacion.TasaDeCambio = pDr["tasaDeCambio"].ToString() != "" ? decimal.Parse(pDr["tasaDeCambio"].ToString()) : (decimal?)null;
            pEvaluacion.NumeroDeCotizacion = pDr["NumeroDeCotizacion"].ToString();
            pEvaluacion.Usuario = pDr["usuario"].ToString();
        }
        #endregion
    }
}