using Datos;
using Dominio.ProduccionTemporal;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.ProduccionTemporal
{
    public partial class MetodosProduccionBobinaTemporal
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionBobinaTemporal pProduccionBobinaTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionBobinaTemporal (fecha, idTurno, idLaminadora, idOperador, idOperador2, idOperador3, idTipoMateriaPrima, " +
                                                                                                "estibasSacadas, sacosUtilizados, sacosColorante, molido, virgen, observacion, " +
                                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pProduccionBobinaTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pProduccionBobinaTemporal.IdTurno + ", " +
                                                                "" + pProduccionBobinaTemporal.IdLaminadora + ", " +
                                                                "" + pProduccionBobinaTemporal.IdOperador + ", " +
                                                                "" + (pProduccionBobinaTemporal.IdOperador2.HasValue ? pProduccionBobinaTemporal.IdOperador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.IdOperador3.HasValue ? pProduccionBobinaTemporal.IdOperador3.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.IdTipoMateriaPrima.HasValue ? pProduccionBobinaTemporal.IdTipoMateriaPrima.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.EstibasSacadas.HasValue ? pProduccionBobinaTemporal.EstibasSacadas.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.SacosUtilizados.HasValue ? pProduccionBobinaTemporal.SacosUtilizados.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.SacosColorante.HasValue ? pProduccionBobinaTemporal.SacosColorante.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.Molido.HasValue ? pProduccionBobinaTemporal.Molido.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaTemporal.Virgen.HasValue ? pProduccionBobinaTemporal.Virgen.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "'" + pProduccionBobinaTemporal.Observacion + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionBobinaTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionBobinaTemporal.Id, "MetodosProduccionBobinaTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionBobinaTemporal pProduccionBobinaTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinaTemporal " +
                                                       "set fecha = '" + pProduccionBobinaTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pProduccionBobinaTemporal.IdTurno + ", " +
                                                           "IdLaminadora = " + pProduccionBobinaTemporal.IdLaminadora + ", " +
                                                           "IdOperador = " + pProduccionBobinaTemporal.IdOperador + ", " +
                                                           "IdOperador2 = " + (pProduccionBobinaTemporal.IdOperador2.HasValue ? pProduccionBobinaTemporal.IdOperador2.Value.ToString() : "null") + ", " +
                                                           "IdOperador3 = " + (pProduccionBobinaTemporal.IdOperador3.HasValue ? pProduccionBobinaTemporal.IdOperador3.Value.ToString() : "null") + ", " +
                                                           "IdTipoMateriaPrima = " + (pProduccionBobinaTemporal.IdTipoMateriaPrima.HasValue ? pProduccionBobinaTemporal.IdTipoMateriaPrima.Value.ToString() : "null") + ", " +
                                                           "EstibasSacadas = " + (pProduccionBobinaTemporal.EstibasSacadas.HasValue ? pProduccionBobinaTemporal.EstibasSacadas.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                           "SacosUtilizados = " + (pProduccionBobinaTemporal.SacosUtilizados.HasValue ? pProduccionBobinaTemporal.SacosUtilizados.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                           "SacosColorante = " + (pProduccionBobinaTemporal.SacosColorante.HasValue ? pProduccionBobinaTemporal.SacosColorante.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                           "Molido = " + (pProduccionBobinaTemporal.Molido.HasValue ? pProduccionBobinaTemporal.Molido.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                           "Virgen = " + (pProduccionBobinaTemporal.Virgen.HasValue ? pProduccionBobinaTemporal.Virgen.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                           "Observacion = '" + pProduccionBobinaTemporal.Observacion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionBobinaTemporal.Usuario + "' " +
                                                       "where id = " + pProduccionBobinaTemporal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinaTemporal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinaTemporal " +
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

        public static proProduccionBobinaTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinaTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinaTemporal _ProduccionBobinaTemporal = new proProduccionBobinaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["IdLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        EstibasSacadas = dr["EstibasSacadas"].ToString() != "" ? decimal.Parse(dr["EstibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["SacosUtilizados"].ToString() != "" ? decimal.Parse(dr["SacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["SacosColorante"].ToString() != "" ? decimal.Parse(dr["SacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["Molido"].ToString() != "" ? decimal.Parse(dr["Molido"].ToString()) : (decimal?)null,
                        Virgen = dr["Virgen"].ToString() != "" ? decimal.Parse(dr["Virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinaTemporal;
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

        public static proProduccionBobinaTemporal BuscarPorFechaPlantaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinaTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "IdLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinaTemporal _ProduccionBobinaTemporal = new proProduccionBobinaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["IdLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        EstibasSacadas = dr["EstibasSacadas"].ToString() != "" ? decimal.Parse(dr["EstibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["SacosUtilizados"].ToString() != "" ? decimal.Parse(dr["SacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["SacosColorante"].ToString() != "" ? decimal.Parse(dr["SacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["Molido"].ToString() != "" ? decimal.Parse(dr["Molido"].ToString()) : (decimal?)null,
                        Virgen = dr["Virgen"].ToString() != "" ? decimal.Parse(dr["Virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinaTemporal;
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

        public static proProduccionBobinaTemporal BuscarPorFechaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinaTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "IdLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinaTemporal _ProduccionBobinaTemporal = new proProduccionBobinaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["IdLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        EstibasSacadas = dr["EstibasSacadas"].ToString() != "" ? decimal.Parse(dr["EstibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["SacosUtilizados"].ToString() != "" ? decimal.Parse(dr["SacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["SacosColorante"].ToString() != "" ? decimal.Parse(dr["SacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["Molido"].ToString() != "" ? decimal.Parse(dr["Molido"].ToString()) : (decimal?)null,
                        Virgen = dr["Virgen"].ToString() != "" ? decimal.Parse(dr["Virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinaTemporal;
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

        public static List<proProduccionBobinaTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionBobinaTemporal> _ProduccionBobinaTemporals = new List<proProduccionBobinaTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinaTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionBobinaTemporal _ProduccionBobinaTemporal = new proProduccionBobinaTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["IdLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        EstibasSacadas = dr["EstibasSacadas"].ToString() != "" ? decimal.Parse(dr["EstibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["SacosUtilizados"].ToString() != "" ? decimal.Parse(dr["SacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["SacosColorante"].ToString() != "" ? decimal.Parse(dr["SacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["Molido"].ToString() != "" ? decimal.Parse(dr["Molido"].ToString()) : (decimal?)null,
                        Virgen = dr["Virgen"].ToString() != "" ? decimal.Parse(dr["Virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionBobinaTemporals.Add(_ProduccionBobinaTemporal);
                }
                return _ProduccionBobinaTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}