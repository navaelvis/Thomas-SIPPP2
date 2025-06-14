using Dominio.ProduccionTemporal;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;

namespace Datos.ProduccionTemporal
{
    public partial class MetodosProduccionPorLineaPP2
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionPorLineaPP2 pProduccionPorLineaPP2, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionPorLineaPP2 (fecha, idTurno, idMaquina, idOperador, idSupervisor, " +
                                                                                          "idProducto, cantidadDeCajas, fechaCreacion, usuario) " +
                                                       "values ('" + pProduccionPorLineaPP2.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pProduccionPorLineaPP2.IdTurno + ", " +
                                                                "" + pProduccionPorLineaPP2.IdMaquina + ", " +
                                                                "" + (pProduccionPorLineaPP2.IdOperador.HasValue ? pProduccionPorLineaPP2.IdOperador.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionPorLineaPP2.IdSupervisor.HasValue ? pProduccionPorLineaPP2.IdSupervisor.Value.ToString() : "null") + ", " +
                                                                "" + pProduccionPorLineaPP2.IdProducto + ", " +
                                                                "" + pProduccionPorLineaPP2.CantidadDeCajas + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionPorLineaPP2.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionPorLineaPP2.Id, "MetodosProduccionPorLineaPP2_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionPorLineaPP2 pProduccionPorLineaPP2, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionPorLineaPP2 " +
                                                       "set fecha = '" + pProduccionPorLineaPP2.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pProduccionPorLineaPP2.IdTurno + ", " +
                                                           "idMaquina = " + pProduccionPorLineaPP2.IdMaquina + ", " +
                                                           "idOperador = " + (pProduccionPorLineaPP2.IdOperador.HasValue ? pProduccionPorLineaPP2.IdOperador.Value.ToString() : "null") + ", " +
                                                           "IdSupervisor = " + (pProduccionPorLineaPP2.IdSupervisor.HasValue ? pProduccionPorLineaPP2.IdSupervisor.Value.ToString() : "null") + ", " +
                                                           "idProducto = " + pProduccionPorLineaPP2.IdProducto + ", " +
                                                           "cantidadDeCajas = " + pProduccionPorLineaPP2.CantidadDeCajas + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionPorLineaPP2.Usuario + "' " +
                                                       "where id = " + pProduccionPorLineaPP2.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionPorLineaPP2.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionPorLineaPP2 " +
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

        public static proProduccionPorLineaPP2 Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionPorLineaPP2 " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionPorLineaPP2 _ProduccionPorLineaPP2 = new proProduccionPorLineaPP2
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CantidadDeCajas = int.Parse(dr["CantidadDeCajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionPorLineaPP2;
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

        public static proProduccionPorLineaPP2 BuscarPorFechaTurnoMaquinaProducto(DateTime pFecha, int pIdTurno, int pIdMaquina, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionPorLineaPP2 " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idProducto = " + pIdProducto + " and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionPorLineaPP2 _ProduccionPorLineaPP2 = new proProduccionPorLineaPP2
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CantidadDeCajas = int.Parse(dr["CantidadDeCajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionPorLineaPP2;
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

        public static List<proProduccionPorLineaPP2> BuscarPorFechaTurnoMaquina(DateTime pFecha, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proProduccionPorLineaPP2> _ProduccionPorLineaPP2s = new List<proProduccionPorLineaPP2>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionPorLineaPP2 " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionPorLineaPP2 _ProduccionPorLineaPP2 = new proProduccionPorLineaPP2
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CantidadDeCajas = int.Parse(dr["CantidadDeCajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionPorLineaPP2s.Add(_ProduccionPorLineaPP2);
                }
                return _ProduccionPorLineaPP2s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionPorLineaPP2> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionPorLineaPP2> _ProduccionPorLineaPP2s = new List<proProduccionPorLineaPP2>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionPorLineaPP2 " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionPorLineaPP2 _ProduccionPorLineaPP2 = new proProduccionPorLineaPP2
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CantidadDeCajas = int.Parse(dr["CantidadDeCajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionPorLineaPP2s.Add(_ProduccionPorLineaPP2);
                }
                return _ProduccionPorLineaPP2s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionPorLineaPP2> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionPorLineaPP2> _ProduccionPorLineaPP2s = new List<proProduccionPorLineaPP2>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionPorLineaPP2", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionPorLineaPP2 _ProduccionPorLineaPP2 = new proProduccionPorLineaPP2
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        CantidadDeCajas = int.Parse(dr["CantidadDeCajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionPorLineaPP2s.Add(_ProduccionPorLineaPP2);
                }
                return _ProduccionPorLineaPP2s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}
