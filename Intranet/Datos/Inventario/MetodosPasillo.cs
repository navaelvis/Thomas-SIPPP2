using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosPasillo
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invPasillo pPasillo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invPasillo (codigoDePasillo, descripcion, idAlmacen, activo, inicioY, inicioX, izquierdaDerecha, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pPasillo.CodigoDePasillo + "', " +
                                                               "'" + pPasillo.Descripcion + "', " +
                                                               "" + (pPasillo.IdAlmacen.HasValue ? pPasillo.IdAlmacen.Value.ToString() : "null") + ", " +
                                                               "" + (pPasillo.Activo ? 1 : 0) + ", " +
                                                               "" + pPasillo.InicioY + ", " +
                                                               "" + pPasillo.InicioX + ", " +
                                                               "" + pPasillo.IzquierdaDerecha + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pPasillo.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPasillo.CodigoDePasillo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invPasillo pPasillo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invPasillo " +
                                                       "set codigoDePasillo = '" + pPasillo.CodigoDePasillo + "', " +
                                                           "descripcion = '" + pPasillo.Descripcion + "', " +
                                                           "idAlmacen = " + "" + (pPasillo.IdAlmacen.HasValue ? pPasillo.IdAlmacen.Value.ToString() : "null") + ", " +
                                                           "activo = " + (pPasillo.Activo ? 1 : 0) + ", " +
                                                           "inicioY = " + pPasillo.InicioY + ", " +
                                                           "inicioX = " + pPasillo.InicioX + ", " +
                                                           "IzquierdaDerecha = " + pPasillo.IzquierdaDerecha + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pPasillo.Usuario + "' " +
                                                       "where id = " + pPasillo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPasillo.CodigoDePasillo, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invPasillo " +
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

        public static invPasillo Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invPasillo " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invPasillo _Pasillo = new invPasillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDePasillo = dr["codigoDePasillo"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdAlmacen = dr["idAlmacen"].ToString() != "" ? int.Parse(dr["idAlmacen"].ToString()) : (int?)null,
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        InicioY = int.Parse(dr["inicioY"].ToString()),
                        InicioX = int.Parse(dr["inicioX"].ToString()),
                        IzquierdaDerecha = dr["IzquierdaDerecha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Pasillo;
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

        public static invPasillo BuscarPorCodigo(string pCodigoDePasillo, string pCodigoDeAlmacen, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invPasillo " +
                                                       "where codigoDePasillo = '" + pCodigoDePasillo + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invPasillo _Pasillo = new invPasillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDePasillo = dr["codigoDePasillo"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdAlmacen = dr["idAlmacen"].ToString() != "" ? int.Parse(dr["idAlmacen"].ToString()) : (int?)null,
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        InicioY = int.Parse(dr["inicioY"].ToString()),
                        InicioX = int.Parse(dr["inicioX"].ToString()),
                        IzquierdaDerecha = dr["IzquierdaDerecha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Pasillo;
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

        public static List<invPasillo> ObtenerTodos()
        {
            List<invPasillo> _almacens = new List<invPasillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invPasillo", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invPasillo _Pasillo = new invPasillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDePasillo = dr["codigoDePasillo"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdAlmacen = dr["idAlmacen"].ToString() != "" ? int.Parse(dr["idAlmacen"].ToString()) : (int?)null,
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        InicioY = int.Parse(dr["inicioY"].ToString()),
                        InicioX = int.Parse(dr["inicioX"].ToString()),
                        IzquierdaDerecha = dr["IzquierdaDerecha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Pasillo);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invPasillo> ObtenerTodos(Conexion pConexion)
        {
            List<invPasillo> _almacens = new List<invPasillo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invPasillo", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invPasillo _Pasillo = new invPasillo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoDePasillo = dr["codigoDePasillo"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdAlmacen = dr["idAlmacen"].ToString() != "" ? int.Parse(dr["idAlmacen"].ToString()) : (int?)null,
                        Activo = dr["activo"].ToString() == "True" ? true : false,
                        InicioY = int.Parse(dr["inicioY"].ToString()),
                        InicioX = int.Parse(dr["inicioX"].ToString()),
                        IzquierdaDerecha = dr["IzquierdaDerecha"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Pasillo);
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