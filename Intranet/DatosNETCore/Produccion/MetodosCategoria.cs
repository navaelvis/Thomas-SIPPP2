using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.Produccion
{
    public partial class MetodosCategoria
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proCategoria pCategoria, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proCategoria (codigoCategoria, descripcion, fechaCreacion) " + 
                                                       "values ('" + pCategoria.CodigoCategoria + "', " +
                                                                "'" + pCategoria.Descripcion + "', " +
                                                                "" + (pCategoria.FechaCreacion.HasValue ? "'" + pCategoria.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCategoria.CodigoCategoria, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proCategoria pCategoria, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proCategoria " +
                                                       "set codigoCategoria = '" + pCategoria.CodigoCategoria + "', " +
                                                           "descripcion = '" + pCategoria.Descripcion + "' " +
                                                       "where id = " + pCategoria.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCategoria.CodigoCategoria, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proCategoria " +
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

        public static proCategoria Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoCategoria, descripcion from proCategoria " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proCategoria _categoria = new proCategoria
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoCategoria = dr[1].ToString(),
                        Descripcion = dr[2].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _categoria;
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

        public static List<proCategoria> ObtenerTodos(Conexion pConexion)
        {
            List<proCategoria> _categorias = new List<proCategoria>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoCategoria, descripcion from proCategoria", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCategoria _categoria = new proCategoria
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoCategoria = dr[1].ToString(),
                        Descripcion = dr[2].ToString()
                    };
                    _categorias.Add(_categoria);
                }
                return _categorias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proCategoria> ObtenerTodos()
        {
            List<proCategoria> _categorias = new List<proCategoria>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoCategoria, descripcion from proCategoria", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCategoria _categoria = new proCategoria
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoCategoria = dr[1].ToString(),
                        Descripcion = dr[2].ToString()
                    };
                    _categorias.Add(_categoria);
                }
                return _categorias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}