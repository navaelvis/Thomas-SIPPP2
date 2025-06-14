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
    public partial class MetodosBobinaNoConformeLaminacion
    {
        #region Métodos públicos
        public static bool Insertar(proBobinaNoConformeLaminacion pBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proBobinaNoConformeLaminacion (fecha, idTurno, idMaquina, idOperador, idOperador2, idOperador3, idProduccionBobinaTemporal, idProduccionBobina, numeroDeBobina, caracteristica " +
                                                                                        "fechaCreacion, usuario" +
                                                                                        ") " +
                                                       "values ('" + pBobinaNoConforme.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pBobinaNoConforme.IdTurno + ", " +
                                                                "" + pBobinaNoConforme.IdMaquina + ", " +
                                                                "" + pBobinaNoConforme.IdOperador + ", " +
                                                                "" + (pBobinaNoConforme.IdOperador2.HasValue ? "" + pBobinaNoConforme.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pBobinaNoConforme.IdOperador3.HasValue ? "" + pBobinaNoConforme.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pBobinaNoConforme.IdProduccionBobinaTemporal.HasValue ? "" + pBobinaNoConforme.IdProduccionBobinaTemporal.Value.ToString() + "" : "null") + ", " +
                                                                "'" + pBobinaNoConforme.NumeroDeBobina + "', " +
                                                                "'" + pBobinaNoConforme.Caracteristica + ", " +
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

        public static bool Actualizar(proBobinaNoConformeLaminacion pBobinaNoConforme, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proBobinaNoConformeLaminacion " +
                                                       "set fecha = '" + pBobinaNoConforme.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pBobinaNoConforme.IdTurno + ", " +
                                                           "idMaquina = " + pBobinaNoConforme.IdMaquina + ", " +
                                                           "idOperador = " + pBobinaNoConforme.IdOperador + ", " +
                                                           "idOperador2 = " + (pBobinaNoConforme.IdOperador2.HasValue ? "" + pBobinaNoConforme.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                           "idOperador3 = " + (pBobinaNoConforme.IdOperador3.HasValue ? "" + pBobinaNoConforme.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                           "IdProduccionBobinaTemporal = " + (pBobinaNoConforme.IdProduccionBobinaTemporal.HasValue ? pBobinaNoConforme.IdProduccionBobinaTemporal.Value.ToString() : "null") + ", " +
                                                           "idProduccion = " + (pBobinaNoConforme.IdProduccionBobina.HasValue ? pBobinaNoConforme.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                           "NumeroDeBobina = '" + pBobinaNoConforme.NumeroDeBobina + "', " +
                                                           "caracteristica = '" + pBobinaNoConforme.Caracteristica + ", " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proBobinaNoConformeLaminacion " +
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

        public static proBobinaNoConformeLaminacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proBobinaNoConformeLaminacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proBobinaNoConformeLaminacion _BobinaNoConforme = new proBobinaNoConformeLaminacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        Caracteristica = dr["Caracteristica"].ToString(),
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

        public static List<proBobinaNoConformeLaminacion> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proBobinaNoConformeLaminacion> _BobinaNoConformes = new List<proBobinaNoConformeLaminacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConformeLaminacion " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConformeLaminacion _BobinaNoConforme = new proBobinaNoConformeLaminacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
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

        public static List<proBobinaNoConformeLaminacion> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proBobinaNoConformeLaminacion> _BobinaNoConformes = new List<proBobinaNoConformeLaminacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConformeLaminacion " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConformeLaminacion _BobinaNoConforme = new proBobinaNoConformeLaminacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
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

        public static List<proBobinaNoConformeLaminacion> ObtenerTodos(Conexion pConexion)
        {
            List<proBobinaNoConformeLaminacion> _BobinaNoConformes = new List<proBobinaNoConformeLaminacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaNoConformeLaminacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaNoConformeLaminacion _BobinaNoConforme = new proBobinaNoConformeLaminacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        NumeroDeBobina = dr["NumeroDeBobina"].ToString(),
                        Caracteristica = dr["Caracteristica"].ToString(),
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