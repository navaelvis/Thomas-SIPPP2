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
    public partial class MetodosCausaParada
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proCausaParada pCausaParada, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proCausaParada (codigoCausaParada, descripcion, idPlanta, idGrupoCausaParada, idSubGrupoCausaParada, activa, fechaCreacion) " +
                                                       "values ('" + pCausaParada.CodigoCausaParada + "', " +
                                                                "" + (pCausaParada.Descripcion != null ? "'" + pCausaParada.Descripcion + "'" : "null") + ", " +
                                                                "" + (pCausaParada.IdPlanta != null ? "" + pCausaParada.IdPlanta + "" : "null") + ", " +
                                                                "" + (pCausaParada.IdGrupo != null ? "" + pCausaParada.IdGrupo + "" : "null") + ", " +
                                                                "" + (pCausaParada.IdSubGrupoCausaParada.HasValue ? "" + pCausaParada.IdSubGrupoCausaParada.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pCausaParada.Activa ? 1 : 0) + ", " +
                                                                "" + (pCausaParada.FechaCreacion.HasValue ? "'" + pCausaParada.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCausaParada.CodigoCausaParada, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proCausaParada pCausaParada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proCausaParada " +
                                                       "set codigoCausaParada = '" + pCausaParada.CodigoCausaParada + "', " +
                                                           "descripcion = " + (pCausaParada.Descripcion != null ? "'" + pCausaParada.Descripcion + "'" : "null") + ", " +
                                                           "idPlanta = " + (pCausaParada.IdPlanta != null ? "" + pCausaParada.IdPlanta + "" : "null") + ", " +
                                                           "idGrupoCausaParada = " + (pCausaParada.IdGrupo != null ? "" + pCausaParada.IdGrupo + "" : "null") + ", " +
                                                           "idSubGrupoCausaParada = " + (pCausaParada.IdSubGrupoCausaParada.HasValue ? "" + pCausaParada.IdSubGrupoCausaParada.Value.ToString() + "" : "null") + ", " +
                                                           "activa = " + (pCausaParada.Activa ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "' " +
                                                       "where id = " + pCausaParada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCausaParada.CodigoCausaParada, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proCausaParada " +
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

        public static proCausaParada Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proCausaParada " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proCausaParada _CausaParada = new proCausaParada
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoCausaParada = dr["codigoCausaParada"].ToString(),
                        Descripcion = dr["descripcion"].ToString() != "" ? dr["descripcion"].ToString() : null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? Int32.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        IdGrupo = dr["idGrupoCausaParada"].ToString() != "" ? Int32.Parse(dr["idGrupoCausaParada"].ToString()) : (int?)null,
                        IdSubGrupoCausaParada = dr["idSubGrupoCausaParada"].ToString() != "" ? int.Parse(dr["idSubGrupoCausaParada"].ToString()) : (int?)null,
                        Activa = dr["activa"].ToString() == "1" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _CausaParada;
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

        public static proCausaParada BuscarPorCodigo(string pCodigoCausaParada, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proCausaParada " +
                                                       "where codigoCausaParada = '" + pCodigoCausaParada + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proCausaParada _CausaParada = new proCausaParada
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoCausaParada = dr["codigoCausaParada"].ToString(),
                        Descripcion = dr["descripcion"].ToString() != "" ? dr["descripcion"].ToString() : null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? Int32.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        IdGrupo = dr["idGrupoCausaParada"].ToString() != "" ? Int32.Parse(dr["idGrupoCausaParada"].ToString()) : (int?)null,
                        IdSubGrupoCausaParada = dr["idSubGrupoCausaParada"].ToString() != "" ? int.Parse(dr["idSubGrupoCausaParada"].ToString()) : (int?)null,
                        Activa = dr["activa"].ToString() == "1" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _CausaParada;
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

        public static List<proCausaParada> ObtenerTodos(Conexion pConexion)
        {
            List<proCausaParada> _CausaParadas = new List<proCausaParada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proCausaParada", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCausaParada _CausaParada = new proCausaParada
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoCausaParada = dr["codigoCausaParada"].ToString(),
                        Descripcion = dr["descripcion"].ToString() != "" ? dr["descripcion"].ToString() : null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? Int32.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        IdGrupo = dr["idGrupoCausaParada"].ToString() != "" ? Int32.Parse(dr["idGrupoCausaParada"].ToString()) : (int?)null,
                        IdSubGrupoCausaParada = dr["idSubGrupoCausaParada"].ToString() != "" ? int.Parse(dr["idSubGrupoCausaParada"].ToString()) : (int?)null,
                        Activa = dr["activa"].ToString() == "True" ? true : false
                    };
                    _CausaParadas.Add(_CausaParada);
                }
                return _CausaParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}