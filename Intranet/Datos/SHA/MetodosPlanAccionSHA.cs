using Dominio.SHA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SHA
{
    public partial class MetodosPlanAccionSHA
    {
        #region Métodos públicos
        public static bool Insertar(shaPlanAccion pPlanAccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into shaPlanAccion (idAccion, numeroAccion, accion, responsable, fechaInicio, fechaFin, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pPlanAccion.IdAccion + ", " +
                                                               "" + pPlanAccion.NumeroAccion + ", " +
                                                               "'" + pPlanAccion.Accion + "', " +
                                                               "'" + pPlanAccion.Responsable + "', " +
                                                               "'" + pPlanAccion.FechaInicio.ToString("yyyy-MM-dd") + "', " +
                                                               "" + (pPlanAccion.FechaFin.HasValue ? "'" + pPlanAccion.FechaFin.Value.ToString("yyyy-MM-dd") + "'" : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pPlanAccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPlanAccion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(shaPlanAccion pPlanAccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update shaPlanAccion " +
                                                       "set idAccion = " + pPlanAccion.IdAccion + ", " +
                                                           "numeroAccion = " + pPlanAccion.NumeroAccion + ", " +
                                                           "accion = '" + pPlanAccion.Accion + "', " +
                                                           "responsable = '" + pPlanAccion.Responsable + "', " +
                                                           "fechaInicio = '" + pPlanAccion.FechaInicio.ToString("yyyy-MM-dd") + ", " +
                                                           "fechaFin = '" + pPlanAccion.FechaFin.Value.ToString("yyyy-MM-dd") + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pPlanAccion.Usuario + "' " +
                                                       "where id = " + pPlanAccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPlanAccion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from shaPlanAccion " +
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

        public static bool BorrarPorIdAccion(int pIdAccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from shaPlanAccion " +
                                                       "where idAccion = " + pIdAccion, pConexion.ConexionZupla);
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

        public static shaPlanAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaPlanAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaPlanAccion _PlanAccion = new shaPlanAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        NumeroAccion = int.Parse(dr["numeroAccion"].ToString()),
                        Accion = dr["descripcionDelHallazgo"].ToString(),
                        Responsable = dr["analisisDeCausa"].ToString(),
                        FechaInicio = DateTime.Parse(dr["fechaInicio"].ToString()),
                        FechaFin = dr["fechaFin"].ToString() != "" ? DateTime.Parse(dr["fechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PlanAccion;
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
        
        public static List<shaPlanAccion> BuscarPorIdAccion(int pIdAccion, Conexion pConexion)
        {
            List<shaPlanAccion> _planAccion = new List<shaPlanAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaPlanAccion " +
                "where idAccion = " + pIdAccion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    shaPlanAccion _PlanAccion = new shaPlanAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        NumeroAccion = int.Parse(dr["numeroAccion"].ToString()),
                        Accion = dr["accion"].ToString(),
                        Responsable = dr["responsable"].ToString(),
                        FechaInicio = DateTime.Parse(dr["fechaInicio"].ToString()),
                        FechaFin = dr["fechaFin"].ToString() != "" ? DateTime.Parse(dr["fechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _planAccion.Add(_PlanAccion);
                }
                return _planAccion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<shaPlanAccion> ObtenerTodos(Conexion pConexion)
        {
            List<shaPlanAccion> _planAccion = new List<shaPlanAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaPlanAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    shaPlanAccion _PlanAccion = new shaPlanAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        NumeroAccion = int.Parse(dr["numeroAccion"].ToString()),
                        Accion = dr["descripcionDelHallazgo"].ToString(),
                        Responsable = dr["analisisDeCausa"].ToString(),
                        FechaInicio = DateTime.Parse(dr["fechaInicio"].ToString()),
                        FechaFin = dr["fechaFin"].ToString() != "" ? DateTime.Parse(dr["fechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _planAccion.Add(_PlanAccion);
                }
                return _planAccion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}