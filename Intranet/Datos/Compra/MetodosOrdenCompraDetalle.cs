using Datos.Inventario;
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
    public partial class MetodosOrdenCompraDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comOrdenCompraDetalle pOrdenCompraDetalle, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comOrdenCompraDetalle (id, idOrdenCompra, numeroItem, idArticulo, cantidad, precioUnitario, multiplicadorDePrecio, cantidadRecibida) " +
                                                       "values (" + pOrdenCompraDetalle.Id + ", " +
                                                               "" + pOrdenCompraDetalle.IdOrdenCompra + ", " +
                                                               "" + pOrdenCompraDetalle.NumeroItem + ", " +
                                                               "'" + pOrdenCompraDetalle.IdArticulo + "', " +
                                                               "" + pOrdenCompraDetalle.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "" + pOrdenCompraDetalle.PrecioUnitario.ToString().Replace(',', '.') + ", " +
                                                               "" + pOrdenCompraDetalle.MultiplicadorDePrecio.ToString().Replace(',', '.') + ", " +
                                                               "" + (pOrdenCompraDetalle.CantidadRecibida.HasValue ? pOrdenCompraDetalle.CantidadRecibida.Value.ToString().Replace(',', '.') : "0") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pOrdenCompraDetalle.IdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comOrdenCompraDetalle pOrdenCompraDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comOrdenCompraDetalle " +
                                                       "set idArticulo = '" + pOrdenCompraDetalle.IdArticulo + "', " +
                                                           "cantidad = " + pOrdenCompraDetalle.Cantidad.ToString().Replace(',', '.') + ", " +
                                                           "precioUnitario = " + pOrdenCompraDetalle.PrecioUnitario.ToString().Replace(',', '.') + ", " +
                                                           "cantidadRecibida = " + pOrdenCompraDetalle.CantidadRecibida.ToString().Replace(',', '.') + ", " +
                                                           "TasaDelDia = " + (pOrdenCompraDetalle.TasaDelDia.HasValue ? pOrdenCompraDetalle.TasaDelDia.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "NumeroDeCotizacion = '" + pOrdenCompraDetalle.NumeroDeCotizacion + "', " +
                                                           "multiplicadorDePrecio = " + pOrdenCompraDetalle.MultiplicadorDePrecio.ToString().Replace(',', '.') + " " +
                                                       "where idOrdenCompra = " + pOrdenCompraDetalle.IdOrdenCompra + " and " +
                                                             "numeroItem = " + pOrdenCompraDetalle.NumeroItem + "", pConexion.ConexionZupla);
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pOrdenCompraDetalle.IdOrdenCompra, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comOrdenCompraDetalle " +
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
        
        public static bool BorrarPorIdOrdenCompra(int pIdOrdenCompra, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comOrdenCompraDetalle " +
                                                       "where idOrdenCompra = " + pIdOrdenCompra, pConexion.ConexionZupla);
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

        public static comOrdenCompraDetalle Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comOrdenCompraDetalle " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _OrdenCompraDetalle;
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

        public static List<comOrdenCompraDetalle> BuscarPorIdOrdenCompra(int pIdOrdenCompra, Conexion pConexion)
        {
            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle " +
                "where idOrdenCompra = " + pIdOrdenCompra, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
                }                
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompraDetalle> BuscarPorIdOrdenCompra(int pIdOrdenCompra)
        {
            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle " +
                "where idOrdenCompra = " + pIdOrdenCompra, _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompraDetalle> BuscarPorIdsOrdenCompra(List<int> pIdsOrdenCompra, Conexion pConexion)
        {
            if (pIdsOrdenCompra.Count == 0)
                return new List<comOrdenCompraDetalle>();

            string _ids = "";
            foreach (int _id in pIdsOrdenCompra)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle " +
                "where idOrdenCompra in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompraDetalle> BuscarPorIdsOrdenCompra(List<int> pIdsOrdenCompra)
        {
            if (pIdsOrdenCompra.Count == 0)
                return new List<comOrdenCompraDetalle>();

            string _ids = "";
            foreach (int _id in pIdsOrdenCompra)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle " +
                "where idOrdenCompra in " + _ids, _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompraDetalle> ObtenerTodos()
        {
            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
                }
                return _ordenesCompraDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comOrdenCompraDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<comOrdenCompraDetalle> _ordenesCompraDetalle = new List<comOrdenCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comOrdenCompraDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comOrdenCompraDetalle _OrdenCompraDetalle = new comOrdenCompraDetalle
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdOrdenCompra = int.Parse(dr["idOrdenCompra"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        IdArticulo = int.Parse(dr["idArticulo"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        PrecioUnitario = double.Parse(dr["precioUnitario"].ToString()),
                        MultiplicadorDePrecio = decimal.Parse(dr["MultiplicadorDePrecio"].ToString()),
                        CantidadRecibida = decimal.Parse(dr["cantidadRecibida"].ToString())
                    };
                    _ordenesCompraDetalle.Add(_OrdenCompraDetalle);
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