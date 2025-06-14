using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosProveedorRequisito
    {
        #region Métodos públicos
        public static bool Insertar(comProveedorRequisito pProveedorRequisito, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comProveedorRequisito (idProveedor, idRequisito, " +
                                                                                "entregado) " +
                                                       "values (" + pProveedorRequisito.IdProveedor + ", " +
                                                               "" + pProveedorRequisito.IdRequisito + ", " +
                                                               "" + (pProveedorRequisito.Entregado ? 1 : 0) + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProveedorRequisito.IdRequisito, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comProveedorRequisito pProveedorRequisito, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comProveedorRequisito " +
                                                       "set entregado = " + (pProveedorRequisito.Entregado ? 1 : 0) + " " +
                                                       "where idProveedor = " + pProveedorRequisito.IdProveedor + " and " +
                                                             "idRequisito = " + pProveedorRequisito.IdRequisito + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProveedorRequisito.IdRequisito, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comProveedorRequisito " +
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

        public static comProveedorRequisito Buscar(int pIdProveedor, int pIdRequisito, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedorRequisito " +
                                                       "where idProveedor = " + pIdProveedor + " and " +
                                                             "idRequisito = " + pIdRequisito + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedorRequisito _ProveedorRequisito = new comProveedorRequisito
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdRequisito = int.Parse(dr["idRequisito"].ToString()),
                        Entregado = (bool)dr["entregado"]//.ToString() == "1" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProveedorRequisito;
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

        public static List<comProveedorRequisito> BuscarPorIdProveedor(int pIdProveedor, Conexion pConexion)
        {
            List<comProveedorRequisito> _proveedorRequisitos = new List<comProveedorRequisito>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorRequisito " +
                                                       "where idProveedor = " + pIdProveedor, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedorRequisito _ProveedorRequisito = new comProveedorRequisito
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdRequisito = int.Parse(dr["idRequisito"].ToString()),
                        Entregado = (bool)dr["entregado"]//.ToString() == "true" ? true : false
                    };
                    _proveedorRequisitos.Add(_ProveedorRequisito);
                }
                return _proveedorRequisitos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedorRequisito> ObtenerTodos(Conexion pConexion)
        {
            List<comProveedorRequisito> _proveedorRequisitos = new List<comProveedorRequisito>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedorRequisito", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comProveedorRequisito _ProveedorRequisito = new comProveedorRequisito
                    {
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        IdRequisito = int.Parse(dr["idRequisito"].ToString()),
                        Entregado = (bool)dr["entregado"]//.ToString() == "1" ? true : false
                    };
                    _proveedorRequisitos.Add(_ProveedorRequisito);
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