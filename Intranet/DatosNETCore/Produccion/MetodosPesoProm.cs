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
    public partial class MetodosPesoProm
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proPesoProm pPesoProm, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoProm (idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, fechaCreacion, funparm) " +
                                                       "values (" + pPesoProm.IdProduccion + ", " +
                                                                "" + (pPesoProm.Pesaje1.HasValue ? pPesoProm.Pesaje1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje2.HasValue ? pPesoProm.Pesaje2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje3.HasValue ? pPesoProm.Pesaje3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje4.HasValue ? pPesoProm.Pesaje4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje5.HasValue ? pPesoProm.Pesaje5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje6.HasValue ? pPesoProm.Pesaje6.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje7.HasValue ? pPesoProm.Pesaje7.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje8.HasValue ? pPesoProm.Pesaje8.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje9.HasValue ? pPesoProm.Pesaje9.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoProm.Pesaje10.HasValue ? pPesoProm.Pesaje10.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'" + ", " +
                                                                "" + (pPesoProm.Funparm.HasValue ? (pPesoProm.Funparm.Value == true ? "1" : "0") : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoProm.IdProduccion, "MetodosPesoProm_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPesoProm pPesoProm, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPesoProm " +
                                                       "set pesaje1 = " + (pPesoProm.Pesaje1.HasValue ? pPesoProm.Pesaje1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje2 = " + (pPesoProm.Pesaje2.HasValue ? pPesoProm.Pesaje2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje3 = " + (pPesoProm.Pesaje3.HasValue ? pPesoProm.Pesaje3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje4 = " + (pPesoProm.Pesaje4.HasValue ? pPesoProm.Pesaje4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje5 = " + (pPesoProm.Pesaje5.HasValue ? pPesoProm.Pesaje5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje6 = " + (pPesoProm.Pesaje6.HasValue ? pPesoProm.Pesaje6.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje7 = " + (pPesoProm.Pesaje7.HasValue ? pPesoProm.Pesaje7.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje8 = " + (pPesoProm.Pesaje8.HasValue ? pPesoProm.Pesaje8.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje9 = " + (pPesoProm.Pesaje9.HasValue ? pPesoProm.Pesaje9.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje10 = " + (pPesoProm.Pesaje10.HasValue ? pPesoProm.Pesaje10.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "funparm = '" + (pPesoProm.Funparm.HasValue ? (pPesoProm.Funparm.Value == true ? "1" : "0") : "null") + "' " +
                                                       "where idProduccion = " + pPesoProm.IdProduccion, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPesoProm.IdProduccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoProm " +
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

        public static bool BorrarPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoProm " +
                                                       "where idProduccion = " + pIdProduccion, pConexion.ConexionZupla);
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

        public static bool BorrarPorProduccionFunparm(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoProm " +
                                                       "where idProduccion = " + pIdProduccion + " and " +
                                                             "funparm = 1", pConexion.ConexionZupla);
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
        
        public static proPesoProm Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false 
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PesoProm;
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

        public static List<proPesoProm> BuscarPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proPesoProm> _pesoPromedio = new List<proPesoProm>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where idProduccion = " + pIdProduccion + " and funparm <> 1", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoProm);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _pesoPromedio.Where(peso => peso.Funparm == false).ToList();
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoProm> BuscarPorProduccion(int pIdProduccion)
        {
            List<proPesoProm> _pesoPromedio = new List<proPesoProm>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where idProduccion = " + pIdProduccion + " and funparm <> 1", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoProm);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _pesoPromedio.Where(peso => peso.Funparm == false).ToList();
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoProm> BuscarPorProduccionFunparm(int pIdProduccion, Conexion pConexion)
        {
            List<proPesoProm> _pesoPromedio = new List<proPesoProm>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where idProduccion = " + pIdProduccion + " and funparm = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoProm);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _pesoPromedio;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoProm> BuscarPorIdsProduccion(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<proPesoProm> _pesoPromedio = new List<proPesoProm>();

            if (pIdsProduccion.Count == 0)
                return _pesoPromedio;

            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where idProduccion in " + _ids + " and funparm <> 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoProm);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _pesoPromedio.Where(peso => peso.Funparm == false).ToList();
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoProm> BuscarPorIdsProduccionFunparm(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<proPesoProm> _pesoPromedio = new List<proPesoProm>();

            if (pIdsProduccion.Count == 0)
                return _pesoPromedio;

            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm " +
                                                       "where idProduccion in " + _ids + " and funparm = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoProm);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _pesoPromedio;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoProm> ObtenerTodos(Conexion pConexion)
        {
            List<proPesoProm> _PesoProms = new List<proPesoProm>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoProm", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoProm _PesoProm = new proPesoProm
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProduccion = Int32.Parse(dr["idProduccion"].ToString()),
                        Pesaje1 = dr["pesaje1"].ToString() != "" ? decimal.Parse(dr["pesaje1"].ToString()) : (decimal?)null,
                        Pesaje2 = dr["pesaje2"].ToString() != "" ? decimal.Parse(dr["pesaje2"].ToString()) : (decimal?)null,
                        Pesaje3 = dr["pesaje3"].ToString() != "" ? decimal.Parse(dr["pesaje3"].ToString()) : (decimal?)null,
                        Pesaje4 = dr["pesaje4"].ToString() != "" ? decimal.Parse(dr["pesaje4"].ToString()) : (decimal?)null,
                        Pesaje5 = dr["pesaje5"].ToString() != "" ? decimal.Parse(dr["pesaje5"].ToString()) : (decimal?)null,
                        Pesaje6 = dr["pesaje6"].ToString() != "" ? decimal.Parse(dr["pesaje6"].ToString()) : (decimal?)null,
                        Pesaje7 = dr["pesaje7"].ToString() != "" ? decimal.Parse(dr["pesaje7"].ToString()) : (decimal?)null,
                        Pesaje8 = dr["pesaje8"].ToString() != "" ? decimal.Parse(dr["pesaje8"].ToString()) : (decimal?)null,
                        Pesaje9 = dr["pesaje9"].ToString() != "" ? decimal.Parse(dr["pesaje9"].ToString()) : (decimal?)null,
                        Pesaje10 = dr["pesaje10"].ToString() != "" ? decimal.Parse(dr["pesaje10"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _PesoProms.Add(_PesoProm);
                }
                return _PesoProms;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<Tuple<int, decimal>> CalcularPesosPromedio(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<Tuple<int, decimal>> _pesosProm = new List<Tuple<int,decimal>>();
            foreach (int _idProduccion in pIdsProduccion)
            {
                proPesoProm _pesoProm = BuscarPorProduccion(_idProduccion, pConexion).FirstOrDefault();

                if (_pesoProm != null)
                {
                    int _pesajes = 0;
                    decimal _pesoTotal = 0;

                    if (_pesoProm.Pesaje1.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje1.Value; }
                    if (_pesoProm.Pesaje2.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje2.Value; }
                    if (_pesoProm.Pesaje3.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje3.Value; }
                    if (_pesoProm.Pesaje4.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje4.Value; }
                    if (_pesoProm.Pesaje5.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje5.Value; }
                    if (_pesoProm.Pesaje6.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje6.Value; }
                    if (_pesoProm.Pesaje7.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje7.Value; }
                    if (_pesoProm.Pesaje8.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje8.Value; }
                    if (_pesoProm.Pesaje9.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje9.Value; }
                    if (_pesoProm.Pesaje10.HasValue) { _pesajes += 1; _pesoTotal += _pesoProm.Pesaje10.Value; }

                    _pesosProm.Add(new Tuple<int, decimal>(_idProduccion, _pesoTotal / _pesajes));
                }
            }
            return _pesosProm;
        }
        #endregion
    }

}