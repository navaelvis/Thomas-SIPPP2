using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosCausaParadaPlanta
    {
        #region Métodos públicos
        public static bool Insertar(proCausaParadaPlanta pCausaParadaPlanta, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proCausaParadaPlanta (idCausaParada, idPlanta, fechaCreacion, usuario) " +
                                                       "values (" + pCausaParadaPlanta.IdCausaParada + ", " +
                                                                "" + pCausaParadaPlanta.IdPlanta + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + pCausaParadaPlanta.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCausaParadaPlanta.IdCausaParada, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        //public static bool Actualizar(proCausaParadaPlanta pCausaParadaPlanta, Conexion pConexion)
        //{
        //    MySqlCommand comActualizar = new MySqlCommand("update proCausaParadaPlanta " +
        //                                               "set idCausaParada = " + pCausaParadaPlanta.IdCausaParada + ", " +
        //                                                   "idPlanta = " + pCausaParadaPlanta.IdPlanta + " " +
        //                                               "where idCausaParada = " + pCausaParadaPlanta.IdCausaParada, pConexion.ConexionZupla);
        //    try
        //    {
        //        if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Open)
        //            pConexion.ConexionZupla.Open();
        //        int i = comActualizar.ExecuteNonQuery();
        //        if (i > 0)
        //            return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        pConexion.ConexionZupla.Close();
        //        throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCausaParadaPlanta.Id, ex.Message));
        //    }
        //    finally
        //    {
        //        if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Closed)
        //            pConexion.ConexionZupla.Close();
        //    }
        //    return false;
        //}

        //public static bool Borrar(int pId, Conexion pConexion)
        //{
        //    MySqlCommand comBorrar = new MySqlCommand("delete from proCausaParadaPlanta " +
        //                                               "where id = " + pId, pConexion.ConexionZupla);
        //    try
        //    {
        //        if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Open)
        //            pConexion.ConexionZupla.Open();
        //        int i = comBorrar.ExecuteNonQuery();
        //        if (i > 0)
        //            return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        pConexion.ConexionZupla.Close();
        //        throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
        //    }
        //    finally
        //    {
        //        if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Closed)
        //            pConexion.ConexionZupla.Close();
        //    }
        //    return false;
        //}

        public static bool BorrarPorCausaParada(int pIdCausaParada, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proCausaParadaPlanta " +
                                                       "where idCausaParada = " + pIdCausaParada + "", pConexion.ConexionZupla);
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

        public static List<proCausaParadaPlanta> BuscarPorCausaParada(int pIdCausaParada, Conexion pConexion)
        {
            List<proCausaParadaPlanta> _CausaParadaPlantas = new List<proCausaParadaPlanta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proCausaParadaPlanta " +
                                                       "where idCausaParada = " + pIdCausaParada, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCausaParadaPlanta _CausaParadaPlanta = new proCausaParadaPlanta
                    {
                        IdCausaParada = Int32.Parse(dr["idCausaParada"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                    };
                    _CausaParadaPlantas.Add(_CausaParadaPlanta);
                }
                return _CausaParadaPlantas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proCausaParadaPlanta> ObtenerTodos(Conexion pConexion)
        {
            List<proCausaParadaPlanta> _CausaParadaPlantas = new List<proCausaParadaPlanta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proCausaParadaPlanta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proCausaParadaPlanta _CausaParadaPlanta = new proCausaParadaPlanta
                    {
                        IdCausaParada = Int32.Parse(dr["idCausaParada"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                    };
                    _CausaParadaPlantas.Add(_CausaParadaPlanta);
                }
                return _CausaParadaPlantas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}