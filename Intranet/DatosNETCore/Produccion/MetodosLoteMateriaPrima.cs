using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosLoteMateriaPrima
    {
        #region Métodos públicos
        public static bool Insertar(proLoteMateriaPrima pLoteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proLoteMateriaPrima (fecha, idTurno, idTipoMateriaPrima, idLote, IdOperador, idMaquina) " +
                                                       "values ('" + pLoteMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pLoteMateriaPrima.IdTurno + ", " +
                                                                "" + pLoteMateriaPrima.IdTipoMateriaPrima + ", " +
                                                                "" + pLoteMateriaPrima.IdLote + ", " +
                                                                "" + pLoteMateriaPrima.IdOperador + ", " +
                                                                "" + pLoteMateriaPrima.IdMaquina + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pLoteMateriaPrima.IdTipoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proLoteMateriaPrima pLoteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proLoteMateriaPrima " +
                                                       "set fecha = '" + pLoteMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "IdTurno = " + pLoteMateriaPrima.IdTurno + ", " +
                                                           "IdTipoMateriaPrima = " + pLoteMateriaPrima.IdTipoMateriaPrima + ", " +
                                                           "IdLote = " + pLoteMateriaPrima.IdLote + ", " +
                                                           "IdOperador = " + pLoteMateriaPrima.IdOperador + ", " +
                                                           "IdMaquina = " + pLoteMateriaPrima.IdMaquina + " " +
                                                       "where id = " + pLoteMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pLoteMateriaPrima.IdTipoMateriaPrima, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteMateriaPrima " +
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

        public static bool BorrarPorIdProduccionBobina(int pIdProduccionBobina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteMateriaPrima " +
                                                       "where id = " + pIdProduccionBobina, pConexion.ConexionZupla);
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

        public static List<proLoteMateriaPrima> Buscar(int pId, Conexion pConexion)
        {
            List<proLoteMateriaPrima> _detalles = new List<proLoteMateriaPrima>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteMateriaPrima _LoteMateriaPrima = new proLoteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdLote = int.Parse(dr["IdLote"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdMaquina = int.Parse(dr["IdMaquina"].ToString())
                    };
                    _detalles.Add(_LoteMateriaPrima);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteMateriaPrima> BuscarPorFechaTurnoMaquina(DateTime pFecha, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proLoteMateriaPrima> _detalles = new List<proLoteMateriaPrima>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteMateriaPrima " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteMateriaPrima _LoteMateriaPrima = new proLoteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdLote = int.Parse(dr["IdLote"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdMaquina = int.Parse(dr["IdMaquina"].ToString())
                    };
                    _detalles.Add(_LoteMateriaPrima);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteMateriaPrima> BuscarPorFechaTurnoMaquinaOperador(DateTime pFecha, int pIdTurno, int pIdMaquina, int pIdOperador, Conexion pConexion)
        {
            List<proLoteMateriaPrima> _detalles = new List<proLoteMateriaPrima>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteMateriaPrima " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idOperador = " + pIdOperador + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteMateriaPrima _LoteMateriaPrima = new proLoteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdLote = int.Parse(dr["IdLote"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdMaquina = int.Parse(dr["IdMaquina"].ToString())
                    };
                    _detalles.Add(_LoteMateriaPrima);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<proLoteMateriaPrima> _LoteMateriaPrimas = new List<proLoteMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proLoteMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proLoteMateriaPrima _LoteMateriaPrima = new proLoteMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdLote = int.Parse(dr["IdLote"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdMaquina = int.Parse(dr["IdMaquina"].ToString())
                    };
                    _LoteMateriaPrimas.Add(_LoteMateriaPrima);
                }
                return _LoteMateriaPrimas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}