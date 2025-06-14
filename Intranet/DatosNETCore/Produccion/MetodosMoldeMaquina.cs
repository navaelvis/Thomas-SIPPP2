using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosMoldeMaquina
    {
        #region Métodos públicos
        public static bool Insertar(proMoldeMaquina pMoldeMaquina, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMoldeMaquina (idMaquina, idMolde, fechaCreacion) " +
                                                       "values (" + pMoldeMaquina.IdMaquina + ", " +
                                                                "" + pMoldeMaquina.IdMolde + ", " +
                                                                "" + (pMoldeMaquina.FechaCreacion.HasValue ? "'" + pMoldeMaquina.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMoldeMaquina.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMoldeMaquina pMoldeMaquina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMoldeMaquina " +
                                                       "set idMaquina = " + pMoldeMaquina.IdMaquina + ", " +
                                                           "idMolde = " + pMoldeMaquina.IdMolde + " " +
                                                       "where id = " + pMoldeMaquina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMoldeMaquina.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proMoldeMaquina " +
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

        public static bool BorrarPorMaquina(int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proMoldeMaquina " +
                                                       "where idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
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

        public static bool BorrarPorMaquinaMolde(int pIdMaquina, int pIdMolde, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proMoldeMaquina " +
                                                       "where idMaquina = " + pIdMaquina + " and " +
                                                             "idMolde = " + pIdMolde + "", pConexion.ConexionZupla);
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

        public static proMoldeMaquina Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idMaquina, idMolde from proMoldeMaquina " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMoldeMaquina _MoldeMaquina = new proMoldeMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        IdMolde = Int32.Parse(dr[2].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MoldeMaquina;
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

        public static List<proMoldeMaquina> ObtenerTodos(Conexion pConexion)
        {
            List<proMoldeMaquina> _MoldeMaquinas = new List<proMoldeMaquina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idMaquina, idMolde from proMoldeMaquina", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMoldeMaquina _MoldeMaquina = new proMoldeMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdMaquina = Int32.Parse(dr[1].ToString()),
                        IdMolde = Int32.Parse(dr[2].ToString())
                    };
                    _MoldeMaquinas.Add(_MoldeMaquina);
                }
                return _MoldeMaquinas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}