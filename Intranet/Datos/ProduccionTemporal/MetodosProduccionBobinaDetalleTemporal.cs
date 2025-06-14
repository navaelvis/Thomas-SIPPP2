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
    public partial class MetodosProduccionBobinaDetalleTemporal
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionBobinaDetalleTemporal pProduccionBobinaDetalleTemporal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionBobinaDetalleTemporal (idProduccionBobinaTemporal, idProducto, codigoDeBobina, cantidad, peso, Conforme, " +
                                                                                                       "horaInicio, horaFin, " +
                                                                                                       "numeroDeBobina, ancho, velocidadPromedio, diametro, " +
                                                                                                       "espesorDeLaminaExtremoIzq1, espesorDeLaminaCentro1, espesorDeLaminaExtremoDer1, " +
                                                                                                       "espesorDeLaminaExtremoIzq2, espesorDeLaminaCentro2, espesorDeLaminaExtremoDer2, " +
                                                                                                       "espesorDeLaminaExtremoIzq3, espesorDeLaminaCentro3, espesorDeLaminaExtremoDer3, " +
                                                                                                       "espesorDeLamina1, espesorDeLamina2, espesorDeLamina3, espesorDeLamina4, tiempoDeFabricacion, " +
                                                                                                       "pnc, " +
                                                                                                       "fechaCreacion, usuario) " +
                                                       "values (" + pProduccionBobinaDetalleTemporal.IdProduccionBobinaTemporal + ", " +
                                                                "" + pProduccionBobinaDetalleTemporal.IdProducto + ", " +
                                                                "'" + pProduccionBobinaDetalleTemporal.CodigoDeBobina + "', " +
                                                                "" + pProduccionBobinaDetalleTemporal.Cantidad + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.Peso.HasValue ? pProduccionBobinaDetalleTemporal.Peso.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.Conforme == true ? "1" : "0") + ", " +
                                                                "'" + pProduccionBobinaDetalleTemporal.HoraInicio.ToString() + "', " +
                                                                "'" + pProduccionBobinaDetalleTemporal.HoraFin.ToString() + "', " +
                                                                "" + pProduccionBobinaDetalleTemporal.NumeroBobina + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.Ancho.HasValue ? pProduccionBobinaDetalleTemporal.Ancho.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.VelocidadPromedio.HasValue ? pProduccionBobinaDetalleTemporal.VelocidadPromedio.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.Diametro.HasValue ? pProduccionBobinaDetalleTemporal.Diametro.ToString().Replace(",", ".") : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLamina1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLamina2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLamina3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.EspesorLamina4.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.TiempoFabricacion.HasValue ? "" + pProduccionBobinaDetalleTemporal.TiempoFabricacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinaDetalleTemporal.PNC ? "1" : "0") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionBobinaDetalleTemporal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionBobinaDetalleTemporal.IdProduccionBobinaTemporal, "MetodosProduccionBobinaDetalleTemporal_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionBobinaDetalleTemporal pProduccionBobinaDetalleTemporal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinaDetalleTemporal " +
                                                       "set IdProduccionBobinaTemporal = " + pProduccionBobinaDetalleTemporal.IdProduccionBobinaTemporal + ", " +
                                                                "IdProducto = " + pProduccionBobinaDetalleTemporal.IdProducto + ", " +
                                                                "CodigoDeBobina = '" + pProduccionBobinaDetalleTemporal.CodigoDeBobina + "', " +
                                                                "Cantidad = " + pProduccionBobinaDetalleTemporal.Cantidad + ", " +
                                                                "Peso = " + (pProduccionBobinaDetalleTemporal.Peso.HasValue ? pProduccionBobinaDetalleTemporal.Peso.Value.ToString().Replace(",", ".") : "null") + ", " +
                                                                "Conforme = " + (pProduccionBobinaDetalleTemporal.Conforme == true ? "1" : "0") + ", " +
                                                                "horaInicio = '" + pProduccionBobinaDetalleTemporal.HoraInicio.ToString() + "', " +
                                                                "horaFin = '" + pProduccionBobinaDetalleTemporal.HoraFin.ToString() + "', " +
                                                                "NumeroDeBobina = " + pProduccionBobinaDetalleTemporal.NumeroBobina + ", " +
                                                                "Ancho = " + (pProduccionBobinaDetalleTemporal.Ancho.HasValue ? pProduccionBobinaDetalleTemporal.Ancho.ToString().Replace(",", ".") : "null") + ", " +
                                                                "VelocidadPromedio = " + (pProduccionBobinaDetalleTemporal.VelocidadPromedio.HasValue ? pProduccionBobinaDetalleTemporal.VelocidadPromedio.ToString().Replace(",", ".") : "null") + ", " +
                                                                "Diametro = " + (pProduccionBobinaDetalleTemporal.Diametro.HasValue ? pProduccionBobinaDetalleTemporal.Diametro.ToString().Replace(",", ".") : "null") + ", " +
                                                                "EspesorDeLaminaExtremoIzq1 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaCentro1 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaExtremoDer1 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaExtremoIzq2 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaCentro2 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaExtremoDer2 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaExtremoIzq3 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoIzq3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaCentro3 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaCentro3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaCentro3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLaminaExtremoDer3 = " + (pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLaminaExtremoDer3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLamina1 = " + (pProduccionBobinaDetalleTemporal.EspesorLamina1.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLamina2 = " + (pProduccionBobinaDetalleTemporal.EspesorLamina2.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLamina3 = " + (pProduccionBobinaDetalleTemporal.EspesorLamina3.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "EspesorDeLamina4 = " + (pProduccionBobinaDetalleTemporal.EspesorLamina4.HasValue ? "" + pProduccionBobinaDetalleTemporal.EspesorLamina4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "TiempoDeFabricacion = " + (pProduccionBobinaDetalleTemporal.TiempoFabricacion.HasValue ? "" + pProduccionBobinaDetalleTemporal.TiempoFabricacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "pnc = " + (pProduccionBobinaDetalleTemporal.PNC ? "1" : "0") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProduccionBobinaDetalleTemporal.Usuario + "' " +
                                                       "where IdProduccionBobinaTemporal = " + pProduccionBobinaDetalleTemporal.IdProduccionBobinaTemporal + " and " +
                                                             "CodigoDeBobina = '" + pProduccionBobinaDetalleTemporal.CodigoDeBobina + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (i > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinaDetalleTemporal.IdProduccionBobinaTemporal, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(string pCodigoDeBobina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinaDetalleTemporal " +
                                                       "where codigoDebobina = '" + pCodigoDeBobina + "'", pConexion.ConexionZupla);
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

        public static proProduccionBobinaDetalleTemporal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinaDetalleTemporal " +
                                                       "where idProduccionBobinaTemporal = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinaDetalleTemporal _ProduccionBobinaDetalleTemporal = new proProduccionBobinaDetalleTemporal
                    {
                        IdProduccionBobinaTemporal = Int32.Parse(dr["idProduccionBobinaTemporal"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        Cantidad = int.Parse(dr["cantidad"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = int.Parse(dr["numeroDeBobina"].ToString()),
                        CodigoDeBobina = dr["codigoDeBobina"].ToString(),
                        HoraInicio = TimeSpan.Parse(dr["horaInicio"].ToString()),
                        HoraFin = TimeSpan.Parse(dr["horaFin"].ToString()),
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorDeLamina1"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorDeLamina2"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorDeLamina3"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorDeLamina4"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorDeLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorDeLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorDeLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorDeLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorDeLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorDeLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorDeLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorDeLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorDeLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        TiempoFabricacion = dr["tiempoDeFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoDeFabricacion"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinaDetalleTemporal;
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

        public static List<proProduccionBobinaDetalleTemporal> BuscarPorIdProduccionBobinaTemporal(int pIdProduccionBobinaTemporal, Conexion pConexion)
        {
            List<proProduccionBobinaDetalleTemporal> _ProduccionBobinaDetalleTemporals = new List<proProduccionBobinaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinaDetalleTemporal " +
                                                       "where idProduccionBobinaTemporal = " + pIdProduccionBobinaTemporal + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionBobinaDetalleTemporal _ProduccionBobinaDetalleTemporal = new proProduccionBobinaDetalleTemporal
                    {
                        IdProduccionBobinaTemporal = Int32.Parse(dr["idProduccionBobinaTemporal"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        Cantidad = int.Parse(dr["cantidad"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = int.Parse(dr["numeroDeBobina"].ToString()),
                        CodigoDeBobina = dr["codigoDeBobina"].ToString(),
                        HoraInicio = TimeSpan.Parse(dr["horaInicio"].ToString()),
                        HoraFin = TimeSpan.Parse(dr["horaFin"].ToString()),
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorDeLamina1"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorDeLamina2"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorDeLamina3"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorDeLamina4"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorDeLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorDeLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorDeLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorDeLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorDeLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorDeLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorDeLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorDeLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorDeLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        TiempoFabricacion = dr["tiempoDeFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoDeFabricacion"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() == "1",
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionBobinaDetalleTemporals.Add(_ProduccionBobinaDetalleTemporal);
                }
                return _ProduccionBobinaDetalleTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinaDetalleTemporal> BuscarPorFechaPlantaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            List<proProduccionBobinaDetalleTemporal> _ProduccionBobinaDetalleTemporals = new List<proProduccionBobinaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinaDetalleTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "IdLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionBobinaDetalleTemporal _ProduccionBobinaDetalleTemporal = new proProduccionBobinaDetalleTemporal
                    {
                        IdProduccionBobinaTemporal = Int32.Parse(dr["idProduccionBobinaTemporal"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        Cantidad = int.Parse(dr["cantidad"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = int.Parse(dr["numeroDeBobina"].ToString()),
                        CodigoDeBobina = dr["codigoDeBobina"].ToString(),
                        HoraInicio = TimeSpan.Parse(dr["horaInicio"].ToString()),
                        HoraFin = TimeSpan.Parse(dr["horaFin"].ToString()),
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorDeLamina1"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorDeLamina2"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorDeLamina3"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorDeLamina4"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorDeLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorDeLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorDeLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorDeLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorDeLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorDeLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorDeLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorDeLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorDeLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        TiempoFabricacion = dr["tiempoDeFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoDeFabricacion"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionBobinaDetalleTemporals.Add(_ProduccionBobinaDetalleTemporal);
                }
                return _ProduccionBobinaDetalleTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinaDetalleTemporal> BuscarPorFechaPlantaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionBobinaDetalleTemporal> _ProduccionBobinaDetalleTemporals = new List<proProduccionBobinaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinaDetalleTemporal " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "IdLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionBobinaDetalleTemporal _ProduccionBobinaDetalleTemporal = new proProduccionBobinaDetalleTemporal
                    {
                        IdProduccionBobinaTemporal = Int32.Parse(dr["idProduccionBobinaTemporal"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        Cantidad = int.Parse(dr["cantidad"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = int.Parse(dr["numeroDeBobina"].ToString()),
                        CodigoDeBobina = dr["codigoDeBobina"].ToString(),
                        HoraInicio = TimeSpan.Parse(dr["horaInicio"].ToString()),
                        HoraFin = TimeSpan.Parse(dr["horaFin"].ToString()),
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorDeLamina1"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorDeLamina2"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorDeLamina3"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorDeLamina4"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorDeLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorDeLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorDeLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorDeLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorDeLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorDeLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorDeLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorDeLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorDeLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        TiempoFabricacion = dr["tiempoDeFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoDeFabricacion"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionBobinaDetalleTemporals.Add(_ProduccionBobinaDetalleTemporal);
                }
                return _ProduccionBobinaDetalleTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinaDetalleTemporal> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionBobinaDetalleTemporal> _ProduccionBobinaDetalleTemporals = new List<proProduccionBobinaDetalleTemporal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinaDetalleTemporal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionBobinaDetalleTemporal _ProduccionBobinaDetalleTemporal = new proProduccionBobinaDetalleTemporal
                    {
                        IdProduccionBobinaTemporal = Int32.Parse(dr["idProduccionBobinaTemporal"].ToString()),
                        IdProducto = int.Parse(dr["idProducto"].ToString()),
                        Cantidad = int.Parse(dr["cantidad"].ToString()),
                        Peso = dr["peso"].ToString() != "" ? decimal.Parse(dr["peso"].ToString()) : (decimal?)null,
                        NumeroBobina = int.Parse(dr["numeroDeBobina"].ToString()),
                        CodigoDeBobina = dr["codigoDeBobina"].ToString(),
                        HoraInicio = TimeSpan.Parse(dr["horaInicio"].ToString()),
                        HoraFin = TimeSpan.Parse(dr["horaFin"].ToString()),
                        Conforme = (bool)dr["Conforme"],
                        Ancho = dr["ancho"].ToString() != "" ? decimal.Parse(dr["ancho"].ToString()) : (decimal?)null,
                        VelocidadPromedio = dr["velocidadPromedio"].ToString() != "" ? decimal.Parse(dr["velocidadPromedio"].ToString()) : (decimal?)null,
                        Diametro = dr["diametro"].ToString() != "" ? decimal.Parse(dr["diametro"].ToString()) : (decimal?)null,
                        EspesorLamina1 = dr["espesorDeLamina1"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina1"].ToString()) : (decimal?)null,
                        EspesorLamina2 = dr["espesorDeLamina2"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina2"].ToString()) : (decimal?)null,
                        EspesorLamina3 = dr["espesorDeLamina3"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina3"].ToString()) : (decimal?)null,
                        EspesorLamina4 = dr["espesorDeLamina4"].ToString() != "" ? decimal.Parse(dr["espesorDeLamina4"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq1 = dr["espesorDeLaminaExtremoIzq1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq1"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro1 = dr["espesorDeLaminaCentro1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer1 = dr["espesorDeLaminaExtremoDer1"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer1"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq2 = dr["espesorDeLaminaExtremoIzq2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq2"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro2 = dr["espesorDeLaminaCentro2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer2 = dr["espesorDeLaminaExtremoDer2"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer2"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoIzq3 = dr["espesorDeLaminaExtremoIzq3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoIzq3"].ToString()) : (decimal?)null,
                        EspesorLaminaCentro3 = dr["espesorDeLaminaCentro3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaCentro3"].ToString()) : (decimal?)null,
                        EspesorLaminaExtremoDer3 = dr["espesorDeLaminaExtremoDer3"].ToString() != "" ? decimal.Parse(dr["espesorDeLaminaExtremoDer3"].ToString()) : (decimal?)null,
                        TiempoFabricacion = dr["tiempoDeFabricacion"].ToString() != "" ? decimal.Parse(dr["tiempoDeFabricacion"].ToString()) : (decimal?)null,
                        PNC = dr["PNC"].ToString() != "1" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ProduccionBobinaDetalleTemporals.Add(_ProduccionBobinaDetalleTemporal);
                }
                return _ProduccionBobinaDetalleTemporals;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}