using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosGrupoMateriaPrima
    {
        #region Métodos públicos
        public static bool Insertar(proGrupoMateriaPrima pGrupoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proGrupoMateriaPrima (codigoGrupoMateriaPrima, descripcion, usuario, fechaCreacion) " + 
                                                       "values ('" + pGrupoMateriaPrima.CodigoGrupoMateriaPrima + "', " +
                                                                "'" + pGrupoMateriaPrima.Descripcion + "', " +
                                                                "'" + pGrupoMateriaPrima.Usuario + "', " +
                                                                "" + (pGrupoMateriaPrima.FechaCreacion.HasValue ? "'" + pGrupoMateriaPrima.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pGrupoMateriaPrima.CodigoGrupoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proGrupoMateriaPrima pGrupoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proGrupoMateriaPrima " +
                                                       "set codigoGrupoMateriaPrima = '" + pGrupoMateriaPrima.CodigoGrupoMateriaPrima + "', " +
                                                           "descripcion = '" + pGrupoMateriaPrima.Descripcion + "' " +
                                                           "usuario = '" + pGrupoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pGrupoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pGrupoMateriaPrima.CodigoGrupoMateriaPrima, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proGrupoMateriaPrima " +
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

        public static proGrupoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoGrupoMateriaPrima, descripcion usuario from proGrupoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proGrupoMateriaPrima _grupoMateriaPrima = new proGrupoMateriaPrima
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoGrupoMateriaPrima = dr[1].ToString(),
                        Descripcion = dr[2].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _grupoMateriaPrima;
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

        public static List<proGrupoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<proGrupoMateriaPrima> _gruposMateriaPrima = new List<proGrupoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proGrupoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proGrupoMateriaPrima _grupoMateriaPrima = new proGrupoMateriaPrima
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        CodigoGrupoMateriaPrima = dr["CodigoGrupoMateriaPrima"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    _gruposMateriaPrima.Add(_grupoMateriaPrima);
                }
                return _gruposMateriaPrima;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}