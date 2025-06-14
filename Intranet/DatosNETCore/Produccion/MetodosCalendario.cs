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
    public partial class MetodosCalendario
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proCalendario pCalendario, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proCalendario (fecha, laborable) " +
                                                       "values ('" + pCalendario.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pCalendario.Laborable ? 1 : 0)  + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCalendario.Fecha, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proCalendario pCalendario, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proCalendario " +
                                                       "set fecha = '" + pCalendario.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "laborable = " + (pCalendario.Laborable ? 1 : 0) + " " +
                                                       "where id = " + pCalendario.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCalendario.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proCalendario " +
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

        public static proCalendario Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, fecha, laborable from proCalendario " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proCalendario _calendario = new proCalendario
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Laborable = (bool)dr["laborable"]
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

        public static List<proCalendario> ObtenerTodos(Conexion pConexion)
        {
            List<proCalendario> _calendarios = new List<proCalendario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, laborable from proCalendario", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCalendario _calendario = new proCalendario
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Laborable = (bool)dr["laborable"]
                    };
                    _calendarios.Add(_calendario);
                }
                return _calendarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proCalendario> ObtenerTodos()
        {
            List<proCalendario> _calendarios = new List<proCalendario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, laborable from proCalendario", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCalendario _calendario = new proCalendario
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Laborable = (bool)dr["laborable"]
                    };
                    _calendarios.Add(_calendario);
                }
                return _calendarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proCalendario> ObtenerTodosParaAno(int pAno)
        {
            List<proCalendario> _calendarios = new List<proCalendario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, laborable from proCalendario " +
                "where year(fecha) = " + pAno, _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCalendario _calendario = new proCalendario
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Laborable = (bool)dr["laborable"]
                    };
                    _calendarios.Add(_calendario);
                }
                return _calendarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proCalendario> ObtenerTodosParaAno(int pAno, Conexion pConexion)
        {
            List<proCalendario> _calendarios = new List<proCalendario>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, fecha, laborable from proCalendario " +
                "where year(fecha) = " + pAno, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proCalendario _calendario = new proCalendario
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Laborable = (bool)dr["laborable"]
                    };
                    _calendarios.Add(_calendario);
                }
                return _calendarios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}