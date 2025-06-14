using Datos;
using Dominio.ProduccionTemporal;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.ProduccionTemporal
{
    public partial class MetodosProduccionTemporal
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccionTemporal pProduccionTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionTemporal (idPlanta, fecha, idTurno, idMaquina, idSupervisor, cajas, " +
                                                                                          "idOperador, idOperador2, idOperador3, idEmpacador1, idEmpacador2, idEmpacador3, observacion, " +
                                                                                          "idProducto, horaArranque, sacosDeJ600, " +
                                                                                          "totalKgMolidos, totalKgVirgenF409, totalKgVirgenF407, totalKgColorante, totalKgProcesados, " +
                                                                                          "desperdicioKgDeMateriaPrimaLamina, desperdicioKgDeMateriaPrimaVasos, desperdicioKgDeMateriaPrimaTorta, desperdicioKgDeEmpaqueBobina, " +
                                                                                          "desperdicioKgDeEmpaqueMalo, desperdicioCartonesManejoInterno, insumosNoConformeCartonesDespegado, " +
                                                                                          "insumosNoConformeCartonesDecolorado, insumosNoConformeCartonesNumeroDeLote, insumosNoConformeBobinaCantidad, " +
                                                                                          "insumosNoConformeBobinaPeso, insumosNoConformeBobinaNumeroDeLote, insumosNoConformeBobinaOtraBobina, " +
                                                                                          "fechaCreacion, usuario) " +
                                                       "values (" + pProduccionTemporal.IdPlanta + ", " +
                                                                "'" + pProduccionTemporal.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pProduccionTemporal.IdTurno + ", " +
                                                                "" + pProduccionTemporal.IdMaquina + ", " +
                                                                "" + (pProduccionTemporal.IdSupervisor.HasValue ? pProduccionTemporal.IdSupervisor.Value.ToString() : "null")  + ", " +
                                                                "" + pProduccionTemporal.Cajas + ", " +
                                                                "" + (pProduccionTemporal.IdOperador.HasValue ? pProduccionTemporal.IdOperador.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.IdOperador2.HasValue ? pProduccionTemporal.IdOperador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.IdOperador3.HasValue ? pProduccionTemporal.IdOperador3.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.IdEmpacador1.HasValue ? pProduccionTemporal.IdEmpacador1.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.IdEmpacador2.HasValue ? pProduccionTemporal.IdEmpacador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.IdEmpacador3.HasValue ? pProduccionTemporal.IdEmpacador3.Value.ToString() : "null") + ", " +
                                                                "'" + pProduccionTemporal.Observacion + "', " +
                                                                "" + (pProduccionTemporal.IdProducto.HasValue ? pProduccionTemporal.IdProducto.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.HoraArranque.HasValue ? "'" + pProduccionTemporal.HoraArranque.Value.ToString("") + "'" : "null") + ", " +
                                                                "" + (pProduccionTemporal.SacosDeJ600.HasValue ? pProduccionTemporal.SacosDeJ600.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionTemporal.TotalKgMolidos.HasValue ? pProduccionTemporal.TotalKgMolidos.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.TotalKgVirgenF409.HasValue ? pProduccionTemporal.TotalKgVirgenF409.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.TotalKgVirgenF407.HasValue ? pProduccionTemporal.TotalKgVirgenF407.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.TotalKgColorante.HasValue ? pProduccionTemporal.TotalKgColorante.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.TotalKgProcesados.HasValue ? pProduccionTemporal.TotalKgProcesados.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaLamina.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaLamina.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaVasos.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaVasos.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaTorta.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaTorta.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioKgDeEmpaqueBobina.HasValue ? pProduccionTemporal.DesperdicioKgDeEmpaqueBobina.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioKgDeEmpaqueMalo.HasValue ? pProduccionTemporal.DesperdicioKgDeEmpaqueMalo.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.DesperdicioCartonesManejoInterno.HasValue ? pProduccionTemporal.DesperdicioCartonesManejoInterno.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeCartonesDespegado.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesDespegado.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeCartonesDecolorado.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesDecolorado.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeCartonesNumeroDeLote.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesNumeroDeLote.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeBobinaCantidad.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaCantidad.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeBobinaPeso.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaPeso.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeBobinaNumeroDeLote.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaNumeroDeLote.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pProduccionTemporal.InsumosNoConformeBobinaOtraBobina ? 1 : 0) + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionTemporal.Id, "MetodosProduccionTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionTemporal pProduccionTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionTemporal " +
                                                       "set idPlanta = " + pProduccionTemporal.IdPlanta + ", " +
                                                           "fecha = '" + pProduccionTemporal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                           "idTurno = " + pProduccionTemporal.IdTurno + ", " +
                                                           "idMaquina = " + pProduccionTemporal.IdMaquina + ", " +
                                                           "idSupervisor = " + (pProduccionTemporal.IdSupervisor.HasValue ? pProduccionTemporal.IdSupervisor.Value.ToString() : "null") + ", " +
                                                           "idOperador = " + (pProduccionTemporal.IdOperador.HasValue ? pProduccionTemporal.IdOperador.Value.ToString() : "null") + ", " +
                                                           "cajas = " + pProduccionTemporal.Cajas + ", " +
                                                           "idOperador2 = " + (pProduccionTemporal.IdOperador2.HasValue ? pProduccionTemporal.IdOperador2.Value.ToString() : "null") + ", " +
                                                           "idOperador3 = " + (pProduccionTemporal.IdOperador3.HasValue ? pProduccionTemporal.IdOperador3.Value.ToString() : "null") + ", " +
                                                           "idEmpacador1 = " + (pProduccionTemporal.IdEmpacador1.HasValue ? pProduccionTemporal.IdEmpacador1.Value.ToString() : "null") + ", " +
                                                           "idEmpacador2 = " + (pProduccionTemporal.IdEmpacador2.HasValue ? pProduccionTemporal.IdEmpacador2.Value.ToString() : "null") + ", " +
                                                           "idEmpacador3 = " + (pProduccionTemporal.IdEmpacador3.HasValue ? pProduccionTemporal.IdEmpacador3.Value.ToString() : "null") + ", " +
                                                           "observacion = '" + pProduccionTemporal.Observacion + "', " +
                                                           "TotalKgMolidos = " + (pProduccionTemporal.TotalKgMolidos.HasValue ? pProduccionTemporal.TotalKgMolidos.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "TotalKgVirgenF409 = " + (pProduccionTemporal.TotalKgVirgenF409.HasValue ? pProduccionTemporal.TotalKgVirgenF409.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "TotalKgVirgenF407 = " + (pProduccionTemporal.TotalKgVirgenF407.HasValue ? pProduccionTemporal.TotalKgVirgenF407.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "TotalKgColorante = " + (pProduccionTemporal.TotalKgColorante.HasValue ? pProduccionTemporal.TotalKgColorante.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "TotalKgProcesados = " + (pProduccionTemporal.TotalKgProcesados.HasValue ? pProduccionTemporal.TotalKgProcesados.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "idProducto = " + (pProduccionTemporal.IdProducto.HasValue ? pProduccionTemporal.IdProducto.Value.ToString() : "null") + ", " +
                                                           "sacosDeJ600 = " + (pProduccionTemporal.SacosDeJ600.HasValue ? pProduccionTemporal.SacosDeJ600.Value.ToString() : "null") + ", " +
                                                           "horaArranque = " + (pProduccionTemporal.HoraArranque.HasValue ? "'" + pProduccionTemporal.HoraArranque.ToString() + "'" : "null") + ", " +
                                                           "DesperdicioKgDeMateriaPrimaLamina = " + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaLamina.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaLamina.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "DesperdicioKgDeMateriaPrimaVasos = " + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaVasos.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaVasos.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "DesperdicioKgDeMateriaPrimaTorta = " + (pProduccionTemporal.DesperdicioKgDeMateriaPrimaTorta.HasValue ? pProduccionTemporal.DesperdicioKgDeMateriaPrimaTorta.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "DesperdicioKgDeEmpaqueBobina = " + (pProduccionTemporal.DesperdicioKgDeEmpaqueBobina.HasValue ? pProduccionTemporal.DesperdicioKgDeEmpaqueBobina.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "DesperdicioKgDeEmpaqueMalo = " + (pProduccionTemporal.DesperdicioKgDeEmpaqueMalo.HasValue ? pProduccionTemporal.DesperdicioKgDeEmpaqueMalo.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "DesperdicioCartonesManejoInterno = " + (pProduccionTemporal.DesperdicioCartonesManejoInterno.HasValue ? pProduccionTemporal.DesperdicioCartonesManejoInterno.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeCartonesDespegado = " + (pProduccionTemporal.InsumosNoConformeCartonesDespegado.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesDespegado.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeCartonesDecolorado = " + (pProduccionTemporal.InsumosNoConformeCartonesDecolorado.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesDecolorado.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeCartonesNumeroDeLote = " + (pProduccionTemporal.InsumosNoConformeCartonesNumeroDeLote.HasValue ? pProduccionTemporal.InsumosNoConformeCartonesNumeroDeLote.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeBobinaCantidad = " + (pProduccionTemporal.InsumosNoConformeBobinaCantidad.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaCantidad.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeBobinaPeso = " + (pProduccionTemporal.InsumosNoConformeBobinaPeso.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaPeso.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeBobinaNumeroDeLote = " + (pProduccionTemporal.InsumosNoConformeBobinaNumeroDeLote.HasValue ? pProduccionTemporal.InsumosNoConformeBobinaNumeroDeLote.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "InsumosNoConformeBobinaOtraBobina = " + (pProduccionTemporal.InsumosNoConformeBobinaOtraBobina ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionTemporal.Usuario + "' " +
                                                       "where id = " + pProduccionTemporal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionTemporal.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionTemporal " +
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

        public static proProduccionTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionTemporal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static proProduccionTemporal BuscarPorFechaPlantaMaquina(DateTime pFecha, int pIdPlanta, int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionTemporal " +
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
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static proProduccionTemporal BuscarPorFechaPlantaMaquinaTurno(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + "", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static proProduccionTemporal BuscarPorFechaPlantaMaquinaTurno(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static proProduccionTemporal BuscarPorFechaPlantaMaquinaTurnoProducto(DateTime pFecha, int pIdPlanta, int pIdMaquina, int pIdTurno, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idProducto = " + pIdProducto + " and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionTemporal;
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

        public static List<proProduccionTemporal> BuscarPorAnoPlanta(int pAno, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "year(fecha) = " + pAno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionTemporal> BuscarPorFechaPlanta(DateTime pFecha, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionTemporal> BuscarPorRangoDeFechasPlanta(DateTime pFechaDesde, DateTime pFechaHasta, int pIdPlanta, Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionTemporal> BuscarPorFechaPlantaTurno(DateTime pFecha, int pIdPlanta, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionTemporal> BuscarPorFechaPlantaTurnoMaquina(DateTime pFecha, int pIdPlanta, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "IdMaquina = " + pIdMaquina + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionTemporal> _ProduccionTemporals = new List<proProduccionTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionTemporal _ProduccionTemporal = new proProduccionTemporal
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdSupervisor = dr["idSupervisor"].ToString() != "" ? int.Parse(dr["idSupervisor"].ToString()) : (int?)null,
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cajas = int.Parse(dr["cajas"].ToString()),
                        IdOperador = dr["IdOperador"].ToString() != "" ? int.Parse(dr["IdOperador"].ToString()) : (int?)null,
                        IdOperador2 = dr["IdOperador2"].ToString() != "" ? int.Parse(dr["IdOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["IdOperador3"].ToString() != "" ? int.Parse(dr["IdOperador3"].ToString()) : (int?)null,
                        IdEmpacador1 = dr["IdEmpacador1"].ToString() != "" ? int.Parse(dr["IdEmpacador1"].ToString()) : (int?)null,
                        IdEmpacador2 = dr["IdEmpacador2"].ToString() != "" ? int.Parse(dr["IdEmpacador2"].ToString()) : (int?)null,
                        IdEmpacador3 = dr["IdEmpacador3"].ToString() != "" ? int.Parse(dr["IdEmpacador3"].ToString()) : (int?)null,
                        Observacion = dr["Observacion"].ToString(),
                        TotalKgMolidos = dr["TotalKgMolidos"].ToString() != "" ? decimal.Parse(dr["TotalKgMolidos"].ToString()) : (decimal?)null,
                        TotalKgVirgenF409 = dr["TotalKgVirgenF409"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF409"].ToString()) : (decimal?)null,
                        TotalKgVirgenF407 = dr["TotalKgVirgenF407"].ToString() != "" ? decimal.Parse(dr["TotalKgVirgenF407"].ToString()) : (decimal?)null,
                        TotalKgColorante = dr["TotalKgColorante"].ToString() != "" ? decimal.Parse(dr["TotalKgColorante"].ToString()) : (decimal?)null,
                        TotalKgProcesados = dr["TotalKgProcesados"].ToString() != "" ? decimal.Parse(dr["TotalKgProcesados"].ToString()) : (decimal?)null,
                        SacosDeJ600 = dr["sacosDeJ600"].ToString() != "" ? int.Parse(dr["sacosDeJ600"].ToString()) : (int?)null,
                        HoraArranque = dr["HoraArranque"].ToString() != "" ? TimeSpan.Parse(dr["HoraArranque"].ToString()) : (TimeSpan?)null,
                        DesperdicioKgDeMateriaPrimaLamina = dr["DesperdicioKgDeMateriaPrimaLamina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaLamina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaVasos = dr["DesperdicioKgDeMateriaPrimaVasos"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaVasos"].ToString()) : (decimal?)null,
                        DesperdicioKgDeMateriaPrimaTorta = dr["DesperdicioKgDeMateriaPrimaTorta"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeMateriaPrimaTorta"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueBobina = dr["DesperdicioKgDeEmpaqueBobina"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueBobina"].ToString()) : (decimal?)null,
                        DesperdicioKgDeEmpaqueMalo = dr["DesperdicioKgDeEmpaqueMalo"].ToString() != "" ? decimal.Parse(dr["DesperdicioKgDeEmpaqueMalo"].ToString()) : (decimal?)null,
                        DesperdicioCartonesManejoInterno = dr["DesperdicioCartonesManejoInterno"].ToString() != "" ? decimal.Parse(dr["DesperdicioCartonesManejoInterno"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDespegado = dr["InsumosNoConformeCartonesDespegado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDespegado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesDecolorado = dr["InsumosNoConformeCartonesDecolorado"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesDecolorado"].ToString()) : (decimal?)null,
                        InsumosNoConformeCartonesNumeroDeLote = dr["InsumosNoConformeCartonesNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeCartonesNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaCantidad = dr["InsumosNoConformeBobinaCantidad"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaCantidad"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaPeso = dr["InsumosNoConformeBobinaPeso"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaPeso"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaNumeroDeLote = dr["InsumosNoConformeBobinaNumeroDeLote"].ToString() != "" ? decimal.Parse(dr["InsumosNoConformeBobinaNumeroDeLote"].ToString()) : (decimal?)null,
                        InsumosNoConformeBobinaOtraBobina = (bool)dr["InsumosNoConformeBobinaOtraBobina"],
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionTemporals.Add(_ProduccionTemporal);
                }
                return _ProduccionTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}