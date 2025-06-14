using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosAjusteMateriaPrimaDetalle
    {
        #region Métodos públicos
        public static bool Insertar(invAjusteMateriaPrimaDetalle pAjusteMateriaPrimaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invAjusteMateriaPrimaDetalle (idAjusteMateriaPrima, idMovimientoMateriaPrima) " +
                                                       "values (" + pAjusteMateriaPrimaDetalle.IdAjusteMateriaPrima + ", " +
                                                               "" + pAjusteMateriaPrimaDetalle.IdMovimientoMateriaPrima + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAjusteMateriaPrimaDetalle.IdAjusteMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdAjusteMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invAjusteMateriaPrimaDetalle " +
                                                       "where idAjusteMateriaPrima = " + pIdAjusteMateriaPrima, pConexion.ConexionZupla);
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

        public static List<invAjusteMateriaPrimaDetalle> BuscarPorAjusteMateriaPrima(int pIdAjusteMateriaPrima, Conexion pConexion)
        {
            List<invAjusteMateriaPrimaDetalle> _ajustes = new List<invAjusteMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrimaDetalle " +
                "where idAjusteMateriaPrima = " + pIdAjusteMateriaPrima, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrimaDetalle _AjusteMateriaPrimaDetalle = new invAjusteMateriaPrimaDetalle
                    {
                        IdAjusteMateriaPrima = int.Parse(dr["idAjusteMateriaPrima"].ToString()),
                        IdMovimientoMateriaPrima = int.Parse(dr["idMovimientoMateriaPrima"].ToString())
                    };
                    _ajustes.Add(_AjusteMateriaPrimaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjusteMateriaPrimaDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invAjusteMateriaPrimaDetalle> _ajustes = new List<invAjusteMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteMateriaPrimaDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAjusteMateriaPrimaDetalle _AjusteMateriaPrimaDetalle = new invAjusteMateriaPrimaDetalle
                    {
                        IdAjusteMateriaPrima = int.Parse(dr["idAjusteMateriaPrima"].ToString()),
                        IdMovimientoMateriaPrima = int.Parse(dr["idMovimientoMateriaPrima"].ToString())
                    };
                    _ajustes.Add(_AjusteMateriaPrimaDetalle);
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