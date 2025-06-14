using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosTipoEmpaque
    {
        #region Métodos públicos
        public static bool Insertar(proTipoEmpaque pTipoEmpaque, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proTipoEmpaque (nombre, material, fechaCreacion) " +
                                                       "values ('" + pTipoEmpaque.Nombre + "', " +
                                                                "" + (pTipoEmpaque.Material != null ? "'" + pTipoEmpaque.Material + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoEmpaque.Nombre, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proTipoEmpaque pTipoEmpaque, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proTipoEmpaque " +
                                                       "set nombre = '" + pTipoEmpaque.Nombre + "', " +
                                                           "material = " + (pTipoEmpaque.Material != null ? "'" + pTipoEmpaque.Material + "'" : "null") + " " +
                                                       "where id = " + pTipoEmpaque.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoEmpaque.Nombre, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proTipoEmpaque " +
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

        public static proTipoEmpaque Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, material from proTipoEmpaque " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proTipoEmpaque _TipoEmpaque = new proTipoEmpaque
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr[1].ToString(),
                        Material = dr[2].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoEmpaque;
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

        public static List<proTipoEmpaque> ObtenerTodos(Conexion pConexion)
        {
            List<proTipoEmpaque> _TipoEmpaques = new List<proTipoEmpaque>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, nombre, material from proTipoEmpaque", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proTipoEmpaque _TipoEmpaque = new proTipoEmpaque
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr[1].ToString(),
                        Material = dr[2].ToString()
                    };
                    _TipoEmpaques.Add(_TipoEmpaque);
                }
                return _TipoEmpaques;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}