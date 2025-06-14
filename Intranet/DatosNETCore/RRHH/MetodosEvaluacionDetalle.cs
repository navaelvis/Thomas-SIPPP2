using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosEvaluacionDetalle
    {
        #region Métodos públicos
        public static bool Insertar(rrhhEvaluacionDetalle pEvaluacionDetalle, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhEvaluacionDetalle (idEvaluacion, idFactor, codigoDeFactor, calificacion) " +
                                                       "values (" + pEvaluacionDetalle.IdEvaluacion + ", " +
                                                               "" + pEvaluacionDetalle.IdFactor + ", " +
                                                               "'" + pEvaluacionDetalle.CodigoDeFactor + "', " +
                                                               "" + pEvaluacionDetalle.Calificacion + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEvaluacionDetalle.IdEvaluacion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhEvaluacionDetalle pEvaluacionDetalle, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhEvaluacionDetalle " +
                "set idEvaluacion, , ,  = " + pEvaluacionDetalle.IdEvaluacion + ", " +
                    "idFactor = " + pEvaluacionDetalle.IdFactor + ", " +
                    "codigoDeFactor = '" + pEvaluacionDetalle.CodigoDeFactor + "', " +
                    "calificacion =  " + pEvaluacionDetalle.Calificacion + " " +
                "where id = " + pEvaluacionDetalle.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEvaluacionDetalle.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhEvaluacionDetalle " +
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

        public static bool BorrarPorIdEvaluacion(int pIdEvaluacion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhEvaluacionDetalle " +
                                                       "where id > 0 and idEvaluacion = " + pIdEvaluacion, pConexion.ConexionZupla);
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

        public static rrhhEvaluacionDetalle Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhEvaluacionDetalle " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhEvaluacionDetalle _evaluacion;
                    MapearCampos(dr, out _evaluacion);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _evaluacion;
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

        public static List<rrhhEvaluacionDetalle> BuscarPorIdEvaluacion(int pIdEvaluacion, Conexion pConexion)
        {
            List<rrhhEvaluacionDetalle> _evaluaciones = new List<rrhhEvaluacionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhEvaluacionDetalle " +
                                                       "where idEvaluacion = " + pIdEvaluacion, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhEvaluacionDetalle _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhEvaluacionDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhEvaluacionDetalle> _evaluaciones = new List<rrhhEvaluacionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhEvaluacionDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhEvaluacionDetalle _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhEvaluacionDetalle pEvaluacionDetalle)
        {
            pEvaluacionDetalle = new rrhhEvaluacionDetalle
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdEvaluacion = int.Parse(pDr["IdEvaluacion"].ToString()),
                IdFactor = int.Parse(pDr["IdFactor"].ToString()),
                CodigoDeFactor = pDr["CodigoDeFactor"].ToString(),
                Calificacion = decimal.Parse(pDr["Calificacion"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhEvaluacionDetalle pEvaluacionDetalle)
        {
            pEvaluacionDetalle = new rrhhEvaluacionDetalle
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdEvaluacion = int.Parse(pDr["IdEvaluacion"].ToString()),
                IdFactor = int.Parse(pDr["IdFactor"].ToString()),
                CodigoDeFactor = pDr["CodigoDeFactor"].ToString(),
                Calificacion = decimal.Parse(pDr["Calificacion"].ToString())
            };
        }
        #endregion
    }
}