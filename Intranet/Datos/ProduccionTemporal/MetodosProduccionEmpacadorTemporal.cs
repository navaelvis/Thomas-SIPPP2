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
    public partial class MetodosProduccionEmpacadorTemporal
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccionEmpacadorTemporal pProduccionEmpacadorTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionEmpacadorTemporal (fecha, idTurno, idMaquina, idProducto, idEmpacador, cajas, " +
                                                                                        "fechaCreacion, usuario) " +
                                                       "values ('" + pProduccionEmpacadorTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pProduccionEmpacadorTemporal.IdTurno + ", " +
                                                                "" + pProduccionEmpacadorTemporal.IdMaquina + ", " +
                                                                "" + pProduccionEmpacadorTemporal.IdProducto + ", " +
                                                                "'" + pProduccionEmpacadorTemporal.IdEmpacador + "', " +
                                                                "" + pProduccionEmpacadorTemporal.Cajas + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionEmpacadorTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionEmpacadorTemporal.Id, "MetodosProduccionEmpacadorTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionEmpacadorTemporal pProduccionEmpacadorTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionEmpacadorTemporal " +
                                                       "set fecha = '" + pProduccionEmpacadorTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pProduccionEmpacadorTemporal.IdTurno + ", " +
                                                           "idMaquina = " + pProduccionEmpacadorTemporal.IdMaquina + ", " +
                                                           "idProducto = " + pProduccionEmpacadorTemporal.IdProducto + ", " +
                                                           "idEmpacador = " + pProduccionEmpacadorTemporal.IdEmpacador + ", " +
                                                           "Cajas = " + pProduccionEmpacadorTemporal.Cajas + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionEmpacadorTemporal.Usuario + "' " +
                                                       "where id = " + pProduccionEmpacadorTemporal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionEmpacadorTemporal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionEmpacadorTemporal " +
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

        public static proProduccionEmpacadorTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionEmpacadorTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionEmpacadorTemporal _ProduccionEmpacadorTemporal = new proProduccionEmpacadorTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdEmpacador = int.Parse(dr["IdEmpacador"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionEmpacadorTemporal;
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

        public static List<proProduccionEmpacadorTemporal> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proProduccionEmpacadorTemporal> _ProduccionEmpacadorTemporals = new List<proProduccionEmpacadorTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionEmpacadorTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacadorTemporal _ProduccionEmpacadorTemporal = new proProduccionEmpacadorTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdEmpacador = int.Parse(dr["IdEmpacador"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionEmpacadorTemporals.Add(_ProduccionEmpacadorTemporal);
                }
                return _ProduccionEmpacadorTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacadorTemporal> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionEmpacadorTemporal> _ProduccionEmpacadorTemporals = new List<proProduccionEmpacadorTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionEmpacadorTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacadorTemporal _ProduccionEmpacadorTemporal = new proProduccionEmpacadorTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdEmpacador = int.Parse(dr["IdEmpacador"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionEmpacadorTemporals.Add(_ProduccionEmpacadorTemporal);
                }
                return _ProduccionEmpacadorTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacadorTemporal> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionEmpacadorTemporal> _ProduccionEmpacadorTemporals = new List<proProduccionEmpacadorTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionEmpacadorTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacadorTemporal _ProduccionEmpacadorTemporal = new proProduccionEmpacadorTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdEmpacador = int.Parse(dr["IdEmpacador"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionEmpacadorTemporals.Add(_ProduccionEmpacadorTemporal);
                }
                return _ProduccionEmpacadorTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacadorTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionEmpacadorTemporal> _ProduccionEmpacadorTemporals = new List<proProduccionEmpacadorTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionEmpacadorTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionEmpacadorTemporal _ProduccionEmpacadorTemporal = new proProduccionEmpacadorTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdEmpacador = int.Parse(dr["IdEmpacador"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionEmpacadorTemporals.Add(_ProduccionEmpacadorTemporal);
                }
                return _ProduccionEmpacadorTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}