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
    public partial class MetodosProduccionBobinasDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccionBobinasDetalle pProduccionBobinasDetalle, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionBobinasDetalle (idProduccionBobina, idProducto, cantidad, peso, " +
                                                                                                "numeroBobina, horaInicio, horaFin, Conforme, codigoBobina, ancho, " +
                                                                                                "velocidadPromedio, " +
                                                                                                "espesorLaminaExtremoIzq1, espesorLaminaCentro1, espesorLaminaExtremoDer1, " +
                                                                                                "espesorLaminaExtremoIzq2, espesorLaminaCentro2, espesorLaminaExtremoDer2, " +
                                                                                                "espesorLaminaExtremoIzq3, espesorLaminaCentro3, espesorLaminaExtremoDer3, " +
                                                                                                "espesorLamina1, espesorLamina2, espesorLamina3, espesorLamina4, " +
                                                                                                "utilizada, tiempoFabricacion, diametro) " +
                                                       "values (" + pProduccionBobinasDetalle.IdProduccionBobina + ", " +
                                                                "" + (pProduccionBobinasDetalle.IdProducto.HasValue ? "" + pProduccionBobinasDetalle.IdProducto.Value + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.Cantidad.HasValue ? "" + pProduccionBobinasDetalle.Cantidad.Value + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.Peso.HasValue ? "" + pProduccionBobinasDetalle.Peso.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.NumeroBobina.HasValue ? "" + pProduccionBobinasDetalle.NumeroBobina + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.HoraInicio.HasValue ? "'" + pProduccionBobinasDetalle.HoraInicio.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.HoraFin.HasValue ? "'" + pProduccionBobinasDetalle.HoraFin.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.Conforme == true ? "1" : "0") + ", " +
                                                                "'" + pProduccionBobinasDetalle.CodigoBobina + "', " +
                                                                "" + (pProduccionBobinasDetalle.Ancho.HasValue ? "" + pProduccionBobinasDetalle.Ancho.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.VelocidadPromedio.HasValue ? "" + pProduccionBobinasDetalle.VelocidadPromedio.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaCentro1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaCentro2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaCentro3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLamina1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLamina2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLamina3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.EspesorLamina4.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.Utilizada == true ? "1" : "0") + ", " +
                                                                "" + (pProduccionBobinasDetalle.TiempoFabricacion.HasValue ? "" + pProduccionBobinasDetalle.TiempoFabricacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinasDetalle.Diametro.HasValue ? "" + pProduccionBobinasDetalle.Diametro.Value.ToString().Replace(',', '.') + "" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionBobinasDetalle.IdProduccionBobina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionBobinasDetalle pProduccionBobinasDetalle, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinasDetalle " +
                                                       "set idProducto = " + (pProduccionBobinasDetalle.IdProducto.HasValue ? "" + pProduccionBobinasDetalle.IdProducto + "" : "null") + ", " +
                                                           "cantidad = " + (pProduccionBobinasDetalle.Cantidad.HasValue ? "" + pProduccionBobinasDetalle.Cantidad + "" : "null") + ", " +
                                                           "peso = " + (pProduccionBobinasDetalle.Peso.HasValue ? "" + pProduccionBobinasDetalle.Peso.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "numeroBobina = " + (pProduccionBobinasDetalle.NumeroBobina.HasValue ? "" + pProduccionBobinasDetalle.NumeroBobina + "" : "null") + ", " +
                                                           "horaInicio = " + (pProduccionBobinasDetalle.HoraInicio.HasValue ? "'" + pProduccionBobinasDetalle.HoraInicio.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                           "horaFin = " + (pProduccionBobinasDetalle.HoraFin.HasValue ? "'" + pProduccionBobinasDetalle.HoraFin.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                           "Conforme = " + (pProduccionBobinasDetalle.Conforme == true ? "1" : "0") + ", " +
                                                           "codigoBobina = '" + pProduccionBobinasDetalle.CodigoBobina + "', " +
                                                           "ancho = " + (pProduccionBobinasDetalle.Ancho.HasValue ? "" + pProduccionBobinasDetalle.Ancho.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "velocidadPromedio = " + (pProduccionBobinasDetalle.VelocidadPromedio.HasValue ? "" + pProduccionBobinasDetalle.VelocidadPromedio.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq1 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro1 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer1 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq2 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro2 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer2 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq3 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro3 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer3 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina1 = " + (pProduccionBobinasDetalle.EspesorLamina1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina2 = " + (pProduccionBobinasDetalle.EspesorLamina2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina3 = " + (pProduccionBobinasDetalle.EspesorLamina3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina4 = " + (pProduccionBobinasDetalle.EspesorLamina4.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Utilizada = " + (pProduccionBobinasDetalle.Utilizada == true ? "1" : "0") + ", " +
                                                           "tiempoFabricacion = " + (pProduccionBobinasDetalle.TiempoFabricacion.HasValue ? "" + pProduccionBobinasDetalle.TiempoFabricacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "diametro = " + (pProduccionBobinasDetalle.Diametro.HasValue ? "" + pProduccionBobinasDetalle.Diametro.Value.ToString().Replace(',', '.') + "" : "null") + " " +
                                                       "where idProduccionBobina = " + pProduccionBobinasDetalle.IdProduccionBobina + " and " +
                                                             "codigoBobina = '" + pProduccionBobinasDetalle.CodigoBobina + "'", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinasDetalle.IdProduccionBobina, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinasDetalle " +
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

        public static bool BorrarPorIdProduccionBobina(int pIdProduccionBobina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinasDetalle " +
                                                       "where idProduccionBobina = " + pIdProduccionBobina, pConexion.ConexionZupla);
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

        public static List<proProduccionBobinasDetalle> Buscar(int pIdProduccionBobina, Conexion pConexion)
        {
            List<proProduccionBobinasDetalle> _detalles = new List<proProduccionBobinasDetalle>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasDetalle " +
                                                       "where idProduccionBobina = " + pIdProduccionBobina, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinasDetalle _ProduccionBobinasDetalle = new proProduccionBobinasDetalle
                    {
                        IdProduccionBobina = Int32.Parse(dr["idProduccionBobina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cantidad = dr["cantidad"].ToString() != "" ? int.Parse(dr["cantidad"].ToString()) : (int?)null,
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = dr["numeroBobina"].ToString() != "" ? int.Parse(dr["numeroBobina"].ToString()) : (int?)null,
                        CodigoBobina = dr["codigoBobina"].ToString(),
                        HoraInicio = dr["horaInicio"].ToString() != "" ? DateTime.Parse(dr["horaInicio"].ToString()) : (DateTime?)null,
                        HoraFin = dr["horaFin"].ToString() != "" ? DateTime.Parse(dr["horaFin"].ToString()) : (DateTime?)null,
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorLamina1"].ToString() != "" ? decimal.Parse(dr["espesorLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorLamina2"].ToString() != "" ? decimal.Parse(dr["espesorLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorLamina3"].ToString() != "" ? decimal.Parse(dr["espesorLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorLamina4"].ToString() != "" ? decimal.Parse(dr["espesorLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        Utilizada = (bool)dr["Utilizada"],
                        TiempoFabricacion = dr["tiempoFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoFabricacion"].ToString()) : (decimal?)null
                    };
                    _detalles.Add(_ProduccionBobinasDetalle);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static proProduccionBobinasDetalle BuscarPorCodigoDeBobina(string pCodigoDeBobina, Conexion pConexion)
        {
            proProduccionBobinasDetalle _detalle = new proProduccionBobinasDetalle();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasDetalle " +
                                                       "where codigoBobina = '" + pCodigoDeBobina + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    _detalle = new proProduccionBobinasDetalle
                    {
                        IdProduccionBobina = Int32.Parse(dr["idProduccionBobina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cantidad = dr["cantidad"].ToString() != "" ? int.Parse(dr["cantidad"].ToString()) : (int?)null,
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = dr["numeroBobina"].ToString() != "" ? int.Parse(dr["numeroBobina"].ToString()) : (int?)null,
                        CodigoBobina = dr["codigoBobina"].ToString(),
                        HoraInicio = dr["horaInicio"].ToString() != "" ? DateTime.Parse(dr["horaInicio"].ToString()) : (DateTime?)null,
                        HoraFin = dr["horaFin"].ToString() != "" ? DateTime.Parse(dr["horaFin"].ToString()) : (DateTime?)null,
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorLamina1"].ToString() != "" ? decimal.Parse(dr["espesorLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorLamina2"].ToString() != "" ? decimal.Parse(dr["espesorLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorLamina3"].ToString() != "" ? decimal.Parse(dr["espesorLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorLamina4"].ToString() != "" ? decimal.Parse(dr["espesorLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        Utilizada = (bool)dr["Utilizada"],
                        TiempoFabricacion = dr["tiempoFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoFabricacion"].ToString()) : (decimal?)null
                    };
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _detalle;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinasDetalle> BuscarPorIdsProduccion(List<int> pIdsProduccionBobina, Conexion pConexion)
        {
            if (pIdsProduccionBobina.Count == 0)
                return new List<proProduccionBobinasDetalle>();

            string _ids = "";
            foreach (int _id in pIdsProduccionBobina)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionBobinasDetalle> _detalles = new List<proProduccionBobinasDetalle>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasDetalle " +
                                                       "where idProduccionBobina in " + _ids, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinasDetalle _ProduccionBobinasDetalle = new proProduccionBobinasDetalle();
                    MapearCampos(dr, ref _ProduccionBobinasDetalle);
                    _detalles.Add(_ProduccionBobinasDetalle);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinasDetalle> BuscarPorIdsProduccion(List<int> pIdsProduccionBobina)
        {
            if (pIdsProduccionBobina.Count == 0)
                return new List<proProduccionBobinasDetalle>();

            string _ids = "";
            foreach (int _id in pIdsProduccionBobina)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionBobinasDetalle> _detalles = new List<proProduccionBobinasDetalle>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasDetalle " +
                                                       "where idProduccionBobina in " + _ids, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinasDetalle _ProduccionBobinasDetalle = new proProduccionBobinasDetalle();
                    MapearCampos(dr, ref _ProduccionBobinasDetalle);
                    _detalles.Add(_ProduccionBobinasDetalle);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _detalles;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinasDetalle> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionBobinasDetalle> _ProduccionBobinasDetalles = new List<proProduccionBobinasDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinasDetalle", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionBobinasDetalle _ProduccionBobinasDetalle = new proProduccionBobinasDetalle
                    {
                        IdProduccionBobina = Int32.Parse(dr["idProduccionBobina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cantidad = dr["cantidad"].ToString() != "" ? int.Parse(dr["cantidad"].ToString()) : (int?)null,
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = dr["numeroBobina"].ToString() != "" ? int.Parse(dr["numeroBobina"].ToString()) : (int?)null,
                        CodigoBobina = dr["codigoBobina"].ToString(),
                        HoraInicio = dr["horaInicio"].ToString() != "" ? DateTime.Parse(dr["horaInicio"].ToString()) : (DateTime?)null,
                        HoraFin = dr["horaFin"].ToString() != "" ? DateTime.Parse(dr["horaFin"].ToString()) : (DateTime?)null,
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorLamina1"].ToString() != "" ? decimal.Parse(dr["espesorLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorLamina2"].ToString() != "" ? decimal.Parse(dr["espesorLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorLamina3"].ToString() != "" ? decimal.Parse(dr["espesorLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorLamina4"].ToString() != "" ? decimal.Parse(dr["espesorLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        Utilizada = (bool)dr["Utilizada"],
                        TiempoFabricacion = dr["tiempoFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoFabricacion"].ToString()) : (decimal?)null
                    };
                    _ProduccionBobinasDetalles.Add(_ProduccionBobinasDetalle);
                }
                return _ProduccionBobinasDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, ref proProduccionBobinasDetalle pDetalle)
        {
            pDetalle.IdProduccionBobina = Int32.Parse(pDr["idProduccionBobina"].ToString());
            pDetalle.IdProducto = pDr["idProducto"].ToString() != "" ? int.Parse(pDr["idProducto"].ToString()) : (int?)null;
            pDetalle.Cantidad = pDr["cantidad"].ToString() != "" ? int.Parse(pDr["cantidad"].ToString()) : (int?)null;
            pDetalle.Peso = pDr["peso"].ToString() != "" ? decimal.Parse(pDr["peso"].ToString()) : (decimal?)null;
            pDetalle.NumeroBobina = pDr["numeroBobina"].ToString() != "" ? int.Parse(pDr["numeroBobina"].ToString()) : (int?)null;
            pDetalle.CodigoBobina = pDr["codigoBobina"].ToString();
            pDetalle.HoraInicio = pDr["horaInicio"].ToString() != "" ? DateTime.Parse(pDr["horaInicio"].ToString()) : (DateTime?)null;
            pDetalle.HoraFin = pDr["horaFin"].ToString() != "" ? DateTime.Parse(pDr["horaFin"].ToString()) : (DateTime?)null;
            pDetalle.Conforme = (bool)pDr["Conforme"];
            pDetalle.Ancho = pDr["ancho"].ToString() != "" ? decimal.Parse(pDr["ancho"].ToString()) : (decimal?)null;
            pDetalle.VelocidadPromedio = pDr["velocidadPromedio"].ToString() != "" ? decimal.Parse(pDr["velocidadPromedio"].ToString()) : (decimal?)null;
            pDetalle.Diametro = pDr["diametro"].ToString() != "" ? decimal.Parse(pDr["diametro"].ToString()) : (decimal?)null;
            pDetalle.EspesorLamina1 = pDr["espesorLamina1"].ToString() != "" ? decimal.Parse(pDr["espesorLamina1"].ToString()) : (decimal?)null;
            pDetalle.EspesorLamina2 = pDr["espesorLamina2"].ToString() != "" ? decimal.Parse(pDr["espesorLamina2"].ToString()) : (decimal?)null;
            pDetalle.EspesorLamina3 = pDr["espesorLamina3"].ToString() != "" ? decimal.Parse(pDr["espesorLamina3"].ToString()) : (decimal?)null;
            pDetalle.EspesorLamina4 = pDr["espesorLamina4"].ToString() != "" ? decimal.Parse(pDr["espesorLamina4"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoIzq1 = pDr["espesorLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoIzq1"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaCentro1 = pDr["espesorLaminaCentro1"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaCentro1"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoDer1 = pDr["espesorLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoDer1"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoIzq2 = pDr["espesorLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoIzq2"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaCentro2 = pDr["espesorLaminaCentro2"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaCentro2"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoDer2 = pDr["espesorLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoDer2"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoIzq3 = pDr["espesorLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoIzq3"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaCentro3 = pDr["espesorLaminaCentro3"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaCentro3"].ToString()) : (decimal?)null;
            pDetalle.EspesorLaminaExtremoDer3 = pDr["espesorLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(pDr["espesorLaminaExtremoDer3"].ToString()) : (decimal?)null;
            pDetalle.Utilizada = (bool)pDr["Utilizada"];
            pDetalle.TiempoFabricacion = pDr["tiempoFabricacion"].ToString() != "" ? decimal.Parse(pDr["tiempoFabricacion"].ToString()) : (decimal?)null;
        }
        #endregion

        #region Métodos públicos con transacción
        public static bool Actualizar(proProduccionBobinasDetalle pProduccionBobinasDetalle, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinasDetalle " +
                                                       "set idProducto = " + (pProduccionBobinasDetalle.IdProducto.HasValue ? "" + pProduccionBobinasDetalle.IdProducto + "" : "null") + ", " +
                                                           "cantidad = " + (pProduccionBobinasDetalle.Cantidad.HasValue ? "" + pProduccionBobinasDetalle.Cantidad + "" : "null") + ", " +
                                                           "peso = " + (pProduccionBobinasDetalle.Peso.HasValue ? "" + pProduccionBobinasDetalle.Peso.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "numeroBobina = " + (pProduccionBobinasDetalle.NumeroBobina.HasValue ? "" + pProduccionBobinasDetalle.NumeroBobina + "" : "null") + ", " +
                                                           "horaInicio = " + (pProduccionBobinasDetalle.HoraInicio.HasValue ? "'" + pProduccionBobinasDetalle.HoraInicio.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                           "horaFin = " + (pProduccionBobinasDetalle.HoraFin.HasValue ? "'" + pProduccionBobinasDetalle.HoraFin.Value.ToString("HH:mm") + "'" : "null") + ", " +
                                                           "Conforme = " + (pProduccionBobinasDetalle.Conforme == true ? "1" : "0") + ", " +
                                                           "codigoBobina = '" + pProduccionBobinasDetalle.CodigoBobina + "', " +
                                                           "ancho = " + (pProduccionBobinasDetalle.Ancho.HasValue ? "" + pProduccionBobinasDetalle.Ancho.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "velocidadPromedio = " + (pProduccionBobinasDetalle.VelocidadPromedio.HasValue ? "" + pProduccionBobinasDetalle.VelocidadPromedio.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq1 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro1 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer1 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq2 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro2 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer2 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoIzq3 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoIzq3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaCentro3 = " + (pProduccionBobinasDetalle.EspesorLaminaCentro3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaCentro3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLaminaExtremoDer3 = " + (pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLaminaExtremoDer3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina1 = " + (pProduccionBobinasDetalle.EspesorLamina1.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina2 = " + (pProduccionBobinasDetalle.EspesorLamina2.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina3 = " + (pProduccionBobinasDetalle.EspesorLamina3.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "espesorLamina4 = " + (pProduccionBobinasDetalle.EspesorLamina4.HasValue ? "" + pProduccionBobinasDetalle.EspesorLamina4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Utilizada = " + (pProduccionBobinasDetalle.Utilizada == true ? "1" : "0") + ", " +
                                                           "tiempoFabricacion = " + (pProduccionBobinasDetalle.TiempoFabricacion.HasValue ? "" + pProduccionBobinasDetalle.TiempoFabricacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "diametro = " + (pProduccionBobinasDetalle.Diametro.HasValue ? "" + pProduccionBobinasDetalle.Diametro.Value.ToString().Replace(',', '.') + "" : "null") + " " +
                                                       "where idProduccionBobina = " + pProduccionBobinasDetalle.IdProduccionBobina + " and " +
                                                             "codigoBobina = '" + pProduccionBobinasDetalle.CodigoBobina + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinasDetalle.IdProduccionBobina, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static proProduccionBobinasDetalle BuscarPorCodigoDeBobina(string pCodigoDeBobina, Conexion pConexion, bool pEnTransaccion)
        {
            proProduccionBobinasDetalle _detalle = new proProduccionBobinasDetalle();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinasDetalle " +
                                                       "where codigoBobina = '" + pCodigoDeBobina + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    _detalle = new proProduccionBobinasDetalle
                    {
                        IdProduccionBobina = Int32.Parse(dr["idProduccionBobina"].ToString()),
                        IdProducto = dr["idProducto"].ToString() != "" ? int.Parse(dr["idProducto"].ToString()) : (int?)null,
                        Cantidad = dr["cantidad"].ToString() != "" ? int.Parse(dr["cantidad"].ToString()) : (int?)null,
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = dr["numeroBobina"].ToString() != "" ? int.Parse(dr["numeroBobina"].ToString()) : (int?)null,
                        CodigoBobina = dr["codigoBobina"].ToString(),
                        HoraInicio = dr["horaInicio"].ToString() != "" ? DateTime.Parse(dr["horaInicio"].ToString()) : (DateTime?)null,
                        HoraFin = dr["horaFin"].ToString() != "" ? DateTime.Parse(dr["horaFin"].ToString()) : (DateTime?)null,
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorLamina1"].ToString() != "" ? decimal.Parse(dr["espesorLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorLamina2"].ToString() != "" ? decimal.Parse(dr["espesorLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorLamina3"].ToString() != "" ? decimal.Parse(dr["espesorLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorLamina4"].ToString() != "" ? decimal.Parse(dr["espesorLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        Utilizada = (bool)dr["Utilizada"],
                        TiempoFabricacion = dr["tiempoFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoFabricacion"].ToString()) : (decimal?)null
                    };
                }
                dr.Close();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                return _detalle;
            }
            catch (Exception ex)
            {
                if (pConexion.EnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}