using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Produccion
{
    public partial class MetodosTurno
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proTurno pTurno, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proTurno (codigoTurno, descripcion, horaEntrada, horaSalida, horasEfectivas, fechaCreacion) " +
                                                       "values ('" + pTurno.CodigoTurno + "', " +
                                                                "" + (pTurno.Descripcion != null ? "'" + pTurno.Descripcion + "'" : "null") + ", " +
                                                                "'" + pTurno.HoraEntrada.ToString("c") + "', " +
                                                                "'" + pTurno.HoraSalida.ToString("c") + "', " +
                                                                "" + (pTurno.Horas != null ? pTurno.Horas.ToString() : "null") + ", " +
                                                                "" + (pTurno.FechaCreacion.HasValue ? "'" + pTurno.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTurno.CodigoTurno, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proTurno pTurno, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proTurno " +
                                                       "set codigoTurno = '" + pTurno.CodigoTurno + "', " +
                                                           "descripcion = " + (pTurno.Descripcion != null ? "'" + pTurno.Descripcion + "'" : "null") + ", " +
                                                           "horaEntrada = '" + pTurno.HoraEntrada + "', " +
                                                           "horaSalida = '" + pTurno.HoraSalida + "', " +
                                                           "horasEfectivas = " + (pTurno.Horas != null ? pTurno.Horas.ToString() : "null") + " " +
                                                       "where id = " + pTurno.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTurno.CodigoTurno, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proTurno " +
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

        public static proTurno Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoTurno, descripcion, horaEntrada, horaSalida, horasEfectivas from proTurno " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proTurno _turno = new proTurno
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoTurno = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        HoraEntrada = TimeSpan.Parse(dr[3].ToString()),
                        HoraSalida = TimeSpan.Parse(dr[4].ToString()),
                        Horas = dr[5].ToString() != "" ? Int32.Parse(dr[5].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _turno;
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

        public static List<proTurno> ObtenerTodos()
        {
            List<proTurno> _turnos = new List<proTurno>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoTurno, descripcion, horaEntrada, horaSalida, horasEfectivas from proTurno", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proTurno _turno = new proTurno
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoTurno = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        HoraEntrada = TimeSpan.Parse(dr[3].ToString()),
                        HoraSalida = TimeSpan.Parse(dr[4].ToString()),
                        Horas = dr[5].ToString() != "" ? Int32.Parse(dr[5].ToString()) : (int?)null
                    };
                    _turnos.Add(_turno);
                }
                return _turnos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proTurno> ObtenerTodos(Conexion pConexion)
        {
            List<proTurno> _turnos = new List<proTurno>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoTurno, descripcion, horaEntrada, horaSalida, horasEfectivas from proTurno", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proTurno _turno = new proTurno
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoTurno = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        HoraEntrada = TimeSpan.Parse(dr[3].ToString()),
                        HoraSalida = TimeSpan.Parse(dr[4].ToString()),
                        Horas = dr[5].ToString() != "" ? Int32.Parse(dr[5].ToString()) : (int?)null
                    };
                    _turnos.Add(_turno);
                }
                return _turnos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}