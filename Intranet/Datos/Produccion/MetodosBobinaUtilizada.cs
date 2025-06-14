using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Produccion
{
    public partial class MetodosBobinaUtilizada
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proBobinaUtilizada pBobinaUtilizada, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proBobinaUtilizada (fecha, numeroDeBobina, idTurno, idMaquina, idOperador, idOperador2, idOperador3, idProduccion, pesoDeCaja, " +
                                                                                       "anchoDeLamina, espesor, diametro, pnc, " +
                                                                                       "fechaDeBobina, idTurnoDeBobina, idOperadorDeBobina, " +
                                                                                       "aprobado, horaDeRollo, produccionDeRollo, horaDeParada, tiempoDeParada, continuidadDeBobina, finDeLamina, cambioPorDefecto, concesion, " +
                                                                                       "fechaCreacion,  usuario) " +
                                                       "values ('" + pBobinaUtilizada.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pBobinaUtilizada.NumeroBobina + "', " +
                                                               "" + pBobinaUtilizada.IdTurno + ", " +
                                                               "" + pBobinaUtilizada.IdMaquina + ", " +
                                                               "" + pBobinaUtilizada.IdOperador + ", " +
                                                               "" + (pBobinaUtilizada.IdOperador2.HasValue ? "" + pBobinaUtilizada.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.IdOperador3.HasValue ? "" + pBobinaUtilizada.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.IdProduccion.HasValue ? "" + pBobinaUtilizada.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.PesoCaja.HasValue ? "" + pBobinaUtilizada.PesoCaja.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.AnchoDeLamina.HasValue ? "" + pBobinaUtilizada.AnchoDeLamina.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.Espesor.HasValue ? "" + pBobinaUtilizada.Espesor.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.Diametro.HasValue ? "" + pBobinaUtilizada.Diametro.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.PNC ? "1" : "0") + ", " +
                                                               "'" + pBobinaUtilizada.FechaDeBobina.ToString("yyyy-MM-dd") + "', " +
                                                               "" + pBobinaUtilizada.IdTurnoDeBobina + ", " +
                                                               "" + pBobinaUtilizada.IdOperadorDeBobina + ", " +
                                                               "" + (pBobinaUtilizada.Aprobado ? "1" : "0") + ", " +
                                                               "" + (pBobinaUtilizada.HoraDeRollo.HasValue ? "'" + pBobinaUtilizada.HoraDeRollo.Value.ToString() + "'" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.ProduccionDeRollo.HasValue ? pBobinaUtilizada.ProduccionDeRollo.Value.ToString() : "null") + ", " +
                                                               "" + (pBobinaUtilizada.HoraDeParada.HasValue ? "'" + pBobinaUtilizada.HoraDeParada.Value.ToString() + "'" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.TiempoDeParada.HasValue ? "'" + pBobinaUtilizada.TiempoDeParada.Value.ToString() + "'" : "null") + ", " +
                                                               "" + (pBobinaUtilizada.ContinuidadDeBobina ? "1" : "0") + ", " +
                                                               "" + (pBobinaUtilizada.FinDeLamina ? "1" : "0") + ", " +
                                                               "" + (pBobinaUtilizada.CambioPorDefecto ? "1" : "0") + ", " +
                                                               "" + (pBobinaUtilizada.Concesion ? "1" : "0") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pBobinaUtilizada.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pBobinaUtilizada.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proBobinaUtilizada pBobinaUtilizada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proBobinaUtilizada " +
                                                       "set fecha = '" + pBobinaUtilizada.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "numeroDeBobina = '" + pBobinaUtilizada.NumeroBobina + "', " +
                                                           "idTurno = " + pBobinaUtilizada.IdTurno + ", " +
                                                           "idMaquina = " + pBobinaUtilizada.IdMaquina + ", " +
                                                           "idOperador = " + pBobinaUtilizada.IdOperador + ", " +
                                                           "idOperador2 = " + (pBobinaUtilizada.IdOperador2.HasValue ? "" + pBobinaUtilizada.IdOperador2.Value.ToString() + "" : "null") + ", " +
                                                           "idOperador3 = " + (pBobinaUtilizada.IdOperador3.HasValue ? "" + pBobinaUtilizada.IdOperador3.Value.ToString() + "" : "null") + ", " +
                                                           "idProduccion = " + (pBobinaUtilizada.IdProduccion.HasValue ? pBobinaUtilizada.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "pesoDeCaja = " + (pBobinaUtilizada.PesoCaja.HasValue ? "" + pBobinaUtilizada.PesoCaja.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                           "AnchoDeLamina = " + (pBobinaUtilizada.AnchoDeLamina.HasValue ? "" + pBobinaUtilizada.AnchoDeLamina.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                           "Espesor = " + (pBobinaUtilizada.Espesor.HasValue ? "" + pBobinaUtilizada.Espesor.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                           "Diametro = " + (pBobinaUtilizada.Diametro.HasValue ? "" + pBobinaUtilizada.Diametro.Value.ToString().Replace(",", ".") + "" : "null") + ", " +
                                                           "PNC = " + (pBobinaUtilizada.PNC ? "1" : "0") + ", " +
                                                           "fechaDeBobina =  '" + pBobinaUtilizada.FechaDeBobina.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurnoDeBobina = " + pBobinaUtilizada.IdTurnoDeBobina + ", " +
                                                           "idOperadorDeBobina = " + pBobinaUtilizada.IdOperadorDeBobina + ", " +
                                                           "Aprobado = " + (pBobinaUtilizada.Aprobado ? "1" : "0") + ", " +
                                                           "HoraDeRollo = " + (pBobinaUtilizada.HoraDeRollo.HasValue ? "'" + pBobinaUtilizada.HoraDeRollo.Value.ToString() + "'" : "null") + ", " +
                                                               "ProduccionDeRollo = " + (pBobinaUtilizada.ProduccionDeRollo.HasValue ? pBobinaUtilizada.ProduccionDeRollo.Value.ToString() : "null") + ", " +
                                                               "HoraDeParada = " + (pBobinaUtilizada.HoraDeParada.HasValue ? "'" + pBobinaUtilizada.HoraDeParada.Value.ToString() + "'" : "null") + ", " +
                                                               "TiempoDeParada = " + (pBobinaUtilizada.TiempoDeParada.HasValue ? "'" + pBobinaUtilizada.TiempoDeParada.Value.ToString() + "'" : "null") + ", " +
                                                               "ContinuidadDeBobina = " + (pBobinaUtilizada.ContinuidadDeBobina ? "1" : "0") + ", " +
                                                               "FinDeLamina = " + (pBobinaUtilizada.FinDeLamina ? "1" : "0") + ", " +
                                                               "CambioPorDefecto = " + (pBobinaUtilizada.CambioPorDefecto ? "1" : "0") + ", " +
                                                               "Concesion = " + (pBobinaUtilizada.Concesion ? "1" : "0") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pBobinaUtilizada.Usuario + "' " +
                                                       "where id = " + pBobinaUtilizada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pBobinaUtilizada.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proBobinaUtilizada " +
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

        public static bool Aprobar(proBobinaUtilizada pBobinaUtilizada, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proBobinaUtilizada " +
                                                       "set aprobado = 1, " +
                                                               "usuarioQueAprueba = '" + pBobinaUtilizada.UsuarioQueAprueba + "', " +
                                                               "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'  " +
                                                       "where id = " + pBobinaUtilizada.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pBobinaUtilizada.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static proBobinaUtilizada Buscar(int pIdBobinaUtilizada, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proBobinaUtilizada " +
                                                       "where idBobinaUtilizada = " + pIdBobinaUtilizada, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _BobinaUtilizada;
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

        public static List<proBobinaUtilizada> BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> BuscarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> BuscarPorRangoFecha(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta, Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proBobinaUtilizada " +
                                                       "where fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                dr.Close();
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proBobinaUtilizada> ObtenerTodos(Conexion pConexion)
        {
            List<proBobinaUtilizada> _BobinaUtilizadas = new List<proBobinaUtilizada>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proBobinaUtilizada", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proBobinaUtilizada _BobinaUtilizada = new proBobinaUtilizada
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        NumeroBobina = dr["numeroDeBobina"].ToString(),
                        PesoCaja = dr["PesoDeCaja"].ToString() != "" ? decimal.Parse(dr["PesoDeCaja"].ToString()) : (decimal?)null,
                        AnchoDeLamina = dr["AnchoDeLamina"].ToString() != "" ? decimal.Parse(dr["AnchoDeLamina"].ToString()) : (decimal?)null,
                        Espesor = dr["Espesor"].ToString() != "" ? decimal.Parse(dr["Espesor"].ToString()) : (decimal?)null,
                        Diametro = dr["Diametro"].ToString() != "" ? decimal.Parse(dr["Diametro"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaDeBobina = DateTime.Parse(dr["fechaDeBobina"].ToString()),
                        IdTurnoDeBobina = int.Parse(dr["idTurnoDeBobina"].ToString()),
                        IdOperadorDeBobina = int.Parse(dr["idOperadorDeBobina"].ToString()),
                        Aprobado = dr["aprobado"].ToString() == "True" ? true : false,
                        HoraDeRollo = dr["HoraDeRollo"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeRollo"].ToString()) : (TimeSpan?)null,
                        ProduccionDeRollo = dr["ProduccionDeRollo"].ToString() != "" ? int.Parse(dr["ProduccionDeRollo"].ToString()) : (int?)null,
                        HoraDeParada = dr["HoraDeParada"].ToString() != "" ? TimeSpan.Parse(dr["HoraDeParada"].ToString()) : (TimeSpan?)null,
                        TiempoDeParada = dr["TiempoDeParada"].ToString() != "" ? int.Parse(dr["TiempoDeParada"].ToString()) : (int?)null,
                        ContinuidadDeBobina = dr["ContinuidadDeBobina"].ToString() == "True" ? true : false,
                        FinDeLamina = dr["FinDeLamina"].ToString() == "True" ? true : false,
                        CambioPorDefecto = dr["CambioPorDefecto"].ToString() == "True" ? true : false,
                        Concesion = dr["Concesion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _BobinaUtilizadas.Add(_BobinaUtilizada);
                }
                return _BobinaUtilizadas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}