using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacion
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacion pFormacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacion (fechaInicio, fechaFin, idTutor, tutor, descripcion, lugar, idEmpresa, empresa, duracion, idEstado, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values ('" + pFormacion.FechaInicio.ToString("yyyyMMdd") + "', " +
                                                                "'" + pFormacion.FechaFin.ToString("yyyyMMdd") + "', " +
                                                                "" + (pFormacion.IdTutor.HasValue ? pFormacion.IdTutor.Value.ToString() : "null") + ", " +
                                                                "'" + pFormacion.Tutor + "', " +
                                                                "'" + pFormacion.Descripcion + "', " +
                                                                "'" + pFormacion.Lugar + "', " +
                                                                "" + (pFormacion.IdEmpresa.HasValue ? pFormacion.IdEmpresa.Value.ToString() : "null") + ", " +
                                                                "'" + pFormacion.Empresa + "', " +
                                                                "'" + pFormacion.Duracion + "', " +
                                                                "" + pFormacion.IdEstado + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacion.Descripcion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacion pFormacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacion " +
                "set FechaInicio = '" + pFormacion.FechaInicio.ToString("yyyyMMdd") + "', " +
                    "FechaFin = '" + pFormacion.FechaFin.ToString("yyyyMMdd") + "', " +
                    "IdTutor = " + (pFormacion.IdTutor.HasValue ? pFormacion.IdTutor.Value.ToString() : "null") + ", " +
                    "Tutor = '" + pFormacion.Tutor + "', " +
                    "Descripcion = '" + pFormacion.Descripcion + "', " +
                    "Lugar = '" + pFormacion.Lugar + "', " +
                    "IdEmpresa = " + (pFormacion.IdEmpresa.HasValue ? pFormacion.IdEmpresa.Value.ToString() : "null") + ", " +
                    "Empresa = '" + pFormacion.Empresa + "', " +
                    "Duracion = '" + pFormacion.Duracion + "', " +
                    "IdEstado = " + pFormacion.IdEstado + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacion.Usuario + "' " +
                "where id = " + pFormacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacion " +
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

        public static rrhhFormacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacion _factor = new rrhhFormacion();
                    MapearCampos(dr, out _factor);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _factor;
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

        public static rrhhFormacion BuscarPorDescripcion(string pDescripcion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacion " +
                                                       "where descripcion = '" + pDescripcion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacion _factor = new rrhhFormacion();
                    MapearCampos(dr, out _factor);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _factor;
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

        public static List<rrhhFormacion> BuscarPorFormacionTrabajador(int pIdFormacion, int _pIdTrabajador, Conexion pConexion)
        {
            List<rrhhFormacion> _factores = new List<rrhhFormacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacion _factor = new rrhhFormacion();
                    MapearCampos(dr, out _factor);
                    _factores.Add(_factor);
                }
                return _factores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhFormacion> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacion> _factores = new List<rrhhFormacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacion _factor = new rrhhFormacion();
                    MapearCampos(dr, out _factor);
                    _factores.Add(_factor);
                }
                return _factores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con transacción
        public static bool Actualizar(rrhhFormacion pFormacion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacion " +
                "set FechaInicio = '" + pFormacion.FechaInicio.ToString("yyyyMMdd") + "', " +
                    "FechaFin = '" + pFormacion.FechaFin.ToString("yyyyMMdd") + "', " +
                    "Tutor = '" + pFormacion.Tutor + "', " +
                    "Descripcion = '" + pFormacion.Descripcion + "', " +
                    "Lugar = '" + pFormacion.Lugar + "', " +
                    "Empresa = '" + pFormacion.Empresa + "', " +
                    "Duracion = '" + pFormacion.Duracion + "', " +
                    "IdEstado = " + pFormacion.IdEstado + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacion.Usuario + "' " +
                "where id = " + pFormacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacion pFormacion)
        {
            pFormacion = new rrhhFormacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                FechaInicio = DateTime.Parse(pDr["FechaInicio"].ToString()),
                FechaFin = DateTime.Parse(pDr["FechaFin"].ToString()),
                IdTutor = pDr["IdTutor"].ToString() != "" ? int.Parse(pDr["IdTutor"].ToString()) : (int?)null,
                Tutor = pDr["Tutor"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Lugar = pDr["Lugar"].ToString(),
                IdEmpresa = pDr["IdEmpresa"].ToString() != "" ? int.Parse(pDr["IdEmpresa"].ToString()) : (int?)null,
                Empresa = pDr["Empresa"].ToString(),
                Duracion = pDr["Duracion"].ToString(),
                IdEstado = int.Parse(pDr["IdEstado"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacion pFormacion)
        {
            pFormacion = new rrhhFormacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                FechaInicio = DateTime.Parse(pDr["FechaInicio"].ToString()),
                FechaFin = DateTime.Parse(pDr["FechaFin"].ToString()),
                Tutor = pDr["Tutor"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Lugar = pDr["Lugar"].ToString(),
                Empresa = pDr["Empresa"].ToString(),
                Duracion = pDr["Duracion"].ToString(),
                IdEstado = int.Parse(pDr["IdEstado"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}