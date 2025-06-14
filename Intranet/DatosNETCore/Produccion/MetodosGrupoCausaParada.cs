using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.Produccion
{
    public partial class MetodosGrupoCausaParada
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proGrupoCausaParada pGrupoCausaParada, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proGrupoCausaParada (codigoGrupoCausaParada, descripcion, fechaCreacion) " + 
                                                       "values ('" + pGrupoCausaParada.CodigoGrupoCausaParada + "', " +
                                                                "'" + pGrupoCausaParada.Descripcion + "', " +
                                                                "" + (pGrupoCausaParada.FechaCreacion.HasValue ? "'" + pGrupoCausaParada.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pGrupoCausaParada.CodigoGrupoCausaParada, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proGrupoCausaParada pGrupoCausaParada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proGrupoCausaParada " +
                                                       "set codigoGrupoCausaParada = '" + pGrupoCausaParada.CodigoGrupoCausaParada + "', " +
                                                           "descripcion = '" + pGrupoCausaParada.Descripcion + "' " +
                                                       "where id = " + pGrupoCausaParada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pGrupoCausaParada.CodigoGrupoCausaParada, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proGrupoCausaParada " +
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

        public static proGrupoCausaParada Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, codigoGrupoCausaParada, descripcion from proGrupoCausaParada " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proGrupoCausaParada _grupoCausaParada = new proGrupoCausaParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoGrupoCausaParada = dr[1].ToString(),
                        Descripcion = dr[2].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _grupoCausaParada;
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

        public static List<proGrupoCausaParada> ObtenerTodos(Conexion pConexion)
        {
            List<proGrupoCausaParada> _grupoCausaParadas = new List<proGrupoCausaParada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, codigoGrupoCausaParada, descripcion from proGrupoCausaParada", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proGrupoCausaParada _grupoCausaParada = new proGrupoCausaParada
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        CodigoGrupoCausaParada = dr[1].ToString(),
                        Descripcion = dr[2].ToString()
                    };
                    _grupoCausaParadas.Add(_grupoCausaParada);
                }
                return _grupoCausaParadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}