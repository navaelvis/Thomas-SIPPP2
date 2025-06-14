using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosPeriodo
    {
        #region Métodos públicos
        public static bool Insertar(rrhhPeriodo pPeriodo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhPeriodo (mes, ano, codigodeperiodo, activo, desde, hasta, fechaCreacion, usuario) " +
                                                       "values (" + pPeriodo.Mes + ", " +
                                                                "" + pPeriodo.Ano + ", " +
                                                                "'" + pPeriodo.CodigoDePeriodo + "', " +
                                                                "" + (pPeriodo.Activo ? 1 : 0) + ", " +
                                                                "'" + pPeriodo.Desde + "', " +
                                                                "'" + pPeriodo.Hasta + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pPeriodo.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPeriodo.Mes, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhPeriodo pPeriodo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhPeriodo " +
                "set mes = " + pPeriodo.Mes + ", " +
                    "ano = " + pPeriodo.Ano + ", " +
                    "codigodeperiodo = '" + pPeriodo.CodigoDePeriodo + "', " +
                    "activo = " + (pPeriodo.Activo ? 1 : 0) + ", " +
                    "desde = '" + pPeriodo.Desde + "', " +
                    "hasta = '" + pPeriodo.Hasta + "', " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pPeriodo.Usuario + "' " +
                "where id = " + pPeriodo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPeriodo.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhPeriodo " +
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

        public static rrhhPeriodo Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhPeriodo " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhPeriodo _calendario = new rrhhPeriodo
                    {
                        Id = int.Parse(dr[0].ToString()),
                        Mes = int.Parse(dr["Mes"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        CodigoDePeriodo = dr["codigoDePeriodo"].ToString(),
                        Activo = dr["activo"].ToString() == "1" ? true : false,
                        Desde = dr["desde"].ToString(),
                        Hasta = dr["hasta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _calendario;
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

        public static List<rrhhPeriodo> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhPeriodo> _ausencias = new List<rrhhPeriodo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhPeriodo", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhPeriodo _calendario = new rrhhPeriodo
                    {
                        Id = int.Parse(dr[0].ToString()),
                        Mes = int.Parse(dr["Mes"].ToString()),
                        Ano = int.Parse(dr["Ano"].ToString()),
                        CodigoDePeriodo = dr["codigoDePeriodo"].ToString(),
                        Activo = dr["activo"].ToString() == "1" ? true : false,
                        Desde = dr["desde"].ToString(),
                        Hasta = dr["hasta"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ausencias.Add(_calendario);
                }
                return _ausencias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}