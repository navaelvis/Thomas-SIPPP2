using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosArticuloPlanta
    {
        #region Métodos públicos
        public static bool Insertar(proArticuloPlanta pArticuloPlanta, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proArticuloPlanta (idArticulo, idPlanta, fechaCreacion, usuario) " +
                                                       "values (" + pArticuloPlanta.IdArticulo + ", " +
                                                                "" + pArticuloPlanta.IdPlanta + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + pArticuloPlanta.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pArticuloPlanta.IdArticulo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        //public static bool Actualizar(proArticuloPlanta pArticuloPlanta, Conexion pConexion)
        //{
        //    MySqlCommand comActualizar = new MySqlCommand("update proArticuloPlanta " +
        //                                               "set idArticulo = " + pArticuloPlanta.IdArticulo + ", " +
        //                                                   "idPlanta = " + pArticuloPlanta.IdPlanta + " " +
        //                                               "where idArticulo = " + pArticuloPlanta.IdArticulo, pConexion.ConexionZupla);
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
        //        throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pArticuloPlanta.Id, ex.Message));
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
        //    MySqlCommand comBorrar = new MySqlCommand("delete from proArticuloPlanta " +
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

        public static bool BorrarPorArticulo(int pIdArticulo, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proArticuloPlanta " +
                                                       "where idArticulo = " + pIdArticulo + "", pConexion.ConexionZupla);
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

        public static List<proArticuloPlanta> BuscarPorArticulo(int pIdArticulo, Conexion pConexion)
        {
            List<proArticuloPlanta> _ArticuloPlantas = new List<proArticuloPlanta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proArticuloPlanta " +
                                                       "where idArticulo = " + pIdArticulo, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proArticuloPlanta _ArticuloPlanta = new proArticuloPlanta
                    {
                        IdArticulo = Int32.Parse(dr["idArticulo"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                    };
                    _ArticuloPlantas.Add(_ArticuloPlanta);
                }
                return _ArticuloPlantas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proArticuloPlanta> ObtenerTodos(Conexion pConexion)
        {
            List<proArticuloPlanta> _ArticuloPlantas = new List<proArticuloPlanta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proArticuloPlanta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proArticuloPlanta _ArticuloPlanta = new proArticuloPlanta
                    {
                        IdArticulo = Int32.Parse(dr["idArticulo"].ToString()),
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                    };
                    _ArticuloPlantas.Add(_ArticuloPlanta);
                }
                return _ArticuloPlantas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}