using Dominio.General;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.General
{
    public partial class MetodosImpuesto
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(genImpuesto pImpuesto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into genImpuesto (valor, vigencia, compras, ventas, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values (" + pImpuesto.Valor.ToString().Replace(',', '.') + ", " +
                                                               "'" + pImpuesto.Vigencia.ToString("yyyy-MM-dd") + "', " +
                                                               "" + (pImpuesto.Compras ? 1 : 0) + ", " +
                                                               "" + (pImpuesto.Ventas ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pImpuesto.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pImpuesto.Valor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(genImpuesto pImpuesto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update genImpuesto " +
                                                       "set valor = " + pImpuesto.Valor.ToString().Replace(',', '.') + ", " +
                                                           "vigencia = '" + pImpuesto.Vigencia.ToString("yyyy-MM-dd") + "', " +
                                                           "compras = " + (pImpuesto.Compras ? 1 : 0) + ", " +
                                                           "ventas = " + (pImpuesto.Ventas ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pImpuesto.Usuario + "' " +
                                                       "where id = " + pImpuesto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pImpuesto.Valor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from genImpuesto " +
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

        public static genImpuesto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from genImpuesto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    genImpuesto _Impuesto = new genImpuesto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Valor = decimal.Parse(dr["valor"].ToString()),
                        Vigencia = DateTime.Parse(dr["vigencia"].ToString()),
                        Compras = dr["compras"].ToString() == "True" ? true : false,
                        Ventas = dr["ventas"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Impuesto;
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

        public static List<genImpuesto> ObtenerTodos(Conexion pConexion)
        {
            List<genImpuesto> _comunicaciones = new List<genImpuesto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from genImpuesto", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    genImpuesto _Impuesto = new genImpuesto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Valor = decimal.Parse(dr["valor"].ToString()),
                        Vigencia = DateTime.Parse(dr["vigencia"].ToString()),
                        Compras = dr["compras"].ToString() == "True" ? true : false,
                        Ventas = dr["ventas"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _comunicaciones.Add(_Impuesto);
                }
                return _comunicaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<genImpuesto> ObtenerTodos()
        {
            List<genImpuesto> _comunicaciones = new List<genImpuesto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from genImpuesto", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    genImpuesto _Impuesto = new genImpuesto
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Valor = decimal.Parse(dr["valor"].ToString()),
                        Vigencia = DateTime.Parse(dr["vigencia"].ToString()),
                        Compras = dr["compras"].ToString() == "True" ? true : false,
                        Ventas = dr["ventas"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _comunicaciones.Add(_Impuesto);
                }
                return _comunicaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}