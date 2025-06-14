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
    public partial class MetodosRequisicionMateriaPrimaDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invRequisicionMateriaPrimaDetalle pRequisicionMateriaPrimaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invRequisicionMateriaPrimaDetalle (idRequisicionMateriaPrima, idMovimientoMateriaPrima) " +
                                                       "values (" + pRequisicionMateriaPrimaDetalle.IdRequisicionMateriaPrima + ", " +
                                                               "" + pRequisicionMateriaPrimaDetalle.IdMovimiento + ")", pConexion.ConexionZupla);
            try
            {
                if(pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicionMateriaPrimaDetalle.IdRequisicionMateriaPrima, ex.Message));
            }
            return false;
        }

        public static bool Borrar(int pIdRequisicionMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionMateriaPrimaDetalle " +
                                                       "where idRequisicionMateriaPrima = " + pIdRequisicionMateriaPrima, pConexion.ConexionZupla);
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

        public static List<invRequisicionMateriaPrimaDetalle> BuscarPorRequisicion(int pIdRequisicionMateriaPrima, Conexion pConexion)
        {
            List<invRequisicionMateriaPrimaDetalle> _ajustes = new List<invRequisicionMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalle " +
                "where idRequisicionMateriaPrima = " + pIdRequisicionMateriaPrima, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalle _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = int.Parse(dr["idRequisicionMateriaPrima"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimientoMateriaPrima"].ToString())
                    };
                    _ajustes.Add(_RequisicionMateriaPrimaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionMateriaPrimaDetalle> ObtenerTodos()
        {
            List<invRequisicionMateriaPrimaDetalle> _ajustes = new List<invRequisicionMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalle", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalle _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = int.Parse(dr["idRequisicionMateriaPrima"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimientoMateriaPrima"].ToString())
                    };
                    _ajustes.Add(_RequisicionMateriaPrimaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionMateriaPrimaDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invRequisicionMateriaPrimaDetalle> _ajustes = new List<invRequisicionMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrimaDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrimaDetalle _RequisicionMateriaPrimaDetalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = int.Parse(dr["idRequisicionMateriaPrima"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimientoMateriaPrima"].ToString())
                    };
                    _ajustes.Add(_RequisicionMateriaPrimaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con transacción
        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionMateriaPrimaDetalle " +
                                                       "where idRequisicionMateriaPrima = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;

            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ImposibleEliminar, pId, ex.Message));
            }
            return false;
        }
        #endregion
    }
}