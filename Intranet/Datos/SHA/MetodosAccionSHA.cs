using Dominio.SGC;
using Dominio.SHA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SHA
{
    public partial class MetodosAccionSHA
    {
        #region Métodos públicos
        public static bool Insertar(shaAccionSHA pAccionSHA, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into shaAccionSHA (codigoAccion, numeroReporte, idTipoAccion, idEstadoAccion, idViaDeteccion, " +
                                                                              "idProceso, correlativo, personaQueDetecta, fecha, " +
                                                                              "fechaCierre, referencia, lugarEspecifico, situacionDetectada, responsable, fechaEnDesarrollo, " +
                                                                              "fechaCreacion, usuario) " +
                                                       "values ('" + pAccionSHA.CodigoAccion + "', " +
                                                               "'" + pAccionSHA.NumeroReporte + "', " +
                                                               "" + pAccionSHA.IdTipoAccion + ", " +
                                                               "" + pAccionSHA.IdEstadoAccion + ", " +
                                                               "" + pAccionSHA.IdViaDeteccion + ", " +
                                                               "" + pAccionSHA.IdProceso + ", " +
                                                               "" + pAccionSHA.Correlativo + ", " +
                                                               "'" + pAccionSHA.PersonaQueDetecta + "', " +
                                                               "'" + pAccionSHA.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "" + (pAccionSHA.FechaCierre.HasValue ? "'" + pAccionSHA.FechaCierre.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                               "'" + pAccionSHA.Referencia + "', " +
                                                               "'" + pAccionSHA.LugarEspecifico + "', " +
                                                               "'" + pAccionSHA.SituacionDetectada + "', " +
                                                               "'" + pAccionSHA.Responsable + "', " +
                                                               "" + (pAccionSHA.FechaEnDesarrollo.HasValue ? "'" + pAccionSHA.FechaEnDesarrollo.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAccionSHA.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAccionSHA.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(shaAccionSHA pAccionSHA, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update shaAccionSHA " +
                                                       "set idTipoAccion = " + pAccionSHA.IdTipoAccion + ", " +
                                                           "idEstadoAccion = " + pAccionSHA.IdEstadoAccion + ", " +
                                                           "idViaDeteccion = " + pAccionSHA.IdViaDeteccion + ", " +
                                                           "personaQueDetecta = '" + pAccionSHA.PersonaQueDetecta + "', " +
                                                           "IdProceso = " + pAccionSHA.IdProceso + ", " +
                                                           "PersonaQueDetecta = '" + pAccionSHA.PersonaQueDetecta + "', " +
                                                           "fecha = '" + pAccionSHA.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "fechaCierre = " + (pAccionSHA.FechaCierre.HasValue ? "'" + pAccionSHA.FechaCierre.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                           "Referencia = '" + pAccionSHA.Referencia + "', " +
                                                           "LugarEspecifico = '" + pAccionSHA.LugarEspecifico + "', " +
                                                           "SituacionDetectada = '" + pAccionSHA.SituacionDetectada + "', " +
                                                           "Responsable = '" + pAccionSHA.Responsable + "', " +
                                                           "FechaEnDesarrollo = " + (pAccionSHA.FechaEnDesarrollo.HasValue ? "'" + pAccionSHA.FechaEnDesarrollo.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAccionSHA.Usuario + "' " +
                                                       "where id = " + pAccionSHA.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAccionSHA.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from shaAccionSHA " +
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

        public static shaAccionSHA Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAccionSHA " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Accion;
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

        public static shaAccionSHA BuscarPorCodigo(string pCodigoAccion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAccionSHA " +
                                                       "where codigoAccion = '" + pCodigoAccion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Accion;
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

        public static shaAccionSHA BuscarPorNumeroReporte(string pNumeroReporte, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAccionSHA " +
                                                       "where numeroReporte = '" + pNumeroReporte + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Accion;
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

        public static shaAccionSHA BuscarPorAnoCorrelativo(string pNumeroReporte, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from shaAccionSHA " +
                                                       "where numeroReporte like '%" + pNumeroReporte + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Accion;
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

        public static List<shaAccionSHA> BuscarAccionesAbiertas(Conexion pConexion)
        {
            List<shaAccionSHA> _almacens = new List<shaAccionSHA>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaAccionSHA " +
                "where idEstadoAccion <> 2", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Accion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<shaAccionSHA> BuscarConFiltros(int pIdProceso, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, Conexion pConexion)
        {
            string _filtros = "";
            _filtros += pIdProceso > 0 ? "idProceso = " + pIdProceso.ToString() + " " : "";
            _filtros += pIdTipoAccion > 0 ? (_filtros != "" ? "and " : "") + "idTipoAccion = " + pIdTipoAccion.ToString() + " " : "";
            _filtros += pIdEstadoAccion > 0 ? (_filtros != "" ? "and " : "") + "idEstadoAccion = " + pIdEstadoAccion.ToString() + " " : "";
            _filtros += pIdViaDeteccion > 0 ? (_filtros != "" ? "and " : "") + "idViaDeteccion = " + pIdViaDeteccion.ToString() + " " : "";

            List<shaAccionSHA> _almacens = new List<shaAccionSHA>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaAccionSHA ", pConexion.ConexionZupla);

            da.SelectCommand.CommandText += _filtros != "" ? "where " + _filtros : "";

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Accion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<shaAccionSHA> BuscarConFiltros(List<int> pIdsProcesos, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, Conexion pConexion)
        {
            string _idsProceso = "";
            foreach (int _id in pIdsProcesos)
            {
                if (_idsProceso == "")
                    _idsProceso += "(" + _id.ToString();
                else
                    _idsProceso += ", " + _id.ToString();
            }
            _idsProceso += ")";

            string _filtros = "";
            _filtros += pIdsProcesos.Count > 0 ? "idProceso in " + _idsProceso + " " : "";
            _filtros += pIdTipoAccion > 0 ? (_filtros != "" ? "and " : "") + "idTipoAccion = " + pIdTipoAccion.ToString() + " " : "";
            _filtros += pIdEstadoAccion > 0 ? (_filtros != "" ? "and " : "") + "idEstadoAccion = " + pIdEstadoAccion.ToString() + " " : "";
            _filtros += pIdViaDeteccion > 0 ? (_filtros != "" ? "and " : "") + "idViaDeteccion = " + pIdViaDeteccion.ToString() + " " : "";

            List<shaAccionSHA> _almacens = new List<shaAccionSHA>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaAccionSHA ", pConexion.ConexionZupla);

            da.SelectCommand.CommandText += _filtros != "" ? "where " + _filtros : "";

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Accion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static int SiguienteCorrelativo(int pAno, Conexion pConexion)
        {
            int resultado = 0;
            MySqlCommand comBuscar = new MySqlCommand("select max(correlativo) as correlativo from shaAccionSHA " +
                "where year(fecha) = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                if (dr.Read())
                {
                    resultado = dr["correlativo"].ToString() != "" ? int.Parse(dr["correlativo"].ToString()) : 0;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return resultado;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<shaAccionSHA> ObtenerTodos(Conexion pConexion)
        {
            List<shaAccionSHA> _almacens = new List<shaAccionSHA>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from shaaccionsha", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    shaAccionSHA _Accion = new shaAccionSHA
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        IdAreaQueImpacta = dr["idAreaQueImpacta"].ToString() != "" ? int.Parse(dr["idAreaQueImpacta"].ToString()) : (int?)null,
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        Referencia = dr["Referencia"].ToString(),
                        LugarEspecifico = dr["LugarEspecifico"].ToString(),
                        SituacionDetectada = dr["SituacionDetectada"].ToString(),
                        Responsable = dr["Responsable"].ToString(),
                        FechaEnDesarrollo = dr["FechaEnDesarrollo"].ToString() != "" ? DateTime.Parse(dr["FechaEnDesarrollo"].ToString()) : (DateTime?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _almacens.Add(_Accion);
                }
                return _almacens;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}