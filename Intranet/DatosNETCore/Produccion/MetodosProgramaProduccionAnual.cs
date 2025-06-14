using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProgramaProduccionAnual
    {
        #region Métodos públicos
        public static bool Insertar(proProgramaProduccionAnual pProgramaProduccionAnual, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProgramaProduccionAnual (ano, mes, idPlanta, idProducto, cantidadEmpacadores, cajas, " +
                                                                                               "fechaCreacion, usuario) " +
                                                       "values (" + pProgramaProduccionAnual.Ano + ", " +
                                                                "" + pProgramaProduccionAnual.Mes + ", " +
                                                                "" + pProgramaProduccionAnual.IdPlanta + ", " +
                                                                "" + pProgramaProduccionAnual.IdProducto + ", " +
                                                                "" + pProgramaProduccionAnual.CantidadEmpacadores + ", " +
                                                                "" + pProgramaProduccionAnual.Cajas + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProgramaProduccionAnual.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProgramaProduccionAnual.IdProducto + "-" + pProgramaProduccionAnual.Mes, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProgramaProduccionAnual pProgramaProduccionAnual, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProgramaProduccionAnual " +
                                                       "set ano = " + pProgramaProduccionAnual.Ano + ", " +
                                                           "mes = " + pProgramaProduccionAnual.Mes + ", " +
                                                           "idPlanta = " + pProgramaProduccionAnual.IdPlanta + ", " +
                                                           "idProducto = " + pProgramaProduccionAnual.IdProducto + ", " +
                                                           "cantidadEmpacadores = " + pProgramaProduccionAnual.CantidadEmpacadores + ", " +
                                                           "cajas = " + pProgramaProduccionAnual.Cajas + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProgramaProduccionAnual.Usuario + "' " +
                                                       "where id = " + pProgramaProduccionAnual.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProgramaProduccionAnual.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProgramaProduccionAnual " +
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

        public static bool BorrarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProgramaProduccionAnual " +
                                                       "where ano = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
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

        public static proProgramaProduccionAnual Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionAnual " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionAnual _programaProduccionDiaria = new proProgramaProduccionAnual
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        CantidadEmpacadores = int.Parse(dr["cantidadEmpacadores"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _programaProduccionDiaria;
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

        public static List<proProgramaProduccionAnual> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionAnual> _programaProduccionDiaria = new List<proProgramaProduccionAnual>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionAnual " +
                                                       "where ano = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionAnual _programa = new proProgramaProduccionAnual
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        CantidadEmpacadores = int.Parse(dr["cantidadEmpacadores"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiaria.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();

                return _programaProduccionDiaria;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionAnual> BuscarPorMesAno(int pMes, int pAno, Conexion pConexion)
        {
            List<proProgramaProduccionAnual> _programaProduccionDiaria = new List<proProgramaProduccionAnual>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionAnual " +
                                                       "where ano = " + pAno + " and mes = " + pMes, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionAnual _programa = new proProgramaProduccionAnual
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        CantidadEmpacadores = int.Parse(dr["cantidadEmpacadores"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiaria.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();

                return _programaProduccionDiaria;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionAnual> BuscarPorMesAnoPlanta(int pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionAnual> _programaProduccionDiaria = new List<proProgramaProduccionAnual>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionAnual " +
                                                       "where ano = " + pAno + " and mes = " + pMes + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionAnual _programa = new proProgramaProduccionAnual
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        CantidadEmpacadores = int.Parse(dr["cantidadEmpacadores"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiaria.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();

                return _programaProduccionDiaria;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionAnual> ObtenerTodos(Conexion pConexion)
        {
            List<proProgramaProduccionAnual> _programaProduccionDiarias = new List<proProgramaProduccionAnual>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProgramaProduccionAnual", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProgramaProduccionAnual _programaProduccionDiaria = new proProgramaProduccionAnual
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Ano = int.Parse(dr["ano"].ToString()),
                        Mes = int.Parse(dr["mes"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        CantidadEmpacadores = int.Parse(dr["cantidadEmpacadores"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiarias.Add(_programaProduccionDiaria);
                }
                return _programaProduccionDiarias;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}