using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosObjetivoEstrategico
    {
        #region Métodos públicos
        public static bool Insertar(sgcObjetivoEstrategico pObjetivoEstrategico, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcObjetivoEstrategico (codigoObjetivoEstrategico, descripcion, activo, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pObjetivoEstrategico.CodigoObjetivoEstrategico + "', " +
                                                               "'" + pObjetivoEstrategico.Descripcion + "', " +
                                                               "" + (pObjetivoEstrategico.Activo ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pObjetivoEstrategico.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pObjetivoEstrategico.CodigoObjetivoEstrategico, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcObjetivoEstrategico pObjetivoEstrategico, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcObjetivoEstrategico " +
                                                       "set codigoObjetivoEstrategico = '" + pObjetivoEstrategico.CodigoObjetivoEstrategico + "', " +
                                                           "descripcion = '" + pObjetivoEstrategico.Descripcion + "', " +
                                                           "activo = " + (pObjetivoEstrategico.Activo ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pObjetivoEstrategico.Usuario + "' " +
                                                       "where id = " + pObjetivoEstrategico.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pObjetivoEstrategico.CodigoObjetivoEstrategico, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcObjetivoEstrategico " +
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

        public static sgcObjetivoEstrategico Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcObjetivoEstrategico " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcObjetivoEstrategico _ObjetivoEstrategico = new sgcObjetivoEstrategico
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoEstrategico = dr["codigoObjetivoEstrategico"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ObjetivoEstrategico;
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

        public static sgcObjetivoEstrategico BuscarPorCodigo(string pCodigoObjetivoEstrategico, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcObjetivoEstrategico " +
                                                       "where codigoObjetivoEstrategico = '" + pCodigoObjetivoEstrategico + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcObjetivoEstrategico _ObjetivoEstrategico = new sgcObjetivoEstrategico
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoEstrategico = dr["codigoObjetivoEstrategico"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ObjetivoEstrategico;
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

        public static List<sgcObjetivoEstrategico> ObtenerTodos(Conexion pConexion)
        {
            List<sgcObjetivoEstrategico> _almacens = new List<sgcObjetivoEstrategico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcObjetivoEstrategico", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcObjetivoEstrategico _ObjetivoEstrategico = new sgcObjetivoEstrategico
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoObjetivoEstrategico = dr["codigoObjetivoEstrategico"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ObjetivoEstrategico);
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