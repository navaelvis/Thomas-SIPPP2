using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosAjusteDetalle
    {
        #region Métodos públicos
        public static bool Insertar(invAjusteDetalle pAjusteDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invAjusteDetalle (idAjuste, idMovimiento) " +
                                                       "values (" + pAjusteDetalle.IdAjuste + ", " +
                                                               "" + pAjusteDetalle.IdMovimiento + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAjusteDetalle.IdAjuste, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdAjuste, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invAjusteDetalle " +
                                                       "where idAjuste = " + pIdAjuste, pConexion.ConexionZupla);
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

        public static List<invAjusteDetalle> BuscarPorAjuste(int pIdAjuste, Conexion pConexion)
        {
            List<invAjusteDetalle> _ajustes = new List<invAjusteDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteDetalle " +
                "where idAjuste = " + pIdAjuste, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invAjusteDetalle _AjusteDetalle = new invAjusteDetalle
                    {
                        IdAjuste = int.Parse(dr["idAjuste"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_AjusteDetalle);
                }
                return _ajustes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invAjusteDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<invAjusteDetalle> _ajustes = new List<invAjusteDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invAjusteDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invAjusteDetalle _AjusteDetalle = new invAjusteDetalle
                    {
                        IdAjuste = int.Parse(dr["idAjuste"].ToString()),
                        IdMovimiento = int.Parse(dr["idMovimiento"].ToString())
                    };
                    _ajustes.Add(_AjusteDetalle);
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