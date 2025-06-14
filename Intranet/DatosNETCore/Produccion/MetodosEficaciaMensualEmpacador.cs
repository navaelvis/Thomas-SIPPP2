using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosEficaciaMensualEmpacador
    {
        #region Métodos públicos
        public static bool Insertar(proEficaciaMensualEmpacador pEficaciaMensualEmpacador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proEficaciaMensualEmpacador (idTrabajador, mes, ano, eficacia, fechaCreacion, usuario) " +
                                                       "values (" + pEficaciaMensualEmpacador.IdTrabajador + ", " +
                                                                "" + pEficaciaMensualEmpacador.Mes + ", " +
                                                                "" + pEficaciaMensualEmpacador.Ano + ", " +
                                                                "" + pEficaciaMensualEmpacador.Eficacia.ToString().Replace(',', '.') + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pEficaciaMensualEmpacador.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pEficaciaMensualEmpacador.IdTrabajador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proEficaciaMensualEmpacador pEficaciaMensualEmpacador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proEficaciaMensualEmpacador " +
                                                       "set idTrabajador = " + pEficaciaMensualEmpacador.IdTrabajador + ", " +
                                                           "mes = " + pEficaciaMensualEmpacador.Mes + ", " +
                                                           "ano = " + pEficaciaMensualEmpacador.Ano + ", " +
                                                           "eficacia = " + pEficaciaMensualEmpacador.Eficacia.ToString().Replace(',', '.') + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pEficaciaMensualEmpacador.Usuario + "' " +
                                                       "where id = " + pEficaciaMensualEmpacador.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pEficaciaMensualEmpacador.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proEficaciaMensualEmpacador " +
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

        public static List<proEficaciaMensualEmpacador> ObtenerTodos(Conexion pConexion)
        {
            List<proEficaciaMensualEmpacador> _EficaciaMensualEmpacadors = new List<proEficaciaMensualEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proEficaciaMensualEmpacador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proEficaciaMensualEmpacador _EficaciaMensualEmpacador = new proEficaciaMensualEmpacador
                    {
                        IdTrabajador = int.Parse(dr["idTrabajador"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Eficacia = decimal.Parse(dr["eficacia"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _EficaciaMensualEmpacadors.Add(_EficaciaMensualEmpacador);
                }
                return _EficaciaMensualEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}