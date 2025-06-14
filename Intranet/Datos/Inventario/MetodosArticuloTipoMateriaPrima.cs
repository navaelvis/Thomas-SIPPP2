using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosArticuloTipoMateriaPrima
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invArticuloTipoMateriaPrima pArticuloTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invArticuloTipoMateriaPrima (idArticulo, idTipoMateriaPrima, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pArticuloTipoMateriaPrima.IdArticulo + ", " +
                                                               "" + pArticuloTipoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pArticuloTipoMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pArticuloTipoMateriaPrima.IdArticulo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invArticuloTipoMateriaPrima pArticuloTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invArticuloTipoMateriaPrima " +
                                                       "set IdArticulo = " + pArticuloTipoMateriaPrima.IdArticulo + ", " +
                                                           "IdTipoMateriaPrima = " + pArticuloTipoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pArticuloTipoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pArticuloTipoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pArticuloTipoMateriaPrima.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invArticuloTipoMateriaPrima " +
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

        public static bool BorrarTodos(Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invArticuloTipoMateriaPrima " +
                                                       "where id > 0", pConexion.ConexionZupla);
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

        public static invArticuloTipoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invArticuloTipoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invArticuloTipoMateriaPrima _ArticuloTipoMateriaPrima = new invArticuloTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdArticulo = int.Parse(dr["IdArticulo"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ArticuloTipoMateriaPrima;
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

        public static invArticuloTipoMateriaPrima BuscarPorIdTipoMateriaPrima(int pIdTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invArticuloTipoMateriaPrima " +
                                                       "where idTipoMateriaPrima = " + pIdTipoMateriaPrima + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invArticuloTipoMateriaPrima _MateriaPrimaTipoMateriaPrima = new invArticuloTipoMateriaPrima
                    {
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdArticulo = int.Parse(dr["IdMateriaPrima"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MateriaPrimaTipoMateriaPrima;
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

        public static List<invArticuloTipoMateriaPrima> ObtenerTodos()
        {
            List<invArticuloTipoMateriaPrima> _almacens = new List<invArticuloTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticuloTipoMateriaPrima", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invArticuloTipoMateriaPrima _ArticuloTipoMateriaPrima = new invArticuloTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdArticulo = int.Parse(dr["IdArticulo"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ArticuloTipoMateriaPrima);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invArticuloTipoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invArticuloTipoMateriaPrima> _almacens = new List<invArticuloTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticuloTipoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invArticuloTipoMateriaPrima _ArticuloTipoMateriaPrima = new invArticuloTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdArticulo = int.Parse(dr["IdArticulo"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ArticuloTipoMateriaPrima);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}