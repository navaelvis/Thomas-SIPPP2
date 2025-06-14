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
    public partial class MetodosPesoPromTemporal
    {
        #region Métodos públicos
        public static bool Insertar(proPesoPromTemporal pPesoPromTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoPromTemporal (fecha, idTurno, idMaquina, idProducto, idOperador, idOperador2, idOperador3, " +
                                                                                        "peso1, peso2, peso3, peso4, peso5, peso6, peso7, peso8, peso9, peso10, " +
                                                                                        "pesoEstuche1, pesoEstuche2, pesoEstuche3, pesoEstuche4, " +
                                                                                        "vasosPorEstuche1, vasosPorEstuche2, vasosPorEstuche3, vasosPorEstuche4, " +
                                                                                        "horaDeMuestra1, horaDeMuestra2, horaDeMuestra3, horaDeMuestra4, totalCajas, funparm, " +
                                                                                        "fechaCreacion, usuario) " +
                                                       "values ('" + pPesoPromTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pPesoPromTemporal.IdTurno + ", " +
                                                                "" + pPesoPromTemporal.IdMaquina + ", " +
                                                                "" + pPesoPromTemporal.IdProducto + ", " +
                                                                "" + pPesoPromTemporal.IdOperador + ", " +
                                                                "" + (pPesoPromTemporal.IdOperador2.HasValue ? pPesoPromTemporal.IdOperador2.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.IdOperador3.HasValue ? pPesoPromTemporal.IdOperador3.ToString().Replace(",", ".") : "Null") + ", " +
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
                                                                "" + (pPesoPromTemporal.VasosPorEstuche1.HasValue ? pPesoPromTemporal.VasosPorEstuche1.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.VasosPorEstuche2.HasValue ? pPesoPromTemporal.VasosPorEstuche2.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.VasosPorEstuche3.HasValue ? pPesoPromTemporal.VasosPorEstuche3.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.VasosPorEstuche4.HasValue ? pPesoPromTemporal.VasosPorEstuche4.ToString().Replace(",", ".") : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra1.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra1.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra2.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra2.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra3.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra3.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.HoraDeMuestra4.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra4.Value.ToString() + "'" : "null") + ", " +
                                                                "" + (pPesoPromTemporal.TotalCajas.HasValue ? pPesoPromTemporal.TotalCajas.ToString() : "Null") + ", " +
                                                                "" + (pPesoPromTemporal.Funparm.HasValue ? (pPesoPromTemporal.Funparm.Value == true ? "1" : "0") : "null") + ", " +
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoPromTemporal.Id, "MetodosPesoPromTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPesoPromTemporal pPesoPromTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPesoPromTemporal " +
                                                       "set fecha = '" + pPesoPromTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pPesoPromTemporal.IdTurno + ", " +
                                                           "idMaquina = " + pPesoPromTemporal.IdMaquina + ", " +
                                                           "idProducto = " + pPesoPromTemporal.IdProducto + ", " +
                                                           "idOperador = " + pPesoPromTemporal.IdOperador + ", " +
                                                           "idOperador2 = " + (pPesoPromTemporal.IdOperador2.HasValue ? pPesoPromTemporal.IdOperador2.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "idOperador3 = " + (pPesoPromTemporal.IdOperador3.HasValue ? pPesoPromTemporal.IdOperador3.ToString().Replace(",", ".") : "Null") + ", " +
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
                                                           "VasosPorEstuche1 = " + (pPesoPromTemporal.VasosPorEstuche1.HasValue ? pPesoPromTemporal.VasosPorEstuche1.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "VasosPorEstuche2 = " + (pPesoPromTemporal.VasosPorEstuche2.HasValue ? pPesoPromTemporal.VasosPorEstuche2.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "VasosPorEstuche3 = " + (pPesoPromTemporal.VasosPorEstuche3.HasValue ? pPesoPromTemporal.VasosPorEstuche3.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "VasosPorEstuche4 = " + (pPesoPromTemporal.VasosPorEstuche4.HasValue ? pPesoPromTemporal.VasosPorEstuche4.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "horaDeMuestra1 = " + (pPesoPromTemporal.HoraDeMuestra1.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra1.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra2 = " + (pPesoPromTemporal.HoraDeMuestra2.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra2.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra3 = " + (pPesoPromTemporal.HoraDeMuestra3.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra3.Value.ToString() + "'" : "null") + ", " +
                                                           "horaDeMuestra4 = " + (pPesoPromTemporal.HoraDeMuestra4.HasValue ? "'" + pPesoPromTemporal.HoraDeMuestra4.Value.ToString() + "'" : "null") + ", " +
                                                           "totalCajas = " + (pPesoPromTemporal.TotalCajas.HasValue ? pPesoPromTemporal.TotalCajas.ToString().Replace(",", ".") : "Null") + ", " +
                                                           "funparm = " + (pPesoPromTemporal.Funparm.HasValue ? (pPesoPromTemporal.Funparm.Value == true ? "1" : "0") : "null") + ", " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromTemporal " +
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

        public static bool BorrarPesaje(int pId, int pPesaje, Conexion pConexion)
        {
            //string _strSQL = "";
            //switch (pPesaje)
            //{
            //    case 1:
            //        _strSQL = "peso1 = 'null', PesoEstuche1 = 'null', VasosPorEstuche1 = 'null', horaDeMuestra1 = 'null'";
            //        break;
            //    case 2:
            //        _strSQL = "peso2 = 'null', PesoEstuche2 = 'null', VasosPorEstuche2 = 'null', horaDeMuestra2 = 'null'";
            //        break;
            //    case 3:
            //        _strSQL = "peso3 = 'null', PesoEstuche3 = 'null', VasosPorEstuche3 = 'null', horaDeMuestra3 = 'null'";
            //        break;
            //    case 4:
            //        _strSQL = "peso4 = 'null', PesoEstuche4 = 'null', VasosPorEstuche4 = 'null', horaDeMuestra4 = 'null'";
            //        break;
            //    default:
            //        break;
            //}

            MySqlCommand comActualizar = new MySqlCommand("delete from proPesoPromEstucheTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static proPesoPromTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proPesoPromTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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

        public static List<proPesoPromTemporal> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proPesoPromTemporal> _PesoPromTemporals = new List<proPesoPromTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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

        public static List<proPesoPromTemporal> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proPesoPromTemporal> _PesoPromTemporals = new List<proPesoPromTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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

        public static List<proPesoPromTemporal> BuscarPorFechaTurnoMaquina(DateTime pFecha, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proPesoPromTemporal> _PesoPromTemporals = new List<proPesoPromTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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

        public static List<proPesoPromTemporal> BuscarPorFechaTurnoOperador(DateTime pFecha, int pIdTurno, int pIdOperador, Conexion pConexion)
        {
            List<proPesoPromTemporal> _PesoPromTemporals = new List<proPesoPromTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idOperador = " + pIdOperador + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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

        public static List<proPesoPromTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proPesoPromTemporal> _PesoPromTemporals = new List<proPesoPromTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proPesoPromTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proPesoPromTemporal _PesoPromTemporal = new proPesoPromTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = int.Parse(dr["IdProducto"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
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
                        VasosPorEstuche1 = dr["VasosPorEstuche1"].ToString() != "" ? int.Parse(dr["VasosPorEstuche1"].ToString()) : (int?)null,
                        VasosPorEstuche2 = dr["VasosPorEstuche2"].ToString() != "" ? int.Parse(dr["VasosPorEstuche2"].ToString()) : (int?)null,
                        VasosPorEstuche3 = dr["VasosPorEstuche3"].ToString() != "" ? int.Parse(dr["VasosPorEstuche3"].ToString()) : (int?)null,
                        VasosPorEstuche4 = dr["VasosPorEstuche4"].ToString() != "" ? int.Parse(dr["VasosPorEstuche4"].ToString()) : (int?)null,
                        HoraDeMuestra1 = dr["HoraDeMuestra1"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra1"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra2 = dr["HoraDeMuestra2"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra2"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra3 = dr["HoraDeMuestra3"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra3"].ToString()) : (TimeSpan?)null,
                        HoraDeMuestra4 = dr["HoraDeMuestra4"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeMuestra4"].ToString()) : (TimeSpan?)null,
                        TotalCajas = dr["totalCajas"].ToString() != "" ? int.Parse(dr["totalCajas"].ToString()) : (int?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false,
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