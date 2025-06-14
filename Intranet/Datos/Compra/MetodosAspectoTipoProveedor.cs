using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosAspectoTipoProveedor
    {
        #region Métodos públicos
        public static bool Insertar(comAspectoTipoProveedor pAspectoTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comAspectoTipoProveedor (idAspecto, idTipoProveedor, " +
                                                                                "pesoEspecifico) " +
                                                       "values (" + pAspectoTipoProveedor.IdAspecto + ", " +
                                                               "" + pAspectoTipoProveedor.IdTipoProveedor + ", " +
                                                               "" + pAspectoTipoProveedor.PesoEspecifico.ToString().Replace(',', '.') + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAspectoTipoProveedor.IdTipoProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comAspectoTipoProveedor pAspectoTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comAspectoTipoProveedor " +
                                                       "set pesoEspecifico = " + pAspectoTipoProveedor.PesoEspecifico.ToString().Replace(',', '.') + " " +
                                                       "where idAspecto = " + pAspectoTipoProveedor.IdAspecto + " and " +
                                                             "idTipoProveedor = " + pAspectoTipoProveedor.IdTipoProveedor + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAspectoTipoProveedor.IdTipoProveedor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comAspectoTipoProveedor " +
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

        public static bool BorrarPorAspecto(int pIdAspecto, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comAspectoTipoProveedor " +
                                                       "where idAspecto = " + pIdAspecto, pConexion.ConexionZupla);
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

        public static comAspectoTipoProveedor Buscar(int pIdAspecto, int pIdTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comAspectoTipoProveedor " +
                                                       "where idAspecto = " + pIdAspecto + " and " +
                                                             "idTipoProveedor = " + pIdTipoProveedor + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comAspectoTipoProveedor _AspectoTipoProveedor = new comAspectoTipoProveedor
                    {
                        IdAspecto = int.Parse(dr["idAspecto"].ToString()),
                        IdTipoProveedor = int.Parse(dr["idTipoProveedor"].ToString()),
                        PesoEspecifico = decimal.Parse(dr["pesoEspecifico"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _AspectoTipoProveedor;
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

        public static List<comAspectoTipoProveedor> BuscarPorIdAspecto(int pIdAspecto, Conexion pConexion)
        {
            List<comAspectoTipoProveedor> _proveedorRequisitos = new List<comAspectoTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comAspectoTipoProveedor " +
                                                       "where idAspecto = " + pIdAspecto, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comAspectoTipoProveedor _AspectoTipoProveedor = new comAspectoTipoProveedor
                    {
                        IdAspecto = int.Parse(dr["idAspecto"].ToString()),
                        IdTipoProveedor = int.Parse(dr["idTipoProveedor"].ToString()),
                        PesoEspecifico = decimal.Parse(dr["pesoEspecifico"].ToString())
                    };
                    _proveedorRequisitos.Add(_AspectoTipoProveedor);
                }
                return _proveedorRequisitos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comAspectoTipoProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comAspectoTipoProveedor> _proveedorRequisitos = new List<comAspectoTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comAspectoTipoProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comAspectoTipoProveedor _AspectoTipoProveedor = new comAspectoTipoProveedor
                    {
                        IdAspecto = int.Parse(dr["idAspecto"].ToString()),
                        IdTipoProveedor = int.Parse(dr["idTipoProveedor"].ToString()),
                        PesoEspecifico = decimal.Parse(dr["pesoEspecifico"].ToString())
                    };
                    _proveedorRequisitos.Add(_AspectoTipoProveedor);
                }
                return _proveedorRequisitos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}