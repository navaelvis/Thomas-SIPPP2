using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.RRHH
{
    /// <summary>
    /// Descripción breve de MetodosTrabajador
    /// </summary>
    public partial class MetodosTrabajador
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        public static bool Actualizar(rrhhTrabajador pTrabajador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhTrabajador " +
                "set codigo = '" + pTrabajador.Codigo + "', " +
                    "cedula = '" + pTrabajador.Cedula + "', " + 
                    "nombre = '" + pTrabajador.Nombre + "', " +
                    "departamento = '" + pTrabajador.Departamento + "', " +
                    "cargo = '" + pTrabajador.Cargo + "', " + 
                    "clase = '" + pTrabajador.Clase + "', " +
                    "fechaIngreso = '" + pTrabajador.FechaIngreso.ToString("yyyy-MM-dd") + "', " +
                    "fechaDesactivacion = " + (pTrabajador.FechaDesactivacion.HasValue ? "'" + pTrabajador.FechaDesactivacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ", " +
                    "activo = " + (pTrabajador.Activo ? 1 : 0) + " " +
                "where id = " + pTrabajador.id, pConexion.ConexionZupla);
            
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTrabajador.id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static rrhhTrabajador Buscar(int pIdTrabajador, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTrabajador " +
                                                       "where id = " + pIdTrabajador + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = DateTime.Parse(dr["fechaIngreso"].ToString()),
                        IdIbix = dr["IdIbix"].ToString() != "" ? Int32.Parse(dr["IdIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["IdHandPunch"].ToString() != "" ? Int32.Parse(dr["IdHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Activo = (bool)(bool)dr["activo"]
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _trabajador;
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

        public static List<rrhhTrabajador> BuscarTrabajadorPorCoincidencia(string pNombre, string pCedula, Conexion pConexion)
        {
            string _com = "select * from rrhhTrabajador where ";
            if (pNombre != "" && pCedula != "")
                _com += "nombre like '%" + pNombre + "%' or cedula like '%" + pCedula + "%'";
            else if (pNombre != "")
                _com += "nombre like '%" + pNombre + "%'";
            else if (pCedula != "")
                _com += "cedula like '%" + pCedula + "%'";

            List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
            MySqlCommand comBuscar = new MySqlCommand(_com, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : DateTime.Parse("01-01-1900"),
                        IdIbix = dr["idIbix"].ToString() != "" ? Int32.Parse(dr["idIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["idHandPunch"].ToString() != "" ? Int32.Parse(dr["idHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        IdRol = dr["idRol"].ToString() != "" ? int.Parse(dr["idRol"].ToString()) : (int?)null,
                        IdTurno = dr["idTurno"].ToString() != "" ? int.Parse(dr["idTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        Activo = (bool)dr["activo"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"]
                    };
                    _trabajadores.Add(_trabajador);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _trabajadores;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhTrabajador> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTrabajador ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : DateTime.Parse("01-01-1900"),
                        IdIbix = dr["idIbix"].ToString() != "" ? Int32.Parse(dr["idIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["idHandPunch"].ToString() != "" ? Int32.Parse(dr["idHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        IdRol = dr["idRol"].ToString() != "" ? int.Parse(dr["idRol"].ToString()) : (int?)null,
                        IdTurno = dr["idTurno"].ToString() != "" ? int.Parse(dr["idTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        Activo = (bool)dr["activo"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"],
                        Evaluador = (bool)dr["evaluador"]
                    };
                    _trabajadores.Add(_trabajador);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _trabajadores;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhTrabajador> ObtenerTodos()
        {
            List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTrabajador ", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : DateTime.Parse("01-01-1900"),
                        IdIbix = dr["idIbix"].ToString() != "" ? Int32.Parse(dr["idIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["idHandPunch"].ToString() != "" ? Int32.Parse(dr["idHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        IdRol = dr["idRol"].ToString() != "" ? int.Parse(dr["idRol"].ToString()) : (int?)null,
                        IdTurno = dr["idTurno"].ToString() != "" ? int.Parse(dr["idTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        Activo = (bool)dr["activo"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"],
                        Evaluador = (bool)dr["evaluador"]
                    };
                    _trabajadores.Add(_trabajador);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _trabajadores;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhTrabajador> ObtenerTrabajadoresActivos()
        {
            List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTrabajador where activo = 1", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : DateTime.Parse("01-01-1900"),
                        IdIbix = dr["idIbix"].ToString() != "" ? Int32.Parse(dr["idIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["idHandPunch"].ToString() != "" ? Int32.Parse(dr["idHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        IdRol = dr["idRol"].ToString() != "" ? int.Parse(dr["idRol"].ToString()) : (int?)null,
                        IdTurno = dr["idTurno"].ToString() != "" ? int.Parse(dr["idTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        Activo = (bool)dr["activo"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"],
                        Evaluador = (bool)dr["evaluador"]
                    };
                    _trabajadores.Add(_trabajador);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _trabajadores;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhTrabajador> ObtenerTodosPorPlanta(int pIdPlanta)
        {
            List<rrhhTrabajador> _trabajadores = new List<rrhhTrabajador>();
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTrabajador " +
                "where idPlanta = " + pIdPlanta, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTrabajador _trabajador = new rrhhTrabajador
                    {
                        id = Int32.Parse(dr["id"].ToString()),
                        Codigo = dr["codigo"].ToString(),
                        Cedula = dr["cedula"].ToString(),
                        Departamento = dr["departamento"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Clase = dr["clase"].ToString(),
                        FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : DateTime.Parse("01-01-1900"),
                        IdIbix = dr["idIbix"].ToString() != "" ? Int32.Parse(dr["idIbix"].ToString()) : (int?)null,
                        IdHandPunch = dr["idHandPunch"].ToString() != "" ? Int32.Parse(dr["idHandPunch"].ToString()) : (int?)null,
                        Nombre = dr["nombre"].ToString(),
                        IdRol = dr["idRol"].ToString() != "" ? int.Parse(dr["idRol"].ToString()) : (int?)null,
                        IdTurno = dr["idTurno"].ToString() != "" ? int.Parse(dr["idTurno"].ToString()) : (int?)null,
                        IdPlanta = dr["idPlanta"].ToString() != "" ? int.Parse(dr["idPlanta"].ToString()) : (int?)null,
                        Activo = (bool)dr["activo"],
                        FechaDesactivacion = dr["fechaDesactivacion"].ToString() != "" ? DateTime.Parse(dr["fechaDesactivacion"].ToString()) : (DateTime?)null,
                        Laminacion = dr["laminacion"].ToString() == "1",
                        Termoformado = dr["termoformado"].ToString() == "1",
                        Supervisor = (bool)dr["supervisor"]
                    };
                    _trabajadores.Add(_trabajador);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _trabajadores;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static bool AsignarPlanta(int pId, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhTrabajador " +
                                                       "set idPlanta = " + pIdPlanta + " " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool ActivarTrabajador(int pId, bool pActivo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhTrabajador " +
                                                       "set activo = " + (pActivo ? 1 : 0) + " " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }
    }
}