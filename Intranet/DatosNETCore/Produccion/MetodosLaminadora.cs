using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosLaminadora
    {
        #region Métodos públicos
        public static bool Insertar(proLaminadora pLaminadora, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proLaminadora (codigoLaminadora, descripcion, capacidad, idPlanta, fechaCreacion) " +
                                                       "values ('" + pLaminadora.CodigoLaminadora + "', " +
                                                                "" + (pLaminadora.Descripcion != null ? "'" + pLaminadora.Descripcion + "'" : "null") + ", " +
                                                                "" + (pLaminadora.Capacidad != null ? "'" + pLaminadora.Capacidad + "'" : "null") + ", " +
                                                                "" + (pLaminadora.IdPlanta != null ? "" + pLaminadora.IdPlanta + "" : "null") + ", " +
                                                                "" + (pLaminadora.FechaCreacion.HasValue ? "'" + pLaminadora.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pLaminadora.CodigoLaminadora, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proLaminadora pLaminadora, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proLaminadora " +
                                                       "set codigoLaminadora = '" + pLaminadora.CodigoLaminadora + "', " +
                                                           "descripcion = " + (pLaminadora.Descripcion != null ? "'" + pLaminadora.Descripcion + "'" : "null") + ", " +
                                                           "capacidad = " + (pLaminadora.Capacidad != null ? "'" + pLaminadora.Capacidad + "'" : "null") + ", " +
                                                           "idPlanta = " + (pLaminadora.IdPlanta != null ? "" + pLaminadora.IdPlanta + "" : "null") + " " +
                                                       "where id = " + pLaminadora.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pLaminadora.CodigoLaminadora, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proLaminadora " +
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

        public static proLaminadora Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoLaminadora, descripcion, capacidad, idPlanta from proLaminadora " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proLaminadora _Laminadora = new proLaminadora
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoLaminadora = dr[1].ToString(),
                        Descripcion = dr[2].ToString() != "" ? dr[2].ToString() : null,
                        Capacidad = dr[3].ToString() != "" ? dr[3].ToString() : null,
                        IdPlanta = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Laminadora;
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

        public static List<proLaminadora> ObtenerTodos(Conexion pConexion)
        {
            List<proLaminadora> _Laminadoras = new List<proLaminadora>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoLaminadora, descripcion, capacidad, idPlanta from proLaminadora", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proLaminadora _Laminadora = new proLaminadora
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoLaminadora = dr[1].ToString(),
                        Descripcion = dr[2].ToString() != "" ? dr[2].ToString() : null,
                        Capacidad = dr[3].ToString() != "" ? dr[3].ToString() : null,
                        IdPlanta = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                    };
                    _Laminadoras.Add(_Laminadora);
                }
                return _Laminadoras;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}