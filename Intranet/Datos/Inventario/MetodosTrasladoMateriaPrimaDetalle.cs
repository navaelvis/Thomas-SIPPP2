using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTrasladoMateriaPrimaDetalle
    {
        #region Métodos públicos
        public static bool Insertar(invTrasladoMateriaPrimaDetalle pTrasladoMateriaPrimaDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTrasladoMateriaPrimaDetalle (idTrasladoMateriaPrima, idMovimientoMateriaPrimaEntrada, " +
                                                                "idMovimientoMateriaPrimaSalida, idTipoMateriaPrima, numeroItem, estibas, sacos, cubigbag, " +
                                                                "cantidad, idLote) " +
                                                       "values (" + pTrasladoMateriaPrimaDetalle.IdTrasladoMateriaPrima + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.IdMovimientoMateriaPrimaEntrada + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.IdMovimientoMateriaPrimaSalida + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.IdTipoMateriaPrima + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.NumeroItem + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.Estibas.ToString().Replace(",", ".") + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.Sacos.ToString().Replace(",", ".") + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.Cubigbag.ToString().Replace(",", ".") + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.Cantidad.ToString().Replace(",", ".") + ", " +
                                                               "" + pTrasladoMateriaPrimaDetalle.IdLote + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTrasladoMateriaPrimaDetalle.IdTrasladoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdTrasladoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invTrasladoMateriaPrimaDetalle " +
                                                       "where idTrasladoMateriaPrima = " + pIdTrasladoMateriaPrima, pConexion.ConexionZupla);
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

        public static List<invTrasladoMateriaPrimaDetalle> BuscarPorTrasladoMateriaPrima(int pIdTrasladoMateriaPrima, Conexion pConexion)
        {
            List<invTrasladoMateriaPrimaDetalle> _ajustes = new List<invTrasladoMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTrasladoMateriaPrimaDetalle " +
                "where idTrasladoMateriaPrima = " + pIdTrasladoMateriaPrima, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTrasladoMateriaPrimaDetalle _TrasladoMateriaPrimaDetalle = new invTrasladoMateriaPrimaDetalle
                    {
                        IdTrasladoMateriaPrima = int.Parse(dr["idTrasladoMateriaPrima"].ToString()),
                        IdMovimientoMateriaPrimaEntrada = int.Parse(dr["IdMovimientoMateriaPrimaEntrada"].ToString()),
                        IdMovimientoMateriaPrimaSalida = int.Parse(dr["IdMovimientoMateriaPrimaSalida"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Sacos = decimal.Parse(dr["sacos"].ToString()),
                        Cubigbag = decimal.Parse(dr["cubigbag"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString())
                    };
                    _ajustes.Add(_TrasladoMateriaPrimaDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTrasladoMateriaPrimaDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invTrasladoMateriaPrimaDetalle> _ajustes = new List<invTrasladoMateriaPrimaDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTrasladoMateriaPrimaDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTrasladoMateriaPrimaDetalle _TrasladoMateriaPrimaDetalle = new invTrasladoMateriaPrimaDetalle
                    {
                        IdTrasladoMateriaPrima = int.Parse(dr["idTrasladoMateriaPrima"].ToString()),
                        IdMovimientoMateriaPrimaEntrada = int.Parse(dr["IdMovimientoMateriaPrimaEntrada"].ToString()),
                        IdMovimientoMateriaPrimaSalida = int.Parse(dr["IdMovimientoMateriaPrimaSalida"].ToString()),
                        IdTipoMateriaPrima = int.Parse(dr["idTipoMateriaPrima"].ToString()),
                        NumeroItem = int.Parse(dr["numeroItem"].ToString()),
                        Estibas = decimal.Parse(dr["Estibas"].ToString()),
                        Sacos = decimal.Parse(dr["sacos"].ToString()),
                        Cubigbag = decimal.Parse(dr["cubigbag"].ToString()),
                        Cantidad = decimal.Parse(dr["cantidad"].ToString()),
                        IdLote = int.Parse(dr["idLote"].ToString())
                    };
                    _ajustes.Add(_TrasladoMateriaPrimaDetalle);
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