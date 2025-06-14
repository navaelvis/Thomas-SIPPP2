using Dominio.SGC;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.SGC
{
    public partial class MetodosAccion
    {
        #region Métodos públicos
        public static bool Insertar(sgcAccion pAccion, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into sgcAccion (codigoAccion, numeroReporte, descripcionDelHallazgo, adjuntoDelHallazgo, analisisDeCausa, idTipoAccion, idEstadoAccion, idViaDeteccion, idProceso, " +
                                                                              "personaQueDetecta, fechaDeAuditoria, idAreaQueImpacta, adjuntoDelAnalisis, correlativo, fecha, " +
                                                                              "accionAplicar, valorAgregado, documentosQueAfecta, estadoActual, estadoEsperado, fechaCierre, responsableDeCierre, idTipoProductoNoConforme, referencia, tipoDeCorreccion, tipoDeMejora, tipoDeProyectoDeMejora, recursos, partesInteresadas, " +
                                                                              "accionesParaAbordarNuevosRiesgos, " +
                                                                              "fechaCreacion, usuario) " +
                                                       "values ('" + pAccion.CodigoAccion + "', " +
                                                               "'" + pAccion.NumeroReporte + "', " +
                                                               "'" + pAccion.DescripcionDelHallazgo + "', " +
                                                               "'" + pAccion.AdjuntoDelHallazgo + "', " +
                                                               "'" + pAccion.AnalisisDeCausa + "', " +
                                                               "" + pAccion.IdTipoAccion + ", " +
                                                               "" + pAccion.IdEstadoAccion + ", " +
                                                               "" + pAccion.IdViaDeteccion + ", " +
                                                               "" + pAccion.IdProceso + ", " +
                                                               "'" + pAccion.PersonaQueDetecta + "', " +
                                                               "'" + pAccion.FechaDeAuditoria + "', " +
                                                               "" + pAccion.IdAreaQueImpacta + ", " +
                                                               "'" + pAccion.AdjuntoDelAnalisis + "', " +
                                                               "" + pAccion.Correlativo + ", " +
                                                               "'" + pAccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pAccion.AccionAplicar + "', " +
                                                               "'" + pAccion.ValorAgregado + "', " +
                                                               "'" + pAccion.DocumentosQueAfecta + "', " +
                                                               "'" + pAccion.EstadoActual + "', " +
                                                               "'" + pAccion.EstadoEsperado + "', " +
                                                               "" + (pAccion.FechaCierre.HasValue ? "'" + pAccion.FechaCierre.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                               "'" + pAccion.ResponsableDeCierre + "', " +
                                                               "" + (pAccion.IdTipoProductoNoConforme.HasValue ? pAccion.IdTipoProductoNoConforme.Value.ToString() : "null") + ", " +
                                                               "'" + pAccion.Referencia + "', " +
                                                               "'" + pAccion.TipoDeCorreccion + "', " +
                                                               "'" + pAccion.TipoDeMejora + "', " +
                                                               "'" + pAccion.TipoDeProyectoDeMejora + "', " +
                                                               "'" + pAccion.Recursos + "', " +
                                                               "'" + pAccion.PartesInteresadas + "', " +
                                                               "" + (pAccion.AccionesParaAbordarNuevosRiesgos ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pAccion.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pAccion.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(sgcAccion pAccion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update sgcAccion " +
                                                       "set descripcionDelHallazgo = '" + pAccion.DescripcionDelHallazgo + "', " +
                                                           "adjuntoDelHallazgo = '" + pAccion.AdjuntoDelHallazgo + "', " +
                                                           "analisisDeCausa = '" + pAccion.AnalisisDeCausa + "', " +
                                                           "idTipoAccion = " + pAccion.IdTipoAccion + ", " +
                                                           "idEstadoAccion = " + pAccion.IdEstadoAccion + ", " +
                                                           "idViaDeteccion = " + pAccion.IdViaDeteccion + ", " +
                                                           "idProceso = " + pAccion.IdProceso + ", " +
                                                           "personaQueDetecta = '" + pAccion.PersonaQueDetecta + "', " +
                                                           "fechaDeAuditoria = '" + pAccion.FechaDeAuditoria + "', " +
                                                           "idAreaQueImpacta = " + pAccion.IdAreaQueImpacta + ", " +
                                                           "adjuntoDelAnalisis = '" + pAccion.AdjuntoDelAnalisis + "', " +
                                                           "fecha = '" + pAccion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "accionAplicar = '" + pAccion.AccionAplicar + "', " +
                                                           "valorAgregado = '" + pAccion.ValorAgregado + "', " +
                                                           "documentosQueAfecta = '" + pAccion.DocumentosQueAfecta + "', " +
                                                           "estadoActual = '" + pAccion.EstadoActual + "', " +
                                                           "estadoEsperado = '" + pAccion.EstadoEsperado + "', " +
                                                           "estadoEsperado = '" + pAccion.EstadoEsperado + "', " +
                                                           "fechaCierre = " + (pAccion.FechaCierre.HasValue ? "'" + pAccion.FechaCierre.Value.ToString("yyyy-MM-dd HH-mm-ss") + "'" : "null") + ", " +
                                                           "responsableDeCierre = '" + pAccion.ResponsableDeCierre + "', " +
                                                           "idTipoProductoNoConforme = " + (pAccion.IdTipoProductoNoConforme.HasValue ? pAccion.IdTipoProductoNoConforme.Value.ToString() : "null") + ", " +
                                                           "Referencia = '" + pAccion.Referencia + "', " +
                                                           "TipoDeCorreccion = '" + pAccion.TipoDeCorreccion + "', " +
                                                           "TipoDeMejora = '" + pAccion.TipoDeMejora + "', " +
                                                           "TipoDeProyectoDeMejora = '" + pAccion.TipoDeProyectoDeMejora + "', " +
                                                           "Recursos = '" + pAccion.Recursos + "', " +
                                                           "PartesInteresadas = '" + pAccion.PartesInteresadas + "', " +
                                                           "AccionesParaAbordarNuevosRiesgos = " + (pAccion.AccionesParaAbordarNuevosRiesgos ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pAccion.Usuario + "' " +
                                                       "where id = " + pAccion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pAccion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from sgcAccion " +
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

        public static sgcAccion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAccion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static sgcAccion BuscarPorCodigo(string pCodigoAccion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAccion " +
                                                       "where codigoAccion = '" + pCodigoAccion + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static sgcAccion BuscarPorNumeroReporte(string pNumeroReporte, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAccion " +
                                                       "where numeroReporte = '" + pNumeroReporte + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static sgcAccion BuscarPorAnoCorrelativo(string pNumeroReporte, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from sgcAccion " +
                                                       "where numeroReporte like '%" + pNumeroReporte + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static List<sgcAccion> BuscarAccionesAbiertas(Conexion pConexion)
        {
            List<sgcAccion> _almacens = new List<sgcAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccion " +
                "where idEstadoAccion = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static List<sgcAccion> BuscarConFiltros(int pIdProceso, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, Conexion pConexion)
        {
            string _filtros = "";
            _filtros += pIdProceso > 0 ? "idProceso = " + pIdProceso.ToString() + " " : "";
            _filtros += pIdTipoAccion > 0 ? (_filtros != "" ? "and " : "") + "idTipoAccion = " + pIdTipoAccion.ToString() + " " : "";
            _filtros += pIdEstadoAccion > 0 ? (_filtros != "" ? "and " : "") + "idEstadoAccion = " + pIdEstadoAccion.ToString() + " " : "";
            _filtros += pIdViaDeteccion > 0 ? (_filtros != "" ? "and " : "") + "idViaDeteccion = " + pIdViaDeteccion.ToString() + " " : "";

            List<sgcAccion> _almacens = new List<sgcAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccion ", pConexion.ConexionZupla);

            da.SelectCommand.CommandText += _filtros != "" ? "where " + _filtros : "";

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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

        public static List<sgcAccion> BuscarConFiltros(List<int> pIdsProcesos, int pIdTipoAccion, int pIdEstadoAccion, int pIdViaDeteccion, Conexion pConexion)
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

            List<sgcAccion> _almacens = new List<sgcAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccion ", pConexion.ConexionZupla);

            da.SelectCommand.CommandText += _filtros != "" ? "where " + _filtros : "";

            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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
            MySqlCommand comBuscar = new MySqlCommand("select max(correlativo) as correlativo from sgcAccion " +
                "where year(fecha) = " + pAno + "",
                                                      pConexion.ConexionZupla);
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

        public static List<sgcAccion> ObtenerTodos(Conexion pConexion)
        {
            List<sgcAccion> _almacens = new List<sgcAccion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from sgcAccion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    sgcAccion _Accion = new sgcAccion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoAccion = dr["codigoAccion"].ToString(),
                        NumeroReporte = dr["numeroReporte"].ToString(),
                        DescripcionDelHallazgo = dr["descripcionDelHallazgo"].ToString(),
                        AdjuntoDelHallazgo = dr["adjuntoDelHallazgo"].ToString(),
                        AnalisisDeCausa = dr["analisisDeCausa"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTipoAccion = int.Parse(dr["idTipoAccion"].ToString()),
                        IdEstadoAccion = int.Parse(dr["idEstadoAccion"].ToString()),
                        IdViaDeteccion = int.Parse(dr["IdViaDeteccion"].ToString()),
                        IdProceso = int.Parse(dr["idProceso"].ToString()),
                        PersonaQueDetecta = dr["personaQueDetecta"].ToString(),
                        FechaDeAuditoria = dr["fechaDeAuditoria"].ToString(),
                        IdAreaQueImpacta = int.Parse(dr["idAreaQueImpacta"].ToString()),
                        AdjuntoDelAnalisis = dr["adjuntoDelAnalisis"].ToString(),
                        Correlativo = int.Parse(dr["correlativo"].ToString()),
                        AccionAplicar = dr["accionAplicar"].ToString(),
                        ValorAgregado = dr["valorAgregado"].ToString(),
                        DocumentosQueAfecta = dr["documentosQueAfecta"].ToString(),
                        EstadoActual = dr["estadoActual"].ToString(),
                        EstadoEsperado = dr["estadoEsperado"].ToString(),
                        FechaCierre = dr["fechaCierre"].ToString() != "" ? DateTime.Parse(dr["fechaCierre"].ToString()) : (DateTime?)null,
                        ResponsableDeCierre = dr["responsableDeCierre"].ToString(),
                        IdTipoProductoNoConforme = dr["idTipoProductoNoConforme"].ToString() != "" ? int.Parse(dr["idTipoProductoNoConforme"].ToString()) : (int?)null,
                        Referencia = dr["Referencia"].ToString(),
                        TipoDeCorreccion = dr["TipoDeCorreccion"].ToString(),
                        TipoDeMejora = dr["TipoDeMejora"].ToString(),
                        TipoDeProyectoDeMejora = dr["TipoDeProyectoDeMejora"].ToString(),
                        Recursos = dr["Recursos"].ToString(),
                        PartesInteresadas = dr["PartesInteresadas"].ToString(),
                        AccionesParaAbordarNuevosRiesgos = dr["AccionesParaAbordarNuevosRiesgos"].ToString() == "True" ? true : false,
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