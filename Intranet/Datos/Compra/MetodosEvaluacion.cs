using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(comEvaluacion pEvaluacion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comEvaluacion (idAspecto, calificacion, idOrdenCompra, numeroItem, idGrupoProveedor, idProveedor, pesoEspecifico, anoDeEvaluacion, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pEvaluacion.IdAspecto + ", " +
                                                               "" + pEvaluacion.Calificacion + ", " +
                                                               "" + (pEvaluacion.IdOrdenCompra.HasValue ? pEvaluacion.IdOrdenCompra.Value.ToString() : "null") + ", " +
                                                               "" + pEvaluacion.NumeroItem + ", " +
                                                               "" + (pEvaluacion.IdGrupoProveedor.HasValue ? pEvaluacion.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                               "" + (pEvaluacion.IdProveedor.HasValue ? pEvaluacion.IdProveedor.Value.ToString() : "null") + ", " +
                                                               "" + pEvaluacion.PesoEspecifico.ToString().Replace(',', '.') + ", " +
                                                               "" + pEvaluacion.AnoDeEvaluacion.ToString() + ", " +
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEvaluacion.IdAspecto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comEvaluacion pEvaluacion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comEvaluacion " +
                                                       "set idAspecto = " + pEvaluacion.IdAspecto + ", " +
                                                           "calificacion = " + pEvaluacion.Calificacion + ", " +
                                                           "idOrdenCompra = " + (pEvaluacion.IdOrdenCompra.HasValue ? pEvaluacion.IdOrdenCompra.Value.ToString() : "null") + ", " +
                                                           "numeroItem = " + pEvaluacion.NumeroItem + ", " +
                                                           "IdGrupoProveedor = " + (pEvaluacion.IdGrupoProveedor.HasValue ? pEvaluacion.IdGrupoProveedor.Value.ToString() : "null") + ", " +
                                                           "IdProveedor = " + (pEvaluacion.IdProveedor.HasValue ? pEvaluacion.IdProveedor.Value.ToString() : "null") + ", " +
                                                           "pesoEspecifico = " + pEvaluacion.PesoEspecifico.ToString().Replace(',', '.') + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "AnoDeEvaluacion = " + pEvaluacion.AnoDeEvaluacion.ToString() + ", " +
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comEvaluacion " +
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

        public static bool BorrarPorIdOrdenCompraNumeroItem(int pIdOrdenCompra, int pNumeroItem, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from comEvaluacion " +
                                                       "where idOrdenCompra = " + pIdOrdenCompra + " and " +
                                                             "numeroItem = " + pNumeroItem + "", pConexion.ConexionZupla);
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comEvaluacion " +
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

        public static comEvaluacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);

                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _evaluacion;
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

        public static List<comEvaluacion> BuscarPorIdOrdenCompra(int pIdOrdenCompra, Conexion pConexion)
        {
            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion " +
                                                       "where idOrdencompra = " + pIdOrdenCompra, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comEvaluacion> BuscarPorIdOrdenCompraNumeroItem(int pIdOrdenCompra, int pNumeroOrden, Conexion pConexion)
        {
            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion " +
                                                       "where idOrdencompra = " + pIdOrdenCompra + " and " +
                                                             "numeroItem = " + pNumeroOrden + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comEvaluacion> BuscarPorIdsOrdenCompra(List<int> pIdsOrdenCompra, Conexion pConexion)
        {
            if (pIdsOrdenCompra.Count == 0)
                return new List<comEvaluacion>();

            string _ids = "";
            foreach (int _id in pIdsOrdenCompra)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion " +
                "where idOrdenCompra in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comEvaluacion> BuscarPorRangoDeFecha(DateTime pFechaDesde, DateTime pFechaHasta, Conexion pConexion)
        {
            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion " +
                                                       "where fechaCreacion between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and " +
                                                             "'" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comEvaluacion> BuscarPorAno(int pAno, Conexion pConexion)
        {
            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion " +
                                                       "where anoDeEvaluacion = " + pAno, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comEvaluacion> ObtenerTodos(Conexion pConexion)
        {
            List<comEvaluacion> _evaluaciones = new List<comEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comEvaluacion _evaluacion;
                    MapearCampos(dr, out _evaluacion);
                    _evaluaciones.Add(_evaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out comEvaluacion pEvaluacion)
        {
            pEvaluacion = new comEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdAspecto = int.Parse(pDr["idAspecto"].ToString()),
                Calificacion = int.Parse(pDr["calificacion"].ToString()),
                IdOrdenCompra = pDr["idOrdenCompra"].ToString() != "" ? int.Parse(pDr["idOrdenCompra"].ToString()) : (int?)null,
                NumeroItem = int.Parse(pDr["numeroItem"].ToString()),
                IdGrupoProveedor = pDr["idGrupoProveedor"].ToString() != "" ? int.Parse(pDr["idGrupoProveedor"].ToString()) : (int?)null,
                IdProveedor = pDr["idProveedor"].ToString() != "" ? int.Parse(pDr["idProveedor"].ToString()) : (int?)null,
                PesoEspecifico = decimal.Parse(pDr["PesoEspecifico"].ToString()),
                AnoDeEvaluacion = int.Parse(pDr["AnoDeEvaluacion"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out comEvaluacion pEvaluacion)
        {
            pEvaluacion = new comEvaluacion
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdAspecto = int.Parse(pDr["idAspecto"].ToString()),
                Calificacion = int.Parse(pDr["calificacion"].ToString()),
                IdOrdenCompra = pDr["idOrdenCompra"].ToString() != "" ? int.Parse(pDr["idOrdenCompra"].ToString()) : (int?)null,
                NumeroItem = int.Parse(pDr["numeroItem"].ToString()),
                IdGrupoProveedor = pDr["idGrupoProveedor"].ToString() != "" ? int.Parse(pDr["idGrupoProveedor"].ToString()) : (int?)null,
                IdProveedor = pDr["idProveedor"].ToString() != "" ? int.Parse(pDr["idProveedor"].ToString()) : (int?)null,
                PesoEspecifico = decimal.Parse(pDr["PesoEspecifico"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                AnoDeEvaluacion = int.Parse(pDr["AnoDeEvaluacion"].ToString()),
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}