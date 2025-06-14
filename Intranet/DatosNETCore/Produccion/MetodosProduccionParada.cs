using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionParada
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionParada pProduccionParada, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionParada (idProduccion, idCausaParada, tiempoParada, cajasAfectadas, fechaCreacion, horaParada, observacion) " +
                                                       "values (" + pProduccionParada.IdProduccion + ", " +
                                                                "" + pProduccionParada.IdCausaParada + ", " +
                                                                "" + (pProduccionParada.TiempoParada != null ? pProduccionParada.TiempoParada.ToString() : "null") + ", " +
                                                                "" + (pProduccionParada.CajasAfectadas != null ? pProduccionParada.CajasAfectadas.ToString() : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "" + (pProduccionParada.HoraParada.HasValue ? "'" + pProduccionParada.HoraParada.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                                "'" + pProduccionParada.Observacion + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionParada.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionParada pProduccionParada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionParada " +
                                                       "set idProduccion = " + pProduccionParada.IdProduccion + ", " +
                                                           "idCausaParada = " + pProduccionParada.IdCausaParada + ", " +
                                                           "tiempoParada = " + (pProduccionParada.TiempoParada != null ? pProduccionParada.TiempoParada.ToString() : "null") + ", " +
                                                           "cajasAfectadas = " + (pProduccionParada.CajasAfectadas != null ? pProduccionParada.CajasAfectadas.ToString() : "null") + ", " +
                                                           "horaParada = " + (pProduccionParada.HoraParada.HasValue ? "'" + pProduccionParada.HoraParada.Value.ToString("yyyy-MM-dd hh-mm-ss") + "'" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "observacion = '" + pProduccionParada.Observacion + "' " +
                                                       "where id = " + pProduccionParada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionParada.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionParada " +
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

        public static bool BorrarPorIdProduccion(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionParada " +
                                                       "where idProduccion = " + pIdProduccion, pConexion.ConexionZupla);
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

        public static proProduccionParada Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idProduccion, idCausaParada, tiempoParada, cajasAfectadas, horaParada, observacion from proProduccionParada " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionParada _ProduccionParada = new proProduccionParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProduccion = Int32.Parse(dr[1].ToString()),
                        IdCausaParada = Int32.Parse(dr[2].ToString()),
                        TiempoParada = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        CajasAfectadas = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        HoraParada = dr["horaParada"].ToString() != "" ? DateTime.Parse(dr["horaParada"].ToString()) : (DateTime?)null,
                        Observacion = dr["observacion"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionParada;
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

        public static List<proProduccionParada> BuscarCausasParadaPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proProduccionParada> _ProduccionParadas = new List<proProduccionParada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProduccion, idCausaParada, tiempoParada, cajasAfectadas, horaParada, observacion from proProduccionParada " +
                                                       "where idProduccion = " + pIdProduccion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionParada _ProduccionParada = new proProduccionParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProduccion = Int32.Parse(dr[1].ToString()),
                        IdCausaParada = Int32.Parse(dr[2].ToString()),
                        TiempoParada = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        CajasAfectadas = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        HoraParada = dr["horaParada"].ToString() != "" ? DateTime.Parse(dr["horaParada"].ToString()) : (DateTime?)null,
                        Observacion = dr["observacion"].ToString()
                    };
                    _ProduccionParadas.Add(_ProduccionParada);
                }
                return _ProduccionParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionParada> BuscarCausasParadaPorIdsProduccion(List<int> pIdsProduccion, Conexion pConexion)
        {
            List<proProduccionParada> _ProduccionParadas = new List<proProduccionParada>();
            if (pIdsProduccion.Count == 0)
                return _ProduccionParadas;

            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProduccion, idCausaParada, tiempoParada, cajasAfectadas, horaParada, observacion from proProduccionParada " +
                                                       "where idProduccion in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionParada _ProduccionParada = new proProduccionParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProduccion = Int32.Parse(dr[1].ToString()),
                        IdCausaParada = Int32.Parse(dr[2].ToString()),
                        TiempoParada = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        CajasAfectadas = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        HoraParada = dr["horaParada"].ToString() != "" ? DateTime.Parse(dr["horaParada"].ToString()) : (DateTime?)null,
                        Observacion = dr["observacion"].ToString()
                    };
                    _ProduccionParadas.Add(_ProduccionParada);
                }
                return _ProduccionParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionParada> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionParada> _ProduccionParadas = new List<proProduccionParada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProduccion, idCausaParada, tiempoParada, cajasAfectadas, horaParada, observacion from proProduccionParada", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionParada _ProduccionParada = new proProduccionParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProduccion = Int32.Parse(dr[1].ToString()),
                        IdCausaParada = Int32.Parse(dr[2].ToString()),
                        TiempoParada = dr[3].ToString() != "" ? Int32.Parse(dr[3].ToString()) : (int?)null,
                        CajasAfectadas = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        HoraParada = dr["horaParada"].ToString() != "" ? DateTime.Parse(dr["horaParada"].ToString()) : (DateTime?)null,
                        Observacion = dr["observacion"].ToString()
                    };
                    _ProduccionParadas.Add(_ProduccionParada);
                }
                return _ProduccionParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}