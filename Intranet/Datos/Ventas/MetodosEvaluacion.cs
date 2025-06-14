using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    public partial class MetodosEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(venEvaluacionClienteTransportista pEvaluacion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venEvaluacion (guia, fechaDeGuia, chofer, factura, idAspecto, descripcion, calificacion, fechaCreacion, usuario) " +
                                                       "values ('" + pEvaluacion.Guia + "', " +
                                                                "'" + pEvaluacion.FechaDeGuia.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pEvaluacion.Chofer + "', " +
                                                                "'" + pEvaluacion.Factura + "', " +
                                                                "" + pEvaluacion.IdAspecto + ", " +
                                                                "'" + pEvaluacion.Descripcion + "', " +
                                                                "" + pEvaluacion.Calificacion + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pEvaluacion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEvaluacion.Guia, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(venEvaluacionClienteTransportista pEvaluacion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update venEvaluacion " +
                "set guia = '" + pEvaluacion.Guia + "', " +
                    "FechaDeGuia = '" + pEvaluacion.FechaDeGuia.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "Chofer = '" + pEvaluacion.Chofer + "', " +
                    "Factura = '" + pEvaluacion.Factura + "', " +
                    "IdAspecto = " + pEvaluacion.IdAspecto + ", " +
                    "Descripcion = '" + pEvaluacion.Descripcion + "', " +
                    "Calificacion = " + pEvaluacion.Calificacion + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pEvaluacion.Usuario + "' " +
                "where id = " + pEvaluacion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from venEvaluacion " +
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

        public static venEvaluacionClienteTransportista Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from venEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venEvaluacionClienteTransportista _aspecto = new venEvaluacionClienteTransportista();
                    MapearCampos(dr, out _aspecto);
                    //{
                    //    Id = int.Parse(dr["id"].ToString()),
                    //    Descripcion = dr["Descripcion"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _aspecto;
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

        public static List<venEvaluacionClienteTransportista> ObtenerTodos(Conexion pConexion)
        {
            List<venEvaluacionClienteTransportista> _aspectoes = new List<venEvaluacionClienteTransportista>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venEvaluacionClienteTransportista _aspecto = new venEvaluacionClienteTransportista();
                    MapearCampos(dr, out _aspecto);
                    _aspectoes.Add(_aspecto);
                }
                return _aspectoes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out venEvaluacionClienteTransportista pEvaluacion)
        {
            pEvaluacion = new venEvaluacionClienteTransportista
            {
                Id = int.Parse(pDr["id"].ToString()),
                Guia = pDr["Guia"].ToString(),
                FechaDeGuia = DateTime.Parse(pDr["FechaDeGuia"].ToString()),
                Chofer = pDr["Chofer"].ToString(),
                Factura = pDr["Factura"].ToString(),
                IdAspecto = int.Parse(pDr["IdAspecto"].ToString()),
                Descripcion = pDr["Descripcion"].ToString(),
                Calificacion = int.Parse(pDr["Calificacion"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out venEvaluacionClienteTransportista pEvaluacion)
        {
            pEvaluacion = new venEvaluacionClienteTransportista
            {
                Id = int.Parse(pDr["id"].ToString()),
                Guia = pDr["Guia"].ToString(),
                FechaDeGuia = DateTime.Parse(pDr["FechaDeGuia"].ToString()),
                Chofer = pDr["Chofer"].ToString(),
                Factura = pDr["Factura"].ToString(),
                IdAspecto = int.Parse(pDr["IdAspecto"].ToString()),
                Descripcion = pDr["Descripcion"].ToString(),
                Calificacion = int.Parse(pDr["Calificacion"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}