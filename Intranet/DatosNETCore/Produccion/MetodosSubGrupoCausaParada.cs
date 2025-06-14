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
    public partial class MetodosSubGrupoCausaParada
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proSubGrupoCausaParada pGrupoCausaParada, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proSubGrupoCausaParada (codigoSubGrupoCausaParada, descripcion, idGrupoCausaParada, usuario, fechaCreacion) " + 
                                                       "values ('" + pGrupoCausaParada.CodigoSubGrupoCausaParada + "', " +
                                                                "'" + pGrupoCausaParada.Descripcion + "', " +
                                                                "" + (pGrupoCausaParada.IdGrupoCausaParada.HasValue ? pGrupoCausaParada.IdGrupoCausaParada.Value.ToString() : "null") + ", " +
                                                                "'" + pGrupoCausaParada.Usuario + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'" + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pGrupoCausaParada.CodigoSubGrupoCausaParada, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proSubGrupoCausaParada pGrupoCausaParada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proSubGrupoCausaParada " +
                                                       "set codigoSubGrupoCausaParada = '" + pGrupoCausaParada.CodigoSubGrupoCausaParada + "', " +
                                                           "descripcion = '" + pGrupoCausaParada.Descripcion + "', " +
                                                           "usuario = '" + pGrupoCausaParada.Descripcion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "idGrupoCausaParada = " + (pGrupoCausaParada.IdGrupoCausaParada.HasValue ? pGrupoCausaParada.IdGrupoCausaParada.Value.ToString() : "null") + " " +
                                                       "where id = " + pGrupoCausaParada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pGrupoCausaParada.CodigoSubGrupoCausaParada, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proSubGrupoCausaParada " +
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

        public static proSubGrupoCausaParada Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proSubGrupoCausaParada " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proSubGrupoCausaParada _grupoCausaParada = new proSubGrupoCausaParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoSubGrupoCausaParada = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdGrupoCausaParada = dr["idGrupoCausaParada"].ToString() != "" ? int.Parse(dr["idGrupoCausaParada"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _grupoCausaParada;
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

        public static List<proSubGrupoCausaParada> ObtenerTodos(Conexion pConexion)
        {
            List<proSubGrupoCausaParada> _grupoCausaParadas = new List<proSubGrupoCausaParada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proSubGrupoCausaParada", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proSubGrupoCausaParada _grupoCausaParada = new proSubGrupoCausaParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoSubGrupoCausaParada = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdGrupoCausaParada = dr["idGrupoCausaParada"].ToString() != "" ? int.Parse(dr["idGrupoCausaParada"].ToString()) : (int?)null
                    };
                    _grupoCausaParadas.Add(_grupoCausaParada);
                }
                return _grupoCausaParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}