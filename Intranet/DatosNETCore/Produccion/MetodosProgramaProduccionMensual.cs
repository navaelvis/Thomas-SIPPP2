using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProgramaProduccionMensual
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProgramaProduccionMensual pProgramaProduccionMensual, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProgramaProduccionMensual (ano, mes, idProducto, idMaquina, fechaCreacion, " +
                                                                                                 "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                                                                 "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                                                                 "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                                                                 "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                                                                 "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                                                                 "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                                                                 "idPlanta) " +
                                                       "values (" + pProgramaProduccionMensual.Ano + ", " +
                                                                "" + pProgramaProduccionMensual.Mes + ", " +
                                                                "" + pProgramaProduccionMensual.IdProducto + ", " +
                                                                "" + pProgramaProduccionMensual.IdMaquina + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "" + (pProgramaProduccionMensual.CajasSemana1.HasValue ? pProgramaProduccionMensual.CajasSemana1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.CajasSemana2.HasValue ? pProgramaProduccionMensual.CajasSemana2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.CajasSemana3.HasValue ? pProgramaProduccionMensual.CajasSemana3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.CajasSemana4.HasValue ? pProgramaProduccionMensual.CajasSemana4.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.CajasSemana5.HasValue ? pProgramaProduccionMensual.CajasSemana5.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana1T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana1T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana1T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana2T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana2T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana2T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana3T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana3T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana3T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana4T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana4T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana4T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana5T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T1.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana5T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T2.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.EmpacadoresSemana5T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T3.Value.ToString() : "null") + ", " +
                                                                "" + (pProgramaProduccionMensual.IdPlanta.HasValue ? pProgramaProduccionMensual.IdPlanta.Value.ToString() : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProgramaProduccionMensual.IdProducto + "-" + pProgramaProduccionMensual.IdMaquina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProgramaProduccionMensual pProgramaProduccionMensual, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProgramaProduccionMensual " +
                                                       "set ano = " + pProgramaProduccionMensual.Ano + ", " +
                                                           "mes = " + pProgramaProduccionMensual.Mes + ", " +
                                                           "idProducto = " + pProgramaProduccionMensual.IdProducto + ", " +
                                                           "idMaquina = " + pProgramaProduccionMensual.IdMaquina + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "cajasSemana1 = " + (pProgramaProduccionMensual.CajasSemana1.HasValue ? pProgramaProduccionMensual.CajasSemana1.Value.ToString() : "null") + ", " +
                                                           "cajasSemana2 = " + (pProgramaProduccionMensual.CajasSemana2.HasValue ? pProgramaProduccionMensual.CajasSemana2.Value.ToString() : "null") + ", " +
                                                           "cajasSemana3 = " + (pProgramaProduccionMensual.CajasSemana3.HasValue ? pProgramaProduccionMensual.CajasSemana3.Value.ToString() : "null") + ", " +
                                                           "cajasSemana4 = " + (pProgramaProduccionMensual.CajasSemana4.HasValue ? pProgramaProduccionMensual.CajasSemana4.Value.ToString() : "null") + ", " +
                                                           "cajasSemana5 = " + (pProgramaProduccionMensual.CajasSemana5.HasValue ? pProgramaProduccionMensual.CajasSemana5.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana1T1 = " + (pProgramaProduccionMensual.EmpacadoresSemana1T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T1.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana1T2 = " + (pProgramaProduccionMensual.EmpacadoresSemana1T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T2.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana1T3 = " + (pProgramaProduccionMensual.EmpacadoresSemana1T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana1T3.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana2T1 = " + (pProgramaProduccionMensual.EmpacadoresSemana2T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T1.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana2T2 = " + (pProgramaProduccionMensual.EmpacadoresSemana2T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T2.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana2T3 = " + (pProgramaProduccionMensual.EmpacadoresSemana2T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana2T3.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana3T1 = " + (pProgramaProduccionMensual.EmpacadoresSemana3T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T1.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana3T2 = " + (pProgramaProduccionMensual.EmpacadoresSemana3T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T2.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana3T3 = " + (pProgramaProduccionMensual.EmpacadoresSemana3T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana3T3.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana4T1 = " + (pProgramaProduccionMensual.EmpacadoresSemana4T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T1.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana4T2 = " + (pProgramaProduccionMensual.EmpacadoresSemana4T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T2.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana4T3 = " + (pProgramaProduccionMensual.EmpacadoresSemana4T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana4T3.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana5T1 = " + (pProgramaProduccionMensual.EmpacadoresSemana5T1.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T1.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana5T2 = " + (pProgramaProduccionMensual.EmpacadoresSemana5T2.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T2.Value.ToString() : "null") + ", " +
                                                           "empacadoresSemana5T3 = " + (pProgramaProduccionMensual.EmpacadoresSemana5T3.HasValue ? pProgramaProduccionMensual.EmpacadoresSemana5T3.Value.ToString() : "null") + ", " +
                                                           "idPlanta = " + (pProgramaProduccionMensual.IdPlanta.HasValue ? pProgramaProduccionMensual.IdPlanta.Value.ToString() : "null") + " " +
                                                       "where id = " + pProgramaProduccionMensual.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProgramaProduccionMensual.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProgramaProduccionMensual " +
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

        public static proProgramaProduccionMensual Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionMensual _programaProduccionMensual = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _programaProduccionMensual;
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

        public static List<proProgramaProduccionMensual> BuscarPorAno(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionMensual> _programaProduccionMensual = new List<proProgramaProduccionMensual>();
            MySqlCommand comBuscar = new MySqlCommand("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual " +
                                                       "where ano = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionMensual _programa = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _programaProduccionMensual.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();

                return _programaProduccionMensual;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionMensual> BuscarPorMesAno(int pMes, int pAno, Conexion pConexion)
        {
            List<proProgramaProduccionMensual> _programaProduccionMensual = new List<proProgramaProduccionMensual>();
            MySqlCommand comBuscar = new MySqlCommand("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual " +
                                                       "where ano = " + pAno + " and mes = " + pMes, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionMensual _programa = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _programaProduccionMensual.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();

                return _programaProduccionMensual;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionMensual> BuscarPorMesAnoPlanta(int pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionMensual> _programaProduccionMensual = new List<proProgramaProduccionMensual>();
            MySqlCommand comBuscar = new MySqlCommand("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual " +
                                                       "where ano = " + pAno + " and mes = " + pMes + " and idPlanta = " + pIdPlanta, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionMensual _programa = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _programaProduccionMensual.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();

                return _programaProduccionMensual;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionMensual> BuscarPorMesAnoPlanta(int pMes, int pAno, int pIdPlanta)
        {
            List<proProgramaProduccionMensual> _programaProduccionMensual = new List<proProgramaProduccionMensual>();
            MySqlCommand comBuscar = new MySqlCommand("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual " +
                                                       "where ano = " + pAno + " and mes = " + pMes + " and idPlanta = " + pIdPlanta, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionMensual _programa = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _programaProduccionMensual.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();

                return _programaProduccionMensual;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionMensual> ObtenerTodos(Conexion pConexion)
        {
            List<proProgramaProduccionMensual> _programaProduccionMensuals = new List<proProgramaProduccionMensual>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, ano, mes, idProducto, idMaquina, fechaCreacion, fechaModificacion, " +
                                                            "cajasSemana1, cajasSemana2, cajasSemana3, cajasSemana4, cajasSemana5, " +
                                                            "empacadoresSemana1T1, empacadoresSemana1T2, empacadoresSemana1T3, " +
                                                            "empacadoresSemana2T1, empacadoresSemana2T2, empacadoresSemana2T3, " +
                                                            "empacadoresSemana3T1, empacadoresSemana3T2, empacadoresSemana3T3, " +
                                                            "empacadoresSemana4T1, empacadoresSemana4T2, empacadoresSemana4T3, " +
                                                            "empacadoresSemana5T1, empacadoresSemana5T2, empacadoresSemana5T3, " +
                                                            "idPlanta from proProgramaProduccionMensual", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProgramaProduccionMensual _programaProduccionMensual = new proProgramaProduccionMensual
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CajasSemana1 = dr["cajasSemana1"].ToString() != "" ? int.Parse(dr["cajasSemana1"].ToString()) : (int?)null,
                        CajasSemana2 = dr["cajasSemana2"].ToString() != "" ? int.Parse(dr["cajasSemana2"].ToString()) : (int?)null,
                        CajasSemana3 = dr["cajasSemana3"].ToString() != "" ? int.Parse(dr["cajasSemana3"].ToString()) : (int?)null,
                        CajasSemana4 = dr["cajasSemana4"].ToString() != "" ? int.Parse(dr["cajasSemana4"].ToString()) : (int?)null,
                        CajasSemana5 = dr["cajasSemana5"].ToString() != "" ? int.Parse(dr["cajasSemana5"].ToString()) : (int?)null,
                        EmpacadoresSemana1T1 = dr["empacadoresSemana1T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T1"].ToString()) : (int?)null,
                        EmpacadoresSemana1T2 = dr["empacadoresSemana1T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T2"].ToString()) : (int?)null,
                        EmpacadoresSemana1T3 = dr["empacadoresSemana1T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana1T3"].ToString()) : (int?)null,
                        EmpacadoresSemana2T1 = dr["empacadoresSemana2T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T1"].ToString()) : (int?)null,
                        EmpacadoresSemana2T2 = dr["empacadoresSemana2T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T2"].ToString()) : (int?)null,
                        EmpacadoresSemana2T3 = dr["empacadoresSemana2T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana2T3"].ToString()) : (int?)null,
                        EmpacadoresSemana3T1 = dr["empacadoresSemana3T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T1"].ToString()) : (int?)null,
                        EmpacadoresSemana3T2 = dr["empacadoresSemana3T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T2"].ToString()) : (int?)null,
                        EmpacadoresSemana3T3 = dr["empacadoresSemana3T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana3T3"].ToString()) : (int?)null,
                        EmpacadoresSemana4T1 = dr["empacadoresSemana4T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T1"].ToString()) : (int?)null,
                        EmpacadoresSemana4T2 = dr["empacadoresSemana4T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T2"].ToString()) : (int?)null,
                        EmpacadoresSemana4T3 = dr["empacadoresSemana4T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana4T3"].ToString()) : (int?)null,
                        EmpacadoresSemana5T1 = dr["empacadoresSemana5T1"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T1"].ToString()) : (int?)null,
                        EmpacadoresSemana5T2 = dr["empacadoresSemana5T2"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T2"].ToString()) : (int?)null,
                        EmpacadoresSemana5T3 = dr["empacadoresSemana5T3"].ToString() != "" ? int.Parse(dr["empacadoresSemana5T3"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null
                    };
                    _programaProduccionMensuals.Add(_programaProduccionMensual);
                }
                return _programaProduccionMensuals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}