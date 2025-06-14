using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacionCriterio
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacionCriterio pFormacionCriterio, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacionCriterio (codigoDeCriterio, descripcion, participanteSupervisor, activo, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values ('" + pFormacionCriterio.CodigoDeCriterio + "', " +
                                                                "'" + pFormacionCriterio.Descripcion + "', " +
                                                                "" + (pFormacionCriterio.ParticipanteSupervisor ? "1" : "0") + ", " +
                                                                "" + (pFormacionCriterio.Activo ? "1" : "0") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacionCriterio.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacionCriterio.CodigoDeCriterio, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacionCriterio pFormacionCriterio, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionCriterio " +
                "set CodigoDeCriterio = '" + pFormacionCriterio.CodigoDeCriterio + "', " +
                    "Descripcion = '" + pFormacionCriterio.Descripcion + "', " +
                    "ParticipanteSupervisor = " + (pFormacionCriterio.ParticipanteSupervisor ? "1" : "0") + ", " +
                    "Activo = " + (pFormacionCriterio.Activo ? "1" : "0") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacionCriterio.Usuario + "' " +
                "where id = " + pFormacionCriterio.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacionCriterio.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionCriterio " +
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

        public static rrhhFormacionCriterio Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionCriterio " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionCriterio _factor = new rrhhFormacionCriterio();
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

        public static List<rrhhFormacionCriterio> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacionCriterio> _factores = new List<rrhhFormacionCriterio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionCriterio", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionCriterio _factor = new rrhhFormacionCriterio();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacionCriterio pFormacionCriterio)
        {
            pFormacionCriterio = new rrhhFormacionCriterio
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeCriterio = pDr["CodigoDeCriterio"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                ParticipanteSupervisor = pDr["ParticipanteSupervisor"].ToString() == "True",
                Activo = pDr["Activo"].ToString() == "True",
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacionCriterio pFormacionCriterio)
        {
            pFormacionCriterio = new rrhhFormacionCriterio
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeCriterio = pDr["CodigoDeCriterio"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                ParticipanteSupervisor = pDr["ParticipanteSupervisor"].ToString() == "True",
                Activo = pDr["Activo"].ToString() == "True",
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        #endregion
    }
}