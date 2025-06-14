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
    public partial class MetodosConteoEstuche
    {
        #region Métodos públicos
        public static bool Insertar(proConteoEstuche pConteoEstuche, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proConteoEstuche (fecha, idTurno, idMaquina, idProducto, idProduccion, vasosPorEstuche, numeroDeConteo, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pConteoEstuche.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pConteoEstuche.IdTurno + ", " +
                                                                "" + pConteoEstuche.IdMaquina + ", " +
                                                                "" + pConteoEstuche.IdProducto + ", " +
                                                                "" + (pConteoEstuche.IdProduccion.HasValue ? "" + pConteoEstuche.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "" + pConteoEstuche.VasosPorEstuche + ", " +
                                                                "" + (pConteoEstuche.NumeroDeConteo.HasValue ? pConteoEstuche.NumeroDeConteo.Value.ToString() : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pConteoEstuche.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pConteoEstuche.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proConteoEstuche pConteoEstuche, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proConteoEstuche " +
                                                       "set fecha = '" + pConteoEstuche.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pConteoEstuche.IdTurno + ", " +
                                                           "idMaquina = " + pConteoEstuche.IdMaquina + ", " +
                                                           "idProducto = " + pConteoEstuche.IdProducto + ", " +
                                                           "idProduccion = " + (pConteoEstuche.IdProduccion.HasValue ? pConteoEstuche.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "VasosPorEstuche = " + pConteoEstuche.VasosPorEstuche + ", " +
                                                           "numerodeConteo = " + (pConteoEstuche.NumeroDeConteo.HasValue ? pConteoEstuche.NumeroDeConteo.Value.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pConteoEstuche.Usuario + "' " +
                                                       "where id = " + pConteoEstuche.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pConteoEstuche.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proConteoEstuche " +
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

        public static proConteoEstuche Buscar(int pIdConteoEstuche, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proConteoEstuche " +
                                                       "where id = " + pIdConteoEstuche, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proConteoEstuche _ConteoEstuche = new proConteoEstuche
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        VasosPorEstuche = int.Parse(dr["VasosPorEstuche"].ToString()),
                        NumeroDeConteo = dr["numeroDeConteo"].ToString() != "" ? int.Parse(dr["numerodeConteo"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ConteoEstuche;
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

        public static List<proConteoEstuche> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proConteoEstuche> _ConteoEstuches = new List<proConteoEstuche>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proConteoEstuche " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proConteoEstuche _ConteoEstuche = new proConteoEstuche
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        VasosPorEstuche = int.Parse(dr["VasosPorEstuche"].ToString()),
                        NumeroDeConteo = dr["numeroDeConteo"].ToString() != "" ? int.Parse(dr["numerodeConteo"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ConteoEstuches.Add(_ConteoEstuche);
                }
                return _ConteoEstuches;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proConteoEstuche> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proConteoEstuche> _ConteoEstuches = new List<proConteoEstuche>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proConteoEstuche " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proConteoEstuche _ConteoEstuche = new proConteoEstuche
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        VasosPorEstuche = int.Parse(dr["VasosPorEstuche"].ToString()),
                        NumeroDeConteo = dr["numeroDeConteo"].ToString() != "" ? int.Parse(dr["numerodeConteo"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ConteoEstuches.Add(_ConteoEstuche);
                }
                return _ConteoEstuches;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proConteoEstuche> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proConteoEstuche> _ConteoEstuches = new List<proConteoEstuche>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proConteoEstuche " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proConteoEstuche _ConteoEstuche = new proConteoEstuche
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        VasosPorEstuche = int.Parse(dr["VasosPorEstuche"].ToString()),
                        NumeroDeConteo = dr["numeroDeConteo"].ToString() != "" ? int.Parse(dr["numerodeConteo"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ConteoEstuches.Add(_ConteoEstuche);
                }
                return _ConteoEstuches;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proConteoEstuche> ObtenerTodos(Conexion pConexion)
        {
            List<proConteoEstuche> _ConteoEstuches = new List<proConteoEstuche>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proConteoEstuche", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proConteoEstuche _ConteoEstuche = new proConteoEstuche
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        VasosPorEstuche = int.Parse(dr["VasosPorEstuche"].ToString()),
                        NumeroDeConteo = dr["numeroDeConteo"].ToString() != "" ? int.Parse(dr["numerodeConteo"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ConteoEstuches.Add(_ConteoEstuche);
                }
                return _ConteoEstuches;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}