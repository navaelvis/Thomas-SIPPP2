using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndicador
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndicador pIndicador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndicador (CodigoDeIndicador, Descripcion, IdProceso,  Activo, " +
                                                                                 //"nombreDeIndicador, idObjetivoEstrategico, idObjetivoDeCalidad, fuentesDeInformacion, " +
                                                                                 "nombreDeIndicador, fuentesDeInformacion, " +
                                                                                 "unidadDeMedida, registroControlDeInformacion, responsable, " +
                                                                                 "FechaCreacion, Usuario) " +
                                                       "values ('" + pIndicador.CodigoDeIndicador + "', " +
                                                               "'" + pIndicador.Descripcion + "', " +
                                                               "" + pIndicador.IdProceso + ", " +
                                                               "" + (pIndicador.Activo ? 1 : 0) + ", " +
                                                               "'" + pIndicador.NombreDeIndicador + "', " +
                                                               //"" + (pIndicador.IdObjetivoEstrategico.HasValue ? pIndicador.IdObjetivoEstrategico.ToString() : "null") + ", " +
                                                               //"" + (pIndicador.IdObjetivoDeCalidad.HasValue ? pIndicador.IdObjetivoDeCalidad.Value.ToString() : "null") + ", " +
                                                               "'" + pIndicador.FuentesDeInformacion + "', " +
                                                               "'" + pIndicador.UnidadDeMedida + "', " +
                                                               "'" + pIndicador.RegistroControlDeInformacion + "', " +
                                                               "'" + pIndicador.Responsable + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pIndicador.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndicador.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndicador pIndicador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndicador " +
                                                       "set CodigoDeIndicador = '" + pIndicador.CodigoDeIndicador + "', " +
                                                               "Descripcion = '" + pIndicador.Descripcion + "', " +
                                                               "IdProceso = " + pIndicador.IdProceso + ", " +
                                                               "Activo = " + (pIndicador.Activo ? 1 : 0) + ", " +
                                                               "NombreDeIndicador = '" + pIndicador.NombreDeIndicador + "', " +
                                                               //"IdObjetivoEstrategico = " + (pIndicador.IdObjetivoEstrategico.HasValue ? pIndicador.IdObjetivoEstrategico.ToString() : "null") + ", " +
                                                               //"IdObjetivoDeCalidad = " + (pIndicador.IdObjetivoDeCalidad.HasValue ? pIndicador.IdObjetivoDeCalidad.Value.ToString() : "null") + ", " +
                                                               "FuentesDeInformacion = '" + pIndicador.FuentesDeInformacion + "', " +
                                                               "UnidadDeMedida = '" + pIndicador.UnidadDeMedida + "', " +
                                                               "RegistroControlDeInformacion = '" + pIndicador.RegistroControlDeInformacion + "', " +
                                                               "Responsable = '" + pIndicador.Responsable + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pIndicador.Usuario + "' " +
                                                       "where id = " + pIndicador.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndicador.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicador " +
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

        public static sgcIndicador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndicador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndicador _Indicador = new sgcIndicador();
                    MapearCampos(dr, out _Indicador);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Indicador;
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

        public static sgcIndicador BuscarPorCodigo(string pCodigoIndicador, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndicador " +
                                                       "where codigoDeIndicador = '" + pCodigoIndicador + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndicador _Indicador = new sgcIndicador();
                    MapearCampos(dr, out _Indicador);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Indicador;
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

        public static List<sgcIndicador> BuscarPorIdProceso(int pIdProceso, Conexion pConexion)
        {
            List<sgcIndicador> _indicadores = new List<sgcIndicador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicador " +
                                                       "where idProceso = " + pIdProceso, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndicador _Indicador = new sgcIndicador();
                    MapearCampos(dr, out _Indicador);
                    _indicadores.Add(_Indicador);
                }
                return _indicadores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcIndicador> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndicador> _indicadores = new List<sgcIndicador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndicador _Indicador = new sgcIndicador();
                    MapearCampos(dr, out _Indicador);
                    _indicadores.Add(_Indicador);
                }
                return _indicadores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndicador pIndicador)
        {
            pIndicador = new sgcIndicador
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeIndicador = pDr["CodigoDeIndicador"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                IdProceso = int.Parse(pDr["IdProceso"].ToString()),
                Activo = (bool)pDr["Activo"],
                NombreDeIndicador = pDr["NombreDeIndicador"].ToString(),
                //IdObjetivoEstrategico = pDr["IdObjetivoEstrategico"].ToString() != "" ? int.Parse(pDr["IdObjetivoEstrategico"].ToString()) : (int?)null,
                //IdObjetivoDeCalidad = pDr["IdObjetivoDeCalidad"].ToString() != "" ? int.Parse(pDr["IdObjetivoDeCalidad"].ToString()) : (int?)null,
                FuentesDeInformacion = pDr["FuentesDeInformacion"].ToString(),
                UnidadDeMedida = pDr["UnidadDeMedida"].ToString(),
                RegistroControlDeInformacion = pDr["RegistroControlDeInformacion"].ToString(),
                Responsable = pDr["Responsable"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndicador pIndicador)
        {
            pIndicador = new sgcIndicador
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeIndicador = pDr["CodigoDeIndicador"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                IdProceso = int.Parse(pDr["IdProceso"].ToString()),
                Activo = (bool)pDr["Activo"],
                NombreDeIndicador = pDr["NombreDeIndicador"].ToString(),
                //IdObjetivoEstrategico = pDr["IdObjetivoEstrategico"].ToString() != "" ? int.Parse(pDr["IdObjetivoEstrategico"].ToString()) : (int?)null,
                //IdObjetivoDeCalidad = pDr["IdObjetivoDeCalidad"].ToString() != "" ? int.Parse(pDr["IdObjetivoDeCalidad"].ToString()) : (int?)null,
                FuentesDeInformacion = pDr["FuentesDeInformacion"].ToString(),
                UnidadDeMedida = pDr["UnidadDeMedida"].ToString(),
                RegistroControlDeInformacion = pDr["RegistroControlDeInformacion"].ToString(),
                Responsable = pDr["Responsable"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}