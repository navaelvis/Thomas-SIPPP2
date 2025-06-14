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
    public partial class MetodosParametroEmpacadora
    {
        #region Métodos públicos
        public static bool Insertar(proParametroEmpacadora pParametroEmpacadora, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proParametroEmpacadora (fecha, idTurno, idMaquina, idProduccion, " +
                                                                                        "soldaduraTransversal, soldaduraLateral, velocidadDeEmpacadora, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pParametroEmpacadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pParametroEmpacadora.IdTurno + ", " +
                                                                "" + pParametroEmpacadora.IdMaquina + ", " +
                                                                "" + (pParametroEmpacadora.IdProduccion.HasValue ? "" + pParametroEmpacadora.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pParametroEmpacadora.SoldaduraTransversal.HasValue ? "" + pParametroEmpacadora.SoldaduraTransversal.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroEmpacadora.SoldaduraLateral.HasValue ? "" + pParametroEmpacadora.SoldaduraLateral.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroEmpacadora.VelocidadDeEmpacadora.HasValue ? "" + pParametroEmpacadora.VelocidadDeEmpacadora.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pParametroEmpacadora.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pParametroEmpacadora.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proParametroEmpacadora pParametroEmpacadora, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proParametroEmpacadora " +
                                                       "set fecha = '" + pParametroEmpacadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pParametroEmpacadora.IdTurno + ", " +
                                                           "idMaquina = " + pParametroEmpacadora.IdMaquina + ", " +
                                                           "idProduccion = " + (pParametroEmpacadora.IdProduccion.HasValue ? pParametroEmpacadora.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "soldaduraTransversal = " + (pParametroEmpacadora.SoldaduraTransversal.HasValue ? "" + pParametroEmpacadora.SoldaduraTransversal.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "SoldaduraLateral = " + (pParametroEmpacadora.SoldaduraLateral.HasValue ? "" + pParametroEmpacadora.SoldaduraLateral.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "velocidadDeEmpacadora = " + (pParametroEmpacadora.VelocidadDeEmpacadora.HasValue ? "" + pParametroEmpacadora.VelocidadDeEmpacadora.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pParametroEmpacadora.Usuario + "' " +
                                                       "where id = " + pParametroEmpacadora.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pParametroEmpacadora.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proParametroEmpacadora " +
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

        public static proParametroEmpacadora Buscar(int pIdParametroEmpacadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroEmpacadora " +
                                                       "where idParametroEmpacadora = " + pIdParametroEmpacadora, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroEmpacadora _ParametroEmpacadora = new proParametroEmpacadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        SoldaduraTransversal = dr["SoldaduraTransversal"].ToString() != "" ? decimal.Parse(dr["SoldaduraTransversal"].ToString()) : (decimal?)null,
                        SoldaduraLateral = dr["SoldaduraLateral"].ToString() != "" ? decimal.Parse(dr["SoldaduraLateral"].ToString()) : (decimal?)null,
                        VelocidadDeEmpacadora = dr["VelocidadDeEmpacadora"].ToString() != "" ? decimal.Parse(dr["VelocidadDeEmpacadora"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroEmpacadora;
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

        public static proParametroEmpacadora BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroEmpacadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroEmpacadora _ParametroEmpacadora = new proParametroEmpacadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        SoldaduraTransversal = dr["SoldaduraTransversal"].ToString() != "" ? decimal.Parse(dr["SoldaduraTransversal"].ToString()) : (decimal?)null,
                        SoldaduraLateral = dr["SoldaduraLateral"].ToString() != "" ? decimal.Parse(dr["SoldaduraLateral"].ToString()) : (decimal?)null,
                        VelocidadDeEmpacadora = dr["VelocidadDeEmpacadora"].ToString() != "" ? decimal.Parse(dr["VelocidadDeEmpacadora"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroEmpacadora;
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

        public static proParametroEmpacadora BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroEmpacadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroEmpacadora _ParametroEmpacadora = new proParametroEmpacadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        SoldaduraTransversal = dr["SoldaduraTransversal"].ToString() != "" ? decimal.Parse(dr["SoldaduraTransversal"].ToString()) : (decimal?)null,
                        SoldaduraLateral = dr["SoldaduraLateral"].ToString() != "" ? decimal.Parse(dr["SoldaduraLateral"].ToString()) : (decimal?)null,
                        VelocidadDeEmpacadora = dr["VelocidadDeEmpacadora"].ToString() != "" ? decimal.Parse(dr["VelocidadDeEmpacadora"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroEmpacadora;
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

        public static List<proParametroEmpacadora> ObtenerTodos(Conexion pConexion)
        {
            List<proParametroEmpacadora> _ParametroEmpacadoras = new List<proParametroEmpacadora>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proParametroEmpacadora", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proParametroEmpacadora _ParametroEmpacadora = new proParametroEmpacadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        SoldaduraTransversal = dr["SoldaduraTransversal"].ToString() != "" ? decimal.Parse(dr["SoldaduraTransversal"].ToString()) : (decimal?)null,
                        SoldaduraLateral = dr["SoldaduraLateral"].ToString() != "" ? decimal.Parse(dr["SoldaduraLateral"].ToString()) : (decimal?)null,
                        VelocidadDeEmpacadora = dr["VelocidadDeEmpacadora"].ToString() != "" ? decimal.Parse(dr["VelocidadDeEmpacadora"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ParametroEmpacadoras.Add(_ParametroEmpacadora);
                }
                return _ParametroEmpacadoras;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}