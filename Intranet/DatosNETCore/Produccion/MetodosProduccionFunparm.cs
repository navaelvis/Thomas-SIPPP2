using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionFunparm
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionFunparm pProduccionFunparm, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionFunparm (idMaquina, cajasProducidas, idProducto, fecha, fechaCreacion, idPlanta) " +
                                                       "values (" + pProduccionFunparm.IdMaquina + ", " +
                                                                "" + pProduccionFunparm.CajasProducidas + ", " +
                                                                "" + pProduccionFunparm.IdProducto + ", " +
                                                                "'" + pProduccionFunparm.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pProduccionFunparm.IdPlanta.HasValue ? pProduccionFunparm.IdPlanta.Value.ToString() : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionFunparm.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionFunparm pProduccionFunparm, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionFunparm " +
                                                       "set idMaquina = " + pProduccionFunparm.IdMaquina + ", " +
                                                           "idProducto = " + pProduccionFunparm.IdProducto + ", " +
                                                           "cajasProducidas = " + pProduccionFunparm.CajasProducidas + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "idPlanta = " + (pProduccionFunparm.IdPlanta.HasValue ? pProduccionFunparm.IdPlanta.Value.ToString() : "null") + " " +
                                                       "where id = " + pProduccionFunparm.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionFunparm.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionFunparm " +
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

        public static proProduccionFunparm Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionFunparm;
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

        public static List<proProduccionFunparm> BuscarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            List<proProduccionFunparm> _ProduccionFunparms = new List<proProduccionFunparm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _ProduccionFunparms.Add(_ProduccionFunparm);
                }
                return _ProduccionFunparms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionFunparm> BuscarPorFechaPlanta(DateTime pFecha, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionFunparm> _ProduccionFunparms = new List<proProduccionFunparm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idPlanta = " + pIdPlanta + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _ProduccionFunparms.Add(_ProduccionFunparm);
                }
                return _ProduccionFunparms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionFunparm> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionFunparm> _ProduccionFunparms = new List<proProduccionFunparm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm " +
                                                       "where year(fecha) = " + pAno + " and " +
                                                             "idPlanta = " + pIdPlanta + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _ProduccionFunparms.Add(_ProduccionFunparm);
                }
                return _ProduccionFunparms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionFunparm> BuscarPorRangoFechaPlanta(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionFunparm> _ProduccionFunparms = new List<proProduccionFunparm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm " +
                                                       "where fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "' and " +
                                                             "idPlanta = " + pIdPlanta + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _ProduccionFunparms.Add(_ProduccionFunparm);
                }
                return _ProduccionFunparms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionFunparm> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionFunparm> _ProduccionFunparms = new List<proProduccionFunparm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, cajasProducidas, fecha, idProducto, fechaCreacion, fechaModificacion, idPlanta from proProduccionFunparm", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionFunparm _ProduccionFunparm = new proProduccionFunparm
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = Int32.Parse(dr[2].ToString()),
                        Fecha = DateTime.Parse(dr[3].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _ProduccionFunparms.Add(_ProduccionFunparm);
                }
                return _ProduccionFunparms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}