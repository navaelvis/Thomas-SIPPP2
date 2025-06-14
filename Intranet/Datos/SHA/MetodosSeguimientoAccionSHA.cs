using Dominio.SHA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SHA
{
    public partial class MetodosSeguimientoAccionSHA
    {
        #region Métodos públicos
        public static bool Insertar(shaSeguimientoAccion pSeguimientoAccionSHA, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into shaSeguimientoAccion (idAccionSHA, comentario, porcentajeDeAvance, fecha, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pSeguimientoAccionSHA.IdAccionSHA + ", " +
                                                               "'" + pSeguimientoAccionSHA.Comentario + "', " +
                                                               "" + pSeguimientoAccionSHA.PorcentajeDeAvance + ", " +
                                                               "'" + pSeguimientoAccionSHA.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pSeguimientoAccionSHA.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pSeguimientoAccionSHA.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(shaSeguimientoAccion pSeguimientoAccionSHA, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update shaSeguimientoAccion " +
                                                       "set idAccionSHA = " + pSeguimientoAccionSHA.IdAccionSHA + ", " +
                                                           "comentario = '" + pSeguimientoAccionSHA.Comentario + "', " +
                                                           "porcentajeDeAvance = " + pSeguimientoAccionSHA.PorcentajeDeAvance + ", " +
                                                           "fecha = '" + pSeguimientoAccionSHA.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pSeguimientoAccionSHA.Usuario + "' " +
                                                       "where id = " + pSeguimientoAccionSHA.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pSeguimientoAccionSHA.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from shaSeguimientoAccion " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from shaSeguimientoAccion " +
                                                       "where idAccionSHA = " + pIdAccion, pConexion.ConexionZupla);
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

        public static shaSeguimientoAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaSeguimientoAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaSeguimientoAccion _SeguimientoAccionSHA = new shaSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccionSHA = int.Parse(dr["idAccionSHA"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _SeguimientoAccionSHA;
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

        public static List<shaSeguimientoAccion> BuscarPorIdAccion(int pIdAccion, Conexion pConexion)
        {
            List<shaSeguimientoAccion> _almacens = new List<shaSeguimientoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaSeguimientoAccion " +
                "where idAccionSHA = " + pIdAccion, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    shaSeguimientoAccion _SeguimientoAccionSHA = new shaSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccionSHA = int.Parse(dr["idAccionSHA"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_SeguimientoAccionSHA);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<shaSeguimientoAccion> ObtenerTodos(Conexion pConexion)
        {
            List<shaSeguimientoAccion> _almacens = new List<shaSeguimientoAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaSeguimientoAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    shaSeguimientoAccion _SeguimientoAccionSHA = new shaSeguimientoAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdAccionSHA = int.Parse(dr["idAccionSHA"].ToString()),
                        Comentario = dr["comentario"].ToString(),
                        PorcentajeDeAvance = int.Parse(dr["porcentajeDeAvance"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_SeguimientoAccionSHA);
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