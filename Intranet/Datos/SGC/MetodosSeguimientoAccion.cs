using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosSeguimientoAccion
    {
        #region Métodos públicos
        public static bool Insertar(sgcSeguimientoAccion pSeguimientoAccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcSeguimientoAccion (idAccion, comentario, porcentajeDeAvance, fecha, extensionDeFechaFin, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pSeguimientoAccion.IdAccion + ", " +
                                                               "'" + pSeguimientoAccion.Comentario + "', " +
                                                               "" + pSeguimientoAccion.PorcentajeDeAvance + ", " +
                                                               "'" + pSeguimientoAccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + (pSeguimientoAccion.ExtensionDeFechaFin.HasValue ? "'" + pSeguimientoAccion.ExtensionDeFechaFin.Value.ToString("yyyy-MM-dd") + "'" : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pSeguimientoAccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pSeguimientoAccion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcSeguimientoAccion pSeguimientoAccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcSeguimientoAccion " +
                                                       "set idAccion = " + pSeguimientoAccion.IdAccion + ", " +
                                                           "comentario = '" + pSeguimientoAccion.Comentario + "', " +
                                                           "porcentajeDeAvance = " + pSeguimientoAccion.PorcentajeDeAvance + ", " +
                                                           "fecha = '" + pSeguimientoAccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "ExtensionDeFechaFin = " + (pSeguimientoAccion.ExtensionDeFechaFin.HasValue ? "'" + pSeguimientoAccion.ExtensionDeFechaFin.Value + "'" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pSeguimientoAccion.Usuario + "' " +
                                                       "where id = " + pSeguimientoAccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pSeguimientoAccion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcSeguimientoAccion " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcSeguimientoAccion " +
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

        public static sgcSeguimientoAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcSeguimientoAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcSeguimientoAccion _SeguimientoAccion = new sgcSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        ExtensionDeFechaFin = dr["ExtensionDeFechaFin"].ToString() != "" ? DateTime.Parse(dr["ExtensionDeFechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _SeguimientoAccion;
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

        public static List<sgcSeguimientoAccion> BuscarPorIdAccion(int pIdAccion, Conexion pConexion)
        {
            List<sgcSeguimientoAccion> _almacens = new List<sgcSeguimientoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcSeguimientoAccion " +
                "where idAccion = " + pIdAccion, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcSeguimientoAccion _SeguimientoAccion = new sgcSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        ExtensionDeFechaFin = dr["ExtensionDeFechaFin"].ToString() != "" ? DateTime.Parse(dr["ExtensionDeFechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_SeguimientoAccion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcSeguimientoAccion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcSeguimientoAccion> _almacens = new List<sgcSeguimientoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcSeguimientoAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcSeguimientoAccion _SeguimientoAccion = new sgcSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccion = int.Parse(dr["idAccion"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        ExtensionDeFechaFin = dr["ExtensionDeFechaFin"].ToString() != "" ? DateTime.Parse(dr["ExtensionDeFechaFin"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_SeguimientoAccion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}