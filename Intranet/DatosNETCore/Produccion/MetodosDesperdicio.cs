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
    public partial class MetodosDesperdicio
    {
        #region Métodos públicos
        public static bool Insertar(proDesperdicio pDesperdicio, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proDesperdicio (fecha, idTurno, idLaminadora, numeroDeTorta, peso, idProduccionTemporal, idProduccion, idOperador, idOperador2, idOperador3, " +
                                                                                   "fechaCreacion, usuario) " +
                                                       "values ('" + pDesperdicio.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pDesperdicio.IdTurno + ", " +
                                                                "" + pDesperdicio.IdLaminadora + ", " +
                                                                "" + pDesperdicio.NumeroDeTorta + ", " +
                                                                "" + pDesperdicio.Peso.ToString().Replace(',', '.') + ", " +
                                                                "" + (pDesperdicio.IdProduccionTemporal.HasValue ? "" + pDesperdicio.IdProduccionTemporal.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pDesperdicio.IdProduccion.HasValue ? "" + pDesperdicio.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "" + pDesperdicio.IdOperador + ", " +
                                                                "" + (pDesperdicio.IdOperador2.HasValue ? "" + pDesperdicio.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pDesperdicio.IdOperador3.HasValue ? "" + pDesperdicio.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pDesperdicio.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pDesperdicio.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proDesperdicio pDesperdicio, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proDesperdicio " +
                                                       "set Fecha = '" + pDesperdicio.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "IdTurno = " + pDesperdicio.IdTurno + ", " +
                                                                "IdLaminadora = " + pDesperdicio.IdLaminadora + ", " +
                                                                "NumeroDeTorta = " + pDesperdicio.NumeroDeTorta + ", " +
                                                                "Peso = " + pDesperdicio.Peso.ToString().Replace(',', '.') + ", " +
                                                                "IdProduccionTemporal = " + (pDesperdicio.IdProduccionTemporal.HasValue ? "" + pDesperdicio.IdProduccionTemporal.Value.ToString() + "" : "null") + ", " +
                                                                "IdProduccion = " + (pDesperdicio.IdProduccion.HasValue ? "" + pDesperdicio.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "IdOperador = " + pDesperdicio.IdOperador + ", " +
                                                                "IdOperador3 = " + (pDesperdicio.IdOperador2.HasValue ? "" + pDesperdicio.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                                "IdOperador3 = " + (pDesperdicio.IdOperador3.HasValue ? "" + pDesperdicio.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pDesperdicio.Usuario + "' " +
                                                       "where id = " + pDesperdicio.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pDesperdicio.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proDesperdicio " +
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

        public static proDesperdicio Buscar(int pIdDesperdicio, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proDesperdicio " +
                                                       "where idDesperdicio = " + pIdDesperdicio, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proDesperdicio _Desperdicio = new proDesperdicio
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),    
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        NumeroDeTorta = int.Parse(dr["NumeroDeTorta"].ToString()),
                        Peso = decimal.Parse(dr["Peso"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = dr["IdProduccionTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionTemporal"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Desperdicio;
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

        public static List<proDesperdicio> BuscarPorAnoLaminadora(int pAno, int pIdLaminadora, Conexion pConexion)
        {
            List<proDesperdicio> _Desperdicios = new List<proDesperdicio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proDesperdicio " +
                                                       "where year(fecha) = " + pAno + " and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proDesperdicio _Desperdicio = new proDesperdicio
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = dr["IdProduccionTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionTemporal"].ToString()) : (int?)null,
                        NumeroDeTorta = int.Parse(dr["NumeroDeTorta"].ToString()),
                        Peso = decimal.Parse(dr["Peso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _Desperdicios.Add(_Desperdicio);
                }
                return _Desperdicios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proDesperdicio> BuscarPorFechaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            List<proDesperdicio> _Desperdicios = new List<proDesperdicio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proDesperdicio " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proDesperdicio _Desperdicio = new proDesperdicio
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = dr["IdProduccionTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionTemporal"].ToString()) : (int?)null,
                        NumeroDeTorta = int.Parse(dr["NumeroDeTorta"].ToString()),
                        Peso = decimal.Parse(dr["Peso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _Desperdicios.Add(_Desperdicio);
                }
                return _Desperdicios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proDesperdicio> BuscarPorFechaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            List<proDesperdicio> _Desperdicios = new List<proDesperdicio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proDesperdicio " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proDesperdicio _Desperdicio = new proDesperdicio
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = dr["IdProduccionTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionTemporal"].ToString()) : (int?)null,
                        NumeroDeTorta = int.Parse(dr["NumeroDeTorta"].ToString()),
                        Peso = decimal.Parse(dr["Peso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _Desperdicios.Add(_Desperdicio);
                }
                return _Desperdicios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proDesperdicio> ObtenerTodos(Conexion pConexion)
        {
            List<proDesperdicio> _Desperdicios = new List<proDesperdicio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proDesperdicio", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proDesperdicio _Desperdicio = new proDesperdicio
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = dr["IdProduccionTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionTemporal"].ToString()) : (int?)null,
                        NumeroDeTorta = int.Parse(dr["NumeroDeTorta"].ToString()),
                        Peso = decimal.Parse(dr["Peso"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _Desperdicios.Add(_Desperdicio);
                }
                return _Desperdicios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}