using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosRequisicionMateriaPrimaDetalleTemporal
    {
        #region Métodos públicos
        public static bool Insertar(invRequisicionMateriaPrimaDetalleTemporal pRequisicionMateriaPrimaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invRequisicionMateriaPrimaDetalleTemporal (Fecha, IdTurno, idMaquina, IdSupervisor, IdOperador, CodigoDeMateriaPrima, NumeroDeEstibas, " +
                                                                                                              "Cubigbag, Sacos, Cantidad, NumeroDeLote, " +
                                                                                                              "fechaCreacion, usuario) " +
                                                       "values ('" + pRequisicionMateriaPrimaDetalle.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pRequisicionMateriaPrimaDetalle.IdTurno + ", " +
                                                               "" + pRequisicionMateriaPrimaDetalle.IdMaquina + ", " +
                                                               "" + (pRequisicionMateriaPrimaDetalle.IdSupervisor.HasValue ? pRequisicionMateriaPrimaDetalle.IdSupervisor.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pRequisicionMateriaPrimaDetalle.IdOperador.HasValue ? pRequisicionMateriaPrimaDetalle.IdOperador.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "'" + pRequisicionMateriaPrimaDetalle.CodigoDeMateriaPrima + "', " +
                                                               "" + (pRequisicionMateriaPrimaDetalle.NumeroDeEstibas.HasValue ? pRequisicionMateriaPrimaDetalle.NumeroDeEstibas.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pRequisicionMateriaPrimaDetalle.Cubigbag.HasValue ? pRequisicionMateriaPrimaDetalle.Cubigbag.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + (pRequisicionMateriaPrimaDetalle.Sacos.HasValue ? pRequisicionMateriaPrimaDetalle.Sacos.ToString().Replace(',', '.') : "null") + ", " +
                                                               "" + pRequisicionMateriaPrimaDetalle.Cantidad.ToString().Replace(',', '.') + ", " +
                                                               "'" + pRequisicionMateriaPrimaDetalle.NumeroDeLote + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRequisicionMateriaPrimaDetalle.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicionMateriaPrimaDetalle.Fecha, ex.Message));
            }
            return false;
        }

        public static bool Actualizar(invRequisicionMateriaPrimaDetalleTemporal pRequisicionMateriaPrimaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invRequisicionMateriaPrimaDetalleTemporal " +
                                                       "set Fecha = '" + pRequisicionMateriaPrimaDetalle.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "IdTurno = " + pRequisicionMateriaPrimaDetalle.IdTurno + ", " +
                                                           "IdMaquina = " + pRequisicionMateriaPrimaDetalle.IdMaquina + ", " +
                                                           "IdSupervisor = " + (pRequisicionMateriaPrimaDetalle.IdSupervisor.HasValue ? pRequisicionMateriaPrimaDetalle.IdSupervisor.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "IdOperador = " + (pRequisicionMateriaPrimaDetalle.IdOperador.HasValue ? pRequisicionMateriaPrimaDetalle.IdOperador.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "CodigoDeMateriaPrima = '" + pRequisicionMateriaPrimaDetalle.CodigoDeMateriaPrima + "', " +
                                                           "NumeroDeEstibas = " + (pRequisicionMateriaPrimaDetalle.NumeroDeEstibas.HasValue ? pRequisicionMateriaPrimaDetalle.NumeroDeEstibas.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Cubigbag = " + (pRequisicionMateriaPrimaDetalle.Cubigbag.HasValue ? pRequisicionMateriaPrimaDetalle.Cubigbag.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Sacos = " + (pRequisicionMateriaPrimaDetalle.Sacos.HasValue ? pRequisicionMateriaPrimaDetalle.Sacos.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Cantidad = " + pRequisicionMateriaPrimaDetalle.Cantidad.ToString().Replace(',', '.') + ", " +
                                                           "NumeroDeLote = '" + pRequisicionMateriaPrimaDetalle.NumeroDeLote + "', " +
                                                           "FechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "Usuario = '" + pRequisicionMateriaPrimaDetalle.Usuario + "' " +
                                                       "where id = " + pRequisicionMateriaPrimaDetalle.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicionMateriaPrimaDetalle.Fecha, ex.Message));
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionMateriaPrimaDetalleTemporal " +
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

        public static List<invRequisicionMateriaPrimaDetalleTemporal> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<invRequisicionMateriaPrimaDetalleTemporal> _requisicionDetalle = new List<invRequisicionMateriaPrimaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalleTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalleTemporal _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalleTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        CodigoDeMateriaPrima = dr["CodigoDeMateriaPrima"].ToString(),
                        NumeroDeEstibas = dr["NumeroDeEstibas"].ToString() != "" ? decimal.Parse(dr["NumeroDeEstibas"].ToString()) : (decimal?)null,
                        Cubigbag = dr["Cubigbag"].ToString() != "" ? decimal.Parse(dr["Cubigbag"].ToString()) : (decimal?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? decimal.Parse(dr["Sacos"].ToString()) : (decimal?)null,
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _requisicionDetalle.Add(_RequisicionMateriaPrimaDetalle);
                }
                return _requisicionDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionMateriaPrimaDetalleTemporal> BuscarPorFechaTurnoMaquina(DateTime pFecha, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<invRequisicionMateriaPrimaDetalleTemporal> _requisicionDetalle = new List<invRequisicionMateriaPrimaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalleTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalleTemporal _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalleTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        CodigoDeMateriaPrima = dr["CodigoDeMateriaPrima"].ToString(),
                        NumeroDeEstibas = dr["NumeroDeEstibas"].ToString() != "" ? decimal.Parse(dr["NumeroDeEstibas"].ToString()) : (decimal?)null,
                        Cubigbag = dr["Cubigbag"].ToString() != "" ? decimal.Parse(dr["Cubigbag"].ToString()) : (decimal?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? decimal.Parse(dr["Sacos"].ToString()) : (decimal?)null,
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _requisicionDetalle.Add(_RequisicionMateriaPrimaDetalle);
                }
                return _requisicionDetalle;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionMateriaPrimaDetalleTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<invRequisicionMateriaPrimaDetalleTemporal> _ajustes = new List<invRequisicionMateriaPrimaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalleTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalleTemporal _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalleTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdSupervisor = dr["IdSupervisor"].ToString() != "" ? int.Parse(dr["IdSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        CodigoDeMateriaPrima = dr["CodigoDeMateriaPrima"].ToString(),
                        NumeroDeEstibas = dr["NumeroDeEstibas"].ToString() != "" ? decimal.Parse(dr["NumeroDeEstibas"].ToString()) : (decimal?)null,
                        Cubigbag = dr["Cubigbag"].ToString() != "" ? decimal.Parse(dr["Cubigbag"].ToString()) : (decimal?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? decimal.Parse(dr["Sacos"].ToString()) : (decimal?)null,
                        Cantidad = decimal.Parse(dr["Cantidad"].ToString()),
                        NumeroDeLote = dr["NumeroDeLote"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ajustes.Add(_RequisicionMateriaPrimaDetalle);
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