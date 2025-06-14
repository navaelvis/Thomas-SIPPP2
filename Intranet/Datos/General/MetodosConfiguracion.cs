using Dominio.General;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.General
{
    /// <summary>
    /// Descripción breve de MetodosConfiguracion
    /// </summary>
    public partial class MetodosConfiguracion
    {
        #region Métodos públicos
        public static bool Insertar(genConfiguracion pConfiguracion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into genConfiguracion (idSupervisorTurno1PS, idSupervisorTurno2PS, idSupervisorTurno3PS, idTurno1, idTurno2, idTurno3, idSupervisorTurno1PP, idSupervisorTurno2PP, idSupervisorTurno3PP, DiasParaEnvioDeAlertaDeCompra, CorreoParaEnvioDeAlertaDeCompra) " +
                                                       "values (" + pConfiguracion.IdSupervisorTurno1PS + ", " +
                                                                "" + pConfiguracion.IdSupervisorTurno2PS + ", " +
                                                                "" + pConfiguracion.IdSupervisorTurno3PS + ", " +
                                                                "" + pConfiguracion.IdTurno1 + ", " +
                                                                "" + pConfiguracion.IdTurno2 + ", " +
                                                                "" + pConfiguracion.IdTurno3 + ", " +
                                                                "" + pConfiguracion.IdSupervisorTurno1PP + ", " +
                                                                "" + pConfiguracion.IdSupervisorTurno2PP + ", " +
                                                                "" + pConfiguracion.IdSupervisorTurno3PP + ", " +
                                                                "" + pConfiguracion.DiasParaEnvioDeAlertaDeCompra + ", " +
                                                                "'" + pConfiguracion.CorreoParaEnvioDeAlertaDeCompra + "'" +
                                                                ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pConfiguracion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(genConfiguracion pConfiguracion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update genConfiguracion " +
                                                       "set idSupervisorTurno1PS = " + pConfiguracion.IdSupervisorTurno1PS + ", " +
                                                           "idSupervisorTurno2PS = " + pConfiguracion.IdSupervisorTurno2PS + ", " +
                                                           "idSupervisorTurno3PS = " + pConfiguracion.IdSupervisorTurno3PS + ", " +
                                                           "idTurno1 = " + pConfiguracion.IdTurno1 + ", " +
                                                           "idTurno2 = " + pConfiguracion.IdTurno2 + ", " +
                                                           "idTurno3 = " + pConfiguracion.IdTurno3 + ", " +
                                                           "idSupervisorTurno1PP = " + pConfiguracion.IdSupervisorTurno1PP + ", " +
                                                           "idSupervisorTurno2PP = " + pConfiguracion.IdSupervisorTurno2PP + ", " +
                                                           "idSupervisorTurno3PP = " + pConfiguracion.IdSupervisorTurno3PP + ", " +
                                                           "DiasParaEnvioDeAlertaDeCompra = " + pConfiguracion.DiasParaEnvioDeAlertaDeCompra + ", " +
                                                           "CorreoParaEnvioDeAlertaDeCompra = '" + pConfiguracion.CorreoParaEnvioDeAlertaDeCompra + "'" +
                                                       "where id = " + pConfiguracion.Id + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pConfiguracion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(string pUserName, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from genConfiguracion " +
                                                       "where id = " + pUserName, pConexion.ConexionZupla);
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

        public static genConfiguracion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from genConfiguracion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    genConfiguracion _pConexionfiguracion = new genConfiguracion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdSupervisorTurno1PS = Int32.Parse(dr["idSupervisorTurno1PS"].ToString()),
                        IdSupervisorTurno2PS = Int32.Parse(dr["idSupervisorTurno2PS"].ToString()),
                        IdSupervisorTurno3PS = Int32.Parse(dr["idSupervisorTurno3PS"].ToString()),
                        IdSupervisorTurno1PP = Int32.Parse(dr["idSupervisorTurno1PP"].ToString()),
                        IdSupervisorTurno2PP = Int32.Parse(dr["idSupervisorTurno2PP"].ToString()),
                        IdSupervisorTurno3PP = Int32.Parse(dr["idSupervisorTurno3PP"].ToString()),
                        IdTurno1 = Int32.Parse(dr["idTurno1"].ToString()),
                        IdTurno2 = Int32.Parse(dr["idTurno2"].ToString()),
                        IdTurno3 = Int32.Parse(dr["idTurno3"].ToString()),
                        DiasParaEnvioDeAlertaDeCompra = Int16.Parse(dr["DiasParaEnvioDeAlertaDeCompra"].ToString()),
                        CorreoParaEnvioDeAlertaDeCompra = dr["CorreoParaEnvioDeAlertaDeCompra"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _pConexionfiguracion;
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

        public static List<genConfiguracion> ObtenerTodos(Conexion pConexion)
        {
            List<genConfiguracion> _pConexionfiguracions = new List<genConfiguracion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * " +
                                                             "from genConfiguracion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    genConfiguracion _pConexionfiguracion = new genConfiguracion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdSupervisorTurno1PS = Int32.Parse(dr["idSupervisorTurno1PS"].ToString()),
                        IdSupervisorTurno2PS = Int32.Parse(dr["idSupervisorTurno2PS"].ToString()),
                        IdSupervisorTurno3PS = Int32.Parse(dr["idSupervisorTurno3PS"].ToString()),
                        IdSupervisorTurno1PP = Int32.Parse(dr["idSupervisorTurno1PP"].ToString()),
                        IdSupervisorTurno2PP = Int32.Parse(dr["idSupervisorTurno2PP"].ToString()),
                        IdSupervisorTurno3PP = Int32.Parse(dr["idSupervisorTurno3PP"].ToString()),
                        IdTurno1 = Int32.Parse(dr["idTurno1"].ToString()),
                        IdTurno2 = Int32.Parse(dr["idTurno2"].ToString()),
                        IdTurno3 = Int32.Parse(dr["idTurno3"].ToString()),
                        DiasParaEnvioDeAlertaDeCompra = Int16.Parse(dr["diasParaEnvioDeAlertaDeCompra"].ToString()),
                        CorreoParaEnvioDeAlertaDeCompra = dr["CorreoParaEnvioDeAlertaDeCompra"].ToString()
                    };
                    _pConexionfiguracions.Add(_pConexionfiguracion);
                }
                return _pConexionfiguracions;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}