using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosMateriaPrimaTipoMateriaPrima
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invMateriaPrimaTipoMateriaPrima pMateriaPrimaTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invMateriaPrimaTipoMateriaPrima (idTipoMateriaPrima, idMateriaPrima) " +
                                                       "values (" + pMateriaPrimaTipoMateriaPrima.IdTipoMateriaPrima + ", " +
                                                               "" + pMateriaPrimaTipoMateriaPrima.IdMateriaPrima + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMateriaPrimaTipoMateriaPrima.IdTipoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invMateriaPrimaTipoMateriaPrima pMateriaPrimaTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invMateriaPrimaTipoMateriaPrima " +
                                                       "set idTipoMateriaPrima = " + pMateriaPrimaTipoMateriaPrima.IdTipoMateriaPrima + "', " +
                                                           "idMateriaPrima = " + pMateriaPrimaTipoMateriaPrima.IdMateriaPrima + "', " +
                                                       "where idTipoMateriaPrima = " + pMateriaPrimaTipoMateriaPrima.IdTipoMateriaPrima, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMateriaPrimaTipoMateriaPrima.IdTipoMateriaPrima, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invMateriaPrimaTipoMateriaPrima " +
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

        public static invMateriaPrimaTipoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMateriaPrimaTipoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMateriaPrimaTipoMateriaPrima _MateriaPrimaTipoMateriaPrima = new invMateriaPrimaTipoMateriaPrima
                    {
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdMateriaPrima = int.Parse(dr["IdMateriaPrima"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MateriaPrimaTipoMateriaPrima;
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

        public static invMateriaPrimaTipoMateriaPrima BuscarPorIdTipoMateriaPrima(int pIdTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invMateriaPrimaTipoMateriaPrima " +
                                                       "where idTipoMateriaPrima = " + pIdTipoMateriaPrima + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invMateriaPrimaTipoMateriaPrima _MateriaPrimaTipoMateriaPrima = new invMateriaPrimaTipoMateriaPrima
                    {
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdMateriaPrima = int.Parse(dr["IdMateriaPrima"].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MateriaPrimaTipoMateriaPrima;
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

        public static List<invMateriaPrimaTipoMateriaPrima> ObtenerTodos()
        {
            List<invMateriaPrimaTipoMateriaPrima> _movimientos = new List<invMateriaPrimaTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMateriaPrimaTipoMateriaPrima", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invMateriaPrimaTipoMateriaPrima _MateriaPrimaTipoMateriaPrima = new invMateriaPrimaTipoMateriaPrima
                    {
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdMateriaPrima = int.Parse(dr["IdMateriaPrima"].ToString())
                    };
                    _movimientos.Add(_MateriaPrimaTipoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invMateriaPrimaTipoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invMateriaPrimaTipoMateriaPrima> _movimientos = new List<invMateriaPrimaTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invMateriaPrimaTipoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invMateriaPrimaTipoMateriaPrima _MateriaPrimaTipoMateriaPrima = new invMateriaPrimaTipoMateriaPrima
                    {
                        IdTipoMateriaPrima = int.Parse(dr["IdTipoMateriaPrima"].ToString()),
                        IdMateriaPrima = int.Parse(dr["IdMateriaPrima"].ToString())
                    };
                    _movimientos.Add(_MateriaPrimaTipoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}