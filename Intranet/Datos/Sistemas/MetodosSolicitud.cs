using Dominio.Sistemas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Sistemas
{
    public partial class MetodosSolicitud
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(sisSolicitud pSolicitud, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sisSolicitud (idtrabajador, solicitante, referencia, descripcion, fechaDeSolicitud, estado, fechaInicio, fechaFin, observacion, fechaCreacion, usuario) " +
                                                       "values (" + pSolicitud.IdTrabajador + ", " +
                                                                "'" + pSolicitud.Solicitante + "', " +
                                                                "'" + pSolicitud.Referencia + "', " +
                                                                "'" + pSolicitud.Descripcion + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + pSolicitud.Estado + "', " +
                                                                "" + (pSolicitud.FechaInicio.HasValue ? "'" + pSolicitud.FechaInicio.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                                "" + (pSolicitud.FechaFin.HasValue ? "'" + pSolicitud.FechaFin.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                                "'" + pSolicitud.Observacion + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pSolicitud.Usuario + "')", pConexion.ConexionZupla);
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
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pSolicitud.Solicitante, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sisSolicitud pSolicitud, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sisSolicitud " +
                "set Referencia = '" + pSolicitud.Referencia + "', " +
                    "descripcion = '" + pSolicitud.Descripcion + "', " +
                    "FechaDeSolicitud = '" + pSolicitud.FechaDeSolicitud.ToString("yyyy-MM-dd") + "', " +
                    "estado = '" + pSolicitud.Estado + "', " +
                    "fechaInicio = " + (pSolicitud.FechaInicio.HasValue ? "'" + pSolicitud.FechaInicio.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'": "null") + ", " +
                    "fechaFin = " + (pSolicitud.FechaFin.HasValue ? "'" + pSolicitud.FechaFin.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                    "Observacion = '" + pSolicitud.Observacion + "', " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pSolicitud.Usuario + "' " +
                "where id = " + pSolicitud.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pSolicitud.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sisSolicitud " +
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

        public static sisSolicitud Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sisSolicitud " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _aspecto;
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

        public static sisSolicitud Buscar(int pId)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sisSolicitud " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _aspecto;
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

        public static List<sisSolicitud> BuscarPorSolicitante(string pSolicitante, Conexion pConexion)
        {
            List<sisSolicitud> _aspectoes = new List<sisSolicitud>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sisSolicitud " +
                "where solicitante = '" + pSolicitante + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sisSolicitud> BuscarPorIdTrabajador(int pIdTrabajador)
        {
            List<sisSolicitud> _aspectoes = new List<sisSolicitud>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sisSolicitud " +
                "where idTrabajador = " + pIdTrabajador + "", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sisSolicitud> ObtenerNoCerrada()
        {
            List<sisSolicitud> _aspectoes = new List<sisSolicitud>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sisSolicitud " +
                "where estado <> 'Cerrada'", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sisSolicitud> ObtenerTodos(Conexion pConexion)
        {
            List<sisSolicitud> _aspectoes = new List<sisSolicitud>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sisSolicitud", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public static List<sisSolicitud> ObtenerTodos()
        {
            List<sisSolicitud> _aspectoes = new List<sisSolicitud>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sisSolicitud", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sisSolicitud _aspecto = new sisSolicitud();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sisSolicitud pSolicitud)
        {
            pSolicitud = new sisSolicitud
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Solicitante = pDr["Solicitante"].ToString(),
                Referencia = pDr["Referencia"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                FechaDeSolicitud = DateTime.Parse(pDr["FechaDeSolicitud"].ToString()),
                Estado = pDr["Estado"].ToString(),
                FechaInicio = pDr["FechaInicio"].ToString() != "" ? DateTime.Parse(pDr["FechaInicio"].ToString()) : (DateTime?)null,
                FechaFin = pDr["FechaFin"].ToString() != "" ? DateTime.Parse(pDr["FechaFin"].ToString()) : (DateTime?)null,
                Observacion = pDr["Observacion"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out sisSolicitud pSolicitud)
        {
            pSolicitud = new sisSolicitud
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Solicitante = pDr["Solicitante"].ToString(),
                Referencia = pDr["Referencia"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                FechaDeSolicitud = DateTime.Parse(pDr["FechaDeSolicitud"].ToString()),
                Estado = pDr["Estado"].ToString(),
                FechaInicio = pDr["FechaInicio"].ToString() != "" ? DateTime.Parse(pDr["FechaInicio"].ToString()) : (DateTime?)null,
                FechaFin = pDr["FechaFin"].ToString() != "" ? DateTime.Parse(pDr["FechaFin"].ToString()) : (DateTime?)null,
                Observacion = pDr["Observacion"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}
