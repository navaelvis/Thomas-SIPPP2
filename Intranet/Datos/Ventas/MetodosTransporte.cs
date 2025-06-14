using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    public partial class MetodosTransporte
    {
        #region Métodos públicos
        public static bool Insertar(venTransporte pTransporte, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venTransporte (codigoDeTransporte, descripcion, activo, fechaCreacion, usuario) " +
                                                       "values ('" + pTransporte.CodigoDeTransporte + "', " +
                                                                "'" + pTransporte.Descripcion + "', " +
                                                                "" + (pTransporte.Activo ? "1" : "0") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pTransporte.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTransporte.CodigoDeTransporte, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(venTransporte pTransporte, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update venTransporte " +
                "set codigoDeTransporte = '" + pTransporte.CodigoDeTransporte + "', " +
                    "descripcion = '" + pTransporte.Descripcion + "', " +
                    "activo = " + (pTransporte.Activo ? "1" : "0") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pTransporte.Usuario + "' " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from venTransporte " +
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

        public static venTransporte Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from venTransporte " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venTransporte _Transporte = new venTransporte();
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

        public static List<venTransporte> ObtenerTodos(Conexion pConexion)
        {
            List<venTransporte> _Transportees = new List<venTransporte>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venTransporte", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venTransporte _Transporte = new venTransporte();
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
        private static void MapearCampos(MySqlDataReader pDr, out venTransporte pTransporte)
        {
            pTransporte = new venTransporte
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeTransporte = pDr["CodigoDeTransporte"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out venTransporte pTransporte)
        {
            pTransporte = new venTransporte
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeTransporte = pDr["CodigoDeTransporte"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}