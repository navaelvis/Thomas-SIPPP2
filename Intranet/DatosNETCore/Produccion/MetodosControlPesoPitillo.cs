using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.Produccion
{
    public partial class MetodosControlPesoPitillo
    {
        #region Métodos públicos
        public static bool Insertar(proControlPesoPitillo pControlPesoPitillo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proControlPesoPitillo (fecha, idTurno, idMaquina, idOperador, idProduccion, pesoDeBulto, " +
                                                                                       "aprobado, " +
                                                                                       "fechaCreacion,  usuario) " +
                                                       "values ('" + pControlPesoPitillo.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pControlPesoPitillo.IdTurno + ", " +
                                                               "" + pControlPesoPitillo.IdMaquina + ", " +
                                                               "" + pControlPesoPitillo.IdOperador + ", " +
                                                               "" + (pControlPesoPitillo.IdProduccion.HasValue ? "" + pControlPesoPitillo.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                               "" + pControlPesoPitillo.PesoDeBulto.ToString().Replace(",", ".") + ", " +
                                                               "" + (pControlPesoPitillo.Aprobado ? "1" : "0") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pControlPesoPitillo.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pControlPesoPitillo.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proControlPesoPitillo pControlPesoPitillo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proControlPesoPitillo " +
                                                       "set fecha = '" + pControlPesoPitillo.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pControlPesoPitillo.IdTurno + ", " +
                                                           "idMaquina = " + pControlPesoPitillo.IdMaquina + ", " +
                                                           "idOperador = " + pControlPesoPitillo.IdOperador + ", " +
                                                           "idProduccion = " + (pControlPesoPitillo.IdProduccion.HasValue ? pControlPesoPitillo.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "pesoDeBulto = " + pControlPesoPitillo.PesoDeBulto.ToString().Replace(",", ".") + ", " +
                                                           "Aprobado = " + (pControlPesoPitillo.Aprobado ? "1" : "0") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pControlPesoPitillo.Usuario + "' " +
                                                       "where id = " + pControlPesoPitillo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pControlPesoPitillo.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proControlPesoPitillo " +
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

        public static bool Aprobar(proControlPesoPitillo pControlPesoPitillo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proControlPesoPitillo " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pControlPesoPitillo.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'  " +
                                                       "where id = " + pControlPesoPitillo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pControlPesoPitillo.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static proControlPesoPitillo Buscar(int pIdControlPesoPitillo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proControlPesoPitillo " +
                                                       "where idControlPesoPitillo = " + pIdControlPesoPitillo, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proControlPesoPitillo _ControlPesoPitillo = new proControlPesoPitillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PesoDeBulto = decimal.Parse(dr["PesoDeBulto"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ControlPesoPitillo;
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

        public static List<proControlPesoPitillo> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proControlPesoPitillo> _ControlPesoPitillos = new List<proControlPesoPitillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlPesoPitillo " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlPesoPitillo _ControlPesoPitillo = new proControlPesoPitillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PesoDeBulto = decimal.Parse(dr["PesoDeBulto"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlPesoPitillos.Add(_ControlPesoPitillo);
                }
                return _ControlPesoPitillos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proControlPesoPitillo> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proControlPesoPitillo> _ControlPesoPitillos = new List<proControlPesoPitillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlPesoPitillo " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlPesoPitillo _ControlPesoPitillo = new proControlPesoPitillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PesoDeBulto = decimal.Parse(dr["PesoDeBulto"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlPesoPitillos.Add(_ControlPesoPitillo);
                }
                return _ControlPesoPitillos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proControlPesoPitillo> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proControlPesoPitillo> _ControlPesoPitillos = new List<proControlPesoPitillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlPesoPitillo " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlPesoPitillo _ControlPesoPitillo = new proControlPesoPitillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PesoDeBulto = decimal.Parse(dr["PesoDeBulto"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlPesoPitillos.Add(_ControlPesoPitillo);
                }
                return _ControlPesoPitillos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proControlPesoPitillo> ObtenerTodos(Conexion pConexion)
        {
            List<proControlPesoPitillo> _ControlPesoPitillos = new List<proControlPesoPitillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlPesoPitillo", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlPesoPitillo _ControlPesoPitillo = new proControlPesoPitillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PesoDeBulto = decimal.Parse(dr["PesoDeBulto"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlPesoPitillos.Add(_ControlPesoPitillo);
                }
                return _ControlPesoPitillos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}