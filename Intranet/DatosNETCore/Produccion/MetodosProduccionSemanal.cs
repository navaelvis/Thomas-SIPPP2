using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionSemanal
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionSemanal pProduccionSemanal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionSemanal (idTurno, idMaquina, idProducto, idPlanta, cajasProgramadas, fechaDesde, fechaHasta, fechaCreacion) " +
                                                       "values (" + pProduccionSemanal.IdTurno + ", " +
                                                                "" + pProduccionSemanal.IdMaquina + ", " +
                                                                "" + pProduccionSemanal.IdProducto + ", " +
                                                                "" + pProduccionSemanal.IdPlanta + ", " +
                                                                "" + pProduccionSemanal.CajasProgramadas + ", " +
                                                                "'" + pProduccionSemanal.FechaDesde.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + pProduccionSemanal.FechaHasta.ToString("yyyy-MM-dd") + "'" + ", " +
                                                                "" + (pProduccionSemanal.FechaCreacion.HasValue ? "'" + pProduccionSemanal.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionSemanal.IdMaquina + ":" + pProduccionSemanal.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionSemanal pProduccionSemanal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionSemanal " +
                                                       "set cajasProgramadas = " + pProduccionSemanal.CajasProgramadas + " " +
                                                       "where idTurno = " + pProduccionSemanal.IdTurno + " and " +
                                                             "idMaquina = " + pProduccionSemanal.IdMaquina + " and " +
                                                             //"idProducto = " + pProduccionSemanal.IdTurno + " and " +
                                                             "idPlanta = " + pProduccionSemanal.IdPlanta + " and " +
                                                             "fechaDesde = '" + pProduccionSemanal.FechaDesde.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionSemanal.IdMaquina + ":" + pProduccionSemanal.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionSemanal " +
                                                       "where id = " + pIdProduccion + "", pConexion.ConexionZupla);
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

        public static proProduccionSemanal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idTurno, idMaquina, idProducto, cajasProgramadas, fechaDesde, fechaHasta, idPlanta from proProduccionSemanal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionSemanal _ProduccionSemanal = new proProduccionSemanal
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        CajasProgramadas = Int32.Parse(dr["cajasProgramadas"].ToString()),
                        FechaDesde = DateTime.Parse(dr["fechaDesde"].ToString()),
                        FechaHasta = DateTime.Parse(dr["fechaHasta"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionSemanal;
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

        public static List<proProduccionSemanal> BuscarPorRangoFechaPlanta(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionSemanal> _produccionesSemanal = new List<proProduccionSemanal>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idTurno, idMaquina, idProducto, cajasProgramadas, fechaDesde, fechaHasta, idPlanta from proProduccionSemanal " +
                                                       "where idPlanta = " + pIdPlanta + " and fechaDesde >= '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and fechaHasta <= '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionSemanal _Produccion = new proProduccionSemanal
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        CajasProgramadas = Int32.Parse(dr["cajasProgramadas"].ToString()),
                        FechaDesde = DateTime.Parse(dr["fechaDesde"].ToString()),
                        FechaHasta = DateTime.Parse(dr["fechaHasta"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString())
                    };
                    _produccionesSemanal.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionesSemanal;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionSemanal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionSemanal> _ProduccionSemanals = new List<proProduccionSemanal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idTurno, idMaquina, idProducto, cajasProgramadas, fechaDesde, fechaHasta, idPlanta from proProduccionSemanal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionSemanal _ProduccionSemanal = new proProduccionSemanal
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        CajasProgramadas = Int32.Parse(dr["cajasProgramadas"].ToString()),
                        FechaDesde = DateTime.Parse(dr["fechaDesde"].ToString()),
                        FechaHasta = DateTime.Parse(dr["fechaHasta"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString())
                    };
                    _ProduccionSemanals.Add(_ProduccionSemanal);
                }
                return _ProduccionSemanals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}