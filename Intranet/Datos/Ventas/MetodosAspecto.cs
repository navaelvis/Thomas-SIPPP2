using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    public partial class MetodosAspecto
    {
        #region Métodos públicos
        public static bool Insertar(venAspecto pAspecto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venAspecto (codigoDeAspecto, descripcion, activo, fechaCreacion, usuario) " +
                                                       "values ('" + pAspecto.CodigoDeAspecto + "', " +
                                                                "'" + pAspecto.Descripcion + "', " +
                                                                "" + (pAspecto.Activo ? "1" : "0") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pAspecto.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAspecto.CodigoDeAspecto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(venAspecto pAspecto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update venAspecto " +
                "set codigoDeAspecto = '" + pAspecto.CodigoDeAspecto + "', " +
                    "descripcion = '" + pAspecto.Descripcion + "', " +
                    "activo = " + (pAspecto.Activo ? "1" : "0") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pAspecto.Usuario + "' " +
                "where id = " + pAspecto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAspecto.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from venAspecto " +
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

        public static venAspecto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from venAspecto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venAspecto _aspecto = new venAspecto();
                    MapearCampos(dr, out _aspecto);
                    //{
                    //    Id = int.Parse(dr["id"].ToString()),
                    //    Descripcion = dr["Descripcion"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _aspecto;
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

        public static List<venAspecto> ObtenerTodos(Conexion pConexion)
        {
            List<venAspecto> _aspectoes = new List<venAspecto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venAspecto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venAspecto _aspecto = new venAspecto();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out venAspecto pAspecto)
        {
            pAspecto = new venAspecto
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeAspecto = pDr["CodigoDeAspecto"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out venAspecto pAspecto)
        {
            pAspecto = new venAspecto
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeAspecto = pDr["CodigoDeAspecto"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}