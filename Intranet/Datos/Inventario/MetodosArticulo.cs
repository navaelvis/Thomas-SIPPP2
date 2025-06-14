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
    public partial class MetodosArticulo
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invArticulo pArticulo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invArticulo (codigoArticulo, codigoProveedor, descripcion, idTipoProveedor, multiplicadorDePrecio, " +
                                                                                "activo, precioReferencia, excento, origenSysman, idUnidadMedida, fechaCreacion, usuario) " +
                                                       "values ('" + pArticulo.CodigoArticulo + "', " +
                                                               "'" + pArticulo.CodigoProveedor + "', " +
                                                               "'" + pArticulo.Descripcion + "', " +
                                                               "" + (pArticulo.IdTipoProveedor.HasValue ? pArticulo.IdTipoProveedor.Value.ToString() : "null") + ", " +
                                                               "" + pArticulo.MultiplicadorDePrecio.ToString().Replace(',', '.') + ", " +
                                                               "" + (pArticulo.Activo ? 1 : 0) + ", " +
                                                               "" + (pArticulo.PrecioReferencia.HasValue ? pArticulo.PrecioReferencia.Value.ToString().Replace(",", ".") : "0") + ", " +
                                                               "" + (pArticulo.Excento ? 1 : 0) + ", " +
                                                               "" + (pArticulo.OrigenSysman ? 1 : 0) + ", " +
                                                               "" + (pArticulo.IdUnidadMedida.HasValue ? pArticulo.IdUnidadMedida.Value.ToString() : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pArticulo.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pArticulo.CodigoArticulo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invArticulo pArticulo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invArticulo " +
                                                       "set codigoArticulo = '" + pArticulo.CodigoArticulo + "', " +
                                                           "codigoProveedor = '" + pArticulo.CodigoProveedor + "', " +
                                                           "descripcion = '" + pArticulo.Descripcion + "', " +
                                                           "idTipoProveedor = " + (pArticulo.IdTipoProveedor.HasValue ? pArticulo.IdTipoProveedor.Value.ToString() : "null") + ", " +
                                                           "multiplicadorDePrecio = " + pArticulo.MultiplicadorDePrecio.ToString().Replace(',', '.') + ", " +
                                                           "activo = " + (pArticulo.Activo ? 1 : 0) + ", " +
                                                           "precioReferencia = " + (pArticulo.PrecioReferencia.HasValue ? pArticulo.PrecioReferencia.Value.ToString().Replace(",", ".") : "0") + ", " +
                                                           "excento = " + (pArticulo.Excento ? 1 : 0) + ", " +
                                                           "origenSysman = " + (pArticulo.OrigenSysman ? 1 : 0) + ", " +
                                                           "idUnidadMedida = " + (pArticulo.IdUnidadMedida.HasValue ? pArticulo.IdUnidadMedida.Value.ToString() : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pArticulo.Usuario + "' " +
                                                       "where id = " + pArticulo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pArticulo.CodigoArticulo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool ActualizarPrecioRefecencia(int pIdArticulo, double pPrecioReferencia, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invArticulo " +
                                                       "set precioReferencia = " + pPrecioReferencia.ToString().Replace(",", ".") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "' " +
                                                       "where id = " + pIdArticulo, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdArticulo, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invArticulo " +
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

        public static invArticulo Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invArticulo " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        OrigenSysman = (bool)dr["origenSysman"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Articulo;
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

        public static invArticulo BuscarPorUnidadMedida(int pIdUnidadMedida, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invArticulo " +
                                                       "where idUnidadMedida = " + pIdUnidadMedida, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Articulo;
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

        public static invArticulo BuscarPorCodigo(string pCodigoArticulo, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invArticulo " +
                                                       "where codigoArticulo = '" + pCodigoArticulo + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Articulo;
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

        public static List<invArticulo> BuscarPorCoincidencia(string pCriterio, Conexion pConexion)
        {
            List<invArticulo> _articulos = new List<invArticulo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticulo " +
                "where codigoArticulo like '%" + pCriterio + "%'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _articulos.Add(_Articulo);
                }
                return _articulos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invArticulo> BuscarPorTipoProveedor(int pIdTipoProveedor, Conexion pConexion)
        {
            List<invArticulo> _articulos = new List<invArticulo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticulo " +
                "where idTipoProveedor = " + pIdTipoProveedor + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _articulos.Add(_Articulo);
                }
                return _articulos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invArticulo> BuscarPorTipoProveedor(List<int> pIdsTipoProveedor, Conexion pConexion)
        {
            if (pIdsTipoProveedor.Count == 0)
                return new List<invArticulo>();

            string _ids = "";
            foreach (int _id in pIdsTipoProveedor)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<invArticulo> _articulos = new List<invArticulo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticulo " +
                "where idTipoProveedor in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _articulos.Add(_Articulo);
                }
                return _articulos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invArticulo> ObtenerTodos(Conexion pConexion)
        {
            List<invArticulo> _articulos = new List<invArticulo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticulo", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _articulos.Add(_Articulo);
                }
                return _articulos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invArticulo> ObtenerTodos()
        {
            List<invArticulo> _articulos = new List<invArticulo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invArticulo", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invArticulo _Articulo = new invArticulo
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        CodigoProveedor = dr["codigoProveedor"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        IdTipoProveedor = dr["idTipoProveedor"].ToString() != "" ? int.Parse(dr["idTipoProveedor"].ToString()) : (int?)null,
                        MultiplicadorDePrecio = decimal.Parse(dr["multiplicadorDePrecio"].ToString()),
                        Activo = (bool)dr["activo"],
                        PrecioReferencia = dr["precioReferencia"].ToString() != "" ? decimal.Parse(dr["precioReferencia"].ToString()) : (decimal?)null,
                        Excento = (bool)dr["excento"],
                        IdUnidadMedida = dr["idUnidadMedida"].ToString() != "" ? int.Parse(dr["idUnidadMedida"].ToString()) : (int?)null,
                        OrigenSysman = dr["origenSysman"].ToString() != "" ? (bool)dr["origenSysman"] : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _articulos.Add(_Articulo);
                }
                return _articulos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}