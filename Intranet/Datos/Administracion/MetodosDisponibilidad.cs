using Dominio.Administracion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Transversal.App_GlobalResources;

namespace Datos.Administracion
{
    public partial class MetodosDisponibilidad
    {
        #region Métodos públicos
        public static bool Insertar(admDisponibilidad pDisponibilidad, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into admDisponibilidad (nombreDeBanco, idCuenta, disponibilidad, " +
                                                                                         "fechaCreacion, usuario) " +
                                                       "values ('" + pDisponibilidad.NombreDeBanco + "', " +
                                                                "" + pDisponibilidad.IdCuenta + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pDisponibilidad.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pDisponibilidad.NombreDeBanco, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(admDisponibilidad pDisponibilidad, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update admDisponibilidad " +
                                                       "set nombreDeBanco = '" + pDisponibilidad.NombreDeBanco + "'," +
                                                           "idCuenta = " + pDisponibilidad.IdCuenta + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pDisponibilidad.Usuario + "' " +
                                                       "where id = " + pDisponibilidad.Id + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pDisponibilidad.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from admDisponibilidad " +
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

        public static admDisponibilidad Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from admDisponibilidad " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    admDisponibilidad _disponibilidad = new admDisponibilidad();
                    MapearCampos(dr, out _disponibilidad);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _disponibilidad;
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

        public static List<admDisponibilidad> ObtenerTodos(Conexion pConexion)
        {
            List<admDisponibilidad> _disponibilidades = new List<admDisponibilidad>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from admDisponibilidad", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    admDisponibilidad _disponibilidad = new admDisponibilidad();
                    MapearCampos(dr, out _disponibilidad);
                    _disponibilidades.Add(_disponibilidad);
                }
                return _disponibilidades;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out admDisponibilidad pEvaluacion)
        {
            pEvaluacion = new admDisponibilidad
            {
                Id = int.Parse(pDr["id"].ToString()),
                NombreDeBanco = pDr["NombreDeBanco"].ToString(),
                IdCuenta = int.Parse(pDr["IdCuenta"].ToString()),
                Disponibilidad = decimal.Parse(pDr["disponibilidad"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out admDisponibilidad pEvaluacion)
        {
            pEvaluacion = new admDisponibilidad
            {
                Id = int.Parse(pDr["id"].ToString()),
                NombreDeBanco = pDr["NombreDeBanco"].ToString(),
                IdCuenta = int.Parse(pDr["IdCuenta"].ToString()),
                Disponibilidad = decimal.Parse(pDr["disponibilidad"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}
