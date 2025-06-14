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
    public partial class MetodosProduccion
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccion pProduccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccion (idProducto, idTurno, `cajas/bultos`, `real/plan`, idPlanta, horaArranque, " +
                                                                                  "idMaquina, idProduccionEmpacador, idSupervisor, fecha, peso, observacion, " +
                                                                                  "idOperador, idOperador2, idOperador3, idMolde, ciclosMin, tolerancia, usuario, fechaCreacion) " +
                                                       "values (" + (pProduccion.IdProducto.HasValue ? pProduccion.IdProducto.Value.ToString() : "null") + ", " +
                                                                "" + pProduccion.IdTurno + ", " +
                                                                "" + pProduccion.CajasBulto + ", " +
                                                                "" + pProduccion.RealPlan + ", " +
                                                                "" + pProduccion.IdPlanta + ", " +
                                                                "" + (pProduccion.HoraDeArranque.HasValue ? "'" + pProduccion.HoraDeArranque.Value.ToString() + "'" : "null") + ", " +
                                                                "" + pProduccion.IdMaquina + ", " +
                                                                "" + (pProduccion.IdProduccionEmpacador != null ? "" + pProduccion.IdProduccionEmpacador + "" : "null") + ", " +
                                                                "" + (pProduccion.IdSupervisor != null ? "" + pProduccion.IdSupervisor + "" : "null") + ", " +
                                                                "'" + pProduccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pProduccion.Peso != null ? "" + pProduccion.Peso.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + pProduccion.Observacion + "', " +
                                                                "" + (pProduccion.IdOperador != null ? "" + pProduccion.IdOperador + "" : "null") + ", " +
                                                                "" + (pProduccion.IdOperador2.HasValue ? pProduccion.IdOperador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccion.IdOperador3.HasValue ? pProduccion.IdOperador3.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccion.IdMolde != null ? "" + pProduccion.IdMolde + "" : "null") + ", " +
                                                                "" + (pProduccion.CiclosMin.HasValue ? pProduccion.CiclosMin.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccion.Tolerancia.HasValue ? pProduccion.Tolerancia.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + pProduccion.Usuario + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccion.Id, "MetodosProduccion_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccion pProduccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccion " +
                                                       "set idProducto = " + (pProduccion.IdProducto.HasValue ? pProduccion.IdProducto.Value.ToString() : "null") + ", " +
                                                           "idTurno = " + pProduccion.IdTurno + ", " +
                                                           "`cajas/bultos` = " + pProduccion.CajasBulto + ", " +
                                                           "`real/plan` = " + pProduccion.RealPlan + ", " +
                                                           "idPlanta = " + pProduccion.IdPlanta + ", " +
                                                           "horaArranque = " + (pProduccion.HoraDeArranque.HasValue ? "'" + pProduccion.HoraDeArranque.Value.ToString() + "'" : "null") + ", " +
                                                           "idMaquina = " + pProduccion.IdMaquina + ", " +
                                                           "idProduccionEmpacador = " + (pProduccion.IdProduccionEmpacador != null ? "" + pProduccion.IdProduccionEmpacador + "" : "null") + ", " +
                                                           "idSupervisor = " + (pProduccion.IdSupervisor != null ? "" + pProduccion.IdSupervisor + "" : "null") + ", " +
                                                           "fecha = '" + pProduccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "peso = " + (pProduccion.Peso != null ? "" + pProduccion.Peso.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Observacion = '" + pProduccion.Observacion + "', " +
                                                           "idOperador = " + (pProduccion.IdOperador != null ? "" + pProduccion.IdOperador + "" : "null") + ", " +
                                                           "idOperador2 = " + (pProduccion.IdOperador2.HasValue ? pProduccion.IdOperador2.Value.ToString() : "null") + ", " +
                                                           "idOperador3 = " + (pProduccion.IdOperador3.HasValue ? pProduccion.IdOperador3.Value.ToString() : "null") + ", " +
                                                           "idMolde = " + (pProduccion.IdMolde != null ? "" + pProduccion.IdMolde + "" : "null") + ", " +
                                                           "ciclosMin = " + (pProduccion.CiclosMin.HasValue ? "" + pProduccion.CiclosMin.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccion.Usuario + "', " +
                                                           "tolerancia = " + (pProduccion.Tolerancia.HasValue ? "" + pProduccion.Tolerancia.Value.ToString().Replace(',', '.') + "" : "null") + " " +
                                                       "where id = " + pProduccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccion " +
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

        public static proProduccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static List<proProduccion> BuscarPorIds(List<int> pIdsProduccion, Conexion pConexion)
        {
            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where id in " + _ids, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static proProduccion BuscarPorMaquina(int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idMaquina = " + pIdMaquina, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static proProduccion BuscarPorProducto(int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static proProduccion BuscarPorTurno(int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idTurno = " + pIdTurno, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static proProduccion BuscarPorPlanta(int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static List<proProduccion> BuscarPorFechaPlanta(DateTime pFecha, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorFechaPlantaTurno(DateTime pFecha, int pIdPlanta, int pIdTurno, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and idTurno = " + pIdTurno + " and fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorAno(int pAno, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where year(fecha) = " + pAno, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorMes(Mes pMes, int pAno, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + (int)pMes, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorMesPlanta(Mes pMes, int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and year(fecha) = " + pAno + " and month(fecha) = " + (int)pMes, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorMesPlanta(Mes pMes, int pAno, int pIdPlanta)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and year(fecha) = " + pAno + " and month(fecha) = " + (int)pMes, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        Usuario = dr["usuario"].ToString(),
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorRangoFechaPlanta(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccion> BuscarPorRangoFechaPlanta(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta)
        {
            List<proProduccion> _producciones = new List<proProduccion>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _producciones.Add(_Produccion);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _producciones;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static proProduccion BuscarPorFechaPlantaMaquina(DateTime pFecha, int pIdPlanta, int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? Double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static proProduccion BuscarPorFechaPlantaMaquinaTurno(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? Double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _Produccion;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static proProduccion BuscarPorFechaPlantaMaquinaTurno(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? Double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static proProduccion BuscarPorFechaPlantaMaquinaTurnoProducto(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccion " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idProducto = " + pIdProducto + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? Double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Produccion;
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

        public static List<proProduccion> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccion> _Produccions = new List<proProduccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccion _Produccion = new proProduccion
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        IdProducto = Int32.Parse(dr["idProducto"].ToString()),
                        IdTurno = Int32.Parse(dr["idTurno"].ToString()),
                        CajasBulto = Int32.Parse(dr["cajas/bultos"].ToString()),
                        RealPlan = dr["real/plan"].ToString() == "0" ? false : true,
                        IdPlanta = Int32.Parse(dr["idPlanta"].ToString()),
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        HoraDeArranque = dr["horaArranque"].ToString() != "" ? TimeSpan.Parse(dr["horaArranque"].ToString()) : (TimeSpan?)null,
                        IdProduccionEmpacador = dr["idProduccionEmpacador"].ToString() != "" ? Int32.Parse(dr["idProduccionEmpacador"].ToString()) : (int?)null,
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? Int32.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? Double.Parse(dr["peso"].ToString()) : (double?)null,
                        Observacion = dr["Observacion"].ToString(),
                        IdOperador = dr["idOperador"].ToString() != "" ? Int32.Parse(dr["idOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdMolde = dr["idMolde"].ToString() != "" ? Int32.Parse(dr["idMolde"].ToString()) : (int?)null,
                        CiclosMin = dr["ciclosMin"].ToString() != "" ? decimal.Parse(dr["ciclosMin"].ToString()) : (decimal?)null,
                        Usuario = dr["usuario"].ToString(),
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _Produccions.Add(_Produccion);
                }
                return _Produccions;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con Transacción
        public static bool Insertar(proProduccion pProduccion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccion (idProducto, idTurno, `cajas/bultos`, `real/plan`, idPlanta, horaArranque, " +
                                                                                  "idMaquina, idProduccionEmpacador, idSupervisor, fecha, peso, observacion, " +
                                                                                  "idOperador, idOperador2, idOperador3, idMolde, ciclosMin, tolerancia, usuario, fechaCreacion) " +
                                                       "values (" + (pProduccion.IdProducto.HasValue ? pProduccion.IdProducto.Value.ToString() : "null") + ", " +
                                                                "" + pProduccion.IdTurno + ", " +
                                                                "" + pProduccion.CajasBulto + ", " +
                                                                "" + pProduccion.RealPlan + ", " +
                                                                "" + pProduccion.IdPlanta + ", " +
                                                                "" + (pProduccion.HoraDeArranque.HasValue ? "'" + pProduccion.HoraDeArranque.Value.ToString() + "'" : "null") + ", " +
                                                                "" + pProduccion.IdMaquina + ", " +
                                                                "" + (pProduccion.IdProduccionEmpacador != null ? "" + pProduccion.IdProduccionEmpacador + "" : "null") + ", " +
                                                                "" + (pProduccion.IdSupervisor != null ? "" + pProduccion.IdSupervisor + "" : "null") + ", " +
                                                                "'" + pProduccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pProduccion.Peso != null ? "" + pProduccion.Peso.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + pProduccion.Observacion + "', " +
                                                                "" + (pProduccion.IdOperador != null ? "" + pProduccion.IdOperador + "" : "null") + ", " +
                                                                "" + (pProduccion.IdOperador2.HasValue ? pProduccion.IdOperador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccion.IdOperador3.HasValue ? pProduccion.IdOperador3.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccion.IdMolde != null ? "" + pProduccion.IdMolde + "" : "null") + ", " +
                                                                "" + (pProduccion.CiclosMin.HasValue ? pProduccion.CiclosMin.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccion.Tolerancia.HasValue ? pProduccion.Tolerancia.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + pProduccion.Usuario + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccion.Id, "MetodosProduccion_Insertar " + ex.Message));
            }
            finally
            {
                
            }
            return false;
        }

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