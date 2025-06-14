using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosIndicadorParametro
    {
        #region Métodos públicos
        public static bool Insertar(sgcIndicadorParametro pIndicadorParametro, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcIndicadorParametro (IdIndicador, FrecuenciaDeMedicion, Formula, ValorDeControl, InicioDePeriodo, FechaDeVigencia) " +
                                                       "values (" + pIndicadorParametro.IdIndicador + ", " +
                                                               "'" + pIndicadorParametro.FrecuenciaDeMedicion + "', " +
                                                               "'" + pIndicadorParametro.Formula + "', " +
                                                               "'" + pIndicadorParametro.ValorDeControl + "', " +
                                                               "" + (pIndicadorParametro.InicioDePeriodo.HasValue ? pIndicadorParametro.InicioDePeriodo.Value.ToString() : "null") + ", " +
                                                               "'" + pIndicadorParametro.FechaDeVigencia.ToString("yyyy-MM-dd") + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pIndicadorParametro.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcIndicadorParametro pIndicadorParametro, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcIndicadorParametro " +
                                                       "set IdIndicador = " + pIndicadorParametro.IdIndicador + ", " +
                                                               "FrecuenciaDeMedicion = '" + pIndicadorParametro.FrecuenciaDeMedicion + "', " +
                                                               "Formula = '" + pIndicadorParametro.Formula + "', " +
                                                               "ValorDeControl = '" + pIndicadorParametro.ValorDeControl + "', " +
                                                               "InicioDePeriodo = " + (pIndicadorParametro.InicioDePeriodo.HasValue ? pIndicadorParametro.InicioDePeriodo.Value.ToString() : "null") + ", " +
                                                               "FechaDeVigencia = '" + pIndicadorParametro.FechaDeVigencia.ToString("yyyy-MM-dd") + "' " +
                                                       "where id = " + pIndicadorParametro.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIndicadorParametro.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcIndicadorParametro " +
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

        public static sgcIndicadorParametro Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcIndicadorParametro " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcIndicadorParametro _IndicadorParametro = new sgcIndicadorParametro();
                    MapearCampos(dr, out _IndicadorParametro);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _IndicadorParametro;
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

        public static List<sgcIndicadorParametro> BuscarPorIdIndicador(int pIdIndicador, Conexion pConexion)
        {
            List<sgcIndicadorParametro> _parametros = new List<sgcIndicadorParametro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorParametro " +
                                                       "where idIndicador = " + pIdIndicador, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcIndicadorParametro _IndicadorParametro = new sgcIndicadorParametro();
                    MapearCampos(dr, out _IndicadorParametro);

                    _parametros.Add(_IndicadorParametro);
                }
                return _parametros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<sgcIndicadorParametro> ObtenerTodos(Conexion pConexion)
        {
            List<sgcIndicadorParametro> _parametros = new List<sgcIndicadorParametro>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcIndicadorParametro", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcIndicadorParametro _IndicadorParametro = new sgcIndicadorParametro();
                    MapearCampos(dr, out _IndicadorParametro);
                    
                    _parametros.Add(_IndicadorParametro);
                }
                return _parametros;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out sgcIndicadorParametro pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorParametro
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                FrecuenciaDeMedicion = pDr["FrecuenciaDeMedicion"].ToString(),
                Formula = pDr["Formula"].ToString(),
                ValorDeControl = pDr["ValorDeControl"].ToString(),
                FechaDeVigencia = DateTime.Parse(pDr["FechaDeVigencia"].ToString()),
                InicioDePeriodo = pDr["InicioDePeriodo"].ToString() != "" ? int.Parse(pDr["InicioDePeriodo"].ToString()) : (int?)null
            };
        }

        private static void MapearCampos(DataRow pDr, out sgcIndicadorParametro pIndicadorParametro) 
        {
            pIndicadorParametro = new sgcIndicadorParametro
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdIndicador = int.Parse(pDr["IdIndicador"].ToString()),
                FrecuenciaDeMedicion = pDr["FrecuenciaDeMedicion"].ToString(),
                Formula = pDr["Formula"].ToString(),
                ValorDeControl = pDr["ValorDeControl"].ToString(),
                FechaDeVigencia = DateTime.Parse(pDr["FechaDeVigencia"].ToString()),
                InicioDePeriodo = pDr["InicioDePeriodo"].ToString() != "" ? int.Parse(pDr["InicioDePeriodo"].ToString()) : (int?)null
            };
        }
        #endregion
    }
}