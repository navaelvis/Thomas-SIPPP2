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
    public partial class MetodosAyudanteDeLinea
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proAyudanteDeLinea pAyudanteDeLinea, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proAyudanteDeLinea (nombre, idProduccionTemporal, idProduccion) " +
                                                       "values ('" + pAyudanteDeLinea.Empacador + "', " +
                                                                "" + pAyudanteDeLinea.IdProduciconTemporal + ", " +
                                                                "" + (pAyudanteDeLinea.IdProduccion.HasValue ? pAyudanteDeLinea.IdProduccion.Value.ToString() : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAyudanteDeLinea.Id, "MetodosAyudanteDeLinea_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proAyudanteDeLinea pAyudanteDeLinea, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proAyudanteDeLinea " +
                                                       "set nombre = '" + pAyudanteDeLinea.Empacador + "', " +
                                                           "idProduccionTemporal = " + pAyudanteDeLinea.IdProduciconTemporal + ", " +
                                                           "idProduccion = " + (pAyudanteDeLinea.IdProduccion.HasValue ? pAyudanteDeLinea.IdProduccion.Value.ToString() : "null") + " " +
                                                       "where id = " + pAyudanteDeLinea.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAyudanteDeLinea.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proAyudanteDeLinea " +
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

        public static proAyudanteDeLinea Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proAyudanteDeLinea " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proAyudanteDeLinea _ProduccionTemporal = new proAyudanteDeLinea
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Empacador = dr["nombre"].ToString(),
                        IdProduciconTemporal = int.Parse(dr["IdProduciconTemporal"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static List<proAyudanteDeLinea> BuscarPorIdProduccionTemporal(int pIdProduccionTemporal)
        {
            List<proAyudanteDeLinea> _ProduccionTemporals = new List<proAyudanteDeLinea>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proAyudanteDeLinea " +
                                                       "where IdProduccionTemporal = " + pIdProduccionTemporal + "", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proAyudanteDeLinea _ProduccionTemporal = new proAyudanteDeLinea
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Empacador = dr["nombre"].ToString(),
                        IdProduciconTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proAyudanteDeLinea> BuscarPorIdProduccionTemporal(int pIdProduccionTemporal, Conexion pConexion)
        {
            List<proAyudanteDeLinea> _ProduccionTemporals = new List<proAyudanteDeLinea>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proAyudanteDeLinea " +
                                                       "where IdProduccionTemporal = " + pIdProduccionTemporal + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proAyudanteDeLinea _ProduccionTemporal = new proAyudanteDeLinea
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Empacador = dr["nombre"].ToString(),
                        IdProduciconTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proAyudanteDeLinea> BuscarPorIdProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proAyudanteDeLinea> _ProduccionTemporals = new List<proAyudanteDeLinea>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proAyudanteDeLinea " +
                                                       "where IdProduccion = " + pIdProduccion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proAyudanteDeLinea _ProduccionTemporal = new proAyudanteDeLinea
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Empacador = dr["nombre"].ToString(),
                        IdProduciconTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proAyudanteDeLinea> ObtenerTodos(Conexion pConexion)
        {
            List<proAyudanteDeLinea> _ProduccionTemporals = new List<proAyudanteDeLinea>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proAyudanteDeLinea", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proAyudanteDeLinea _ProduccionTemporal = new proAyudanteDeLinea
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Empacador = dr["nombre"].ToString(),
                        IdProduciconTemporal = int.Parse(dr["IdProduccionTemporal"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}