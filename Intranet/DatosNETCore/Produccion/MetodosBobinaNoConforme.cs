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
    public partial class MetodosBobinaNoConforme
    {
        #region Métodos públicos
        public static bool Insertar(proBobinaNoConforme pBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proBobinaNoConforme (fecha, idTurno, idMaquina, idOperador, idOperador2, idOperador3, idProduccion, numeroDeBobina, caracteristica, aprobado, " +
                                                                                        "fechaDeBobina, idTurnoDeBobina, idOperadorDeBobina, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pBobinaNoConforme.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pBobinaNoConforme.IdTurno + ", " +
                                                                "" + pBobinaNoConforme.IdMaquina + ", " +
                                                                "" + pBobinaNoConforme.IdOperador + ", " +
                                                                "" + (pBobinaNoConforme.IdOperador2.HasValue ? "" + pBobinaNoConforme.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pBobinaNoConforme.IdOperador3.HasValue ? "" + pBobinaNoConforme.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pBobinaNoConforme.IdProduccion.HasValue ? "" + pBobinaNoConforme.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "'" + pBobinaNoConforme.NumeroDeBobina + "', " +
                                                                "'" + pBobinaNoConforme.Caracteristica + "', " +
                                                                "" + (pBobinaNoConforme.Aprobado ? "1" : "0") + ", " +
                                                                "'" + pBobinaNoConforme.FechaDeBobina.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pBobinaNoConforme.IdTurnoDeBobina + ", " +
                                                                "" + pBobinaNoConforme.IdOperadorDeBobina + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pBobinaNoConforme.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pBobinaNoConforme.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proBobinaNoConforme pBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proBobinaNoConforme " +
                                                       "set fecha = '" + pBobinaNoConforme.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pBobinaNoConforme.IdTurno + ", " +
                                                           "idMaquina = " + pBobinaNoConforme.IdMaquina + ", " +
                                                           "idOperador = " + pBobinaNoConforme.IdOperador + ", " +
                                                           "idOperador2 = " + (pBobinaNoConforme.IdOperador2.HasValue ? "" + pBobinaNoConforme.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                           "idOperador3 = " + (pBobinaNoConforme.IdOperador3.HasValue ? "" + pBobinaNoConforme.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                           "idProduccion = " + (pBobinaNoConforme.IdProduccion.HasValue ? pBobinaNoConforme.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "NumeroDeBobina = '" + pBobinaNoConforme.NumeroDeBobina + "', " +
                                                           "caracteristica = '" + pBobinaNoConforme.Caracteristica + "', " +
                                                           "Aprobado = " + (pBobinaNoConforme.Aprobado ? "1" : "0") + ", " +
                                                           "fechaDeBobina =  '" + pBobinaNoConforme.FechaDeBobina.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurnoDeBobina = " + pBobinaNoConforme.IdTurnoDeBobina + ", " +
                                                           "idOperadorDeBobina = " + pBobinaNoConforme.IdOperadorDeBobina + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pBobinaNoConforme.Usuario + "' " +
                                                       "where id = " + pBobinaNoConforme.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pBobinaNoConforme.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proBobinaNoConforme " +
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

        public static bool Aprobar(proBobinaNoConforme pBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update pBobinaNoConforme " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pBobinaNoConforme.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'  " +
                                                       "where id = " + pBobinaNoConforme.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pBobinaNoConforme.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static proBobinaNoConforme Buscar(int pIdBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proBobinaNoConforme " +
                                                       "where idBobinaNoConforme = " + pIdBobinaNoConforme, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proBobinaNoConforme _BobinaNoConforme = new proBobinaNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        Caracteristica = dr["Caracteristica"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _BobinaNoConforme;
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

        public static List<proBobinaNoConforme> BuscarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            List<proBobinaNoConforme> _BobinaNoConformes = new List<proBobinaNoConforme>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConforme " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConforme _BobinaNoConforme = new proBobinaNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaNoConformes.Add(_BobinaNoConforme);
                }
                return _BobinaNoConformes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaNoConforme> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proBobinaNoConforme> _BobinaNoConformes = new List<proBobinaNoConforme>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConforme " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConforme _BobinaNoConforme = new proBobinaNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaNoConformes.Add(_BobinaNoConforme);
                }
                return _BobinaNoConformes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaNoConforme> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proBobinaNoConforme> _BobinaNoConformes = new List<proBobinaNoConforme>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConforme " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConforme _BobinaNoConforme = new proBobinaNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaNoConformes.Add(_BobinaNoConforme);
                }
                return _BobinaNoConformes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaNoConforme> ObtenerTodos(Conexion pConexion)
        {
            List<proBobinaNoConforme> _BobinaNoConformes = new List<proBobinaNoConforme>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConforme", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConforme _BobinaNoConforme = new proBobinaNoConforme
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaNoConformes.Add(_BobinaNoConforme);
                }
                return _BobinaNoConformes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}