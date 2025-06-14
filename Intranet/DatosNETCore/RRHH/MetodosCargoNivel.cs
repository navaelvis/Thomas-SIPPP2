using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosCargoNivel
    {
        #region Métodos públicos
        public static bool Insertar(rrhhCargoNivel pCargo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhCargoNivel (idCargo, idNivel) " +
                                                       "values (" + pCargo.IdCargo + ", " +
                                                               "" + pCargo.IdNivel + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCargo.IdCargo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhCargoNivel pCargo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhCargoNivel " +
                "set idCargo = " + pCargo.IdCargo + ", " +
                    "idNivel = " + pCargo.IdNivel + ", " +
                "where id = " + pCargo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCargo.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhCargoNivel " +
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

        public static bool BorrarPorCargo(int pIdCargo, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhCargoNivel " +
                                                       "where idCargo = " + pIdCargo + " and id > 0", pConexion.ConexionZupla);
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

        public static rrhhCargoNivel Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhCargoNivel " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhCargoNivel _factor = new rrhhCargoNivel();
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

        public static List<rrhhCargoNivel> BuscarPorCargo(int pIdCargo, Conexion pConexion)
        {
            List<rrhhCargoNivel> _factores = new List<rrhhCargoNivel>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhCargoNivel " +
                                                       "where idCargo = " + pIdCargo, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhCargoNivel _factor = new rrhhCargoNivel();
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

        public static List<rrhhCargoNivel> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhCargoNivel> _factores = new List<rrhhCargoNivel>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhCargoNivel", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhCargoNivel _factor = new rrhhCargoNivel();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhCargoNivel pCargo)
        {
            pCargo = new rrhhCargoNivel
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdCargo = int.Parse(pDr["IdCargo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString())
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhCargoNivel pCargo)
        {
            pCargo = new rrhhCargoNivel
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdCargo = int.Parse(pDr["IdCargo"].ToString()),
                IdNivel = int.Parse(pDr["IdNivel"].ToString())
            };
        }
        #endregion
    }
}