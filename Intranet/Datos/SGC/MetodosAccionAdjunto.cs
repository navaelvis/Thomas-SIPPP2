using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosAccionAdjunto
    {
        #region Métodos públicos
        public static bool Insertar(sgcAccionAdjunto pAccionAdjunto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcAccionAdjunto (codigoDelAdjunto, descripcion, hallazgoAnalisis, adjunto, idAccion) " +
                                                       "values ('" + pAccionAdjunto.CodigoDelAdjunto + "', " +
                                                               "'" + pAccionAdjunto.Descripcion + "', " +
                                                               "" + (pAccionAdjunto.HallazgoAnalisis ? 1 : 0) + ", " +
                                                               "'" + pAccionAdjunto.Adjunto + "', " +
                                                               "" + pAccionAdjunto.IdAccion + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAccionAdjunto.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcAccionAdjunto pAccionAdjunto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcAccionAdjunto " +
                                                       "set codigoDelAdjunto  = '" + pAccionAdjunto.CodigoDelAdjunto + "', " +
                                                           "descripcion = '" + pAccionAdjunto.Descripcion + "', " +
                                                           "hallazgoAnalisis = " + (pAccionAdjunto.HallazgoAnalisis ? 1 : 0) + ", " +
                                                           "adjunto = " + pAccionAdjunto.Adjunto + ", " +
                                                           "idAccion = " + pAccionAdjunto.IdAccion + " " +
                                                       "where id = " + pAccionAdjunto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAccionAdjunto.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcAccionAdjunto " +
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

        public static sgcAccionAdjunto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAccionAdjunto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAccionAdjunto _AccionAdjunto = new sgcAccionAdjunto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDelAdjunto = dr["codigoDelAdjunto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        HallazgoAnalisis = dr["HallazgoAnalisis"].ToString() == "True" ? true : false,
                        Adjunto = dr["adjunto"].ToString(),
                        IdAccion = int.Parse(dr["idAccion"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _AccionAdjunto;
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

        public static List<sgcAccionAdjunto> BuscarPorIdAccion(int pIdAccion, Conexion pConexion)
        {
            List<sgcAccionAdjunto> _almacens = new List<sgcAccionAdjunto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccionAdjunto " +
                                                       "where idAccion = " + pIdAccion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAccionAdjunto _AccionAdjunto = new sgcAccionAdjunto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDelAdjunto = dr["codigoDelAdjunto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        HallazgoAnalisis = dr["HallazgoAnalisis"].ToString() == "True" ? true : false,
                        Adjunto = dr["adjunto"].ToString(),
                        IdAccion = int.Parse(dr["idAccion"].ToString())
                    };
                    _almacens.Add(_AccionAdjunto);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcAccionAdjunto> ObtenerTodos(Conexion pConexion)
        {
            List<sgcAccionAdjunto> _almacens = new List<sgcAccionAdjunto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccionAdjunto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcAccionAdjunto _AccionAdjunto = new sgcAccionAdjunto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDelAdjunto = dr["codigoDelAdjunto"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        HallazgoAnalisis = dr["HallazgoAnalisis"].ToString() == "True" ? true : false,
                        Adjunto = dr["adjunto"].ToString(),
                        IdAccion = int.Parse(dr["idAccion"].ToString())
                    };
                    _almacens.Add(_AccionAdjunto);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}