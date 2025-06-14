using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacionEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacionEvaluacion pFormacionEvaluacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacionEvaluacion (idFormacionTrabajador, idCriterio, idEscala, explique, mejora, sino, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pFormacionEvaluacion.IdFormacionTrabajador.ToString() + ", " +
                                                                "" + pFormacionEvaluacion.IdCriterio.ToString() + ", " +
                                                                "" + (pFormacionEvaluacion.IdEscala.HasValue ? pFormacionEvaluacion.IdEscala.Value.ToString() : "null") + ", " +
                                                                "'" + pFormacionEvaluacion.Explique + "', " +
                                                                "'" + pFormacionEvaluacion.Mejora + "', " +
                                                                "" + (pFormacionEvaluacion.SiNo.HasValue ? (pFormacionEvaluacion.SiNo.Value ? "1" : "0") : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacionEvaluacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacionEvaluacion.IdFormacionTrabajador + ":" + pFormacionEvaluacion.IdCriterio, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacionEvaluacion pFormacionEvaluacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionEvaluacion " +
                "set IdFormacionTrabajador = " + pFormacionEvaluacion.IdFormacionTrabajador.ToString() + ", " +
                    "IdCriterio = " + pFormacionEvaluacion.IdCriterio.ToString() + ", " +
                    "IdEscala = " + (pFormacionEvaluacion.IdEscala.HasValue ? pFormacionEvaluacion.IdEscala.Value.ToString() : "null") + ", " +
                    "Explique = '" + pFormacionEvaluacion.Explique + "', " +
                    "Mejora = '" + pFormacionEvaluacion.Mejora + "', " +
                    "SiNo = " + (pFormacionEvaluacion.SiNo.HasValue ? (pFormacionEvaluacion.SiNo.Value ? "1" : "0") : "null") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacionEvaluacion.Usuario + "' " +
                "where id = " + pFormacionEvaluacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacionEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionEvaluacion " +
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

        public static bool BorrarPorIdFormacion(int pIdFormacionTrabajador, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionEvaluacion " +
                                                       "where idFormacionTrabajador = " + pIdFormacionTrabajador + " and id > 0", pConexion.ConexionZupla);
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

        public static rrhhFormacionEvaluacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionEvaluacion _factor = new rrhhFormacionEvaluacion();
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

        public static List<rrhhFormacionEvaluacion> BuscarPorIdFormacionTrabajador(int pIdFormacionTrabajador, Conexion pConexion)
        {
            List<rrhhFormacionEvaluacion> _evaluacionesPorParticipante = new List<rrhhFormacionEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionEvaluacion " +
                                                       "where IdFormacionTrabajador = " + pIdFormacionTrabajador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionEvaluacion _evaluacionPorTrabajador = new rrhhFormacionEvaluacion();
                    MapearCampos(dr, out _evaluacionPorTrabajador);
                    _evaluacionesPorParticipante.Add(_evaluacionPorTrabajador);
                }
                return _evaluacionesPorParticipante;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhFormacionEvaluacion> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacionEvaluacion> _factores = new List<rrhhFormacionEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionEvaluacion _factor = new rrhhFormacionEvaluacion();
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

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacionEvaluacion pFormacionEvaluacion)
        {
            pFormacionEvaluacion = new rrhhFormacionEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFormacionTrabajador = int.Parse(pDr["IdFormacionTrabajador"].ToString()),
                IdCriterio = int.Parse(pDr["IdCriterio"].ToString()),
                IdEscala = pDr["IdEscala"].ToString() != "" ? int.Parse(pDr["IdEscala"].ToString()) : (int?)null,
                Explique = pDr["Explique"].ToString(),
                Mejora = pDr["Mejora"].ToString(),
                SiNo = pDr["sino"].ToString() != "" ? pDr["sino"].ToString() == "True" : (bool?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacionEvaluacion pFormacionEvaluacion)
        {
            pFormacionEvaluacion = new rrhhFormacionEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFormacionTrabajador = int.Parse(pDr["IdFormacionTrabajador"].ToString()),
                IdCriterio = int.Parse(pDr["IdCriterio"].ToString()),
                IdEscala = pDr["IdEscala"].ToString() != "" ? int.Parse(pDr["IdEscala"].ToString()) : (int?)null,
                Explique = pDr["Explique"].ToString(),
                Mejora = pDr["Mejora"].ToString(),
                SiNo = pDr["sino"].ToString() != "" ? pDr["sino"].ToString() == "True" : (bool?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        #endregion
    }
}