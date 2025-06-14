using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Ventas
{
    public partial class MetodosEvaluacionClienteTransportista
    {
        #region Métodos públicos
        public static bool Insertar(venEvaluacionClienteTransportista pEvaluacionClienteTransportista, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into venEvaluacionClienteTransportista " +
                                                                    "(guia, factura, idAspecto, descripcion, calificacion, fechaCreacion, usuario) " +
                                                       "values ('" + pEvaluacionClienteTransportista.Guia + "', " +
                                                               "'" + pEvaluacionClienteTransportista.Factura + "', " +
                                                                "" + pEvaluacionClienteTransportista.IdAspecto + ", " +
                                                                "'" + pEvaluacionClienteTransportista.Descripcion + "', " +
                                                                "" + pEvaluacionClienteTransportista.Calificacion + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pEvaluacionClienteTransportista.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEvaluacionClienteTransportista.Guia, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(venEvaluacionClienteTransportista pEvaluacionClienteTransportista, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update venEvaluacionClienteTransportista " +
                "set Guia = '" + pEvaluacionClienteTransportista.Guia + "', " +
                    "IdAspecto = " + pEvaluacionClienteTransportista.IdAspecto + ", " +
                    "Descripcion = '" + pEvaluacionClienteTransportista.Descripcion + "', " +
                    "Calificacion = " + pEvaluacionClienteTransportista.Calificacion + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "Usuario = '" + pEvaluacionClienteTransportista.Usuario + "' " +
                "where id = " + pEvaluacionClienteTransportista.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEvaluacionClienteTransportista.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from venEvaluacionClienteTransportista " +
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
            MySqlCommand comBuscar = new MySqlCommand("select * from venEvaluacionClienteTransportista " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    venEvaluacionClienteTransportista _EvaluacionClienteTransportista = new venEvaluacionClienteTransportista();
                    MapearCampos(dr, out _EvaluacionClienteTransportista);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _EvaluacionClienteTransportista;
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

        public static List<venEvaluacionClienteTransportista> BuscarPorNumeroDeGuia(string pNumeroDeGuia, Conexion pConexion)
        {
            List<venEvaluacionClienteTransportista> _EvaluacionClienteTransportistaes = new List<venEvaluacionClienteTransportista>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venEvaluacionClienteTransportista " +
                                                       "where guia = '" + pNumeroDeGuia + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venEvaluacionClienteTransportista _EvaluacionClienteTransportista = new venEvaluacionClienteTransportista();
                    MapearCampos(dr, out _EvaluacionClienteTransportista);
                    _EvaluacionClienteTransportistaes.Add(_EvaluacionClienteTransportista);
                }
                return _EvaluacionClienteTransportistaes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venEvaluacionClienteTransportista> ObtenerTodos(Conexion pConexion)
        {
            List<venEvaluacionClienteTransportista> _EvaluacionClienteTransportistaes = new List<venEvaluacionClienteTransportista>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from venEvaluacionClienteTransportista", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venEvaluacionClienteTransportista _EvaluacionClienteTransportista = new venEvaluacionClienteTransportista();
                    MapearCampos(dr, out _EvaluacionClienteTransportista);
                    _EvaluacionClienteTransportistaes.Add(_EvaluacionClienteTransportista);
                }
                return _EvaluacionClienteTransportistaes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out venEvaluacionClienteTransportista pEvaluacionClienteTransportista)
        {
            pEvaluacionClienteTransportista = new venEvaluacionClienteTransportista
            {
                Id = int.Parse(pDr["id"].ToString()),
                Guia = pDr["guia"].ToString(),
                Factura = pDr["Factura"].ToString(),
                IdAspecto = int.Parse(pDr["idAspecto"].ToString()),
                Descripcion = pDr["Descripcion"].ToString(),
                Calificacion = int.Parse(pDr["Calificacion"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out venEvaluacionClienteTransportista pEvaluacionClienteTransportista)
        {
            pEvaluacionClienteTransportista = new venEvaluacionClienteTransportista
            {
                Id = int.Parse(pDr["id"].ToString()),
                Guia = pDr["guia"].ToString(),
                Factura = pDr["Factura"].ToString(),
                IdAspecto = int.Parse(pDr["idAspecto"].ToString()),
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