using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Produccion
{
    public partial class MetodosProducto
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProducto pProducto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProducto (codigoProducto, descripcion, idCategoria, idGrupoMateriaPrima, codigoVentor, codigoSAP, " +
            //pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja`, 
                                                                                "fechaCreacion) " + 
                                                       "values ('" + pProducto.CodigoProducto + "', " +
                                                                "'" + pProducto.Descripcion + "', " +
                                                                "" + (pProducto.IdCategoria == null ? "null" : pProducto.IdCategoria.ToString()) + ", " +
                                                                "" + (pProducto.IdGrupoMateriaPrima == null ? "null" : pProducto.IdGrupoMateriaPrima.ToString()) + ", " +
                                                                "" + (pProducto.CodigoVentor == null ? "null" : "'" + pProducto.CodigoVentor + "'") + ", " +
                                                                "" + (pProducto.CodigoSAP == null ? "null" : "'" + pProducto.CodigoSAP + "'") + ", " +
                                                                //"" + (pProducto.PesoRef == null ? "null" : pProducto.PesoRef.ToString().Replace(',', '.')) + ", " +
                                                                //"" + (pProducto.KgCaja == null ? "null" : pProducto.KgCaja.ToString().Replace(',', '.')) + ", " +
                                                                //"" + (pProducto.GrEstuche == null ? "null" : pProducto.GrEstuche.ToString().Replace(',', '.')) + ", " +
                                                                //"" + (pProducto.KgCajaBolsa == null ? "null" : pProducto.KgCajaBolsa.ToString().Replace(',', '.')) + ", " + 
                                                                //"" + (pProducto.ProductoEstuche == null ? "null" : pProducto.ProductoEstuche.ToString()) + ", " +
                                                                //"" + (pProducto.EstucheCaja == null ? "null" : pProducto.EstucheCaja.ToString()) + ", " +
                                                                "" + (pProducto.FechaCreacion.HasValue ? "'" + pProducto.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProducto.CodigoProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProducto pProducto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProducto " +
                                                       "set codigoProducto = '" + pProducto.CodigoProducto + "', " +
                                                           "descripcion = '" + pProducto.Descripcion + "', " +
                                                           "idCategoria = " + (pProducto.IdCategoria == null ? "null" : pProducto.IdCategoria.ToString()) + ", " +
                                                           "idGrupoMateriaPrima = " + (pProducto.IdGrupoMateriaPrima == null ? "null" : pProducto.IdGrupoMateriaPrima.ToString()) + ", " +
                                                           "codigoVentor = " + (pProducto.CodigoVentor == null ? "null" : "'" + pProducto.CodigoVentor + "'") + ", " +
                                                           "codigoSAP = " + (pProducto.CodigoSAP == null ? "null" : "'" + pProducto.CodigoSAP + "'") + " " +
                                                       //"pesoReferencial = " + (pProducto.PesoRef == null ? "null" : pProducto.PesoRef.ToString().Replace(',', '.')) + ", " +
                                                       //"`kg/caja` = " + (pProducto.KgCaja == null ? "null" : pProducto.KgCaja.ToString().Replace(',', '.')) + ", " +
                                                       //"`gr/estuche` = " + (pProducto.GrEstuche == null ? "null" : pProducto.GrEstuche.ToString().Replace(',', '.')) + ", " +
                                                       //"`kg/caja/bolsa` = " + (pProducto.KgCajaBolsa == null ? "null" : pProducto.KgCajaBolsa.ToString().Replace(',', '.')) + ", " +
                                                       //"`producto/estuche` = " + (pProducto.ProductoEstuche == null ? "null" : pProducto.ProductoEstuche.ToString()) + ", " +
                                                       //"`estuche/caja` = " + (pProducto.EstucheCaja == null ? "null" : pProducto.EstucheCaja.ToString()) + " " +
                                                       "where id = " + pProducto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProducto.CodigoProducto, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProducto " +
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

        public static proProducto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoProducto, descripcion, idCategoria, codigoVentor, idGrupoMateriaPrima, codigoSAP " +
                //pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja`
                                                      "from proProducto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProducto _producto = new proProducto
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoProducto = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdCategoria = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        IdGrupoMateriaPrima = dr["IdGrupoMateriaPrima"].ToString() != "" ? Int32.Parse(dr["IdGrupoMateriaPrima"].ToString()) : (int?)null,
                        CodigoVentor = dr[4].ToString(),
                        CodigoSAP = dr["codigoSAP"].ToString(),
                        //PesoRef = dr[5].ToString() != "" ? Double.Parse(dr[5].ToString()) : (double?)null,
                        //KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        //GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        //KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        //ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        //EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _producto;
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

        public static proProducto BuscarPorCodigo(string pCodigoProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoProducto, descripcion, idCategoria, codigoVentor, idGrupoMateriaPrima, codigoSAP " +
            //pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja` 
                                                      "from proProducto " +
                                                       "where codigoProducto = '" + pCodigoProducto + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProducto _producto = new proProducto
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoProducto = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdCategoria = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        IdGrupoMateriaPrima = dr["IdGrupoMateriaPrima"].ToString() != "" ? Int32.Parse(dr["IdGrupoMateriaPrima"].ToString()) : (int?)null,
                        CodigoVentor = dr[4].ToString(),
                        CodigoSAP = dr["codigoSAP"].ToString(),
                        //PesoRef = dr[5].ToString() != "" ? Double.Parse(dr[5].ToString()) : (double?)null,
                        //KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        //GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        //KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        //ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        //EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _producto;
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

        public static List<proProducto> ObtenerTodos(Conexion pConexion)
        {
            List<proProducto> _productos = new List<proProducto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoProducto, descripcion, idCategoria, codigoVentor, idGrupoMateriaPrima, codigoSAP " +
                //pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja` 
                                                       "from proProducto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProducto _producto = new proProducto
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoProducto = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdCategoria = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        IdGrupoMateriaPrima = dr["IdGrupoMateriaPrima"].ToString() != "" ? Int32.Parse(dr["IdGrupoMateriaPrima"].ToString()) : (int?)null,
                        CodigoVentor = dr[4].ToString(),
                        CodigoSAP = dr["codigoSAP"].ToString(),
                        //PesoRef = dr[5].ToString() != "" ? Double.Parse(dr[5].ToString()) : (double?)null,
                        //KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        //GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        //KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        //ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        //EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null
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

        public static List<proProducto> ObtenerTodos()
        {
            List<proProducto> _productos = new List<proProducto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoProducto, descripcion, idCategoria, codigoVentor, idGrupoMateriaPrima, codigoSAP " +
                                                       //pesoReferencial, `kg/caja`, `gr/estuche`, `kg/caja/bolsa`, `producto/estuche`, `estuche/caja` 
                                                       "from proProducto", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProducto _producto = new proProducto
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoProducto = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        IdCategoria = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        IdGrupoMateriaPrima = dr["IdGrupoMateriaPrima"].ToString() != "" ? Int32.Parse(dr["IdGrupoMateriaPrima"].ToString()) : (int?)null,
                        CodigoVentor = dr[4].ToString(),
                        CodigoSAP = dr["codigoSAP"].ToString(),
                        //PesoRef = dr[5].ToString() != "" ? Double.Parse(dr[5].ToString()) : (double?)null,
                        //KgCaja = dr["kg/caja"].ToString() != "" ? Double.Parse(dr["kg/caja"].ToString()) : (double?)null,
                        //GrEstuche = dr["gr/estuche"].ToString() != "" ? Double.Parse(dr["gr/estuche"].ToString()) : (double?)null,
                        //KgCajaBolsa = dr["kg/caja/bolsa"].ToString() != "" ? Double.Parse(dr["kg/caja/bolsa"].ToString()) : (double?)null,
                        //ProductoEstuche = dr["producto/estuche"].ToString() != "" ? Int32.Parse(dr["producto/estuche"].ToString()) : (int?)null,
                        //EstucheCaja = dr["estuche/caja"].ToString() != "" ? Int32.Parse(dr["estuche/caja"].ToString()) : (int?)null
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