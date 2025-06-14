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
    public partial class MetodosProductoCartonBolsa
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invProductoCartonBolsa pProductoCartonBolsa, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invProductoCartonBolsa (idProducto, idCarton, idBolsa, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pProductoCartonBolsa.IdProducto + ", " +
                                                               "" + pProductoCartonBolsa.IdCarton + ", " +
                                                               "" + pProductoCartonBolsa.IdBolsa + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pProductoCartonBolsa.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProductoCartonBolsa.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invProductoCartonBolsa pProductoCartonBolsa, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invProductoCartonBolsa " +
                                                       "set idProducto = " + pProductoCartonBolsa.IdProducto + ", " +
                                                           "idCarton = " + pProductoCartonBolsa.IdCarton + ", " +
                                                           "idBolsa = " + pProductoCartonBolsa.IdBolsa + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProductoCartonBolsa.Usuario + "' " +
                                                       "where id = " + pProductoCartonBolsa.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProductoCartonBolsa.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invProductoCartonBolsa " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invProductoCartonBolsa " +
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

        public static invProductoCartonBolsa Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invProductoCartonBolsa " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invProductoCartonBolsa _ProductoCartonBolsa = new invProductoCartonBolsa
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdCarton = int.Parse(dr["idCarton"].ToString()),
                        IdBolsa = int.Parse(dr["idBolsa"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProductoCartonBolsa;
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

        public static List<invProductoCartonBolsa> BuscarPorIdsProductos(List<int> pIdsProductos, Conexion pConexion)
        {
            string _ids = "";
            foreach (int _id in pIdsProductos)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invProductoCartonBolsa> _almacens = new List<invProductoCartonBolsa>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invProductoCartonBolsa " +
                "where idProducto in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invProductoCartonBolsa _ProductoCartonBolsa = new invProductoCartonBolsa
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdCarton = int.Parse(dr["idCarton"].ToString()),
                        IdBolsa = int.Parse(dr["idBolsa"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ProductoCartonBolsa);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invProductoCartonBolsa> ObtenerTodos()
        {
            List<invProductoCartonBolsa> _almacens = new List<invProductoCartonBolsa>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invProductoCartonBolsa", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invProductoCartonBolsa _ProductoCartonBolsa = new invProductoCartonBolsa
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdCarton = dr["idCarton"].ToString() != "" ? int.Parse(dr["idCarton"].ToString()) : 0,
                        IdBolsa = dr["idBolsa"].ToString() != "" ? int.Parse(dr["idBolsa"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ProductoCartonBolsa);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invProductoCartonBolsa> ObtenerTodos(Conexion pConexion)
        {
            List<invProductoCartonBolsa> _almacens = new List<invProductoCartonBolsa>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invProductoCartonBolsa", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invProductoCartonBolsa _ProductoCartonBolsa = new invProductoCartonBolsa
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdCarton = dr["idCarton"].ToString() != "" ? int.Parse(dr["idCarton"].ToString()) : 0,
                        IdBolsa = dr["idBolsa"].ToString() != "" ? int.Parse(dr["idBolsa"].ToString()) : 0,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_ProductoCartonBolsa);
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