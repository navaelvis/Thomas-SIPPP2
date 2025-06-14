using Dominio.Mantenimiento;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Mantenimiento
{
    public partial class MetodosAusenciaMantenimiento
    {
        #region Métodos públicos
        public static bool Insertar(manAusencia pAusencia, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into manAusencia (fecha, idTrabajador, idTipoAusencia, fechaCreacion, usuario) " +
                                                       "values ('" + pAusencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pAusencia.IdTrabajador + ", " +
                                                                "" + (pAusencia.IdTipoAusencia.HasValue ? pAusencia.IdTipoAusencia.Value.ToString() : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pAusencia.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAusencia.Fecha, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(manAusencia pAusencia, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update manAusencia " +
                "set fecha = '" + pAusencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                    "idTrabajador = " + pAusencia.IdTrabajador + ", " +
                    "idTipoAusencia = " + (pAusencia.IdTipoAusencia.HasValue ? pAusencia.IdTipoAusencia.Value.ToString() : "null") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pAusencia.Usuario + "' " +
                "where id = " + pAusencia.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAusencia.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from manAusencia " +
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

        public static bool BorrarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from manAusencia " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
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

        public static manAusencia Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from manAusencia " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _calendario;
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

        public static manAusencia BuscarPorTipoAusencia(int pIdTipoAusencia, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from manAusencia " +
                                                       "where idTipoAusencia = " + pIdTipoAusencia, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _calendario;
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

        public static List<manAusencia> BuscarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            List<manAusencia> _ausencias = new List<manAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from manAusencia " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<manAusencia> BuscarPorMes(int pMes, int pAno, Conexion pConexion)
        {
            List<manAusencia> _ausencias = new List<manAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from manAusencia " +
                                                       "where month(fecha) = " + pMes + " and year(fecha) = " + pAno, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<manAusencia> BuscarPorAno(int pAno, Conexion pConexion)
        {
            List<manAusencia> _ausencias = new List<manAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from manAusencia " +
                                                       "where year(fecha) = " + pAno, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<manAusencia> ObtenerTodos(Conexion pConexion)
        {
            List<manAusencia> _ausencias = new List<manAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from manAusencia", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    manAusencia _calendario = new manAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        IdTipoAusencia = dr["idTipoAusencia"].ToString() != "" ? int.Parse(dr["idTipoAusencia"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}