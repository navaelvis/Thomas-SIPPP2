using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosEmpaque
    {
        #region Métodos públicos
        public static bool Insertar(proEmpaque pEmpaque, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proEmpaque (idTipoEmpaque, pesoRef, idProducto, nombre, capacidad, fechaCreacion) " +
                                                       "values (" + pEmpaque.IdTipoEmpaque + ", " +
                                                                "" + (pEmpaque.PesoRef != null ? "" + pEmpaque.PesoRef + "" : "null") + ", " +
                                                                "" + pEmpaque.IdProducto + ", " +
                                                                "" + (pEmpaque.Nombre != null ? "'" + pEmpaque.Nombre + "'" : "null") + ", " +
                                                                "" + (pEmpaque.Capacidad != null ? "" + pEmpaque.Capacidad + "" : "null") + ", " +
                                                                "" + (pEmpaque.FechaCreacion.HasValue ? "'" + pEmpaque.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEmpaque.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proEmpaque pEmpaque, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proEmpaque " +
                                                       "set idTipoEmpaque = " + pEmpaque.IdTipoEmpaque + ", " +
                                                           "pesoRef = " + (pEmpaque.PesoRef != null ? "" + pEmpaque.PesoRef + "" : "null") + ", " +
                                                           "idProducto = " + pEmpaque.IdProducto + ", " +
                                                           "nombre = " + (pEmpaque.Nombre != null ? "'" + pEmpaque.Nombre + "'" : "null") + ", " +
                                                           "capacidad = " + (pEmpaque.Capacidad != null ? "" + pEmpaque.Capacidad + "" : "null") + " " +
                                                       "where id = " + pEmpaque.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEmpaque.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proEmpaque " +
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

        public static proEmpaque Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idTipoEmpaque, pesoRef, idProducto, nombre, capacidad from proEmpaque " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proEmpaque _Empaque = new proEmpaque
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdTipoEmpaque = Int32.Parse(dr[1].ToString()),
                        PesoRef = dr[2].ToString() != "" ? Double.Parse(dr[2].ToString()) : (double?)null,
                        IdProducto = Int32.Parse(dr[3].ToString()),
                        Nombre = dr[4].ToString() != "" ? dr[4].ToString() : null,
                        Capacidad = dr[5].ToString() != "" ? dr[5].ToString() : null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Empaque;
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

        public static List<proEmpaque> ObtenerTodos(Conexion pConexion)
        {
            List<proEmpaque> _Empaques = new List<proEmpaque>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idTipoEmpaque, pesoRef, idProducto, nombre, capacidad from proEmpaque", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proEmpaque _Empaque = new proEmpaque
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdTipoEmpaque = Int32.Parse(dr[1].ToString()),
                        PesoRef = dr[2].ToString() != "" ? Double.Parse(dr[2].ToString()) : (double?)null,
                        IdProducto = Int32.Parse(dr[3].ToString()),
                        Nombre = dr[4].ToString() != "" ? dr[4].ToString() : null,
                        Capacidad = dr[5].ToString() != "" ? dr[5].ToString() : null
                    };
                    _Empaques.Add(_Empaque);
                }
                return _Empaques;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}