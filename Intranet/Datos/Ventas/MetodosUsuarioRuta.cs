using Dominio.Produccion;
using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Ventas
{
    public partial class MetodosUsuarioRuta
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(venUsuarioRuta pUsuarioRuta, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venUsuarioRuta (username, codigoRuta, fechaCreacion, usuario) " +
                                                       "values ('" + pUsuarioRuta.UserName + "', " +
                                                                "" + (pUsuarioRuta.CodigoRuta != null ? "'" + pUsuarioRuta.CodigoRuta + "'" : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pUsuarioRuta.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pUsuarioRuta.UserName, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(string pUserName, string pCodigoRuta, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from venUsuarioRuta " +
                                                       "where username = '" + pUserName + "' and codigoRuta = '" + pCodigoRuta + "'", pConexion.ConexionZupla);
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

        public static bool BorrarPorUserName(string pUserName, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from venUsuarioRuta " +
                                                       "where username = '" + pUserName + "'", pConexion.ConexionZupla);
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

        public static venUsuarioRuta Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, descripcion from venUsuarioRuta " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venUsuarioRuta _UsuarioRuta = new venUsuarioRuta
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        UserName = dr["username"].ToString(),
                        CodigoRuta = dr["CodigoRuta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _UsuarioRuta;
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

        public static List<venUsuarioRuta> BuscarPorUsuario(string pUserName)
        {
            List<venUsuarioRuta> _UsuarioRutas = new List<venUsuarioRuta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venUsuarioRuta " +
                                                       "where username = '" + pUserName + "'", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venUsuarioRuta _UsuarioRuta = new venUsuarioRuta
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        UserName = dr["userName"].ToString(),
                        CodigoRuta = dr["codigoRuta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _UsuarioRutas.Add(_UsuarioRuta);
                }
                return _UsuarioRutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venUsuarioRuta> BuscarPorUsuario(string pUserName, Conexion pConexion)
        {
            List<venUsuarioRuta> _UsuarioRutas = new List<venUsuarioRuta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venUsuarioRuta " +
                                                       "where username = '" + pUserName + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    venUsuarioRuta _UsuarioRuta = new venUsuarioRuta
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        UserName = dr["userName"].ToString(),
                        CodigoRuta = dr["codigoRuta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _UsuarioRutas.Add(_UsuarioRuta);
                }
                return _UsuarioRutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venUsuarioRuta> ObtenerTodos(Conexion pConexion)
        {
            List<venUsuarioRuta> _UsuarioRutas = new List<venUsuarioRuta>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venUsuarioRuta", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venUsuarioRuta _UsuarioRuta = new venUsuarioRuta
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        UserName = dr["userName"].ToString(),
                        CodigoRuta = dr["codigoRuta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _UsuarioRutas.Add(_UsuarioRuta);
                }
                return _UsuarioRutas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}