using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Compras
{
    public partial class MetodosRecepcion
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comRecepcion pRecepcion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comRecepcion (idOrdenCompra, numeroItem, codigoArticulo, cantidad, fecha, " +
                                                                                 "codigoRecepcion, numeroDeLote, " +
                                                                                 "fechaCreacion, usuario) " +
                                                       "values (" + pRecepcion.IdOrdenCompra + ", " +
                                                               "" + pRecepcion.NumeroItem + ", " +
                                                               "'" + pRecepcion.CodigoArticulo + "', " +
                                                               "" + pRecepcion.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "'" + pRecepcion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pRecepcion.CodigoRecepcion + "', " +
                                                               "'" + pRecepcion.NumeroDeLote + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRecepcion.Usuario + "')", pConexion.ConexionZupla);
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRecepcion.IdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comRecepcion pRecepcion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comRecepcion " +
                                                       "set codigoArticulo = '" + pRecepcion.CodigoArticulo + "', " +
                                                           "cantidad = " + pRecepcion.Cantidad.ToString().Replace(',', '.') + ", " +
                                                           "fecha = '" + pRecepcion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "codigoRecepcion = '" + pRecepcion.CodigoRecepcion + "', " +
                                                           "numeroDeLote = '" + pRecepcion.NumeroDeLote + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pRecepcion.Usuario + "' " +
                                                       "where idOrdenCompra = " + pRecepcion.IdOrdenCompra + " and " +
                                                           "numeroItem = " + pRecepcion.NumeroItem + " ",
                                                            pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRecepcion.IdOrdenCompra, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comRecepcion " +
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

        public static bool BorrarPorIdOrdenCompra(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comRecepcion " +
                                                       "where idOrdenCompra = " + pId, pConexion.ConexionZupla);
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

        public static List<comRecepcion> BuscarPorIdOrdenCompra(int pIdOrdenCompra, Conexion pConexion)
        {
            List<comRecepcion> _recepciones = new List<comRecepcion>();

            MySqlCommand comBuscar = new MySqlCommand("select * from comRecepcion " +
                                                       "where idOrdenCompra = " + pIdOrdenCompra, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRecepcion _Recepcion = new comRecepcion
                    {
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRecepcion = dr["codigoRecepcion"].ToString(),
                        NumeroDeLote = dr["numeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _recepciones.Add(_Recepcion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _recepciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<comRecepcion> BuscarPorIdsOrdenCompra(List<int> pIdsOrdenCompra, Conexion pConexion)
        {
            if (pIdsOrdenCompra.Count == 0)
                return new List<comRecepcion>();

            string _ids = "";
            foreach (int _id in pIdsOrdenCompra)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comRecepcion> _Recepciones = new List<comRecepcion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRecepcion " +
                "where idOrdenCompra in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRecepcion _Recepcion = new comRecepcion();
                    _Recepcion.IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString());
                    _Recepcion.NumeroItem = int.Parse(dr["numeroItem"].ToString());
                    _Recepcion.CodigoArticulo = dr["codigoArticulo"].ToString();
                    _Recepcion.Cantidad = decimal.Parse(dr["cantidad"].ToString());
                    _Recepcion.Fecha = DateTime.Parse(dr["fecha"].ToString());
                    _Recepcion.CodigoRecepcion = dr["codigoRecepcion"].ToString();
                    _Recepcion.NumeroDeLote = dr["numeroDeLote"].ToString();
                    _Recepcion.FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null;
                    _Recepcion.FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null;
                    _Recepcion.Usuario = dr["usuario"].ToString();

                    _Recepciones.Add(_Recepcion);
                }
                return _Recepciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comRecepcion> BuscarPorCodigoRecepcion(string pCodigoRecepcion, Conexion pConexion)
        {
            List<comRecepcion> _recepciones = new List<comRecepcion>();

            MySqlCommand comBuscar = new MySqlCommand("select * from comRecepcion " +
                                                       "where codigoRecepcion = '" + pCodigoRecepcion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRecepcion _Recepcion = new comRecepcion
                    {
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        CodigoArticulo = dr["codigoArticulo"].ToString(),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRecepcion = dr["codigoRecepcion"].ToString(),
                        NumeroDeLote = dr["numeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _recepciones.Add(_Recepcion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _recepciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<comRecepcion> ObtenerTodos()
        {
            List<comRecepcion> _ordenesCompraDetalle = new List<comRecepcion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRecepcion", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRecepcion _Recepcion = new comRecepcion();
                    _Recepcion.IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString());
                    _Recepcion.NumeroItem = int.Parse(dr["numeroItem"].ToString());
                    _Recepcion.CodigoArticulo = dr["codigoArticulo"].ToString();
                    _Recepcion.Cantidad = decimal.Parse(dr["cantidad"].ToString());
                    _Recepcion.Fecha = DateTime.Parse(dr["fecha"].ToString());
                    _Recepcion.CodigoRecepcion = dr["codigoRecepcion"].ToString();
                    _Recepcion.NumeroDeLote = dr["numeroDeLote"].ToString();
                    _Recepcion.FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null;
                    _Recepcion.FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null;
                    _Recepcion.Usuario = dr["usuario"].ToString();

                    _ordenesCompraDetalle.Add(_Recepcion);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comRecepcion> ObtenerTodos(Conexion pConexion)
        {
            List<comRecepcion> _ordenesCompraDetalle = new List<comRecepcion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRecepcion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comRecepcion _Recepcion = new comRecepcion();
                        _Recepcion.IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString());
                        _Recepcion.NumeroItem = int.Parse(dr["numeroItem"].ToString());
                        _Recepcion.CodigoArticulo = dr["codigoArticulo"].ToString();
                        _Recepcion.Cantidad = decimal.Parse(dr["cantidad"].ToString());
                        _Recepcion.Fecha = DateTime.Parse(dr["fecha"].ToString());
                        _Recepcion.CodigoRecepcion = dr["codigoRecepcion"].ToString();
                        _Recepcion.NumeroDeLote = dr["numeroDeLote"].ToString();
                        _Recepcion.FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null;
                        _Recepcion.FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null;
                        _Recepcion.Usuario = dr["usuario"].ToString();
                    
                    _ordenesCompraDetalle.Add(_Recepcion);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}