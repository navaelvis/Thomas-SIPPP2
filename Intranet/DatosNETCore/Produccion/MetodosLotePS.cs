using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosLotePS
    {
        #region Métodos públicos
        public static bool Insertar(proLotePS pLotePS, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proLotePS (idProduccionBobina, idLote, codigoLote, numeroEstibas, " +
                                                                                                "idProduccionBobinaTemporal) " +
                                                       "values (" + (pLotePS.IdProduccionBobina.HasValue ? pLotePS.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                                "" + pLotePS.IdLote + ", " +
                                                                "'" + pLotePS.CodigoLote + "', " +
                                                                "" + pLotePS.NumeroEstibas + ", " +
                                                                "" + pLotePS.IdProduccionBobinaTemporal + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pLotePS.IdProduccionBobina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proLotePS pLotePS, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proLotePS " +
                                                       "set idProduccionBobina = " + (pLotePS.IdProduccionBobina.HasValue ? pLotePS.IdProduccionBobina.Value.ToString() : "null") + ", " +
                                                           "idLote = " + pLotePS.IdLote + ", " +
                                                           "codigoLote = '" + pLotePS.CodigoLote + "', " +
                                                           "numeroEstibas = " + pLotePS.NumeroEstibas + ", " +
                                                           "idProduccionBobinaTemporal = " + pLotePS.IdProduccionBobinaTemporal + " " +
                                                       "where id = " + pLotePS.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pLotePS.IdProduccionBobina, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLotePS " +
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLotePS " +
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

        public static List<proLotePS> Buscar(int pId, Conexion pConexion)
        {
            List<proLotePS> _detalles = new List<proLotePS>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLotePS " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLotePS _LotePS = new proLotePS
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ?  int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _detalles.Add(_LotePS);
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

        public static List<proLotePS> BuscarPorIdProduccionBobinaTemporal(int pIdProduccionBobinaTemporal, Conexion pConexion)
        {
            List<proLotePS> _detalles = new List<proLotePS>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proLotePS " +
                                                       "where idProduccionBobinaTemporal = " + pIdProduccionBobinaTemporal, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLotePS _LotePS = new proLotePS
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ? int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _detalles.Add(_LotePS);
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

        public static List<proLotePS> ObtenerTodos(Conexion pConexion)
        {
            List<proLotePS> _LotePSs = new List<proLotePS>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proLotePS", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proLotePS _LotePS = new proLotePS
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProduccionBobina = dr["idProduccionBobina"].ToString() != "" ? int.Parse(dr["idProduccionBobina"].ToString()) : (int?)null,
                        IdProduccionBobinaTemporal = int.Parse(dr["IdProduccionBobinaTemporal"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString()),
                        CodigoLote = dr["CodigoLote"].ToString(),
                        NumeroEstibas = int.Parse(dr["numeroEstibas"].ToString())
                    };
                    _LotePSs.Add(_LotePS);
                }
                return _LotePSs;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}