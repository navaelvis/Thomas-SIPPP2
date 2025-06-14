using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTeorico
    {
        #region Métodos públicos
        public static bool Insertar(invTeorico pTeorico, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTeorico (idProductoTeorico, codigoDeUbicacionTeorico, " +
                                                                                  "cantidadTeorico, NumeroDeLoteTeorico, " +
                                                                                  "idProductoFisico, " +
                                                                                  "cantidadFisico, NumeroDeLoteFisico, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pTeorico.IdProductoTeorico+ ", " +
                                                               "'" + pTeorico.CodigoDeUbicacionTeorico + "', " +
                                                               "" + pTeorico.CantidadTeorico + ", " +
                                                               "'" + pTeorico.NumeroDeLoteTeorico + "', " +
                                                               "" + (pTeorico.IdProductoFisico.HasValue ? pTeorico.IdProductoFisico.Value.ToString() : "null") + ", " +
                                                               "" + pTeorico.CantidadFisico + ", " +
                                                               "'" + pTeorico.NumeroDeLoteFisico + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTeorico.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;

            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTeorico.CodigoDeUbicacionTeorico, ex.Message));
            }
            return false;
        }

        public static bool Actualizar(invTeorico pTeorico, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTeorico " +
                                                       "set idProductoTeorico = " + pTeorico.IdProductoTeorico + ", " +
                                                               "codigoDeUbicacionTeorico = '" + pTeorico.CodigoDeUbicacionTeorico + "', " +
                                                               "cantidadTeorico = " + pTeorico.CantidadTeorico + ", " +
                                                               "NumeroDeLoteTeorico = '" + pTeorico.NumeroDeLoteTeorico + "', " +
                                                               "idProductoFisico = " + (pTeorico.IdProductoFisico.HasValue ? pTeorico.IdProductoFisico.Value.ToString() : "null") + ", " +
                                                               "cantidadFisico = " + pTeorico.CantidadFisico + ", " +
                                                               "NumeroDeLoteFisico = '" + pTeorico.NumeroDeLoteFisico + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTeorico.Usuario + "' " +
                                                       "where id = " + pTeorico.Id, pConexion.ConexionZupla);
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
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTeorico.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invTeorico " +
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
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool BorrarTodosLosRegistros(Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invTeorico " +
                                                       "where id > 0", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
            }
        }

        public static invTeorico Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTeorico " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTeorico _Teorico = new invTeorico
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProductoTeorico = int.Parse(dr["IdProductoTeorico"].ToString()),
                        CodigoDeUbicacionTeorico = dr["CodigoDeUbicacionTeorico"].ToString(),
                        CantidadTeorico = int.Parse(dr["CantidadTeorico"].ToString()),
                        NumeroDeLoteTeorico = dr["NumeroDeLoteTeorico"].ToString(),
                        IdProductoFisico = dr["IdProductoFisico"].ToString() != "" ? int.Parse(dr["IdProductoFisico"].ToString()) : (int?)null,
                        CantidadFisico = int.Parse(dr["CantidadFisico"].ToString()),
                        NumeroDeLoteFisico = dr["NumeroDeLoteFisico"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Teorico;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<invTeorico> ObtenerTodos(Conexion pConexion)
        {
            List<invTeorico> _ajustes = new List<invTeorico>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTeorico", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTeorico _Teorico = new invTeorico
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProductoTeorico = int.Parse(dr["IdProductoTeorico"].ToString()),
                        CodigoDeUbicacionTeorico = dr["CodigoDeUbicacionTeorico"].ToString(),
                        CantidadTeorico = int.Parse(dr["CantidadTeorico"].ToString()),
                        NumeroDeLoteTeorico = dr["NumeroDeLoteTeorico"].ToString(),
                        IdProductoFisico = dr["IdProductoFisico"].ToString() != "" ? int.Parse(dr["IdProductoFisico"].ToString()) : (int?)null,
                        CantidadFisico = int.Parse(dr["CantidadFisico"].ToString()),
                        NumeroDeLoteFisico = dr["NumeroDeLoteFisico"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_Teorico);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}