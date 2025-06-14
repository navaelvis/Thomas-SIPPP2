using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosCondicionPago
    {
        #region Métodos públicos
        public static bool Insertar(comCondicionPago pCondicionPago, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comCondicionPago (codigoCondicionPago, descripcion, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pCondicionPago.CodigoCondicionPago + "', " +
                                                               "'" + pCondicionPago.Descripcion + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pCondicionPago.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCondicionPago.CodigoCondicionPago, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comCondicionPago pCondicionPago, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comCondicionPago " +
                                                       "set codigoCondicionPago = '" + pCondicionPago.CodigoCondicionPago + "', " +
                                                           "descripcion = '" + pCondicionPago.Descripcion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pCondicionPago.Usuario + "' " +
                                                       "where id = " + pCondicionPago.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCondicionPago.CodigoCondicionPago, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comCondicionPago " +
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

        public static comCondicionPago Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comCondicionPago " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comCondicionPago _CondicionPago = new comCondicionPago
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoCondicionPago = dr["codigoCondicionPago"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _CondicionPago;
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

        public static List<comCondicionPago> ObtenerTodos(Conexion pConexion)
        {
            List<comCondicionPago> _pConexiondicionesPago = new List<comCondicionPago>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comCondicionPago", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comCondicionPago _CondicionPago = new comCondicionPago
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoCondicionPago = dr["codigoCondicionPago"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _pConexiondicionesPago.Add(_CondicionPago);
                }
                return _pConexiondicionesPago;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}