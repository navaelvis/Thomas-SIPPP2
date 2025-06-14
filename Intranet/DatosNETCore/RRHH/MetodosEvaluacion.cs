using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(rrhhEvaluacion pEvaluacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhEvaluacion (idEvaluador, idPeriodo, idTrabajador, cargo, idNivel, codigoDeNivel, " +
                                                                                   "formacion, mejoramiento, desarrollo, aspectosPositivos, aspectosFortalecer, objetivos, comentarios, " +
                                                                                   "codigoDeEvaluacion, departamento, fecha, " +
                                                                                   "fechaCreacion, usuario) " +
                                                       "values (" + pEvaluacion.IdEvaluador + ", " +
                                                               "" + pEvaluacion.IdPeriodo + ", " +
                                                               "" + pEvaluacion.IdTrabajador + ", " +
                                                               "'" + pEvaluacion.Cargo + "', " +
                                                               "" + pEvaluacion.IdNivel + ", " +
                                                               "'" + pEvaluacion.CodigoDeNivel + "', " +
                                                               "'" + pEvaluacion.Formacion + "', " +
                                                               "'" + pEvaluacion.Mejoramiento + "', " +
                                                               "'" + pEvaluacion.Desarrollo + "', " +
                                                               "'" + pEvaluacion.AspectosPositivos + "', " +
                                                               "'" + pEvaluacion.AspectosFortalecer + "', " +
                                                               "'" + pEvaluacion.Objetivos + "', " +
                                                               "'" + pEvaluacion.Comentarios + "', " +
                                                               "'" + pEvaluacion.CodigoDeEvaluacion + "', " +
                                                               "'" + pEvaluacion.Departamento + "', " +
                                                               "'" + pEvaluacion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pEvaluacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEvaluacion.IdTrabajador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhEvaluacion pEvaluacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhEvaluacion " +
                "set idEvaluador = " + pEvaluacion.IdEvaluador + ", " +
                    "idPeriodo = " + pEvaluacion.IdPeriodo + ", " +
                    "idTrabajador = " + pEvaluacion.IdTrabajador + ", " +
                    "cargo = '" + pEvaluacion.Cargo + "', " +
                    "idNivel = " + pEvaluacion.IdNivel + ", " +
                    "codigoDeNivel = '" + pEvaluacion.CodigoDeNivel + "', " +
                    "formacion = '" + pEvaluacion.Formacion + "', " +
                    "mejoramiento = '" + pEvaluacion.Mejoramiento + "', " +
                    "desarrollo = '" + pEvaluacion.Desarrollo + "', " +
                    "aspectosPositivos = '" + pEvaluacion.AspectosPositivos + "', " +
                    "aspectosFortalecer = '" + pEvaluacion.AspectosFortalecer + "', " +
                    "objetivos = '" + pEvaluacion.Objetivos + "', " +
                    "comentarios = '" + pEvaluacion.Comentarios + "', " +
                    "codigoDeEvaluacion = '" + pEvaluacion.CodigoDeEvaluacion + "', " +
                    "departamento = '" + pEvaluacion.Departamento + "', " +
                    "fecha = '" + pEvaluacion.Fecha.ToString("yyyy-MM-dd") + "', " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pEvaluacion.Usuario + "' " +
                "where id = " + pEvaluacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhEvaluacion " +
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

        public static rrhhEvaluacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhEvaluacion _evaluacion;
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
        
        public static rrhhEvaluacion Buscar(string pCodigoDeEvaluacion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhEvaluacion " +
                                                       "where codigoDeEvaluacion = '" + pCodigoDeEvaluacion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhEvaluacion _evaluacion;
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

        public static List<rrhhEvaluacion> BuscarPorPeriodo(int pIdPeriodo, Conexion pConexion)
        {
            List<rrhhEvaluacion> _evaluaciones = new List<rrhhEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhEvaluacion " +
                                                       "where idPeriodo = " + pIdPeriodo + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhEvaluacion _evaluacion;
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

        public static List<rrhhEvaluacion> BuscarPorPeriodoDepartamento(int pIdPeriodo, string pDepartamento, Conexion pConexion)
        {
            List<rrhhEvaluacion> _evaluaciones = new List<rrhhEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhEvaluacion " +
                                                       "where idPeriodo = " + pIdPeriodo + " and " +
                                                             "departamento = '" + pDepartamento + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhEvaluacion _evaluacion;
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

        public static List<rrhhEvaluacion> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhEvaluacion> _evaluaciones = new List<rrhhEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhEvaluacion _evaluacion;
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhEvaluacion pEvaluacion)
        {
            pEvaluacion = new rrhhEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdEvaluador = int.Parse(pDr["IdEvaluador"].ToString()),
                IdPeriodo = int.Parse(pDr["IdPeriodo"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Cargo = pDr["cargo"].ToString(),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                CodigoDeNivel = pDr["CodigoDeNivel"].ToString(),
                Formacion = pDr["Formacion"].ToString(),
                Mejoramiento = pDr["Mejoramiento"].ToString(),
                Desarrollo = pDr["Desarrollo"].ToString(),
                AspectosPositivos = pDr["AspectosPositivos"].ToString(),
                AspectosFortalecer = pDr["AspectosFortalecer"].ToString(),
                Objetivos = pDr["Objetivos"].ToString(),
                Comentarios = pDr["Comentarios"].ToString(),
                CodigoDeEvaluacion = pDr["CodigoDeEvaluacion"].ToString(),
                Departamento = pDr["Departamento"].ToString(),
                Fecha = DateTime.Parse(pDr["Fecha"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhEvaluacion pEvaluacion)
        {
            pEvaluacion = new rrhhEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdEvaluador = int.Parse(pDr["IdEvaluador"].ToString()),
                IdPeriodo = int.Parse(pDr["IdPeriodo"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Cargo = pDr["cargo"].ToString(),
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                CodigoDeNivel = pDr["CodigoDeNivel"].ToString(),
                Formacion = pDr["Formacion"].ToString(),
                Mejoramiento = pDr["Mejoramiento"].ToString(),
                Desarrollo = pDr["Desarrollo"].ToString(),
                AspectosPositivos = pDr["AspectosPositivos"].ToString(),
                AspectosFortalecer = pDr["AspectosFortalecer"].ToString(),
                Objetivos = pDr["Objetivos"].ToString(),
                Comentarios = pDr["Comentarios"].ToString(),
                CodigoDeEvaluacion = pDr["CodigoDeEvaluacion"].ToString(),
                Departamento = pDr["Departamento"].ToString(),
                Fecha = DateTime.Parse(pDr["Fecha"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}