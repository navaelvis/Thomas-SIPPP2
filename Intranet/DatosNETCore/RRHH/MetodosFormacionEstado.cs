using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacionEstado
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacionEstado pFormacionEstado, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacionEstado (codigoDeEstado, descripcion, activo, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values ('" + pFormacionEstado.CodigoDeEstado + "', " +
                                                                "'" + pFormacionEstado.Descripcion + "', " +
                                                                "" + (pFormacionEstado.Activo ? "1" : "0") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacionEstado.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacionEstado.CodigoDeEstado, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacionEstado pFormacionEstado, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionEstado " +
                "set CodigoDeEstado = '" + pFormacionEstado.CodigoDeEstado + "', " +
                    "Descripcion = '" + pFormacionEstado.Descripcion + "', " +
                    "Activo = " + (pFormacionEstado.Activo ? "1" : "0") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacionEstado.Usuario + "' " +
                "where id = " + pFormacionEstado.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacionEstado.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionEstado " +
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

        public static rrhhFormacionEstado Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionEstado " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionEstado _factor = new rrhhFormacionEstado();
                    MapearCampos(dr, out _factor);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _factor;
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

        public static List<rrhhFormacionEstado> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacionEstado> _factores = new List<rrhhFormacionEstado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionEstado", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionEstado _factor = new rrhhFormacionEstado();
                    MapearCampos(dr, out _factor);
                    _factores.Add(_factor);
                }
                return _factores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacionEstado pFormacionEstado)
        {
            pFormacionEstado = new rrhhFormacionEstado
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeEstado = pDr["CodigoDeEstado"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["Activo"].ToString() == "True",
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacionEstado pFormacionEstado)
        {
            pFormacionEstado = new rrhhFormacionEstado
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeEstado = pDr["CodigoDeEstado"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["Activo"].ToString() == "True",
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        #endregion
    }
}