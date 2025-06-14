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
    public partial class MetodosProgramaProduccionDiaria
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProgramaProduccionDiaria pProgramaProduccionDiaria, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProgramaProduccionDiaria (idplanta, idProducto, idMaquina, fecha, fechaCreacion, " +
                                                                                                "cajas, aprobado, usuarioQueAprueba, usuario) " +
                                                       "values (" + pProgramaProduccionDiaria.IdPlanta + ", " +
                                                                "" + pProgramaProduccionDiaria.IdProducto + ", " +
                                                                "" + pProgramaProduccionDiaria.IdMaquina + ", " +
                                                                "'" + pProgramaProduccionDiaria.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "" + pProgramaProduccionDiaria.Cajas + ", " +
                                                                "" + (pProgramaProduccionDiaria.Aprobado ? "1" : "0") + ", " +
                                                                "'" + pProgramaProduccionDiaria.UsuarioQueAprueba + "', " +
                                                                "'" + pProgramaProduccionDiaria.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProgramaProduccionDiaria.IdProducto + "-" + pProgramaProduccionDiaria.IdMaquina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProgramaProduccionDiaria pProgramaProduccionDiaria, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProgramaProduccionDiaria " +
                                                       "set idPlanta = " + pProgramaProduccionDiaria.IdPlanta + ", " +
                                                           "idProducto = " + pProgramaProduccionDiaria.IdProducto + ", " +
                                                           "IdMaquina = " + pProgramaProduccionDiaria.IdMaquina + ", " +
                                                           "fecha = '" + pProgramaProduccionDiaria.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "cajas = " + pProgramaProduccionDiaria.Cajas + ", " +
                                                           "aprobado = " + (pProgramaProduccionDiaria.Aprobado ? "1" : "0") + ", " +
                                                           "UsuarioQueAprueba = '" + pProgramaProduccionDiaria.UsuarioQueAprueba + "', " +
                                                           "usuario = '" + pProgramaProduccionDiaria.Usuario + "' " +
                                                       "where id = " + pProgramaProduccionDiaria.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProgramaProduccionDiaria.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProgramaProduccionDiaria " +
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

        public static bool BorrarPorMesPlanta(int pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProgramaProduccionDiaria " +
                                                      "where year(fecha) = " + pAno + " and month(fecha) = " + pMes + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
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

        public static bool Aprobar(proProgramaProduccionDiaria pAjuste, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProgramaProduccionDiaria " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pAjuste.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAjuste.Usuario + "' " +
                                                       "where id = " + pAjuste.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                if (pEnTransaccion)
                    comActualizar.Transaction = pConexion.TransaccionZupla;
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                    return true;
                else
                {
                    pConexion.CancelarTransaccionZupla();
                    pConexion.CerrarTrasaccionZupla();
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (!pEnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAjuste.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pEnTransaccion) pConexion.ConexionZupla.Close();
            }
        }

        public static proProgramaProduccionDiaria Buscar(int pId, Conexion pConexion, bool pEntransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionDiaria " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionDiaria _programaProduccionDiaria = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if(!pEntransaccion)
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

        public static List<proProgramaProduccionDiaria> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionDiaria> _programaProduccionDiaria = new List<proProgramaProduccionDiaria>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionDiaria " +
                                                       "where year(fecha) = " + pAno + " and idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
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

        public static List<proProgramaProduccionDiaria> BuscarPorMesAno(int pMes, int pAno, Conexion pConexion)
        {
            List<proProgramaProduccionDiaria> _programaProduccionDiaria = new List<proProgramaProduccionDiaria>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionDiaria " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + pMes, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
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

        public static List<proProgramaProduccionDiaria> BuscarPorMesAnoPlanta(int pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProgramaProduccionDiaria> _programaProduccionDiaria = new List<proProgramaProduccionDiaria>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionDiaria " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + pMes + " and idPlanta = " + pIdPlanta, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiaria.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();

                return _programaProduccionDiaria;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionDiaria> BuscarPorMesAnoPlanta(int pMes, int pAno, int pIdPlanta)
        {
            List<proProgramaProduccionDiaria> _programaProduccionDiaria = new List<proProgramaProduccionDiaria>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProgramaProduccionDiaria " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + pMes + " and idPlanta = " + pIdPlanta, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _programaProduccionDiaria.Add(_programa);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();

                return _programaProduccionDiaria;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProgramaProduccionDiaria> ObtenerTodos(Conexion pConexion)
        {
            List<proProgramaProduccionDiaria> _programaProduccionDiarias = new List<proProgramaProduccionDiaria>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProgramaProduccionDiaria", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProgramaProduccionDiaria _programaProduccionDiaria = new proProgramaProduccionDiaria
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        UsuarioQueAprueba = dr["usuarioQueAprueba"].ToString(),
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

        #region Métodos públicos con Transacción
        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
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