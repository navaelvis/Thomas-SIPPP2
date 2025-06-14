using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Compras
{
    public partial class MetodosHistoricoDeEvaluacion
    {
        #region Métodos públicos
        public static bool Insertar(comHistoricoDeEvaluacion pHistoricoDeEvaluacion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comHistoricoDeEvaluacion (idProveedor, idTipoDeProveedor, ano, evaluacion, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pHistoricoDeEvaluacion.IdProveedor + ", " +
                                                               "" + pHistoricoDeEvaluacion.IdTipoProveedor + ", " +
                                                               "" + pHistoricoDeEvaluacion.Ano + ", " +
                                                               "" + pHistoricoDeEvaluacion.Evaluacion.ToString().Replace(',', '.') + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pHistoricoDeEvaluacion.Usuario + "')", pConexion.ConexionZupla);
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
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pHistoricoDeEvaluacion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comHistoricoDeEvaluacion pHistoricoDeEvaluacion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comHistoricoDeEvaluacion " +
                                                       "set idProveedor = " + pHistoricoDeEvaluacion.IdProveedor + ", " +
                                                           "idTipoDeProveedor = " + pHistoricoDeEvaluacion.IdTipoProveedor+ ", " +
                                                           "ano = " + pHistoricoDeEvaluacion.Ano + ", " +
                                                           "evaluacion = " + pHistoricoDeEvaluacion.Evaluacion.ToString().Replace(',', '.') + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pHistoricoDeEvaluacion.Usuario + "' " +
                                                           "where id = " + pHistoricoDeEvaluacion.Id, pConexion.ConexionZupla);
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
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pHistoricoDeEvaluacion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comHistoricoDeEvaluacion " +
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

        public static comHistoricoDeEvaluacion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comHistoricoDeEvaluacion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comHistoricoDeEvaluacion _HistoricoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["IdProveedor"].ToString()),
                        IdTipoProveedor = int.Parse(dr["IdTipoDeProveedor"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        Evaluacion = decimal.Parse(dr["Evaluacion"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["FechaModificacion"].ToString() != "" ? DateTime.Parse(dr["FechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _HistoricoDeEvaluacion;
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

        public static comHistoricoDeEvaluacion BuscarPorIdProveedorTipoAno(int pIdProveedor, int pIdTipoProveedor, int pAno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comHistoricoDeEvaluacion " +
                                                       "where idProveedor = " + pIdProveedor + " and " +
                                                             "idTipoDeProveedor = " + pIdTipoProveedor + " and " +
                                                             "ano = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comHistoricoDeEvaluacion _HistoricoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["IdProveedor"].ToString()),
                        IdTipoProveedor = int.Parse(dr["IdTipoDeProveedor"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        Evaluacion = decimal.Parse(dr["Evaluacion"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["FechaModificacion"].ToString() != "" ? DateTime.Parse(dr["FechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _HistoricoDeEvaluacion;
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

        public static List<comHistoricoDeEvaluacion> BuscarPorIdsProveedorTipoAno(List<int> pIdsProveedor, int pAno, Conexion pConexion)
        {
            if (pIdsProveedor.Count == 0)
                return new List<comHistoricoDeEvaluacion>();

            string _ids = "";
            foreach (int _id in pIdsProveedor)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<comHistoricoDeEvaluacion> _historico = new List<comHistoricoDeEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comHistoricoDeEvaluacion " +
                "where idProveedor in " + _ids + " and " +
                      "ano = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comHistoricoDeEvaluacion _HistoricoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["IdProveedor"].ToString()),
                        IdTipoProveedor = int.Parse(dr["IdTipoDeProveedor"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        Evaluacion = decimal.Parse(dr["Evaluacion"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["FechaModificacion"].ToString() != "" ? DateTime.Parse(dr["FechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _historico.Add(_HistoricoDeEvaluacion);
                }
                return _historico;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comHistoricoDeEvaluacion> BuscarPorAno(int pAno, Conexion pConexion)
        {
            List<comHistoricoDeEvaluacion> _historico = new List<comHistoricoDeEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comHistoricoDeEvaluacion " +
                "where ano = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comHistoricoDeEvaluacion _HistoricoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["IdProveedor"].ToString()),
                        IdTipoProveedor = int.Parse(dr["IdTipoDeProveedor"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        Evaluacion = decimal.Parse(dr["Evaluacion"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["FechaModificacion"].ToString() != "" ? DateTime.Parse(dr["FechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _historico.Add(_HistoricoDeEvaluacion);
                }
                return _historico;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comHistoricoDeEvaluacion> ObtenerTodos(Conexion pConexion)
        {
            List<comHistoricoDeEvaluacion> _evaluaciones = new List<comHistoricoDeEvaluacion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comHistoricoDeEvaluacion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comHistoricoDeEvaluacion _HistoricoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdProveedor = int.Parse(dr["IdProveedor"].ToString()),
                        IdTipoProveedor = int.Parse(dr["IdTipoDeProveedor"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        Evaluacion = decimal.Parse(dr["Evaluacion"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["FechaModificacion"].ToString() != "" ? DateTime.Parse(dr["FechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _evaluaciones.Add(_HistoricoDeEvaluacion);
                }
                return _evaluaciones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}