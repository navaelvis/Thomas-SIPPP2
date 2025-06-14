using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionBobinasMateriaPrima
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionBobinasMateriaPrima pProduccionBobinasMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionBobinasMateriaPrima (idProduccionBobina, idProduccionBobinaTemporal, idMateriaPrima, estibasUtilizadas, idLote, numeroDeLote, sacos) " +
                                                       "values (" + (pProduccionBobinasMateriaPrima.IdProduccionBobina.HasValue ? pProduccionBobinasMateriaPrima.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.HasValue ? pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinasMateriaPrima.IdMateriaPrima.HasValue ? pProduccionBobinasMateriaPrima.IdMateriaPrima.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinasMateriaPrima.EstibasUtilizadas.HasValue ? pProduccionBobinasMateriaPrima.EstibasUtilizadas.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinasMateriaPrima.IdLote.HasValue ? pProduccionBobinasMateriaPrima.IdLote.Value.ToString() : "null") + ", " +
                                                                "'" + pProduccionBobinasMateriaPrima.NumeroDeLote + "', " +
                                                                "" + (pProduccionBobinasMateriaPrima.Sacos.HasValue ? pProduccionBobinasMateriaPrima.Sacos.Value.ToString().Replace(',', '.') : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionBobinasMateriaPrima.IdProduccionBobina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionBobinasMateriaPrima pProduccionBobinasMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinasMateriaPrima " +
                                                       "set idProduccionBobina = " + (pProduccionBobinasMateriaPrima.IdProduccionBobina.HasValue ? pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.Value.ToString() : "null") + ", " +
                                                           "idProduccionBobinaTemporal = " + (pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.HasValue ? pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.Value.ToString() : "null") + ", " +
                                                           "idMateriaPrima = " + (pProduccionBobinasMateriaPrima.IdMateriaPrima.HasValue ? pProduccionBobinasMateriaPrima.IdProduccionBobinaTemporal.Value.ToString() : "null") + ", " +
                                                           "sacos = " + (pProduccionBobinasMateriaPrima.Sacos.HasValue ? pProduccionBobinasMateriaPrima.Sacos.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "estibasUtilizadas = " + (pProduccionBobinasMateriaPrima.EstibasUtilizadas.HasValue ? pProduccionBobinasMateriaPrima.EstibasUtilizadas.Value.ToString() : "null") + ", " +
                                                           "idLote = " + (pProduccionBobinasMateriaPrima.IdLote.HasValue ? pProduccionBobinasMateriaPrima.IdLote.Value.ToString() : "null") + ", " +
                                                           "numeroDeLote = '" + pProduccionBobinasMateriaPrima.NumeroDeLote.ToString().Replace(',', '.') + "' " +
                                                       "where id = " + pProduccionBobinasMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinasMateriaPrima.IdProduccionBobina, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinasMateriaPrima " +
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

        public static bool BorrarPorIdProduccionBobina(int pIdProduccionBobina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinasMateriaPrima " +
                                                       "where idProduccionBobina = " + pIdProduccionBobina, pConexion.ConexionZupla);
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

        public static bool ActualizarIdProduccionBobina(int pIdProduccionBobinaTemporal, int pIdProduccionBobina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinasMateriaPrima " +
                                                       "set idProduccionBobina = " + pIdProduccionBobina + " " +
                                                       "where idProduccionBobinaTemporal = " + pIdProduccionBobinaTemporal + " and id > 0", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pIdProduccionBobinaTemporal, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static List<proProduccionBobinasMateriaPrima> Buscar(int pIdProduccionBobinas, Conexion pConexion)
        {
            List<proProduccionBobinasMateriaPrima> _produccionBobinasMateriaPrima = new List<proProduccionBobinasMateriaPrima>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasMateriaPrima " +
                                                       "where idProduccionBobina = " + pIdProduccionBobinas, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinasMateriaPrima _ProduccionBobinasMateriaPrima = new proProduccionBobinasMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdMateriaPrima = dr["IdMateriaPrima"].ToString() != "" ? int.Parse(dr["IdMateriaPrima"].ToString()) : (int?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? int.Parse(dr["Sacos"].ToString()) : (int?)null,
                        EstibasUtilizadas = dr["EstibasUtilizadas"].ToString() != "" ? decimal.Parse(dr["EstibasUtilizadas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["numeroDeLote"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null
                    };
                    _produccionBobinasMateriaPrima.Add(_ProduccionBobinasMateriaPrima);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionBobinasMateriaPrima;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinasMateriaPrima> BuscarPorIdProduccionBobinaTempral(int pIdProduccionBobinaTemporal, Conexion pConexion)
        {
            List<proProduccionBobinasMateriaPrima> _ProduccionBobinaMateriaPrimas = new List<proProduccionBobinasMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinasMateriaPrima " +
                                                       "where idProduccionBobinaTemporal = " + pIdProduccionBobinaTemporal, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionBobinasMateriaPrima _ProduccionBobinaMateriaPrima = new proProduccionBobinasMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdMateriaPrima = dr["IdMateriaPrima"].ToString() != "" ? int.Parse(dr["IdMateriaPrima"].ToString()) : (int?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? int.Parse(dr["Sacos"].ToString()) : (int?)null,
                        EstibasUtilizadas = dr["EstibasUtilizadas"].ToString() != "" ? decimal.Parse(dr["EstibasUtilizadas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["numeroDeLote"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null
                    };
                    _ProduccionBobinaMateriaPrimas.Add(_ProduccionBobinaMateriaPrima);
                }
                return _ProduccionBobinaMateriaPrimas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinasMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionBobinasMateriaPrima> _ProduccionBobinaMateriaPrimas = new List<proProduccionBobinasMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinasMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionBobinasMateriaPrima _ProduccionBobinaMateriaPrima = new proProduccionBobinasMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["IdProduccionBobina"].ToString() != "" ? int.Parse(dr["IdProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = dr["IdProduccionBobinaTemporal"].ToString() != "" ? int.Parse(dr["IdProduccionBobinaTemporal"].ToString()) : (int?)null,
                        IdMateriaPrima = dr["IdMateriaPrima"].ToString() != "" ? int.Parse(dr["IdMateriaPrima"].ToString()) : (int?)null,
                        Sacos = dr["Sacos"].ToString() != "" ? int.Parse(dr["Sacos"].ToString()) : (int?)null,
                        EstibasUtilizadas = dr["EstibasUtilizadas"].ToString() != "" ? decimal.Parse(dr["EstibasUtilizadas"].ToString()) : (decimal?)null,
                        NumeroDeLote = dr["numeroDeLote"].ToString(),
                        IdLote = dr["idLote"].ToString() != "" ? int.Parse(dr["idLote"].ToString()) : (int?)null
                    };
                    _ProduccionBobinaMateriaPrimas.Add(_ProduccionBobinaMateriaPrima);
                }
                return _ProduccionBobinaMateriaPrimas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}