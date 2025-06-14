using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTransferenciaDetalle
    {
        #region Métodos públicos
        public static bool Insertar(invTransferenciaDetalle pTransferenciaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTransferenciaDetalle (idTransferencia, idMovimiento) " +
                                                       "values (" + pTransferenciaDetalle.IdTransferencia + ", " +
                                                               "" + pTransferenciaDetalle.IdMovimiento + ")", pConexion.ConexionZupla);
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTransferenciaDetalle.IdTransferencia, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdTransferencia, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invTransferenciaDetalle " +
                                                       "where idTransferencia = " + pIdTransferencia, pConexion.ConexionZupla);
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

        public static List<invTransferenciaDetalle> BuscarPorTransferencia(int pIdTransferencia, Conexion pConexion)
        {
            List<invTransferenciaDetalle> _ajustes = new List<invTransferenciaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferenciaDetalle " +
                "where idTransferencia = " + pIdTransferencia, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTransferenciaDetalle _TransferenciaDetalle = new invTransferenciaDetalle
                    {
                        IdTransferencia = int.Parse(dr["idTransferencia"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_TransferenciaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTransferenciaDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invTransferenciaDetalle> _ajustes = new List<invTransferenciaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTransferenciaDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTransferenciaDetalle _TransferenciaDetalle = new invTransferenciaDetalle
                    {
                        IdTransferencia = int.Parse(dr["idTransferencia"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_TransferenciaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}