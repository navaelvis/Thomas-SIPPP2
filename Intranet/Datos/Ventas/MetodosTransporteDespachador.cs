using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    public partial class MetodosTransporteDespachador
    {
        #region Métodos públicos
        public static bool Insertar(venTransporteDespachador pTransporte, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venTransporteDespachador (IdTransporte, codiDesp) " +
                                                       "values ('" + pTransporte.IdTransporte + "', " +
                                                                "'" + pTransporte.CodiDesp + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTransporte.IdTransporte, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(venTransporteDespachador pTransporte, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update venTransporteDespachador " +
                "set IdTransporte = " + pTransporte.IdTransporte + ", " +
                    "CodiDesp = '" + pTransporte.CodiDesp + "' " +
                "where id = " + pTransporte.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTransporte.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from venTransporteDespachador " +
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

        public static bool BorrarPorTransporte(int pTransporte, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from venTransporteDespachador " +
                                                       "where idTransporte = " + pTransporte + "", pConexion.ConexionZupla);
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

        public static venTransporteDespachador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from venTransporteDespachador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venTransporteDespachador _Transporte = new venTransporteDespachador();
                    MapearCampos(dr, out _Transporte);
                    //{
                    //    Id = int.Parse(dr["id"].ToString()),
                    //    Descripcion = dr["Descripcion"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Transporte;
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

        public static List<venTransporteDespachador> ObtenerTodos(Conexion pConexion)
        {
            List<venTransporteDespachador> _Transportees = new List<venTransporteDespachador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venTransporteDespachador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venTransporteDespachador _Transporte = new venTransporteDespachador();
                    MapearCampos(dr, out _Transporte);
                    _Transportees.Add(_Transporte);
                }
                return _Transportees;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out venTransporteDespachador pTransporte)
        {
            pTransporte = new venTransporteDespachador
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdTransporte = int.Parse(pDr["IdTransporte"].ToString()),
                CodiDesp = pDr["CodiDesp"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out venTransporteDespachador pTransporte)
        {
            pTransporte = new venTransporteDespachador
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdTransporte = int.Parse(pDr["IdTransporte"].ToString()),
                CodiDesp = pDr["CodiDesp"].ToString()
            };
        }
        #endregion
    }
}