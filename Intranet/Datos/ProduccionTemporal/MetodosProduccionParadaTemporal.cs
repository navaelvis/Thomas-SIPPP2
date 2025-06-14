using Datos;
using Dominio.ProduccionTemporal;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.ProduccionTemporal
{
    public partial class MetodosProduccionParadaTemporal
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionParadaTemporal pProduccionParadaTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionParadaTemporal (idPlanta, fecha, idTurno, idMaquina, idCausaParada, observacion, horaParada, horaArranque, tiempoParada, fechaCreacion, usuario) " +
                                                       "values (" + pProduccionParadaTemporal.IdPlanta + ", " +
                                                                "'" + pProduccionParadaTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pProduccionParadaTemporal.IdTurno + ", " +
                                                                "" + pProduccionParadaTemporal.IdMaquina + ", " +
                                                                "" + pProduccionParadaTemporal.IdCausaParada + ", " +
                                                                "'" + pProduccionParadaTemporal.Observacion + "', " +
                                                                "'" + pProduccionParadaTemporal.HoraParada.ToString() + "', " +
                                                                "" + (pProduccionParadaTemporal.HoraArranque.HasValue ? "'" + pProduccionParadaTemporal.HoraArranque.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pProduccionParadaTemporal.TiempoParada.HasValue ? pProduccionParadaTemporal.TiempoParada.Value.ToString() : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionParadaTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionParadaTemporal.Id, "MetodosProduccionParadaTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionParadaTemporal pProduccionParadaTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionParadaTemporal " +
                                                       "set idPlanta = " + pProduccionParadaTemporal.IdPlanta + ", " +
                                                           "fecha = '" + pProduccionParadaTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pProduccionParadaTemporal.IdTurno + ", " +
                                                           "idMaquina = " + pProduccionParadaTemporal.IdMaquina + ", " +
                                                           "idCausaParada = " + pProduccionParadaTemporal.IdCausaParada + ", " +
                                                           "observacion = '" + pProduccionParadaTemporal.Observacion + "', " +
                                                           "horaParada = '" + pProduccionParadaTemporal.HoraParada.ToString() + "', " +
                                                           "horaArranque = " + (pProduccionParadaTemporal.HoraArranque.HasValue ? "'" + pProduccionParadaTemporal.HoraArranque.Value.ToString() + "'" : "null") + ", " +
                                                           "tiempoParada = " + (pProduccionParadaTemporal.TiempoParada.HasValue ? pProduccionParadaTemporal.TiempoParada.Value.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionParadaTemporal.Usuario + "' " +
                                                       "where id = " + pProduccionParadaTemporal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionParadaTemporal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionParadaTemporal " +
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

        public static proProduccionParadaTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionParadaTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionParadaTemporal _ProduccionParadaTemporal = new proProduccionParadaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdCausaParada = int.Parse(dr["IdCausaParada"].ToString()),
                        Observacion = dr["Observacion"].ToString(),
                        HoraParada = TimeSpan.Parse(dr["HoraParada"].ToString()),
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        TiempoParada = dr["TiempoParada"].ToString() != "" ? int.Parse(dr["fechaCreacion"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionParadaTemporal;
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

        public static List<proProduccionParadaTemporal> BuscarPorFechaPlantaMaquina(DateTime pFecha, int pIdPlanta, int pIdMaquina, Conexion pConexion)
        {
            List<proProduccionParadaTemporal> _ProduccionParadaTemporals = new List<proProduccionParadaTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionParadaTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionParadaTemporal _ProduccionParadaTemporal = new proProduccionParadaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdCausaParada = int.Parse(dr["IdCausaParada"].ToString()),
                        Observacion = dr["Observacion"].ToString(),
                        HoraParada = TimeSpan.Parse(dr["HoraParada"].ToString()),
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        TiempoParada = dr["TiempoParada"].ToString() != "" ? int.Parse(dr["tiempoParada"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionParadaTemporals.Add(_ProduccionParadaTemporal);
                }
                return _ProduccionParadaTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionParadaTemporal> BuscarPorFechaPlantaTurno(DateTime pFecha, int pIdPlanta, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionParadaTemporal> _ProduccionParadaTemporals = new List<proProduccionParadaTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionParadaTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionParadaTemporal _ProduccionParadaTemporal = new proProduccionParadaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdCausaParada = int.Parse(dr["IdCausaParada"].ToString()),
                        Observacion = dr["Observacion"].ToString(),
                        HoraParada = TimeSpan.Parse(dr["HoraParada"].ToString()),
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        TiempoParada = dr["TiempoParada"].ToString() != "" ? int.Parse(dr["tiempoParada"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionParadaTemporals.Add(_ProduccionParadaTemporal);
                }
                return _ProduccionParadaTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionParadaTemporal> BuscarPorFechaPlantaMaquinaTurno(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionParadaTemporal> _ProduccionParadaTemporals = new List<proProduccionParadaTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionParadaTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionParadaTemporal _ProduccionParadaTemporal = new proProduccionParadaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdCausaParada = int.Parse(dr["IdCausaParada"].ToString()),
                        Observacion = dr["Observacion"].ToString(),
                        HoraParada = TimeSpan.Parse(dr["HoraParada"].ToString()),
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        TiempoParada = dr["TiempoParada"].ToString() != "" ? int.Parse(dr["tiempoParada"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionParadaTemporals.Add(_ProduccionParadaTemporal);
                }
                return _ProduccionParadaTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionParadaTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionParadaTemporal> _ProduccionParadaTemporals = new List<proProduccionParadaTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionParadaTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionParadaTemporal _ProduccionParadaTemporal = new proProduccionParadaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdCausaParada = int.Parse(dr["IdCausaParada"].ToString()),
                        Observacion = dr["Observacion"].ToString(),
                        HoraParada = TimeSpan.Parse(dr["HoraParada"].ToString()),
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        TiempoParada = dr["TiempoParada"].ToString() != "" ? int.Parse(dr["tiempoParada"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionParadaTemporals.Add(_ProduccionParadaTemporal);
                }
                return _ProduccionParadaTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}