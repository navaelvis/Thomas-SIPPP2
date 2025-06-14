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
    public partial class MetodosRequisicionDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invRequisicionDetalle pRequisicionDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invRequisicionDetalle (idRequisicion, idMovimiento) " +
                                                       "values (" + pRequisicionDetalle.IdRequisicion + ", " +
                                                               "" + pRequisicionDetalle.IdMovimiento + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicionDetalle.IdRequisicion, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdRequisicion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionDetalle " +
                                                       "where idRequisicion = " + pIdRequisicion, pConexion.ConexionZupla);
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

        public static List<invRequisicionDetalle> BuscarPorRequisicion(int pIdRequisicion, Conexion pConexion)
        {
            List<invRequisicionDetalle> _ajustes = new List<invRequisicionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionDetalle " +
                "where idRequisicion = " + pIdRequisicion, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionDetalle _RequisicionDetalle = new invRequisicionDetalle
                    {
                        IdRequisicion = int.Parse(dr["idRequisicion"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_RequisicionDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static invRequisicionDetalle BuscarPorMovimeinto(int pIdMovimiento, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionDetalle " +
                "where idMovimiento = " + pIdMovimiento, pConexion.ConexionZupla);
            try
            {
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionDetalle _RequisicionDetalle = new invRequisicionDetalle
                    {
                        IdRequisicion = int.Parse(dr["idRequisicion"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    dr.Close();

                    return _RequisicionDetalle;
                }
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionDetalle> ObtenerTodos()
        {
            List<invRequisicionDetalle> _ajustes = new List<invRequisicionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionDetalle", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionDetalle _RequisicionDetalle = new invRequisicionDetalle
                    {
                        IdRequisicion = int.Parse(dr["idRequisicion"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_RequisicionDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invRequisicionDetalle> _ajustes = new List<invRequisicionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invRequisicionDetalle _RequisicionDetalle = new invRequisicionDetalle
                    {
                        IdRequisicion = int.Parse(dr["idRequisicion"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_RequisicionDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con Transacción
        public static bool BorrarPorMovimiento(int pIdMovimiento, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionDetalle " +
                                                       "where IdMovimiento = " + pIdMovimiento, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorBorrandoRegistro, pIdMovimiento, ex.Message));
            }
            return false;
        }
        #endregion
    }
}