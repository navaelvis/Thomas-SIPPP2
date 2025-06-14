using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosHHDisponible
    {
        #region Métodos públicos
        public static bool Insertar(proHHDisponible pHHDisponible, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proHHDisponible (ano, mes, horasHombre, idPlanta, fechaCreacion, usuario) " +
                                                       "values (" + pHHDisponible.Ano + ", " +
                                                                "" + pHHDisponible.Mes + ", " +
                                                                "" + pHHDisponible.HorasHombre.ToString().Replace(',', '.') + ", " +
                                                                "" + pHHDisponible.IdPlanta + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pHHDisponible.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pHHDisponible.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proHHDisponible pHHDisponible, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proHHDisponible " +
                "set ano = " + pHHDisponible.Ano + ", " +
                    "mes = " + pHHDisponible.Mes + ", " +
                    "horasHombre = " + pHHDisponible.HorasHombre.ToString().Replace(',', '.') + ", " +
                    "idPlanta = " + pHHDisponible.IdPlanta + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pHHDisponible.Usuario + "' " +
                "where id = " + pHHDisponible.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pHHDisponible.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proHHDisponible " +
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

        public static proHHDisponible Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proHHDisponible " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proHHDisponible _hh = new proHHDisponible
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        HorasHombre = decimal.Parse(dr["horasHombre"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _hh;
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

        public static List<proHHDisponible> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proHHDisponible> _hhDisponibles = new List<proHHDisponible>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proHHDisponible " +
                                                       "where ano = " + pAno + " and " +
                                                             "idPlanta = " + pIdPlanta + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proHHDisponible _hh = new proHHDisponible
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        HorasHombre = decimal.Parse(dr["horasHombre"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _hhDisponibles.Add(_hh);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _hhDisponibles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proHHDisponible> ObtenerTodos(Conexion pConexion)
        {
            List<proHHDisponible> _hhDisponibles = new List<proHHDisponible>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proHHDisponible", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proHHDisponible _hh = new proHHDisponible
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        HorasHombre = decimal.Parse(dr["horasHombre"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _hhDisponibles.Add(_hh);
                }
                return _hhDisponibles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}