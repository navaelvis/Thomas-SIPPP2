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
    public partial class MetodosProductoEspecificacion
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProductoEspecificacion pProductoEspecificacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProductoEspecificacion (idProducto, fechaVigencia, pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja`, `cajas/kgBobina`, AprovechamientoDeBobina, diferenciaPorcentual) " + 
                                                       "values (" + pProductoEspecificacion.IdProducto + ", " +
                                                                "'" + pProductoEspecificacion.FechaVigencia.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pProductoEspecificacion.PesoRef == null ? "null" : pProductoEspecificacion.PesoRef.ToString().Replace(',', '.')) + ", " +
                                                                "" + (pProductoEspecificacion.KgCaja == null ? "null" : pProductoEspecificacion.KgCaja.ToString().Replace(',', '.')) + ", " +
                                                                "" + (pProductoEspecificacion.GrEstuche == null ? "null" : pProductoEspecificacion.GrEstuche.ToString().Replace(',', '.')) + ", " +
                                                                "" + (pProductoEspecificacion.KgCajaBolsa == null ? "null" : pProductoEspecificacion.KgCajaBolsa.ToString().Replace(',', '.')) + ", " +
                                                                "" + (pProductoEspecificacion.ProductoEstuche == null ? "null" : pProductoEspecificacion.ProductoEstuche.ToString().Replace(',', '.')) + ", " +
                                                                "" + (pProductoEspecificacion.EstucheCaja == null ? "null" : pProductoEspecificacion.EstucheCaja.ToString()) + ", " +
                                                                "" + (pProductoEspecificacion.CajasKgBobina == null ? "null" : pProductoEspecificacion.CajasKgBobina.ToString()) + ", " +
                                                                "" + (pProductoEspecificacion.AprovechamientoDeBobina == null ? "null" : pProductoEspecificacion.AprovechamientoDeBobina.ToString()) + ", " +
                                                                "" + pProductoEspecificacion.DiferenciaPorcentual.ToString().Replace(',', '.') + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProductoEspecificacion.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProductoEspecificacion pProductoEspecificacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProductoEspecificacion " +
                                                       "set pesoReferencial = " + (pProductoEspecificacion.PesoRef == null ? "null" : pProductoEspecificacion.PesoRef.ToString().Replace(',', '.')) + ", " +
                                                           "`kg/caja` = " + (pProductoEspecificacion.KgCaja == null ? "null" : pProductoEspecificacion.KgCaja.ToString().Replace(',', '.')) + ", " +
                                                           "`gr/estuche` = " + (pProductoEspecificacion.GrEstuche == null ? "null" : pProductoEspecificacion.GrEstuche.ToString().Replace(',', '.')) + ", " +
                                                           "`kg/caja/bolsa` = " + (pProductoEspecificacion.KgCajaBolsa == null ? "null" : pProductoEspecificacion.KgCajaBolsa.ToString().Replace(',', '.')) + ", " +
                                                           "`producto/estuche` = " + (pProductoEspecificacion.ProductoEstuche == null ? "null" : pProductoEspecificacion.ProductoEstuche.ToString()) + ", " +
                                                           "`estuche/caja` = " + (pProductoEspecificacion.EstucheCaja == null ? "null" : pProductoEspecificacion.EstucheCaja.ToString()) + ", " +
                                                           "`cajas/kgbobina` = " + (pProductoEspecificacion.CajasKgBobina == null ? "null" : pProductoEspecificacion.CajasKgBobina.ToString().Replace(",", ".")) + ", " +
                                                           "AprovechamientoDeBobina = " + (pProductoEspecificacion.AprovechamientoDeBobina == null ? "null" : pProductoEspecificacion.AprovechamientoDeBobina.ToString()) + ", " +
                                                           "diferenciaPorcentual = " + pProductoEspecificacion.DiferenciaPorcentual.ToString().Replace(",", ".") + " " +
                                                       "where idProducto = " + pProductoEspecificacion.IdProducto + " and " +
                                                             "fechaVigencia = '" + pProductoEspecificacion.FechaVigencia.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProductoEspecificacion.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(proProductoEspecificacion pProductoEspecificaion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProductoEspecificacion " +
                                                       "where idProducto = " + pProductoEspecificaion.IdProducto + " and " +
                                                             "fechaVigencia = '" + pProductoEspecificaion.FechaVigencia.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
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

        public static List<proProductoEspecificacion> BuscarPorIdProducto(int pIdProducto, Conexion pConexion)
        {
            List<proProductoEspecificacion> _especificaciones = new List<proProductoEspecificacion>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProductoEspecificacion " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProductoEspecificacion _especicicacion = new proProductoEspecificacion
                    {
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaVigencia = DateTime.Parse(dr["fechaVigencia"].ToString()),
                        PesoRef = dr["pesoReferencial"].ToString() != "" ? Double.Parse(dr["pesoReferencial"].ToString()) : (double?)null,
                        KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null,
                        CajasKgBobina = dr["cajas/kgbobina"].ToString() != "" ? decimal.Parse(dr["cajas/kgbobina"].ToString()) : (decimal?)null,
                        AprovechamientoDeBobina = dr["AprovechamientoDeBobina"].ToString() != "" ? decimal.Parse(dr["AprovechamientoDeBobina"].ToString()) : (decimal?)null,
                        DiferenciaPorcentual = decimal.Parse(dr["diferenciaPorcentual"].ToString())
                    };
                    _especificaciones.Add(_especicicacion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _especificaciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProductoEspecificacion> ObtenerTodos(Conexion pConexion)
        {
            List<proProductoEspecificacion> _productos = new List<proProductoEspecificacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProductoEspecificacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProductoEspecificacion _producto = new proProductoEspecificacion
                    {
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaVigencia = DateTime.Parse(dr["fechaVigencia"].ToString()),
                        PesoRef = dr["pesoReferencial"].ToString() != "" ? Double.Parse(dr["pesoReferencial"].ToString()) : (double?)null,
                        KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null,
                        CajasKgBobina = dr["cajas/kgbobina"].ToString() != "" ? decimal.Parse(dr["cajas/kgbobina"].ToString()) : (decimal?)null,
                        AprovechamientoDeBobina = dr["AprovechamientoDeBobina"].ToString() != "" ? decimal.Parse(dr["AprovechamientoDeBobina"].ToString()) : (decimal?)null,
                        DiferenciaPorcentual = decimal.Parse(dr["diferenciaPorcentual"].ToString())
                    };
                    _productos.Add(_producto);
                }
                return _productos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProductoEspecificacion> ObtenerTodos()
        {
            List<proProductoEspecificacion> _productos = new List<proProductoEspecificacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProductoEspecificacion", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProductoEspecificacion _producto = new proProductoEspecificacion
                    {
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        FechaVigencia = DateTime.Parse(dr["fechaVigencia"].ToString()),
                        PesoRef = dr["pesoReferencial"].ToString() != "" ? Double.Parse(dr["pesoReferencial"].ToString()) : (double?)null,
                        KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null,
                        CajasKgBobina = dr["cajas/kgbobina"].ToString() != "" ? decimal.Parse(dr["cajas/kgbobina"].ToString()) : (decimal?)null,
                        AprovechamientoDeBobina = dr["AprovechamientoDeBobina"].ToString() != "" ? decimal.Parse(dr["AprovechamientoDeBobina"].ToString()) : (decimal?)null,
                        DiferenciaPorcentual = decimal.Parse(dr["diferenciaPorcentual"].ToString())
                    };
                    _productos.Add(_producto);
                }
                return _productos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}