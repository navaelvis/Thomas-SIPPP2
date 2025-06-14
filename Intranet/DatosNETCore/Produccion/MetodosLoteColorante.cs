using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosLoteColorante
    {
        #region Métodos públicos
        public static bool Insertar(proLoteColorante pLoteColorante, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proLoteColorante (idProduccionBobina, idLote, codigoLote, " +
                                                                                                "idProduccionBobinaTemporal) " +
                                                       "values (" + (pLoteColorante.IdProduccionBobina.HasValue ? pLoteColorante.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                                "" + pLoteColorante.IdLote + ", " +
                                                                "'" + pLoteColorante.CodigoLote + "', " +
                                                                "" + pLoteColorante.IdProduccionBobinaTemporal + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pLoteColorante.IdProduccionBobina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proLoteColorante pLoteColorante, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proLoteColorante " +
                                                       "set idProduccionBobina = " + (pLoteColorante.IdProduccionBobina.HasValue ? pLoteColorante.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                           "idLote = " + pLoteColorante.IdLote + ", " +
                                                           "codigoLote = '" + pLoteColorante.CodigoLote + "', " +
                                                           "idProduccionBobinaTemporal = " + pLoteColorante.IdProduccionBobinaTemporal + " " +
                                                       "where id = " + pLoteColorante.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pLoteColorante.IdProduccionBobina, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteColorante " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLoteColorante " +
                                                       "where id = " + pIdProduccionBobina, pConexion.ConexionZupla);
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

        public static List<proLoteColorante> Buscar(int pId, Conexion pConexion)
        {
            List<proLoteColorante> _detalles = new List<proLoteColorante>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteColorante " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteColorante _LoteColorante = new proLoteColorante
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ?  int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString()
                    };
                    _detalles.Add(_LoteColorante);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteColorante> BuscarPorIdProduccionBobinaTemporal(int pIdProduccionBobinaTemporal, Conexion pConexion)
        {
            List<proLoteColorante> _detalles = new List<proLoteColorante>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLoteColorante " +
                                                       "where idProduccionBobinaTemporal = " + pIdProduccionBobinaTemporal, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLoteColorante _LoteColorante = new proLoteColorante
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ? int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString()
                    };
                    _detalles.Add(_LoteColorante);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proLoteColorante> ObtenerTodos(Conexion pConexion)
        {
            List<proLoteColorante> _LoteColorantes = new List<proLoteColorante>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proLoteColorante", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proLoteColorante _LoteColorante = new proLoteColorante
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ? int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString()
                    };
                    _LoteColorantes.Add(_LoteColorante);
                }
                return _LoteColorantes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}