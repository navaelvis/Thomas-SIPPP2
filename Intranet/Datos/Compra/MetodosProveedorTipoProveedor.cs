using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Compras
{
    public partial class MetodosProveedorTipoProveedor
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comProveedorTipoProveedor pProveedorTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comProveedorTipoProveedor (idProveedor, " +
                                                                                "idGrupoProveedor) " +
                                                       "values (" + pProveedorTipoProveedor.IdProveedor + ", " +
                                                               "" + pProveedorTipoProveedor.IdGrupoProveedor + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProveedorTipoProveedor.IdGrupoProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static comProveedorTipoProveedor Buscar(int pIdProveedor, int pIdGrupoProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedorTipoProveedor " +
                                                       "where idProveedor = " + pIdProveedor + " and " +
                                                             "idGrupoProveedor = " + pIdGrupoProveedor + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedorTipoProveedor _ProveedorTipoProveedor = new comProveedorTipoProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdGrupoProveedor = int.Parse(dr["idGrupoProveedor"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProveedorTipoProveedor;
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

        public static List<comProveedorTipoProveedor> BuscarPorIdProveedor(int pIdProveedor, Conexion pConexion)
        {
            List<comProveedorTipoProveedor> _proveedorTipoProveedors = new List<comProveedorTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorTipoProveedor " +
                                                       "where idProveedor = " + pIdProveedor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedorTipoProveedor _ProveedorTipoProveedor = new comProveedorTipoProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdGrupoProveedor = int.Parse(dr["idGrupoProveedor"].ToString())
                    };
                    _proveedorTipoProveedors.Add(_ProveedorTipoProveedor);
                }
                return _proveedorTipoProveedors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedorTipoProveedor> BuscarPorIdGrupoProveedor(int pIdGrupoProveedor, Conexion pConexion)
        {
            List<comProveedorTipoProveedor> _proveedorTipoProveedors = new List<comProveedorTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorTipoProveedor " +
                                                       "where idGrupoProveedor = " + pIdGrupoProveedor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedorTipoProveedor _ProveedorTipoProveedor = new comProveedorTipoProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdGrupoProveedor = int.Parse(dr["idGrupoProveedor"].ToString())
                    };
                    _proveedorTipoProveedors.Add(_ProveedorTipoProveedor);
                }
                return _proveedorTipoProveedors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static bool BorrarPorProveedor(int pIdProveedor, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comProveedorTipoProveedor " +
                                                       "where idProveedor = " + pIdProveedor, pConexion.ConexionZupla);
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

        public static List<comProveedorTipoProveedor> ObtenerTodos()
        {
            List<comProveedorTipoProveedor> _proveedorTipoProveedors = new List<comProveedorTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorTipoProveedor", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comProveedorTipoProveedor _ProveedorTipoProveedor = new comProveedorTipoProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdGrupoProveedor = int.Parse(dr["idGrupoProveedor"].ToString())
                    };
                    _proveedorTipoProveedors.Add(_ProveedorTipoProveedor);
                }
                return _proveedorTipoProveedors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedorTipoProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comProveedorTipoProveedor> _proveedorTipoProveedors = new List<comProveedorTipoProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorTipoProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedorTipoProveedor _ProveedorTipoProveedor = new comProveedorTipoProveedor
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdGrupoProveedor = int.Parse(dr["idGrupoProveedor"].ToString())
                    };
                    _proveedorTipoProveedors.Add(_ProveedorTipoProveedor);
                }
                return _proveedorTipoProveedors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}