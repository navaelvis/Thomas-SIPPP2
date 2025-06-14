using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionSemanalOperador
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionSemanalOperador pProduccionSemanalOperador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionSemanalOperador (idProduccionSemanal, idOperador, fechaCreacion) " +
                                                       "values (" + pProduccionSemanalOperador.IdProduccionSemanal + ", " +
                                                                "" + pProduccionSemanalOperador.IdOperador + "" + ", " +
                                                                "" + (pProduccionSemanalOperador.FechaCreacion.HasValue ? "'" + pProduccionSemanalOperador.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionSemanalOperador.IdProduccionSemanal + ":" + pProduccionSemanalOperador.IdOperador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        [Obsolete]
        public static bool Actualizar(proProduccionSemanalOperador pProduccionSemanalOperador, Conexion pConexion)
        {
            //MySqlCommand comActualizar = new MySqlCommand("update proProduccionSemanalOperador " +
            //                                           "set cajasProducidas = '" + (pProduccionSemanalOperador.CajasProducidas != null ? "" + pProduccionSemanalOperador.CajasProducidas.ToString().Replace(',', '.') + "" : "null") + "' " +
            //                                           "where idProduccionSemanal = " + pProduccionSemanalOperador.IdProduccionSemanal + " and " +
            //                                                 "idOperador = " + pProduccionSemanalOperador.IdOperador + "", pConexion.ConexionZupla);
            //try
            //{
            //    if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Open)
            //        pConexion.ConexionZupla.Open();
            //    int i = comActualizar.ExecuteNonQuery();
            //    if (i > 0)
            //        return true;
            //}
            //catch (Exception ex)
            //{
            //    pConexion.ConexionZupla.Close();
            //    throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionSemanalOperador.IdProduccionSemanal + ":" + pProduccionSemanalOperador.IdOperador, ex.Message));
            //}
            //finally
            //{
            //    if (pConexion.ConexionZupla.State != System.Data.ConnectionState.Closed)
            //        pConexion.ConexionZupla.Close();
            //}
            return false;
        }

        public static bool Borrar(int pIdProduccionSemanal, int pIdOperador, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionSemanalOperador " +
                                                       "where idProduccionSemanal = " + pIdProduccionSemanal + " and " +
                                                             "idOperador = " + pIdOperador + "", pConexion.ConexionZupla);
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

        public static proProduccionSemanalOperador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idProduccionSemanal, idOperador from proProduccionSemanalOperador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionSemanalOperador _ProduccionSemanalOperador = new proProduccionSemanalOperador
                    {
                        IdProduccionSemanal = Int32.Parse(dr[0].ToString()),
                        IdOperador = Int32.Parse(dr[1].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionSemanalOperador;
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

        public static List<proProduccionSemanalOperador> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionSemanalOperador> _ProduccionSemanalOperadors = new List<proProduccionSemanalOperador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccionSemanal, idOperador from proProduccionSemanalOperador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionSemanalOperador _ProduccionSemanalOperador = new proProduccionSemanalOperador
                    {
                        IdProduccionSemanal = Int32.Parse(dr[0].ToString()),
                        IdOperador = Int32.Parse(dr[1].ToString())
                    };
                    _ProduccionSemanalOperadors.Add(_ProduccionSemanalOperador);
                }
                return _ProduccionSemanalOperadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}