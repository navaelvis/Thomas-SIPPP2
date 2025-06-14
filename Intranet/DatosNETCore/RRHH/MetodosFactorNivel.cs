using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFactorNivel
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFactorNivel pFactor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFactorNivel (idFactor, idNivel) " +
                                                       "values (" + pFactor.IdFactor + ", " +
                                                               "" + pFactor.IdNivel + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFactor.IdFactor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFactorNivel pFactor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFactorNivel " +
                "set idFactor = " + pFactor.IdFactor + ", " +
                    "idNivel = " + pFactor.IdNivel + ", " +
                "where id = " + pFactor.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFactor.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFactorNivel " +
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

        public static bool BorrarPorFactor(int pIdFactor, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFactorNivel " +
                                                       "where idFactor = " + pIdFactor + " and id > 0", pConexion.ConexionZupla);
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

        public static rrhhFactorNivel Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFactorNivel " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFactorNivel _factor = new rrhhFactorNivel();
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

        public static List<rrhhFactorNivel> BuscarPorFactor(int pIdFactor, Conexion pConexion)
        {
            List<rrhhFactorNivel> _factores = new List<rrhhFactorNivel>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFactorNivel " +
                                                       "where idFactor = " + pIdFactor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFactorNivel _factor = new rrhhFactorNivel();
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

        public static List<rrhhFactorNivel> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFactorNivel> _factores = new List<rrhhFactorNivel>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFactorNivel", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFactorNivel _factor = new rrhhFactorNivel();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFactorNivel pFactor)
        {
            pFactor = new rrhhFactorNivel
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFactor = int.Parse(pDr["IdFactor"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFactorNivel pFactor)
        {
            pFactor = new rrhhFactorNivel
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFactor = int.Parse(pDr["IdFactor"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString())
            };
        }
        #endregion
    }
}