using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Produccion
{    
    public partial class MetodosPesoPromEstuche
    {   
        #region Métodos públicos
        public static bool Insertar(proPesoPromEstuche pPesoPromEstuche, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoPromEstuche (idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, fechaCreacion, funparm) " +
                                                       "values (" + pPesoPromEstuche.IdProduccion + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje1.HasValue ? pPesoPromEstuche.Pesaje1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje2.HasValue ? pPesoPromEstuche.Pesaje2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje3.HasValue ? pPesoPromEstuche.Pesaje3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje4.HasValue ? pPesoPromEstuche.Pesaje4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje5.HasValue ? pPesoPromEstuche.Pesaje5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje6.HasValue ? pPesoPromEstuche.Pesaje6.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje7.HasValue ? pPesoPromEstuche.Pesaje7.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje8.HasValue ? pPesoPromEstuche.Pesaje8.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje9.HasValue ? pPesoPromEstuche.Pesaje9.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje10.HasValue ? pPesoPromEstuche.Pesaje10.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'" + ", " +
                                                                "" + (pPesoPromEstuche.Funparm.HasValue ? (pPesoPromEstuche.Funparm.Value == true ? "1" : "0") : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoPromEstuche.IdProduccion, "MetodosPesoPromEstuche_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPesoPromEstuche pPesoPromEstuche, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPesoPromEstuche " +
                                                       "set pesaje1 = " + (pPesoPromEstuche.Pesaje1.HasValue ? pPesoPromEstuche.Pesaje1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje2 = " + (pPesoPromEstuche.Pesaje2.HasValue ? pPesoPromEstuche.Pesaje2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje3 = " + (pPesoPromEstuche.Pesaje3.HasValue ? pPesoPromEstuche.Pesaje3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje4 = " + (pPesoPromEstuche.Pesaje4.HasValue ? pPesoPromEstuche.Pesaje4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje5 = " + (pPesoPromEstuche.Pesaje5.HasValue ? pPesoPromEstuche.Pesaje5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje6 = " + (pPesoPromEstuche.Pesaje6.HasValue ? pPesoPromEstuche.Pesaje6.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje7 = " + (pPesoPromEstuche.Pesaje7.HasValue ? pPesoPromEstuche.Pesaje7.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje8 = " + (pPesoPromEstuche.Pesaje8.HasValue ? pPesoPromEstuche.Pesaje8.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje9 = " + (pPesoPromEstuche.Pesaje9.HasValue ? pPesoPromEstuche.Pesaje9.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "pesaje10 = " + (pPesoPromEstuche.Pesaje10.HasValue ? pPesoPromEstuche.Pesaje10.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "funparm = '" + (pPesoPromEstuche.Funparm.HasValue ? (pPesoPromEstuche.Funparm.Value == true ? "1" : "0") : "null") + "' " +
                                                       "where idProduccion = " + pPesoPromEstuche.IdProduccion, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPesoPromEstuche.IdProduccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromEstuche " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromEstuche " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromEstuche " +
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
        
        public static proPesoPromEstuche Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    return _PesoPromEstuche;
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

        public static List<proPesoPromEstuche> BuscarPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proPesoPromEstuche> _pesoPromedio = new List<proPesoPromEstuche>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche " +
                                                       "where idProduccion = " + pIdProduccion + " and funparm <> 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    _pesoPromedio.Add(_PesoPromEstuche);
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

        public static List<proPesoPromEstuche> BuscarPorProduccionFunparm(int pIdProduccion, Conexion pConexion)
        {
            List<proPesoPromEstuche> _pesoPromedio = new List<proPesoPromEstuche>();
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche " +
                                                       "where idProduccion = " + pIdProduccion + " and funparm = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    _pesoPromedio.Add(_PesoPromEstuche);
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

        public static List<proPesoPromEstuche> BuscarPorIdsProduccion(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<proPesoPromEstuche> _pesoPromedio = new List<proPesoPromEstuche>();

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

            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche " +
                                                       "where idProduccion in " + _ids + " and funparm <> 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    _pesoPromedio.Add(_PesoPromEstuche);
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

        public static List<proPesoPromEstuche> BuscarPorIdsProduccionFunparm(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<proPesoPromEstuche> _pesoPromedio = new List<proPesoPromEstuche>();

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

            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche " +
                                                       "where idProduccion in " + _ids + " and funparm = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    _pesoPromedio.Add(_PesoPromEstuche);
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

        public static List<proPesoPromEstuche> ObtenerTodos(Conexion pConexion)
        {
            List<proPesoPromEstuche> _PesoPromEstuches = new List<proPesoPromEstuche>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, funparm, fechaCreacion, fechaModificacion from proPesoPromEstuche", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromEstuche _PesoPromEstuche = new proPesoPromEstuche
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
                    _PesoPromEstuches.Add(_PesoPromEstuche);
                }
                return _PesoPromEstuches;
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
                proPesoPromEstuche _pesoProm = BuscarPorProduccion(_idProduccion, pConexion).FirstOrDefault();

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

        #region Métodos públicos con Transacción
        public static bool Insertar(proPesoPromEstuche pPesoPromEstuche, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoPromEstuche (idProduccion, pesaje1, pesaje2, pesaje3, pesaje4, pesaje5, pesaje6, pesaje7, pesaje8, pesaje9, pesaje10, fechaCreacion, funparm) " +
                                                       "values (" + pPesoPromEstuche.IdProduccion + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje1.HasValue ? pPesoPromEstuche.Pesaje1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje2.HasValue ? pPesoPromEstuche.Pesaje2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje3.HasValue ? pPesoPromEstuche.Pesaje3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje4.HasValue ? pPesoPromEstuche.Pesaje4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje5.HasValue ? pPesoPromEstuche.Pesaje5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje6.HasValue ? pPesoPromEstuche.Pesaje6.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje7.HasValue ? pPesoPromEstuche.Pesaje7.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje8.HasValue ? pPesoPromEstuche.Pesaje8.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje9.HasValue ? pPesoPromEstuche.Pesaje9.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pPesoPromEstuche.Pesaje10.HasValue ? pPesoPromEstuche.Pesaje10.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'" + ", " +
                                                                "" + (pPesoPromEstuche.Funparm.HasValue ? (pPesoPromEstuche.Funparm.Value == true ? "1" : "0") : "null") + ")", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoPromEstuche.IdProduccion, "MetodosPesoPromEstuche_Insertar " + ex.Message));
            }
            finally
            {
                
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromEstuche " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;

            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ImposibleEliminar, pId, ex.Message));
            }
            return false;
        }
        #endregion
    }

}