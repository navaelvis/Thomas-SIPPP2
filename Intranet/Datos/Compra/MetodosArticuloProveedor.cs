using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosArticuloProveedor
    {
        #region Métodos públicos
        public static bool Insertar(comArticuloProveedor pArticuloProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comArticuloProveedor (idProveedor, idArticulo, " +
                                                                                "codigoProveedor) " +
                                                       "values (" + pArticuloProveedor.IdProveedor + ", " +
                                                               "" + pArticuloProveedor.IdArticulo + ", " +
                                                               "'" + pArticuloProveedor.CodigoProveedor + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pArticuloProveedor.IdArticulo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comArticuloProveedor pArticuloProveedor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comArticuloProveedor " +
                                                       "set codigoProveedor = '" + pArticuloProveedor.CodigoProveedor + "' " +
                                                       "where idProveedor = " + pArticuloProveedor.IdProveedor + " and " +
                                                             "idArticulo = " + pArticuloProveedor.IdArticulo + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pArticuloProveedor.IdArticulo, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comArticuloProveedor " +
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

        public static bool BorrarPorIdArticulo(int pIdArticulo, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comArticuloProveedor " +
                                                       "where idArticulo = " + pIdArticulo, pConexion.ConexionZupla);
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

        public static comArticuloProveedor Buscar(int pIdProveedor, int pIdArticulo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comArticuloProveedor " +
                                                       "where idProveedor = " + pIdProveedor + " and " +
                                                             "idArticulo = " + pIdArticulo + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comArticuloProveedor _ArticuloProveedor = new comArticuloProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        CodigoProveedor = dr["codigoProveedor"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ArticuloProveedor;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static List<comArticuloProveedor> BuscarPorIdArticulo(int pIdArticulo, Conexion pConexion)
        {
            List<comArticuloProveedor> _proveedorRequisitos = new List<comArticuloProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comArticuloProveedor " +
                                                       "where idArticulo = " + pIdArticulo, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comArticuloProveedor _ArticuloProveedor = new comArticuloProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        CodigoProveedor = dr["codigoProveedor"].ToString()
                    };
                    _proveedorRequisitos.Add(_ArticuloProveedor);
                }
                return _proveedorRequisitos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comArticuloProveedor> BuscarPorIdProveedor(int pIdProveedor, Conexion pConexion)
        {
            List<comArticuloProveedor> _proveedorRequisitos = new List<comArticuloProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comArticuloProveedor " +
                                                       "where idProveedor = " + pIdProveedor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comArticuloProveedor _ArticuloProveedor = new comArticuloProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        CodigoProveedor = dr["codigoProveedor"].ToString()
                    };
                    _proveedorRequisitos.Add(_ArticuloProveedor);
                }
                return _proveedorRequisitos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comArticuloProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comArticuloProveedor> _proveedorRequisitos = new List<comArticuloProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comArticuloProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comArticuloProveedor _ArticuloProveedor = new comArticuloProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        CodigoProveedor = dr["codigoProveedor"].ToString()
                    };
                    _proveedorRequisitos.Add(_ArticuloProveedor);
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