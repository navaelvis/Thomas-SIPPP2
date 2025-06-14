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
    /// Descripción breve de MetodosAlerta
    /// </summary>
    public partial class MetodosAlerta
    {
        #region Métodos públicos
        public static bool Insertar(genAlerta pAlerta, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into genAlerta (userName, ultimaAlertaDeCompra) " +
                                                       "values ('" + pAlerta.UserName + "', " +
                                                                "'" + pAlerta.UltimaAlertaDeCompra.ToString("yyyy-MM-dd") + "'" +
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAlerta.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(genAlerta pAlerta, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update genAlerta " +
                                                       "set userName = '" + pAlerta.UserName + "', " +
                                                           "ultimaAlertaDeCompra = '" + pAlerta.UltimaAlertaDeCompra.ToString("yyyy-MM-dd") + "' " +
                                                       "where id = " + pAlerta.Id + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAlerta.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from genAlerta " +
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

        public static genAlerta Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from genAlerta " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    genAlerta _pConexionfiguracion = new genAlerta
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UltimaAlertaDeCompra = DateTime.Parse(dr["UltimaAlertaDeCompra"].ToString())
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

        public static List<genAlerta> ObtenerTodos(Conexion pConexion)
        {
            List<genAlerta> _pConexionfiguracions = new List<genAlerta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from genAlerta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    genAlerta _pConexionfiguracion = new genAlerta
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        UserName = dr["UserName"].ToString(),
                        UltimaAlertaDeCompra = DateTime.Parse(dr["UltimaAlertaDeCompra"].ToString())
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