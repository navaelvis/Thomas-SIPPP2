using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosPlanProduccion
    {
        #region Métodos públicos
        public static bool Insertar(proPlanProduccion pPlanProduccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPlanProduccion (idProducto, mes, ano, cantidad, idplanta, idturno, fechaCreacion) " +
                                                       "values (" + pPlanProduccion.IdProducto + ", " +
                                                                "" + (pPlanProduccion.Mes != null ? "" + pPlanProduccion.Mes + "" : "null") + ", " +
                                                                "" + pPlanProduccion.Ano + ", " +
                                                                "" + (pPlanProduccion.Cantidad != null ? "" + pPlanProduccion.Cantidad + "" : "null") + ", " +
                                                                "" + pPlanProduccion.IdPlanta + ", " +
                                                                "" + (pPlanProduccion.IdTurno != null ? "" + pPlanProduccion.IdTurno + "" : "null") + ", " +
                                                                "" + (pPlanProduccion.FechaCreacion.HasValue ? "'" + pPlanProduccion.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPlanProduccion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPlanProduccion pPlanProduccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPlanProduccion " +
                                                       "set idProducto = '" + pPlanProduccion.IdProducto + "', " +
                                                           "mes = " + (pPlanProduccion.Mes != null ? "" + pPlanProduccion.Mes + "" : "null") + ", " +
                                                           "ano = " + pPlanProduccion.Ano + ", " +
                                                           "cantidad = " + (pPlanProduccion.Cantidad != null ? "" + pPlanProduccion.Cantidad + "" : "null") + ", " +
                                                           "idPlanta = " + pPlanProduccion.IdPlanta + ", " +
                                                           "idTurno = " + (pPlanProduccion.IdTurno != null ? "" + pPlanProduccion.IdTurno + "" : "null") + " " +
                                                       "where id = " + pPlanProduccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPlanProduccion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPlanProduccion " +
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

        public static proPlanProduccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, idProducto, mes, ano, cantidad, idplanta, idturno from proPlanProduccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPlanProduccion _PlanProduccion = new proPlanProduccion
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        Mes = dr[2].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        Ano = Int32.Parse(dr[3].ToString()),
                        Cantidad = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        IdPlanta = Int32.Parse(dr[5].ToString()),
                        IdTurno = dr[6].ToString() != "" ? Int32.Parse(dr[6].ToString()) : (int?)null,
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PlanProduccion;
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

        public static List<proPlanProduccion> ObtenerTodos(Conexion pConexion)
        {
            List<proPlanProduccion> _PlanProduccions = new List<proPlanProduccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, idProducto, mes, ano, cantidad, idplanta, idturno from proPlanProduccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proPlanProduccion _PlanProduccion = new proPlanProduccion
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        Mes = dr[2].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        Ano = Int32.Parse(dr[3].ToString()),
                        Cantidad = dr[4].ToString() != "" ? Int32.Parse(dr[4].ToString()) : (int?)null,
                        IdPlanta = Int32.Parse(dr[5].ToString()),
                        IdTurno = dr[6].ToString() != "" ? Int32.Parse(dr[6].ToString()) : (int?)null,
                    };
                    _PlanProduccions.Add(_PlanProduccion);
                }
                return _PlanProduccions;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}