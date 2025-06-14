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
    public partial class MetodosPesoPromEstucheTemporal
    {
        #region Métodos públicos
        public static bool Insertar(proPesoPromEstucheTemporal pPesoPromTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoPromEstucheTemporal (fecha, idTurno, idMaquina, CodigoDeProducto, idSupervisor, idOperador, " +
                                                                                        "peso1, peso2, peso3, peso4, peso5, peso6, peso7, peso8, peso9, peso10, " +
                                                                                        "pesoEstuche1, pesoEstuche2, pesoEstuche3, pesoEstuche4, " +
                                                                                        "horaDeMuestra1, horaDeMuestra2, horaDeMuestra3, horaDeMuestra4, totalCajas, funparm, vasosPorEstuche, " +
                                                                                        "fechaCreacion, usuario) " +
                                                       "values ('" + pPesoPromTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pPesoPromTemporal.IdTurno + ", " +
                                                                "" + pPesoPromTemporal.IdMaquina + ", " +
                                                                "'" + pPesoPromTemporal.CodigoDeProducto + "', " +
                                                                "" + (pPesoPromTemporal.IdSupervisor.HasValue ? pPesoPromTemporal.IdSupervisor.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.IdOperador.HasValue ? pPesoPromTemporal.IdOperador.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso1.HasValue ? pPesoPromTemporal.Peso1.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso2.HasValue ? pPesoPromTemporal.Peso2.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso3.HasValue ? pPesoPromTemporal.Peso3.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso4.HasValue ? pPesoPromTemporal.Peso4.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso5.HasValue ? pPesoPromTemporal.Peso5.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso6.HasValue ? pPesoPromTemporal.Peso6.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso7.HasValue ? pPesoPromTemporal.Peso7.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso8.HasValue ? pPesoPromTemporal.Peso8.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso9.HasValue ? pPesoPromTemporal.Peso9.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Peso10.HasValue ? pPesoPromTemporal.Peso10.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.PesoEstuche1.HasValue ? pPesoPromTemporal.PesoEstuche1.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.PesoEstuche2.HasValue ? pPesoPromTemporal.PesoEstuche2.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.PesoEstuche3.HasValue ? pPesoPromTemporal.PesoEstuche3.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.PesoEstuche4.HasValue ? pPesoPromTemporal.PesoEstuche4.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra1.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra1.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra2.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra2.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra3.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra3.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra4.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra4.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.TotalCajas.HasValue ? pPesoPromTemporal.TotalCajas.ToString() : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Funparm.HasValue ? (pPesoPromTemporal.Funparm.Value == true ? "1" : "0") : "null") + ", " +
                                                                "" + pPesoPromTemporal.VasosPorEstuche + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pPesoPromTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoPromTemporal.Id, "MetodosPesoPromEstucheTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPesoPromEstucheTemporal pPesoPromTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPesoPromEstucheTemporal " +
                                                       "set fecha = '" + pPesoPromTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pPesoPromTemporal.IdTurno + ", " +
                                                           "idMaquina = " + pPesoPromTemporal.IdMaquina + ", " +
                                                           "codigoDeProducto = '" + pPesoPromTemporal.CodigoDeProducto + "', " +
                                                           "idSupervisor = " + (pPesoPromTemporal.IdSupervisor.HasValue ? pPesoPromTemporal.IdSupervisor.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "idOperador = " + (pPesoPromTemporal.IdOperador.HasValue ? pPesoPromTemporal.IdOperador.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso1 = " + (pPesoPromTemporal.Peso1.HasValue ? pPesoPromTemporal.Peso1.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso2 = " + (pPesoPromTemporal.Peso2.HasValue ? pPesoPromTemporal.Peso2.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso3 = " + (pPesoPromTemporal.Peso3.HasValue ? pPesoPromTemporal.Peso3.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso4 = " + (pPesoPromTemporal.Peso4.HasValue ? pPesoPromTemporal.Peso4.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso5 = " + (pPesoPromTemporal.Peso5.HasValue ? pPesoPromTemporal.Peso5.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso6 = " + (pPesoPromTemporal.Peso6.HasValue ? pPesoPromTemporal.Peso6.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso7 = " + (pPesoPromTemporal.Peso7.HasValue ? pPesoPromTemporal.Peso7.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso8 = " + (pPesoPromTemporal.Peso8.HasValue ? pPesoPromTemporal.Peso8.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso9 = " + (pPesoPromTemporal.Peso9.HasValue ? pPesoPromTemporal.Peso9.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "peso10 = " + (pPesoPromTemporal.Peso10.HasValue ? pPesoPromTemporal.Peso10.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "PesoEstuche1 = " + (pPesoPromTemporal.PesoEstuche1.HasValue ? pPesoPromTemporal.PesoEstuche1.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "PesoEstuche2 = " + (pPesoPromTemporal.PesoEstuche2.HasValue ? pPesoPromTemporal.PesoEstuche2.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "PesoEstuche3 = " + (pPesoPromTemporal.PesoEstuche3.HasValue ? pPesoPromTemporal.PesoEstuche3.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "PesoEstuche4 = " + (pPesoPromTemporal.PesoEstuche4.HasValue ? pPesoPromTemporal.PesoEstuche4.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "horaDeMuestra1 = " + (pPesoPromTemporal.HoraDeMuestra1.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra1.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra2 = " + (pPesoPromTemporal.HoraDeMuestra2.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra2.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra3 = " + (pPesoPromTemporal.HoraDeMuestra3.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra3.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra4 = " + (pPesoPromTemporal.HoraDeMuestra4.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra4.Value.ToString() + "'" : "null") + ", " +
                                                           "totalCajas = " + (pPesoPromTemporal.TotalCajas.HasValue ? pPesoPromTemporal.TotalCajas.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "funparm = " + (pPesoPromTemporal.Funparm.HasValue ? (pPesoPromTemporal.Funparm.Value == true ? "1" : "0") : "null") + ", " +
                                                           "VasosPorEstuche = " + pPesoPromTemporal.VasosPorEstuche + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pPesoPromTemporal.Usuario + "' " +
                                                       "where id = " + pPesoPromTemporal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPesoPromTemporal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromEstucheTemporal " +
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

        public static proPesoPromEstucheTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proPesoPromEstucheTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PesoPromTemporal;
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

        public static List<proPesoPromEstucheTemporal> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proPesoPromEstucheTemporal> _PesoPromTemporals = new List<proPesoPromEstucheTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromEstucheTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _PesoPromTemporals.Add(_PesoPromTemporal);
                }
                return _PesoPromTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoPromEstucheTemporal> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proPesoPromEstucheTemporal> _PesoPromTemporals = new List<proPesoPromEstucheTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromEstucheTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _PesoPromTemporals.Add(_PesoPromTemporal);
                }
                return _PesoPromTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoPromEstucheTemporal> BuscarPorFechaTurnoMaquina(DateTime pFecha, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proPesoPromEstucheTemporal> _PesoPromTemporals = new List<proPesoPromEstucheTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromEstucheTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _PesoPromTemporals.Add(_PesoPromTemporal);
                }
                return _PesoPromTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoPromEstucheTemporal> BuscarPorFechaTurnoOperador(DateTime pFecha, int pIdTurno, int pIdOperador, Conexion pConexion)
        {
            List<proPesoPromEstucheTemporal> _PesoPromTemporals = new List<proPesoPromEstucheTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromEstucheTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idOperador = " + pIdOperador + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _PesoPromTemporals.Add(_PesoPromTemporal);
                }
                return _PesoPromTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoPromEstucheTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proPesoPromEstucheTemporal> _PesoPromTemporals = new List<proPesoPromEstucheTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromEstucheTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proPesoPromEstucheTemporal _PesoPromTemporal = new proPesoPromEstucheTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        CodigoDeProducto = dr["CodigoDeProducto"].ToString(),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        Peso1 = dr["peso1"].ToString() != "" ? decimal.Parse(dr["peso1"].ToString()) : (decimal?)null,
                        Peso2 = dr["peso2"].ToString() != "" ? decimal.Parse(dr["peso2"].ToString()) : (decimal?)null,
                        Peso3 = dr["peso3"].ToString() != "" ? decimal.Parse(dr["peso3"].ToString()) : (decimal?)null,
                        Peso4 = dr["peso4"].ToString() != "" ? decimal.Parse(dr["peso4"].ToString()) : (decimal?)null,
                        Peso5 = dr["peso5"].ToString() != "" ? decimal.Parse(dr["peso5"].ToString()) : (decimal?)null,
                        Peso6 = dr["peso6"].ToString() != "" ? decimal.Parse(dr["peso6"].ToString()) : (decimal?)null,
                        Peso7 = dr["peso7"].ToString() != "" ? decimal.Parse(dr["peso7"].ToString()) : (decimal?)null,
                        Peso8 = dr["peso8"].ToString() != "" ? decimal.Parse(dr["peso8"].ToString()) : (decimal?)null,
                        Peso9 = dr["peso9"].ToString() != "" ? decimal.Parse(dr["peso9"].ToString()) : (decimal?)null,
                        Peso10 = dr["peso10"].ToString() != "" ? decimal.Parse(dr["peso10"].ToString()) : (decimal?)null,
                        PesoEstuche1 = dr["PesoEstuche1"].ToString() != "" ? decimal.Parse(dr["PesoEstuche1"].ToString()) : (decimal?)null,
                        PesoEstuche2 = dr["PesoEstuche2"].ToString() != "" ? decimal.Parse(dr["PesoEstuche2"].ToString()) : (decimal?)null,
                        PesoEstuche3 = dr["PesoEstuche3"].ToString() != "" ? decimal.Parse(dr["PesoEstuche3"].ToString()) : (decimal?)null,
                        PesoEstuche4 = dr["PesoEstuche4"].ToString() != "" ? decimal.Parse(dr["PesoEstuche4"].ToString()) : (decimal?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
                        VasosPorEstuche = dr["vasosPorEstuche"].ToString() != "" ? int.Parse(dr["vasosPorEstuche"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _PesoPromTemporals.Add(_PesoPromTemporal);
                }
                return _PesoPromTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}