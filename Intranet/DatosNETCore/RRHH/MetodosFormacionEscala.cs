using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacionEscala
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacionEscala pFormacionEscala, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacionEscala (codigoDeEscala, descripcion, activa, valor, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values ('" + pFormacionEscala.CodigoDeEscala + "', " +
                                                                "'" + pFormacionEscala.Descripcion + "', " +
                                                                "" + (pFormacionEscala.Activa ? "1" : "0") + ", " +
                                                                "" + pFormacionEscala.Valor.ToString().Replace(',', '.') + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacionEscala.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacionEscala.CodigoDeEscala, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacionEscala pFormacionEscala, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionEscala " +
                "set CodigoDeEscala = '" + pFormacionEscala.CodigoDeEscala + "', " +
                    "Descripcion = '" + pFormacionEscala.Descripcion + "', " +
                    "Activa = " + (pFormacionEscala.Activa ? "1" : "0") + ", " +
                    "Valor = " + pFormacionEscala.Valor.ToString().Replace(',', '.') + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacionEscala.Usuario + "' " +
                "where id = " + pFormacionEscala.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacionEscala.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionEscala " +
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

        public static rrhhFormacionEscala Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionEscala " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionEscala _factor = new rrhhFormacionEscala();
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

        public static List<rrhhFormacionEscala> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacionEscala> _factores = new List<rrhhFormacionEscala>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionEscala", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionEscala _factor = new rrhhFormacionEscala();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacionEscala pFormacionEscala)
        {
            pFormacionEscala = new rrhhFormacionEscala
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeEscala = pDr["CodigoDeEscala"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activa = pDr["Activa"].ToString() == "True",
                Valor = decimal.Parse(pDr["Valor"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacionEscala pFormacionEscala)
        {
            pFormacionEscala = new rrhhFormacionEscala
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeEscala = pDr["CodigoDeEscala"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activa = pDr["Activa"].ToString() == "True",
                Valor = decimal.Parse(pDr["Valor"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        #endregion
    }
}