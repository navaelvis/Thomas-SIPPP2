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
    public partial class MetodosControlJ600
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proControlJ600 pControlJ600, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proControlJ600 (fecha, idTurno, idMaquina, idProduccion, " +
                                                                                        "estibas, numeroDeLote, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pControlJ600.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pControlJ600.IdTurno + ", " +
                                                                "" + pControlJ600.IdMaquina + ", " +
                                                                "" + (pControlJ600.IdProduccion.HasValue ? "" + pControlJ600.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pControlJ600.Estibas.HasValue ? "" + pControlJ600.Estibas.Value.ToString() + "" : "null") + ", " +
                                                                "'" + pControlJ600.NumeroDeLote + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pControlJ600.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pControlJ600.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proControlJ600 pControlJ600, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proControlJ600 " +
                                                       "set fecha = '" + pControlJ600.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pControlJ600.IdTurno + ", " +
                                                           "idMaquina = " + pControlJ600.IdMaquina + ", " +
                                                           "idProduccion = " + (pControlJ600.IdProduccion.HasValue ? pControlJ600.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "estibas = " + (pControlJ600.Estibas.HasValue ? "" + pControlJ600.Estibas.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "numeroDeLote = '" + pControlJ600.NumeroDeLote + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pControlJ600.Usuario + "' " +
                                                       "where id = " + pControlJ600.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pControlJ600.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proControlJ600 " +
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

        public static proControlJ600 Buscar(int pIdControlJ600, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proControlJ600 " +
                                                       "where idControlJ600 = " + pIdControlJ600, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proControlJ600 _ControlJ600 = new proControlJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        Estibas  = dr["Estibas"].ToString() != "" ? decimal.Parse(dr["Estibas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ControlJ600;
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

        public static List<proControlJ600> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proControlJ600> _ControlJ600s = new List<proControlJ600>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlJ600 " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlJ600 _ControlJ600 = new proControlJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        Estibas = dr["Estibas"].ToString() != "" ? decimal.Parse(dr["Estibas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlJ600s.Add(_ControlJ600);
                }
                return _ControlJ600s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proControlJ600> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proControlJ600> _ControlJ600s = new List<proControlJ600>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlJ600 " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlJ600 _ControlJ600 = new proControlJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        Estibas = dr["Estibas"].ToString() != "" ? decimal.Parse(dr["Estibas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlJ600s.Add(_ControlJ600);
                }
                return _ControlJ600s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proControlJ600> ObtenerTodos(Conexion pConexion)
        {
            List<proControlJ600> _ControlJ600s = new List<proControlJ600>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proControlJ600", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proControlJ600 _ControlJ600 = new proControlJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        Estibas = dr["Estibas"].ToString() != "" ? decimal.Parse(dr["Estibas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ControlJ600s.Add(_ControlJ600);
                }
                return _ControlJ600s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}