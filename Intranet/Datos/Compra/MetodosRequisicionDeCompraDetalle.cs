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
    public partial class MetodosRequisicionDeCompraDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comRequisicionDeCompraDetalle pRequisicion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comRequisicionDeCompraDetalle (idRequisicion, referencia, descripcion, cantidad, requiereVerificacion, requiereCertificado) " +
                                                       "values (" + pRequisicion.IdRequisicion + ", " +
                                                               "'" + pRequisicion.Referencia + "', " +
                                                               "'" + pRequisicion.Descripcion + "', " +
                                                               "" + pRequisicion.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "" + (pRequisicion.RequiereVerificacion ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.RequiereCertificado ? "1" : "0") + ")", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicion.Descripcion, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Insertar(comRequisicionDeCompraDetalle pRequisicion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comRequisicionDeCompraDetalle (idRequisicion, referencia, descripcion, cantidad, requiereVerificacion, requiereCertificado) " +
                                                       "values (" + pRequisicion.IdRequisicion + ", " +
                                                               "'" + pRequisicion.Referencia + "', " +
                                                               "'" + pRequisicion.Descripcion + "', " +
                                                               "" + pRequisicion.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "" + (pRequisicion.RequiereVerificacion ? "1" : "0") + ", " +
                                                               "" + (pRequisicion.RequiereCertificado ? "1" : "0") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicion.Descripcion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comRequisicionDeCompraDetalle pRequisicion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comRequisicionDeCompraDetalle " +
                                                       "set IdRequisicion = " + pRequisicion.IdRequisicion + ", " +
                                                               "Referencia = '" + pRequisicion.Referencia + "', " +
                                                               "Descripcion = '" + pRequisicion.Descripcion + "', " +
                                                               "Cantidad = " + pRequisicion.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "RequiereVerificacion = " + (pRequisicion.RequiereVerificacion ? "1" : "0") + ", " +
                                                               "RequiereCertificado = " + (pRequisicion.RequiereCertificado ? "1" : "0") + " " +
                                                       "where id = " + pRequisicion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicion.Cantidad, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comRequisicionDeCompraDetalle " +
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

        public static bool BorrarPorIdRequisicionDeCompra(int pIdRequisicionDeCompra, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comRequisicionDeCompraDetalle " +
                                                       "where IdRequisicion = " + pIdRequisicionDeCompra, pConexion.ConexionZupla);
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

        public static bool BorrarPorIdRequisicionDeCompra(int pIdRequisicionDeCompra)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comRequisicionDeCompraDetalle " +
                                                       "where IdRequisicion = " + pIdRequisicionDeCompra, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                _conexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
            }
            return false;
        }

        public static comRequisicionDeCompraDetalle Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comRequisicionDeCompraDetalle " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRequisicionDeCompraDetalle _Requisicion = new comRequisicionDeCompraDetalle
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdRequisicion = Int32.Parse(dr["IdRequisicion"].ToString()),
                        Referencia = dr["Referencia"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        RequiereVerificacion = dr["RequiereVerificacion"].ToString() == "True" ? true : false,
                        RequiereCertificado = dr["RequiereCertificado"].ToString() == "True" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static comRequisicionDeCompraDetalle BuscarPorCodigo(string pCodigoRequisicion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comRequisicionDeCompraDetalle " +
                                                       "where codigoRequisicion = '" + pCodigoRequisicion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comRequisicionDeCompraDetalle _Requisicion = new comRequisicionDeCompraDetalle
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdRequisicion = Int32.Parse(dr["IdRequisicion"].ToString()),
                        Referencia = dr["Referencia"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        RequiereVerificacion = dr["RequiereVerificacion"].ToString() == "True" ? true : false,
                        RequiereCertificado = dr["RequiereCertificado"].ToString() == "True" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static List<comRequisicionDeCompraDetalle> BuscarPorIdRequisicionDeCompra(int pIdRequisicion, Conexion pConexion)
        {
            List<comRequisicionDeCompraDetalle> _TiposProveedor = new List<comRequisicionDeCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompraDetalle " +
                                                       "where idRequisicion = " + pIdRequisicion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompraDetalle _Requisicion = new comRequisicionDeCompraDetalle
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdRequisicion = Int32.Parse(dr["IdRequisicion"].ToString()),
                        Referencia = dr["Referencia"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        RequiereVerificacion = dr["RequiereVerificacion"].ToString() == "True" ? true : false,
                        RequiereCertificado = dr["RequiereCertificado"].ToString() == "True" ? true : false
                    };
                    _TiposProveedor.Add(_Requisicion);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comRequisicionDeCompraDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<comRequisicionDeCompraDetalle> _TiposProveedor = new List<comRequisicionDeCompraDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comRequisicionDeCompraDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comRequisicionDeCompraDetalle _Requisicion = new comRequisicionDeCompraDetalle
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdRequisicion = Int32.Parse(dr["IdRequisicion"].ToString()),
                        Referencia = dr["Referencia"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        RequiereVerificacion = dr["RequiereVerificacion"].ToString() == "True" ? true : false,
                        RequiereCertificado = dr["RequiereCertificado"].ToString() == "True" ? true : false
                    };
                    _TiposProveedor.Add(_Requisicion);
                }
                return _TiposProveedor;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}