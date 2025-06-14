using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosMedicion
    {
        #region Métodos públicos
        public static bool Insertar(sgcMedicion pMedicion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcMedicion (IdIndicador, Periodo, Meta, Resultado, " +
                                                                                "analisisDeDatos, observaciones, accionParaSeguimiento, " +
                                                                                "aporteAlIndiceGlobal, planificado, ejecutado, " +
                                                                              "fechaCreacion, usuario) " +
                                                       "values (" + pMedicion.IdIndicador + ", " +
                                                               "'" + pMedicion.Periodo + "', " +
                                                               "'" + pMedicion.Meta + "', " +
                                                               "" + (pMedicion.Resultado.HasValue ? pMedicion.Resultado.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "'" + pMedicion.AnalisisDeDatos + "', " +
                                                               "'" + pMedicion.Observacion + "', " +
                                                               "'" + pMedicion.AccionesParaSeguimiento + "', " +
                                                               "" + (pMedicion.AporteAlIndiceGlobal.HasValue ? pMedicion.AporteAlIndiceGlobal.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pMedicion.Planificado.HasValue ? pMedicion.Planificado.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pMedicion.Ejecutado.HasValue ? pMedicion.Ejecutado.ToString().Replace(',', '.') : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pMedicion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMedicion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcMedicion pMedicion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcMedicion " +
                                                       "set IdIndicador = " + pMedicion.IdIndicador + ", " +
                                                               "Periodo = '" + pMedicion.Periodo + "', " +
                                                               "Meta = '" + pMedicion.Meta + "', " +
                                                               "Resultado = " + (pMedicion.Resultado.HasValue ? pMedicion.Resultado.ToString().Replace(',', '.') : "null")  + ", " +
                                                               "AnalisisDeDatos = '" + pMedicion.AnalisisDeDatos + "', " +
                                                               "Observaciones = '" + pMedicion.Observacion + "', " +
                                                               "AccionParaSeguimiento = '" + pMedicion.AccionesParaSeguimiento + "', " +
                                                               "AporteAlIndiceGlobal = " + (pMedicion.AporteAlIndiceGlobal.HasValue ? pMedicion.AporteAlIndiceGlobal.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "Planificado = " + (pMedicion.Planificado.HasValue ? pMedicion.Planificado.ToString().Replace(',', '.') : "null") + ", " +
                                                               "Ejecutado = " + (pMedicion.Ejecutado.HasValue ? pMedicion.Ejecutado.ToString().Replace(',', '.') : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMedicion.Usuario + "' " +
                                                       "where id = " + pMedicion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMedicion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcMedicion " +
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

        public static sgcMedicion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcMedicion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcMedicion _Medicion = new sgcMedicion();
                    MapearCampos(dr, out _Medicion);
                    
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Medicion;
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

        public static sgcMedicion BuscarPorPeriodoIndicador(string pPeriodo, int pIdIndicador, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcMedicion " +
                                                       "where periodo = '" + pPeriodo + "' and " +
                                                             "idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcMedicion _Medicion = new sgcMedicion();
                    MapearCampos(dr, out _Medicion);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Medicion;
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

        public static List<sgcMedicion> BuscarPorAnoIndicador(int pAno, int pIdIndicador, Conexion pConexion)
{
            List<sgcMedicion> _almacens = new List<sgcMedicion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcMedicion " +
                                                            "where periodo like '%" + pAno + "' and " +
                                                             "idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcMedicion _Medicion = new sgcMedicion();
                    MapearCampos(dr, out _Medicion);
                    _almacens.Add(_Medicion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcMedicion> BuscarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            List<sgcMedicion> _almacens = new List<sgcMedicion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcMedicion " +
                                                            "where idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcMedicion _Medicion = new sgcMedicion();
                    MapearCampos(dr, out _Medicion);
                    _almacens.Add(_Medicion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcMedicion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcMedicion> _almacens = new List<sgcMedicion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcMedicion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcMedicion _Medicion = new sgcMedicion();
                    MapearCampos(dr, out _Medicion);
                    _almacens.Add(_Medicion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sgcMedicion pMedicion)
        {
            pMedicion = new sgcMedicion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                Periodo = pDr["Periodo"].ToString(),
                Meta = pDr["Meta"].ToString(),
                Resultado = pDr["Resultado"].ToString() != "" ? decimal.Parse(pDr["Resultado"].ToString()) : (decimal?)null,
                AnalisisDeDatos = pDr["AnalisisDeDatos"].ToString(),
                Observacion = pDr["Observaciones"].ToString(),
                AccionesParaSeguimiento = pDr["AccionParaSeguimiento"].ToString(),
                AporteAlIndiceGlobal = pDr["AporteAlIndiceGlobal"].ToString()  != "" ? decimal.Parse(pDr["AporteAlIndiceGlobal"].ToString()) : (decimal?)null,
                Planificado = pDr["Planificado"].ToString() != "" ? decimal.Parse(pDr["Planificado"].ToString()) : (decimal?)null,
                Ejecutado = pDr["Ejecutado"].ToString() != "" ? decimal.Parse(pDr["Ejecutado"].ToString()) : (decimal?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcMedicion pMedicion)
        {
            pMedicion = new sgcMedicion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                Periodo = pDr["Periodo"].ToString(),
                Meta = pDr["Meta"].ToString(),
                Resultado = pDr["Resultado"].ToString() != "" ? decimal.Parse(pDr["Resultado"].ToString()) : (decimal?)null,
                AnalisisDeDatos = pDr["AnalisisDeDatos"].ToString(),
                Observacion = pDr["Observaciones"].ToString(),
                AccionesParaSeguimiento = pDr["AccionParaSeguimiento"].ToString(),
                AporteAlIndiceGlobal = pDr["AporteAlIndiceGlobal"].ToString() != "" ? decimal.Parse(pDr["AporteAlIndiceGlobal"].ToString()) : (decimal?)null,
                Planificado = pDr["Planificado"].ToString() != "" ? decimal.Parse(pDr["Planificado"].ToString()) : (decimal?)null,
                Ejecutado = pDr["Ejecutado"].ToString() != "" ? decimal.Parse(pDr["Ejecutado"].ToString()) : (decimal?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}