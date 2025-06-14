using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosAusencias
    {
        #region Métodos públicos
        public static bool Insertar(rrhhAusencia pAusencia, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhAusencia (fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, usuario) " +
                                                       "values ('" + pAusencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pAusencia.IdPlanta + ", " +
                                                                "" + pAusencia.IdTurno + ", " +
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

        public static bool Actualizar(rrhhAusencia pAusencia, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhAusencia " +
                "set fecha = '" + pAusencia.Fecha.ToString("yyyy-MM-dd") + "', " +
                    "idPlanta = " + pAusencia.IdPlanta + ", " +
                    "idTurno = " + pAusencia.IdTurno + ", " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhAusencia " +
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

        public static bool BorrarPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhAusencia " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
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

        public static rrhhAusencia Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from rrhhAusencia " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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

        public static rrhhAusencia BuscarPorTipoAusencia(int pIdTipoAusencia, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from rrhhAusencia " +
                                                       "where idTipoAusencia = " + pIdTipoAusencia, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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

        public static List<rrhhAusencia> BuscarPorFechaPlanta(DateTime pFecha, int pIdPlanta, Conexion pConexion)
        {
            List<rrhhAusencia> _ausencias = new List<rrhhAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from rrhhAusencia " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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

        public static List<rrhhAusencia> BuscarPorMesPlanta(int pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<rrhhAusencia> _ausencias = new List<rrhhAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from rrhhAusencia " +
                                                       "where month(fecha) = " + pMes + " and year(fecha) = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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

        public static List<rrhhAusencia> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<rrhhAusencia> _ausencias = new List<rrhhAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario " +
                                                       "from rrhhAusencia " +
                                                       "where year(fecha) = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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

        public static List<rrhhAusencia> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhAusencia> _ausencias = new List<rrhhAusencia>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, idPlanta, idTurno, idTrabajador, idTipoAusencia, fechaCreacion, fechaModificacion, usuario from rrhhAusencia", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhAusencia _calendario = new rrhhAusencia
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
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