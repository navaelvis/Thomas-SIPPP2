using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosLoteJ600
    {
        #region Métodos públicos
        public static bool Insertar(proLoteJ600 pLoteJ600, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proLoteJ600 (idProduccion, idLote, codigoLote, numeroEstibas, " +
                                                                                                "idProduccionTemporal) " +
                                                       "values (" + (pLoteJ600.IdProduccion.HasValue ? pLoteJ600.IdProduccion.Value.ToString() : "null") + ", " +
                                                                "" + pLoteJ600.IdLote + ", " +
                                                                "'" + pLoteJ600.CodigoLote + "', " +
                                                                "" + pLoteJ600.NumeroEstibas + ", " +
                                                                "" + pLoteJ600.IdProduccionTemporal + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pLoteJ600.IdProduccion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proLoteJ600 pLoteJ600, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proLoteJ600 " +
                                                       "set idProduccion = " + (pLoteJ600.IdProduccion.HasValue ? pLoteJ600.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "idLote = " + pLoteJ600.IdLote + ", " +
                                                           "codigoLote = '" + pLoteJ600.CodigoLote + "', " +
                                                           "numeroEstibas = " + pLoteJ600.NumeroEstibas + ", " +
                                                           "idProduccionTemporal = " + pLoteJ600.IdProduccionTemporal + " " +
                                                       "where id = " + pLoteJ600.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pLoteJ600.IdProduccion, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteJ600 " +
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

        public static bool BorrarPorIdProduccion(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteJ600 " +
                                                       "where id = " + pIdProduccion, pConexion.ConexionZupla);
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

        public static List<proLoteJ600> Buscar(int pId, Conexion pConexion)
        {
            List<proLoteJ600> _detalles = new List<proLoteJ600>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteJ600 " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteJ600 _LoteJ600 = new proLoteJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccion = dr["idProduccion"].ToString() != "" ?  int.Parse(dr["idProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _detalles.Add(_LoteJ600);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteJ600> BuscarPorIdProduccionTemporal(int pIdProduccionTemporal, Conexion pConexion)
        {
            List<proLoteJ600> _detalles = new List<proLoteJ600>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteJ600 " +
                                                       "where idProduccionTemporal = " + pIdProduccionTemporal, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteJ600 _LoteJ600 = new proLoteJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccion = dr["idProduccion"].ToString() != "" ? int.Parse(dr["idProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _detalles.Add(_LoteJ600);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteJ600> ObtenerTodos(Conexion pConexion)
        {
            List<proLoteJ600> _LoteJ600s = new List<proLoteJ600>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proLoteJ600", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proLoteJ600 _LoteJ600 = new proLoteJ600
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccion = dr["idProduccion"].ToString() != "" ? int.Parse(dr["idProduccion"].ToString()) : (int?)null,
                        IdProduccionTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _LoteJ600s.Add(_LoteJ600);
                }
                return _LoteJ600s;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}