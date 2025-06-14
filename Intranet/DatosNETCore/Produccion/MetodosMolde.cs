using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosMolde
    {
        #region Métodos públicos
        public static bool Insertar(proMolde pMolde, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMolde (nombre, descripcion, fechaCreacion, cavidades, idProducto) " +
                                                       "values ('" + pMolde.Nombre + "', " +
                                                                "" + (pMolde.Descripcion != null ? "'" + pMolde.Descripcion + "'" : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pMolde.Cavidades + ", " +
                                                                "" + pMolde.IdProducto + " " + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMolde.Nombre, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMolde pMolde, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMolde " +
                                                       "set nombre = '" + pMolde.Nombre + "', " +
                                                           "descripcion = " + (pMolde.Descripcion != null ? "'" + pMolde.Descripcion + "'" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "cavidades = " + pMolde.Cavidades + ", " +
                                                           "idProducto = " + pMolde.IdProducto + " " +
                                                       "where id = " + pMolde.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMolde.Nombre, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proMolde " +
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

        public static proMolde Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, descripcion, fechaCreacion, fechaModificacion, cavidades, idProducto from proMolde " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMolde _Molde = new proMolde
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr["nombre"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Cavidades = dr["cavidades"].ToString() != "" ? int.Parse(dr["cavidades"].ToString()) : (int?)null,
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Molde;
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

        public static proMolde BuscarPorProducto(int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, descripcion, fechaCreacion, fechaModificacion, cavidades, idProducto from proMolde " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMolde _Molde = new proMolde
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr["nombre"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Cavidades = dr["cavidades"].ToString() != "" ? int.Parse(dr["cavidades"].ToString()) : (int?)null,
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Molde;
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

        public static List<proMolde> ObtenerTodos(Conexion pConexion)
        {
            List<proMolde> _Moldes = new List<proMolde>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, nombre, descripcion, fechaCreacion, fechaModificacion, cavidades, idProducto from proMolde", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMolde _Molde = new proMolde
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr["nombre"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Cavidades = dr["cavidades"].ToString() != "" ? int.Parse(dr["cavidades"].ToString()) : (int?)null,
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null
                    };
                    _Moldes.Add(_Molde);
                }
                return _Moldes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}