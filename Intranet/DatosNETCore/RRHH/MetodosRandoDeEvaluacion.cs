using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosRangoDeEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(rrhhRangoDeEvaluacion pRangoDeEvaluacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhRangoDeEvaluacion (codigoDeRango, descripcion, descripcionLarga, limiteInferior, limiteSuperior, activo, fechaCreacion, usuario) " +
                                                       "values ('" + pRangoDeEvaluacion.CodigoDeRango + "', " +
                                                               "'" + pRangoDeEvaluacion.Descripcion + "', " +
                                                               "'" + pRangoDeEvaluacion.DescripcionLarga + "', " +
                                                                "" + pRangoDeEvaluacion.LimiteInferior.ToString().Replace(',', '.') + ", " +
                                                                "" + pRangoDeEvaluacion.LimiteSuperior.ToString().Replace(',', '.') + ", " +
                                                                "" + (pRangoDeEvaluacion.Activo ? 1 : 0) + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pRangoDeEvaluacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRangoDeEvaluacion.CodigoDeRango, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhRangoDeEvaluacion pRangoDeEvaluacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhRangoDeEvaluacion " +
                "set CodigoDeRango = '" + pRangoDeEvaluacion.CodigoDeRango + "', " +
                    "descripcion = '" + pRangoDeEvaluacion.Descripcion + "', " +
                    "descripcionLarga = '" + pRangoDeEvaluacion.DescripcionLarga + "', " +
                    "limiteInferior = " + pRangoDeEvaluacion.LimiteInferior.ToString().Replace(',', '.') + ", " +
                    "limiteSuperior = " + pRangoDeEvaluacion.LimiteSuperior.ToString().Replace(',', '.') + ", " +
                    "activo = " + (pRangoDeEvaluacion.Activo ? 1 : 0) + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pRangoDeEvaluacion.Usuario + "' " +
                "where id = " + pRangoDeEvaluacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRangoDeEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhRangoDeEvaluacion " +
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

        public static rrhhRangoDeEvaluacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhRangoDeEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhRangoDeEvaluacion _calendario = new rrhhRangoDeEvaluacion
                    {
                        Id = int.Parse(dr[0].ToString()),
                        CodigoDeRango = dr["CodigoDeRango"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        DescripcionLarga = dr["DescripcionLarga"].ToString(),
                        LimiteInferior = decimal.Parse(dr["limiteInferior"].ToString()),
                        LimiteSuperior = decimal.Parse(dr["LimiteSuperior"].ToString()),
                        Activo = dr["activo"].ToString() == "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _calendario;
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

        public static List<rrhhRangoDeEvaluacion> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhRangoDeEvaluacion> _ausencias = new List<rrhhRangoDeEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhRangoDeEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhRangoDeEvaluacion _calendario = new rrhhRangoDeEvaluacion
                    {
                        Id = int.Parse(dr[0].ToString()),
                        CodigoDeRango = dr["CodigoDeRango"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        DescripcionLarga = dr["DescripcionLarga"].ToString(),
                        LimiteInferior = decimal.Parse(dr["limiteInferior"].ToString()),
                        LimiteSuperior = decimal.Parse(dr["LimiteSuperior"].ToString()),
                        Activo = dr["activo"].ToString() == "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}