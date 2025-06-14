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
    public partial class MetodosParametroMaquina
    {
        #region Métodos públicos
        public static bool Insertar(proParametroMaquina pParametroMaquina, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proParametroMaquina (fecha, idTurno, idMaquina, idProduccion, " +
                                                                                        "presionDePreformado, presionDeFormacion, presionDeSoplado, velocidad, presionDeVacio, " +
                                                                                        "potenciaDeTornillo, velocidadDeArrastre, velocidadDeCorte, " +
                                                                                        "zona1, zona2, zona3, zona4, zona5, zona6, zona7, zona8, zona9, zona10, zona11, zona12, zona13, " +
                                                                                        "ciclosPorMinuto, tiempoDeProduccion, ciclosDeProduccion, " +
                                                                                        "cantidadDeVasos, presionRedDeAire, presionAireDeMoldeo, presionPisadorPrincipal, " +
                                                                                        "presionPisadorInicial, presionCilindroFuelle, presionRedDeAgua, temperaturaRedAgua, " +
                                                                                        "temperaturaEntradaMolde, temperaturaMoldeSuperiorSalida, temperaturaMoldeInferiorSalida, " +
                                                                                        "temperaturaFondo, temperaturaRieles, " +
                                                                                        "pistonSuperiorCon, " +
                                                                                        "aireDeMoldeoCon, " +
                                                                                        "pisadorCon, " +
                                                                                        "expulsorAireSopladoCon, " +
                                                                                        "vacioCon, " +
                                                                                        "expulsorHaciaAdelanteCon, " +
                                                                                        "expulsorHaciaAtrasCon, " +
                                                                                        "presionDeMoldeoCon, " +
                                                                                        "presionDePisadorCon, " +
                                                                                        "pistonSuperiorDesc, " +
                                                                                        "aireDeMoldeoDesc, " +
                                                                                        "pisadorDesc, " +
                                                                                        "expulsorSopladoDesc, " +
                                                                                        "vacioDesc, " +
                                                                                        "aireDeMoldeoDespues, " +
                                                                                        "alturaDelPiston, " +
                                                                                        "velocidadHaciaArriba, " +
                                                                                        "velocidadHaciaAbajo, " +
                                                                                        "unoSuperiorCalefaccion, " +
                                                                                        "dosSuperiorCalefaccion, " +
                                                                                        "tresSuperiorCalefaccion, " +
                                                                                        "cuatroSuperiorCalefaccion, " +
                                                                                        "cincoSuperiorCalefaccion, " +
                                                                                        "seisSuperiorCalefaccion, " +
                                                                                        "sieteSuperiorCalefaccion, " +
                                                                                        "ochoSuperiorCalefaccion, " +
                                                                                        "nueveSuperiorCalefaccion, " +
                                                                                        "unoInferiorCalefaccion, " +
                                                                                        "dosInferiorCalefaccion, " +
                                                                                        "tresInferiorCalefaccion, " +
                                                                                        "cuatroInferiorCalefaccion, " +
                                                                                        "cincoInferiorCalefaccion, " +
                                                                                        "seisInferiorCalefaccion, " +
                                                                                        "sieteInferiorCalefaccion, " +
                                                                                        "ochoInferiorCalefaccion, " +
                                                                                        "nueveInferiorCalefaccion, " +
                                                                                        "temperaturaDeAguaCalefaccion, " +
                                                                                        "presionDeAguaCalefaccion, " +
                                                                                        "cargaMM, " +
                                                                                        "esperaMM, " +
                                                                                        "velocidadPorcentaje, " +
                                                                                        "descargaMM, " +
                                                                                        "rodillo1, " +
                                                                                        "rodillo2, " +
                                                                                        "refaccion, " +
                                                                                        "ciclosDeArranque, " +
                                                                                        "longitudDeAvance, " +
                                                                                        "velocidadDeAvance, " +
                                                                                        "regulacionDeMesaSuperior, " +
                                                                                        "sectorDeMoldeoAngulo, " +
                                                                                        "haciaAbajoAngulo, " +
                                                                                        "bascularAngulo, " +
                                                                                        "haciaArribaAngulo, " +
                                                                                        "cerrarAngulo, " +
                                                                                        "finAngulo, " +
                                                                                        "sectorDeMoldeoVelocidad, " +
                                                                                        "haciaAbajoVelocidad, " +
                                                                                        "bascularVelocidad, " +
                                                                                        "haciaArribaVelocidad, " +
                                                                                        "cerrarVelocidad, " +
                                                                                        "finVelocidad, " +
                                                                                        "proporcion, " +
                                                                                        "VelocidadDeMotorPrincipal, " +
                                                                                        "VelicidadDeBombaDeEngranaje, " +
                                                                                        "Entrada01, " +
                                                                                        "Tornillo1x, " +
                                                                                        "Filtro2x, " +
                                                                                        "Bomba3x, " +
                                                                                        "Cabezal4x, " +
                                                                                        "Rodillo1Temperatura, " +
                                                                                        "Rodillo2Temperatura, " +
                                                                                        "Rodillo3Temperatura, " +
                                                                                        "Rodillo1Velocidad, " +
                                                                                        "Rodillo2Velocidad, " +
                                                                                        "Rodillo3Velocidad, " +
                                                                                        "RodilloDeArrastre, " +
                                                                                        "IzqRodillo12Der, " +
                                                                                        "IzqRodillo23Der, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pParametroMaquina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pParametroMaquina.IdTurno + ", " +
                                                                "" + pParametroMaquina.IdMaquina + ", " +
                                                                "" + (pParametroMaquina.IdProduccion.HasValue ? "" + pParametroMaquina.IdProduccion.Value.ToString() + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionDePreformado.HasValue ? "" + pParametroMaquina.PresionDePreformado.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionDeFormacion.HasValue ? "" + pParametroMaquina.PresionDeFormacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionDeSoplado.HasValue ? "" + pParametroMaquina.PresionDeSoplado.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Velocidad.HasValue ? "" + pParametroMaquina.Velocidad.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionDeVacio.HasValue ? "" + pParametroMaquina.PresionDeVacio.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PotenciaDeTornillo.HasValue ? "" + pParametroMaquina.PotenciaDeTornillo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.VelocidadDeArrastre.HasValue ? "" + pParametroMaquina.VelocidadDeArrastre.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.VelocidadDeCorte.HasValue ? "" + pParametroMaquina.VelocidadDeCorte.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona1.HasValue ? "" + pParametroMaquina.Zona1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona2.HasValue ? "" + pParametroMaquina.Zona2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona3.HasValue ? "" + pParametroMaquina.Zona3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona4.HasValue ? "" + pParametroMaquina.Zona4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona5.HasValue ? "" + pParametroMaquina.Zona5.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona6.HasValue ? "" + pParametroMaquina.Zona6.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona7.HasValue ? "" + pParametroMaquina.Zona7.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona8.HasValue ? "" + pParametroMaquina.Zona8.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona9.HasValue ? "" + pParametroMaquina.Zona9.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona10.HasValue ? "" + pParametroMaquina.Zona10.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona11.HasValue ? "" + pParametroMaquina.Zona11.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona12.HasValue ? "" + pParametroMaquina.Zona12.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.Zona13.HasValue ? "" + pParametroMaquina.Zona13.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.CiclosPorMinuto.HasValue ? "" + pParametroMaquina.CiclosPorMinuto.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TiempoDeProduccion.HasValue ? "" + pParametroMaquina.TiempoDeProduccion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.CiclosDeProduccion.HasValue ? "" + pParametroMaquina.CiclosDeProduccion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.CantidadDeVasos.HasValue ? "" + pParametroMaquina.CantidadDeVasos.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionRedDeAire.HasValue ? "" + pParametroMaquina.PresionRedDeAire.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionAireDeMoldeo.HasValue ? "" + pParametroMaquina.PresionAireDeMoldeo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionPisadorPrincipal.HasValue ? "" + pParametroMaquina.PresionPisadorPrincipal.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionPisadorInicial.HasValue ? "" + pParametroMaquina.PresionPisadorInicial.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionCilindroFuelle.HasValue ? "" + pParametroMaquina.PresionCilindroFuelle.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.PresionRedDeAgua.HasValue ? "" + pParametroMaquina.PresionRedDeAgua.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaRedAgua.HasValue ? "" + pParametroMaquina.TemperaturaRedAgua.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaEntradaMolde.HasValue ? "" + pParametroMaquina.TemperaturaEntradaMolde.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaMoldeSuperiorSalida.HasValue ? "" + pParametroMaquina.TemperaturaMoldeSuperiorSalida.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaMoldeInferiorSalida.HasValue ? "" + pParametroMaquina.TemperaturaMoldeInferiorSalida.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaFondo.HasValue ? "" + pParametroMaquina.TemperaturaFondo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pParametroMaquina.TemperaturaRieles.HasValue ? "" + pParametroMaquina.TemperaturaRieles.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + pParametroMaquina.PistonSuperiorCon + "', " +
                                                                "'" + pParametroMaquina.AireDeMoldeoCon + "', " +
                                                                "'" + pParametroMaquina.PisadorCon + "', " +
                                                                "'" + pParametroMaquina.ExpulsorSopladoCon + "', " +
                                                                "'" + pParametroMaquina.VacioCon + "', " +
                                                                "'" + pParametroMaquina.ExpulsorAdelanteCon + "', " +
                                                                "'" + pParametroMaquina.ExpulsorAtrasCon + "', " +
                                                                "'" + pParametroMaquina.PresionDeMoldeoCon + "', " +
                                                                "'" + pParametroMaquina.PresionDePisadorCon + "', " +
                                                                "'" + pParametroMaquina.PistonSuperiorDesc + "', " +
                                                                "'" + pParametroMaquina.AireDeMoldeoDesc + "', " +
                                                                "'" + pParametroMaquina.PisadorDesc + "', " +
                                                                "'" + pParametroMaquina.ExpulsorSopladoDesc + "', " +
                                                                "'" + pParametroMaquina.VacioDesc + "', " +
                                                                "'" + pParametroMaquina.AireDeMoldeoDespues + "', " +
                                                                "'" + pParametroMaquina.AlturaDelPiston + "', " +
                                                                "'" + pParametroMaquina.VelocidadHaciaArriba + "', " +
                                                                "'" + pParametroMaquina.VelocidadHaciaAbajo + "', " +
                                                                "'" + pParametroMaquina.UnoSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.DosSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.TresSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.CuatroSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.CincoSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.SeisSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.SieteSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.OchoSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.NueveSuperiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.UnoInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.DosInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.TresInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.CuatroInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.CincoInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.SeisInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.SieteInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.OchoInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.NueveInferiorCalefaccion + "', " +
                                                                "'" + pParametroMaquina.TemperaturaDeAguaCalefaccion + "', " +
                                                                "'" + pParametroMaquina.PresionDeAguaCalefaccion + "', " +
                                                                "'" + pParametroMaquina.CargaMM + "', " +
                                                                "'" + pParametroMaquina.EsperaMM + "', " +
                                                                "'" + pParametroMaquina.VelocidadPorcentaje + "', " +
                                                                "'" + pParametroMaquina.DescargaMM + "', " +
                                                                "'" + pParametroMaquina.Rodillo1 + "', " +
                                                                "'" + pParametroMaquina.Rodillo2 + "', " +
                                                                "'" + pParametroMaquina.Refaccion + "', " +
                                                                "'" + pParametroMaquina.CiclosDeArranque + "', " +
                                                                "'" + pParametroMaquina.LongitudDeAvance + "', " +
                                                                "'" + pParametroMaquina.VelocidadDeAvance + "', " +
                                                                "'" + pParametroMaquina.RegulacionDeMesaDespues + "', " +
                                                                "'" + pParametroMaquina.SectorDeMoldeoAngulo + "', " +
                                                                "'" + pParametroMaquina.HaciaAbajoAngulo + "', " +
                                                                "'" + pParametroMaquina.BascularAngulo + "', " +
                                                                "'" + pParametroMaquina.HaciaArribaAngulo + "', " +
                                                                "'" + pParametroMaquina.CerrarAngulo + "', " +
                                                                "'" + pParametroMaquina.FinAngulo + "', " +
                                                                "'" + pParametroMaquina.SectorDeMoldeoVelocidad + "', " +
                                                                "'" + pParametroMaquina.HaciaAbajoVelocidad + "', " +
                                                                "'" + pParametroMaquina.BascularVelocidad + "', " +
                                                                "'" + pParametroMaquina.HaciaArribaVelocidad + "', " +
                                                                "'" + pParametroMaquina.CerrarVelocidad + "', " +
                                                                "'" + pParametroMaquina.FinVelocidad + "', " +
                                                                "'" + pParametroMaquina.Proporcion + "', " +
                                                                "'" + pParametroMaquina.VelocidadDeMotorPrincipal + "', " +
                                                                "'" + pParametroMaquina.VelicidadDeBombaDeEngranaje + "', " +
                                                                "'" + pParametroMaquina.Entrada01 + "', " +
                                                                "'" + pParametroMaquina.Tornillo1x + "', " +
                                                                "'" + pParametroMaquina.Filtro2x + "', " +
                                                                "'" + pParametroMaquina.Bomba3x + "', " +
                                                                "'" + pParametroMaquina.Cabezal4x + "', " +
                                                                "'" + pParametroMaquina.Rodillo1Temperatura + "', " +
                                                                "'" + pParametroMaquina.Rodillo2Temperatura + "', " +
                                                                "'" + pParametroMaquina.Rodillo3Temperatura + "', " +
                                                                "'" + pParametroMaquina.Rodillo1Velocidad + "', " +
                                                                "'" + pParametroMaquina.Rodillo2Velocidad + "', " +
                                                                "'" + pParametroMaquina.Rodillo3Velocidad + "', " +
                                                                "'" + pParametroMaquina.RodilloDeArrastre + "', " +
                                                                "'" + pParametroMaquina.IzqRodillo12Der + "', " +
                                                                "'" + pParametroMaquina.IzqRodillo23Der + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pParametroMaquina.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pParametroMaquina.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proParametroMaquina pParametroMaquina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proParametroMaquina " +
                                                       "set fecha = '" + pParametroMaquina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pParametroMaquina.IdTurno + ", " +
                                                           "idMaquina = " + pParametroMaquina.IdMaquina + ", " +
                                                           "idProduccion = " + (pParametroMaquina.IdProduccion.HasValue ? pParametroMaquina.IdProduccion.Value.ToString() : "null") + ", " +
                                                           "presionDePreformado = " + (pParametroMaquina.PresionDePreformado.HasValue ? "" + pParametroMaquina.PresionDePreformado.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionDeFormacion = " + (pParametroMaquina.PresionDeFormacion.HasValue ? "" + pParametroMaquina.PresionDeFormacion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionDeSoplado = " + (pParametroMaquina.PresionDeSoplado.HasValue ? "" + pParametroMaquina.PresionDeSoplado.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Velocidad = " + (pParametroMaquina.Velocidad.HasValue ? "" + pParametroMaquina.Velocidad.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionDeVacio = " + (pParametroMaquina.PresionDeVacio.HasValue ? "" + pParametroMaquina.PresionDeVacio.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PotenciaDeTornillo = " + (pParametroMaquina.PotenciaDeTornillo.HasValue ? "" + pParametroMaquina.PotenciaDeTornillo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "VelocidadDeArrastre = " + (pParametroMaquina.VelocidadDeArrastre.HasValue ? "" + pParametroMaquina.VelocidadDeArrastre.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "VelocidadDeCorte = " + (pParametroMaquina.VelocidadDeCorte.HasValue ? "" + pParametroMaquina.VelocidadDeCorte.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona1 = " + (pParametroMaquina.Zona1.HasValue ? "" + pParametroMaquina.Zona1.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona2 = " + (pParametroMaquina.Zona2.HasValue ? "" + pParametroMaquina.Zona2.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona3 = " + (pParametroMaquina.Zona3.HasValue ? "" + pParametroMaquina.Zona3.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona4 = " + (pParametroMaquina.Zona4.HasValue ? "" + pParametroMaquina.Zona4.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona5 = " + (pParametroMaquina.Zona5.HasValue ? "" + pParametroMaquina.Zona5.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona6 = " + (pParametroMaquina.Zona6.HasValue ? "" + pParametroMaquina.Zona6.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona7 = " + (pParametroMaquina.Zona7.HasValue ? "" + pParametroMaquina.Zona7.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona8 = " + (pParametroMaquina.Zona8.HasValue ? "" + pParametroMaquina.Zona8.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona9 = " + (pParametroMaquina.Zona9.HasValue ? "" + pParametroMaquina.Zona9.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona10 = " + (pParametroMaquina.Zona10.HasValue ? "" + pParametroMaquina.Zona10.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona11 = " + (pParametroMaquina.Zona11.HasValue ? "" + pParametroMaquina.Zona11.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona12 = " + (pParametroMaquina.Zona12.HasValue ? "" + pParametroMaquina.Zona12.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Zona13 = " + (pParametroMaquina.Zona13.HasValue ? "" + pParametroMaquina.Zona13.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "CiclosPorMinuto = " + (pParametroMaquina.CiclosPorMinuto.HasValue ? "" + pParametroMaquina.CiclosPorMinuto.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TiempoDeProduccion = " + (pParametroMaquina.TiempoDeProduccion.HasValue ? "" + pParametroMaquina.TiempoDeProduccion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "CiclosDeProduccion = " + (pParametroMaquina.CiclosDeProduccion.HasValue ? "" + pParametroMaquina.CiclosDeProduccion.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "CantidadDeVasos = " + (pParametroMaquina.CantidadDeVasos.HasValue ? "" + pParametroMaquina.CantidadDeVasos.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionRedDeAire = " + (pParametroMaquina.PresionRedDeAire.HasValue ? "" + pParametroMaquina.PresionRedDeAire.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionAireDeMoldeo = " + (pParametroMaquina.PresionAireDeMoldeo.HasValue ? "" + pParametroMaquina.PresionAireDeMoldeo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionPisadorPrincipal = " + (pParametroMaquina.PresionPisadorPrincipal.HasValue ? "" + pParametroMaquina.PresionPisadorPrincipal.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionPisadorInicial = " + (pParametroMaquina.PresionPisadorInicial.HasValue ? "" + pParametroMaquina.PresionPisadorInicial.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionCilindroFuelle = " + (pParametroMaquina.PresionCilindroFuelle.HasValue ? "" + pParametroMaquina.PresionCilindroFuelle.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "PresionRedDeAgua = " + (pParametroMaquina.PresionRedDeAgua.HasValue ? "" + pParametroMaquina.PresionRedDeAgua.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaRedAgua = " + (pParametroMaquina.TemperaturaRedAgua.HasValue ? "" + pParametroMaquina.TemperaturaRedAgua.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaEntradaMolde = " + (pParametroMaquina.TemperaturaEntradaMolde.HasValue ? "" + pParametroMaquina.TemperaturaEntradaMolde.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaMoldeSuperiorSalida = " + (pParametroMaquina.TemperaturaMoldeSuperiorSalida.HasValue ? "" + pParametroMaquina.TemperaturaMoldeSuperiorSalida.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaMoldeInferiorSalida = " + (pParametroMaquina.TemperaturaMoldeInferiorSalida.HasValue ? "" + pParametroMaquina.TemperaturaMoldeInferiorSalida.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaFondo = " + (pParametroMaquina.TemperaturaFondo.HasValue ? "" + pParametroMaquina.TemperaturaFondo.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "TemperaturaRieles = " + (pParametroMaquina.TemperaturaRieles.HasValue ? "" + pParametroMaquina.TemperaturaRieles.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "PistonSuperiorCon = '" + pParametroMaquina.PistonSuperiorCon + "', " +
                                                            "AireDeMoldeoCon = '" + pParametroMaquina.AireDeMoldeoCon + "', " +
                                                            "PisadorCon = '" + pParametroMaquina.PisadorCon + "', " +
                                                            "ExpulsorAireSopladoCon = '" + pParametroMaquina.ExpulsorSopladoCon + "', " +
                                                            "VacioCon = '" + pParametroMaquina.VacioCon + "', " +
                                                            "ExpulsorHaciaAdelanteCon = '" + pParametroMaquina.ExpulsorAdelanteCon + "', " +
                                                            "ExpulsorHaciaAtrasCon = '" + pParametroMaquina.ExpulsorAtrasCon + "', " +
                                                            "PresionDeMoldeoCon = '" + pParametroMaquina.PresionDeMoldeoCon + "', " +
                                                            "PresionDePisadorCon = '" + pParametroMaquina.PresionDePisadorCon + "', " +
                                                            "PistonSuperiorDesc = '" + pParametroMaquina.PistonSuperiorDesc + "', " +
                                                            "AireDeMoldeoDesc = '" + pParametroMaquina.AireDeMoldeoDesc + "', " +
                                                            "PisadorDesc = '" + pParametroMaquina.PisadorDesc + "', " +
                                                            "ExpulsorSopladoDesc = '" + pParametroMaquina.ExpulsorSopladoDesc + "', " +
                                                            "VacioDesc = '" + pParametroMaquina.VacioDesc + "', " +
                                                            "AireDeMoldeoDespues = '" + pParametroMaquina.AireDeMoldeoDespues + "', " +
                                                            "AlturaDelPiston = '" + pParametroMaquina.AlturaDelPiston + "', " +
                                                            "VelocidadHaciaArriba = '" + pParametroMaquina.VelocidadHaciaArriba + "', " +
                                                            "VelocidadHaciaAbajo = '" + pParametroMaquina.VelocidadHaciaAbajo + "', " +
                                                            "UnoSuperiorCalefaccion = '" + pParametroMaquina.UnoSuperiorCalefaccion + "', " +
                                                            "DosSuperiorCalefaccion = '" + pParametroMaquina.DosSuperiorCalefaccion + "', " +
                                                            "TresSuperiorCalefaccion = '" + pParametroMaquina.TresSuperiorCalefaccion + "', " +
                                                            "CuatroSuperiorCalefaccion = '" + pParametroMaquina.CuatroSuperiorCalefaccion + "', " +
                                                            "CincoSuperiorCalefaccion = '" + pParametroMaquina.CincoSuperiorCalefaccion + "', " +
                                                            "SeisSuperiorCalefaccion = '" + pParametroMaquina.SeisSuperiorCalefaccion + "', " +
                                                            "SieteSuperiorCalefaccion = '" + pParametroMaquina.SieteSuperiorCalefaccion + "', " +
                                                            "OchoSuperiorCalefaccion = '" + pParametroMaquina.OchoSuperiorCalefaccion + "', " +
                                                            "NueveSuperiorCalefaccion = '" + pParametroMaquina.NueveSuperiorCalefaccion + "', " +
                                                            "UnoInferiorCalefaccion = '" + pParametroMaquina.UnoInferiorCalefaccion + "', " +
                                                            "DosInferiorCalefaccion = '" + pParametroMaquina.DosInferiorCalefaccion + "', " +
                                                            "TresInferiorCalefaccion = '" + pParametroMaquina.TresInferiorCalefaccion + "', " +
                                                            "CuatroInferiorCalefaccion = '" + pParametroMaquina.CuatroInferiorCalefaccion + "', " +
                                                            "CincoInferiorCalefaccion = '" + pParametroMaquina.CincoInferiorCalefaccion + "', " +
                                                            "SeisInferiorCalefaccion = '" + pParametroMaquina.SeisInferiorCalefaccion + "', " +
                                                            "SieteInferiorCalefaccion = '" + pParametroMaquina.SieteInferiorCalefaccion + "', " +
                                                            "OchoInferiorCalefaccion = '" + pParametroMaquina.OchoInferiorCalefaccion + "', " +
                                                            "NueveInferiorCalefaccion = '" + pParametroMaquina.NueveInferiorCalefaccion + "', " +
                                                            "TemperaturaDeAguaCalefaccion = '" + pParametroMaquina.TemperaturaDeAguaCalefaccion + "', " +
                                                            "PresionDeAguaCalefaccion = '" + pParametroMaquina.PresionDeAguaCalefaccion + "', " +
                                                            "CargaMM = '" + pParametroMaquina.CargaMM + "', " +
                                                            "EsperaMM = '" + pParametroMaquina.EsperaMM + "', " +
                                                            "VelocidadPorcentaje = '" + pParametroMaquina.VelocidadPorcentaje + "', " +
                                                            "DescargaMM = '" + pParametroMaquina.DescargaMM + "', " +
                                                            "Rodillo1 = '" + pParametroMaquina.Rodillo1 + "', " +
                                                            "Rodillo2 = '" + pParametroMaquina.Rodillo2 + "', " +
                                                            "Refaccion = '" + pParametroMaquina.Refaccion + "', " +
                                                            "CiclosDeArranque = '" + pParametroMaquina.CiclosDeArranque + "', " +
                                                            "LongitudDeAvance = '" + pParametroMaquina.LongitudDeAvance + "', " +
                                                            "VelocidadDeAvance = '" + pParametroMaquina.VelocidadDeAvance + "', " +
                                                            "RegulacionDeMesaSuperior = '" + pParametroMaquina.RegulacionDeMesaDespues + "', " +
                                                            "SectorDeMoldeoAngulo = '" + pParametroMaquina.SectorDeMoldeoAngulo + "', " +
                                                            "HaciaAbajoAngulo = '" + pParametroMaquina.HaciaAbajoAngulo + "', " +
                                                            "BascularAngulo = '" + pParametroMaquina.BascularAngulo + "', " +
                                                            "HaciaArribaAngulo = '" + pParametroMaquina.HaciaArribaAngulo + "', " +
                                                            "CerrarAngulo = '" + pParametroMaquina.CerrarAngulo + "', " +
                                                            "FinAngulo = '" + pParametroMaquina.FinAngulo + "', " +
                                                            "SectorDeMoldeoVelocidad = '" + pParametroMaquina.SectorDeMoldeoVelocidad + "', " +
                                                            "HaciaAbajoVelocidad = '" + pParametroMaquina.HaciaAbajoVelocidad + "', " +
                                                            "BascularVelocidad = '" + pParametroMaquina.BascularVelocidad + "', " +
                                                            "HaciaArribaVelocidad = '" + pParametroMaquina.HaciaArribaVelocidad + "', " +
                                                            "CerrarVelocidad = '" + pParametroMaquina.CerrarVelocidad + "', " +
                                                            "FinVelocidad = '" + pParametroMaquina.FinVelocidad + "', " +
                                                            "Proporcion = '" + pParametroMaquina.Proporcion + "', " +
                                                            "VelocidadDeMotorPrincipal = '" + pParametroMaquina.VelocidadDeMotorPrincipal + "', " +
                                                            "VelicidadDeBombaDeEngranaje = '" + pParametroMaquina.VelicidadDeBombaDeEngranaje + "', " +
                                                            "Entrada01 = '" + pParametroMaquina.Entrada01 + "', " +
                                                            "Tornillo1x = '" + pParametroMaquina.Tornillo1x + "', " +
                                                            "Filtro2x = '" + pParametroMaquina.Filtro2x + "', " +
                                                            "Bomba3x = '" + pParametroMaquina.Bomba3x + "', " +
                                                            "Cabezal4x = '" + pParametroMaquina.Cabezal4x + "', " +
                                                            "Rodillo1Temperatura = '" + pParametroMaquina.Rodillo1Temperatura + "', " +
                                                            "Rodillo2Temperatura = '" + pParametroMaquina.Rodillo2Temperatura + "', " +
                                                            "Rodillo3Temperatura = '" + pParametroMaquina.Rodillo3Temperatura + "', " +
                                                            "Rodillo1Velocidad = '" + pParametroMaquina.Rodillo1Velocidad + "', " +
                                                            "Rodillo2Velocidad = '" + pParametroMaquina.Rodillo2Velocidad + "', " +
                                                            "Rodillo3Velocidad = '" + pParametroMaquina.Rodillo3Velocidad + "', " +
                                                            "RodilloDeArrastre = '" + pParametroMaquina.RodilloDeArrastre + "', " +
                                                            "IzqRodillo12Der = '" + pParametroMaquina.IzqRodillo12Der + "', " +
                                                            "IzqRodillo23Der = '" + pParametroMaquina.IzqRodillo23Der + "', " +
                                                           "usuario = '" + pParametroMaquina.Usuario + "' " +
                                                       "where id = " + pParametroMaquina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pParametroMaquina.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proParametroMaquina " +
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

        public static proParametroMaquina Buscar(int pIdParametroMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroMaquina " +
                                                       "where idParametroMaquina = " + pIdParametroMaquina, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroMaquina _ParametroMaquina = new proParametroMaquina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PresionDePreformado = dr["PresionDePreformado"].ToString() != "" ? decimal.Parse(dr["PresionDePreformado"].ToString()) : (decimal?)null,
                        PresionDeFormacion = dr["PresionDeFormacion"].ToString() != "" ? decimal.Parse(dr["PresionDeFormacion"].ToString()) : (decimal?)null,
                        PresionDeSoplado = dr["PresionDeSoplado"].ToString() != "" ? decimal.Parse(dr["PresionDeSoplado"].ToString()) : (decimal?)null,
                        Velocidad = dr["Velocidad"].ToString() != "" ? decimal.Parse(dr["Velocidad"].ToString()) : (decimal?)null,
                        PresionDeVacio = dr["PresionDeVacio"].ToString() != "" ? decimal.Parse(dr["PresionDeVacio"].ToString()) : (decimal?)null,
                        PotenciaDeTornillo = dr["PotenciaDeTornillo"].ToString() != "" ? decimal.Parse(dr["PotenciaDeTornillo"].ToString()) : (decimal?)null,
                        VelocidadDeArrastre = dr["VelocidadDeArrastre"].ToString() != "" ? decimal.Parse(dr["VelocidadDeArrastre"].ToString()) : (decimal?)null,
                        VelocidadDeCorte = dr["VelocidadDeCorte"].ToString() != "" ? decimal.Parse(dr["VelocidadDeCorte"].ToString()) : (decimal?)null,
                        Zona1 = dr["Zona1"].ToString() != "" ? decimal.Parse(dr["Zona1"].ToString()) : (decimal?)null,
                        Zona2 = dr["Zona2"].ToString() != "" ? decimal.Parse(dr["Zona2"].ToString()) : (decimal?)null,
                        Zona3 = dr["Zona3"].ToString() != "" ? decimal.Parse(dr["Zona3"].ToString()) : (decimal?)null,
                        Zona4 = dr["Zona4"].ToString() != "" ? decimal.Parse(dr["Zona4"].ToString()) : (decimal?)null,
                        Zona5 = dr["Zona5"].ToString() != "" ? decimal.Parse(dr["Zona5"].ToString()) : (decimal?)null,
                        Zona6 = dr["Zona6"].ToString() != "" ? decimal.Parse(dr["Zona6"].ToString()) : (decimal?)null,
                        Zona7 = dr["Zona7"].ToString() != "" ? decimal.Parse(dr["Zona7"].ToString()) : (decimal?)null,
                        Zona8 = dr["Zona8"].ToString() != "" ? decimal.Parse(dr["Zona8"].ToString()) : (decimal?)null,
                        Zona9 = dr["Zona9"].ToString() != "" ? decimal.Parse(dr["Zona9"].ToString()) : (decimal?)null,
                        Zona10 = dr["Zona10"].ToString() != "" ? decimal.Parse(dr["Zona10"].ToString()) : (decimal?)null,
                        Zona11 = dr["Zona11"].ToString() != "" ? decimal.Parse(dr["Zona11"].ToString()) : (decimal?)null,
                        Zona12 = dr["Zona12"].ToString() != "" ? decimal.Parse(dr["Zona12"].ToString()) : (decimal?)null,
                        Zona13 = dr["Zona13"].ToString() != "" ? decimal.Parse(dr["Zona13"].ToString()) : (decimal?)null,
                        CiclosPorMinuto = dr["ciclosPorMinuto"].ToString() != "" ? decimal.Parse(dr["ciclosPorMinuto"].ToString()) : (decimal?)null,
                        TiempoDeProduccion = dr["TiempoDeProduccion"].ToString() != "" ? decimal.Parse(dr["TiempoDeProduccion"].ToString()) : (decimal?)null,
                        CiclosDeProduccion = dr["CiclosDeProduccion"].ToString() != "" ? decimal.Parse(dr["CiclosDeProduccion"].ToString()) : (decimal?)null,
                        CantidadDeVasos = dr["CantidadDeVasos"].ToString() != "" ? decimal.Parse(dr["CantidadDeVasos"].ToString()) : (decimal?)null,
                        PresionRedDeAire = dr["PresionRedDeAire"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAire"].ToString()) : (decimal?)null,
                        PresionAireDeMoldeo = dr["PresionAireDeMoldeo"].ToString() != "" ? decimal.Parse(dr["PresionAireDeMoldeo"].ToString()) : (decimal?)null,
                        PresionPisadorPrincipal = dr["PresionPisadorPrincipal"].ToString() != "" ? decimal.Parse(dr["PresionPisadorPrincipal"].ToString()) : (decimal?)null,
                        PresionPisadorInicial = dr["PresionPisadorInicial"].ToString() != "" ? decimal.Parse(dr["PresionPisadorInicial"].ToString()) : (decimal?)null,
                        PresionCilindroFuelle = dr["PresionCilindroFuelle"].ToString() != "" ? decimal.Parse(dr["PresionCilindroFuelle"].ToString()) : (decimal?)null,
                        PresionRedDeAgua = dr["PresionRedDeAgua"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAgua"].ToString()) : (decimal?)null,
                        TemperaturaRedAgua = dr["TemperaturaRedAgua"].ToString() != "" ? decimal.Parse(dr["TemperaturaRedAgua"].ToString()) : (decimal?)null,
                        TemperaturaEntradaMolde = dr["TemperaturaEntradaMolde"].ToString() != "" ? decimal.Parse(dr["TemperaturaEntradaMolde"].ToString()) : (decimal?)null,
                        TemperaturaMoldeSuperiorSalida = dr["TemperaturaMoldeSuperiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeSuperiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaMoldeInferiorSalida = dr["TemperaturaMoldeInferiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeInferiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaFondo = dr["TemperaturaFondo"].ToString() != "" ? decimal.Parse(dr["TemperaturaFondo"].ToString()) : (decimal?)null,
                        TemperaturaRieles = dr["TemperaturaRieles"].ToString() != "" ? decimal.Parse(dr["TemperaturaRieles"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        PistonSuperiorCon = dr["PistonSuperiorCon"].ToString(),
                        AireDeMoldeoCon = dr["AireDeMoldeoCon"].ToString(),
                        PisadorCon = dr["PisadorCon"].ToString(),
                        ExpulsorSopladoCon = dr["ExpulsorAireSopladoCon"].ToString(),
                        VacioCon = dr["VacioCon"].ToString(),
                        ExpulsorAdelanteCon = dr["ExpulsorHaciaAdelanteCon"].ToString(),
                        ExpulsorAtrasCon = dr["ExpulsorHaciaAtrasCon"].ToString(),
                        PresionDeMoldeoCon = dr["PresionDeMoldeoCon"].ToString(),
                        PresionDePisadorCon = dr["PresionDePisadorCon"].ToString(),
                        PistonSuperiorDesc = dr["PistonSuperiorDesc"].ToString(),
                        AireDeMoldeoDesc = dr["AireDeMoldeoDesc"].ToString(),
                        PisadorDesc = dr["PisadorDesc"].ToString(),
                        ExpulsorSopladoDesc = dr["ExpulsorSopladoDesc"].ToString(),
                        VacioDesc = dr["VacioDesc"].ToString(),
                        AireDeMoldeoDespues = dr["AireDeMoldeoDespues"].ToString(),
                        AlturaDelPiston = dr["AlturaDelPiston"].ToString(),
                        VelocidadHaciaArriba = dr["VelocidadHaciaArriba"].ToString(),
                        VelocidadHaciaAbajo = dr["VelocidadHaciaAbajo"].ToString(),
                        UnoSuperiorCalefaccion = dr["UnoSuperiorCalefaccion"].ToString(),
                        DosSuperiorCalefaccion = dr["DosSuperiorCalefaccion"].ToString(),
                        TresSuperiorCalefaccion = dr["TresSuperiorCalefaccion"].ToString(),
                        CuatroSuperiorCalefaccion = dr["CuatroSuperiorCalefaccion"].ToString(),
                        CincoSuperiorCalefaccion = dr["CincoSuperiorCalefaccion"].ToString(),
                        SeisSuperiorCalefaccion = dr["SeisSuperiorCalefaccion"].ToString(),
                        SieteSuperiorCalefaccion = dr["SieteSuperiorCalefaccion"].ToString(),
                        OchoSuperiorCalefaccion = dr["OchoSuperiorCalefaccion"].ToString(),
                        NueveSuperiorCalefaccion = dr["NueveSuperiorCalefaccion"].ToString(),
                        UnoInferiorCalefaccion = dr["UnoInferiorCalefaccion"].ToString(),
                        DosInferiorCalefaccion = dr["DosInferiorCalefaccion"].ToString(),
                        TresInferiorCalefaccion = dr["TresInferiorCalefaccion"].ToString(),
                        CuatroInferiorCalefaccion = dr["CuatroInferiorCalefaccion"].ToString(),
                        CincoInferiorCalefaccion = dr["CincoInferiorCalefaccion"].ToString(),
                        SeisInferiorCalefaccion = dr["SeisInferiorCalefaccion"].ToString(),
                        SieteInferiorCalefaccion = dr["SieteInferiorCalefaccion"].ToString(),
                        OchoInferiorCalefaccion = dr["OchoInferiorCalefaccion"].ToString(),
                        NueveInferiorCalefaccion = dr["NueveInferiorCalefaccion"].ToString(),
                        TemperaturaDeAguaCalefaccion = dr["TemperaturaDeAguaCalefaccion"].ToString(),
                        PresionDeAguaCalefaccion = dr["PresionDeAguaCalefaccion"].ToString(),
                        CargaMM = dr["CargaMM"].ToString(),
                        EsperaMM = dr["EsperaMM"].ToString(),
                        VelocidadPorcentaje = dr["VelocidadPorcentaje"].ToString(),
                        DescargaMM = dr["DescargaMM"].ToString(),
                        Rodillo1 = dr["Rodillo1"].ToString(),
                        Rodillo2 = dr["Rodillo2"].ToString(),
                        Refaccion = dr["Refaccion"].ToString(),
                        CiclosDeArranque = dr["CiclosDeArranque"].ToString(),
                        LongitudDeAvance = dr["LongitudDeAvance"].ToString(),
                        VelocidadDeAvance = dr["VelocidadDeAvance"].ToString(),
                        RegulacionDeMesaDespues = dr["regulacionDeMesaSuperior"].ToString(),
                        SectorDeMoldeoAngulo = dr["SectorDeMoldeoAngulo"].ToString(),
                        HaciaAbajoAngulo = dr["HaciaAbajoAngulo"].ToString(),
                        BascularAngulo = dr["BascularAngulo"].ToString(),
                        HaciaArribaAngulo = dr["HaciaArribaAngulo"].ToString(),
                        CerrarAngulo = dr["CerrarAngulo"].ToString(),
                        FinAngulo = dr["FinAngulo"].ToString(),
                        SectorDeMoldeoVelocidad = dr["SectorDeMoldeoVelocidad"].ToString(),
                        HaciaAbajoVelocidad = dr["HaciaAbajoVelocidad"].ToString(),
                        BascularVelocidad = dr["BascularVelocidad"].ToString(),
                        HaciaArribaVelocidad = dr["HaciaArribaVelocidad"].ToString(),
                        CerrarVelocidad = dr["CerrarVelocidad"].ToString(),
                        FinVelocidad = dr["FinVelocidad"].ToString(),
                        Proporcion = dr["Proporcion"].ToString(),
                        VelocidadDeMotorPrincipal = dr["VelocidadDeMotorPrincipal"].ToString(),
                        VelicidadDeBombaDeEngranaje = dr["VelicidadDeBombaDeEngranaje"].ToString(),
                        Entrada01 = dr["Entrada01"].ToString(),
                        Tornillo1x = dr["Tornillo1x"].ToString(),
                        Filtro2x = dr["Filtro2x"].ToString(),
                        Bomba3x = dr["Bomba3x"].ToString(),
                        Cabezal4x = dr["Cabezal4x"].ToString(),
                        Rodillo1Temperatura = dr["Rodillo1Temperatura"].ToString(),
                        Rodillo2Temperatura = dr["Rodillo2Temperatura"].ToString(),
                        Rodillo3Temperatura = dr["Rodillo3Temperatura"].ToString(),
                        Rodillo1Velocidad = dr["Rodillo1Velocidad"].ToString(),
                        Rodillo2Velocidad = dr["Rodillo2Velocidad"].ToString(),
                        Rodillo3Velocidad = dr["Rodillo3Velocidad"].ToString(),
                        RodilloDeArrastre = dr["RodilloDeArrastre"].ToString(),
                        IzqRodillo12Der = dr["IzqRodillo12Der"].ToString(),
                        IzqRodillo23Der = dr["IzqRodillo23Der"].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroMaquina;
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

        public static proParametroMaquina BuscarPorFechaMaquina(DateTime pFecha, int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroMaquina " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroMaquina _ParametroMaquina = new proParametroMaquina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PresionDePreformado = dr["PresionDePreformado"].ToString() != "" ? decimal.Parse(dr["PresionDePreformado"].ToString()) : (decimal?)null,
                        PresionDeFormacion = dr["PresionDeFormacion"].ToString() != "" ? decimal.Parse(dr["PresionDeFormacion"].ToString()) : (decimal?)null,
                        PresionDeSoplado = dr["PresionDeSoplado"].ToString() != "" ? decimal.Parse(dr["PresionDeSoplado"].ToString()) : (decimal?)null,
                        Velocidad = dr["Velocidad"].ToString() != "" ? decimal.Parse(dr["Velocidad"].ToString()) : (decimal?)null,
                        PresionDeVacio = dr["PresionDeVacio"].ToString() != "" ? decimal.Parse(dr["PresionDeVacio"].ToString()) : (decimal?)null,
                        PotenciaDeTornillo = dr["PotenciaDeTornillo"].ToString() != "" ? decimal.Parse(dr["PotenciaDeTornillo"].ToString()) : (decimal?)null,
                        VelocidadDeArrastre = dr["VelocidadDeArrastre"].ToString() != "" ? decimal.Parse(dr["VelocidadDeArrastre"].ToString()) : (decimal?)null,
                        VelocidadDeCorte = dr["VelocidadDeCorte"].ToString() != "" ? decimal.Parse(dr["VelocidadDeCorte"].ToString()) : (decimal?)null,
                        Zona1 = dr["Zona1"].ToString() != "" ? decimal.Parse(dr["Zona1"].ToString()) : (decimal?)null,
                        Zona2 = dr["Zona2"].ToString() != "" ? decimal.Parse(dr["Zona2"].ToString()) : (decimal?)null,
                        Zona3 = dr["Zona3"].ToString() != "" ? decimal.Parse(dr["Zona3"].ToString()) : (decimal?)null,
                        Zona4 = dr["Zona4"].ToString() != "" ? decimal.Parse(dr["Zona4"].ToString()) : (decimal?)null,
                        Zona5 = dr["Zona5"].ToString() != "" ? decimal.Parse(dr["Zona5"].ToString()) : (decimal?)null,
                        Zona6 = dr["Zona6"].ToString() != "" ? decimal.Parse(dr["Zona6"].ToString()) : (decimal?)null,
                        Zona7 = dr["Zona7"].ToString() != "" ? decimal.Parse(dr["Zona7"].ToString()) : (decimal?)null,
                        Zona8 = dr["Zona8"].ToString() != "" ? decimal.Parse(dr["Zona8"].ToString()) : (decimal?)null,
                        Zona9 = dr["Zona9"].ToString() != "" ? decimal.Parse(dr["Zona9"].ToString()) : (decimal?)null,
                        Zona10 = dr["Zona10"].ToString() != "" ? decimal.Parse(dr["Zona10"].ToString()) : (decimal?)null,
                        Zona11 = dr["Zona11"].ToString() != "" ? decimal.Parse(dr["Zona11"].ToString()) : (decimal?)null,
                        Zona12 = dr["Zona12"].ToString() != "" ? decimal.Parse(dr["Zona12"].ToString()) : (decimal?)null,
                        Zona13 = dr["Zona13"].ToString() != "" ? decimal.Parse(dr["Zona13"].ToString()) : (decimal?)null,
                        CiclosPorMinuto = dr["ciclosPorMinuto"].ToString() != "" ? decimal.Parse(dr["ciclosPorMinuto"].ToString()) : (decimal?)null,
                        TiempoDeProduccion = dr["TiempoDeProduccion"].ToString() != "" ? decimal.Parse(dr["TiempoDeProduccion"].ToString()) : (decimal?)null,
                        CiclosDeProduccion = dr["CiclosDeProduccion"].ToString() != "" ? decimal.Parse(dr["CiclosDeProduccion"].ToString()) : (decimal?)null,
                        CantidadDeVasos = dr["CantidadDeVasos"].ToString() != "" ? decimal.Parse(dr["CantidadDeVasos"].ToString()) : (decimal?)null,
                        PresionRedDeAire = dr["PresionRedDeAire"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAire"].ToString()) : (decimal?)null,
                        PresionAireDeMoldeo = dr["PresionAireDeMoldeo"].ToString() != "" ? decimal.Parse(dr["PresionAireDeMoldeo"].ToString()) : (decimal?)null,
                        PresionPisadorPrincipal = dr["PresionPisadorPrincipal"].ToString() != "" ? decimal.Parse(dr["PresionPisadorPrincipal"].ToString()) : (decimal?)null,
                        PresionPisadorInicial = dr["PresionPisadorInicial"].ToString() != "" ? decimal.Parse(dr["PresionPisadorInicial"].ToString()) : (decimal?)null,
                        PresionCilindroFuelle = dr["PresionCilindroFuelle"].ToString() != "" ? decimal.Parse(dr["PresionCilindroFuelle"].ToString()) : (decimal?)null,
                        PresionRedDeAgua = dr["PresionRedDeAgua"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAgua"].ToString()) : (decimal?)null,
                        TemperaturaRedAgua = dr["TemperaturaRedAgua"].ToString() != "" ? decimal.Parse(dr["TemperaturaRedAgua"].ToString()) : (decimal?)null,
                        TemperaturaEntradaMolde = dr["TemperaturaEntradaMolde"].ToString() != "" ? decimal.Parse(dr["TemperaturaEntradaMolde"].ToString()) : (decimal?)null,
                        TemperaturaMoldeSuperiorSalida = dr["TemperaturaMoldeSuperiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeSuperiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaMoldeInferiorSalida = dr["TemperaturaMoldeInferiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeInferiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaFondo = dr["TemperaturaFondo"].ToString() != "" ? decimal.Parse(dr["TemperaturaFondo"].ToString()) : (decimal?)null,
                        TemperaturaRieles = dr["TemperaturaRieles"].ToString() != "" ? decimal.Parse(dr["TemperaturaRieles"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        PistonSuperiorCon = dr["PistonSuperiorCon"].ToString(),
                        AireDeMoldeoCon = dr["AireDeMoldeoCon"].ToString(),
                        PisadorCon = dr["PisadorCon"].ToString(),
                        ExpulsorSopladoCon = dr["ExpulsorAireSopladoCon"].ToString(),
                        VacioCon = dr["VacioCon"].ToString(),
                        ExpulsorAdelanteCon = dr["ExpulsorHaciaAdelanteCon"].ToString(),
                        ExpulsorAtrasCon = dr["ExpulsorHaciaAtrasCon"].ToString(),
                        PresionDeMoldeoCon = dr["PresionDeMoldeoCon"].ToString(),
                        PresionDePisadorCon = dr["PresionDePisadorCon"].ToString(),
                        PistonSuperiorDesc = dr["PistonSuperiorDesc"].ToString(),
                        AireDeMoldeoDesc = dr["AireDeMoldeoDesc"].ToString(),
                        PisadorDesc = dr["PisadorDesc"].ToString(),
                        ExpulsorSopladoDesc = dr["ExpulsorSopladoDesc"].ToString(),
                        VacioDesc = dr["VacioDesc"].ToString(),
                        AireDeMoldeoDespues = dr["AireDeMoldeoDespues"].ToString(),
                        AlturaDelPiston = dr["AlturaDelPiston"].ToString(),
                        VelocidadHaciaArriba = dr["VelocidadHaciaArriba"].ToString(),
                        VelocidadHaciaAbajo = dr["VelocidadHaciaAbajo"].ToString(),
                        UnoSuperiorCalefaccion = dr["UnoSuperiorCalefaccion"].ToString(),
                        DosSuperiorCalefaccion = dr["DosSuperiorCalefaccion"].ToString(),
                        TresSuperiorCalefaccion = dr["TresSuperiorCalefaccion"].ToString(),
                        CuatroSuperiorCalefaccion = dr["CuatroSuperiorCalefaccion"].ToString(),
                        CincoSuperiorCalefaccion = dr["CincoSuperiorCalefaccion"].ToString(),
                        SeisSuperiorCalefaccion = dr["SeisSuperiorCalefaccion"].ToString(),
                        SieteSuperiorCalefaccion = dr["SieteSuperiorCalefaccion"].ToString(),
                        OchoSuperiorCalefaccion = dr["OchoSuperiorCalefaccion"].ToString(),
                        NueveSuperiorCalefaccion = dr["NueveSuperiorCalefaccion"].ToString(),
                        UnoInferiorCalefaccion = dr["UnoInferiorCalefaccion"].ToString(),
                        DosInferiorCalefaccion = dr["DosInferiorCalefaccion"].ToString(),
                        TresInferiorCalefaccion = dr["TresInferiorCalefaccion"].ToString(),
                        CuatroInferiorCalefaccion = dr["CuatroInferiorCalefaccion"].ToString(),
                        CincoInferiorCalefaccion = dr["CincoInferiorCalefaccion"].ToString(),
                        SeisInferiorCalefaccion = dr["SeisInferiorCalefaccion"].ToString(),
                        SieteInferiorCalefaccion = dr["SieteInferiorCalefaccion"].ToString(),
                        OchoInferiorCalefaccion = dr["OchoInferiorCalefaccion"].ToString(),
                        NueveInferiorCalefaccion = dr["NueveInferiorCalefaccion"].ToString(),
                        TemperaturaDeAguaCalefaccion = dr["TemperaturaDeAguaCalefaccion"].ToString(),
                        PresionDeAguaCalefaccion = dr["PresionDeAguaCalefaccion"].ToString(),
                        CargaMM = dr["CargaMM"].ToString(),
                        EsperaMM = dr["EsperaMM"].ToString(),
                        VelocidadPorcentaje = dr["VelocidadPorcentaje"].ToString(),
                        DescargaMM = dr["DescargaMM"].ToString(),
                        Rodillo1 = dr["Rodillo1"].ToString(),
                        Rodillo2 = dr["Rodillo2"].ToString(),
                        Refaccion = dr["Refaccion"].ToString(),
                        CiclosDeArranque = dr["CiclosDeArranque"].ToString(),
                        LongitudDeAvance = dr["LongitudDeAvance"].ToString(),
                        VelocidadDeAvance = dr["VelocidadDeAvance"].ToString(),
                        RegulacionDeMesaDespues = dr["RegulacionDeMesaSuperior"].ToString(),
                        SectorDeMoldeoAngulo = dr["SectorDeMoldeoAngulo"].ToString(),
                        HaciaAbajoAngulo = dr["HaciaAbajoAngulo"].ToString(),
                        BascularAngulo = dr["BascularAngulo"].ToString(),
                        HaciaArribaAngulo = dr["HaciaArribaAngulo"].ToString(),
                        CerrarAngulo = dr["CerrarAngulo"].ToString(),
                        FinAngulo = dr["FinAngulo"].ToString(),
                        SectorDeMoldeoVelocidad = dr["SectorDeMoldeoVelocidad"].ToString(),
                        HaciaAbajoVelocidad = dr["HaciaAbajoVelocidad"].ToString(),
                        BascularVelocidad = dr["BascularVelocidad"].ToString(),
                        HaciaArribaVelocidad = dr["HaciaArribaVelocidad"].ToString(),
                        CerrarVelocidad = dr["CerrarVelocidad"].ToString(),
                        FinVelocidad = dr["FinVelocidad"].ToString(),
                        Proporcion = dr["Proporcion"].ToString(),
                        VelocidadDeMotorPrincipal = dr["VelocidadDeMotorPrincipal"].ToString(),
                        VelicidadDeBombaDeEngranaje = dr["VelicidadDeBombaDeEngranaje"].ToString(),
                        Entrada01 = dr["Entrada01"].ToString(),
                        Tornillo1x = dr["Tornillo1x"].ToString(),
                        Filtro2x = dr["Filtro2x"].ToString(),
                        Bomba3x = dr["Bomba3x"].ToString(),
                        Cabezal4x = dr["Cabezal4x"].ToString(),
                        Rodillo1Temperatura = dr["Rodillo1Temperatura"].ToString(),
                        Rodillo2Temperatura = dr["Rodillo2Temperatura"].ToString(),
                        Rodillo3Temperatura = dr["Rodillo3Temperatura"].ToString(),
                        Rodillo1Velocidad = dr["Rodillo1Velocidad"].ToString(),
                        Rodillo2Velocidad = dr["Rodillo2Velocidad"].ToString(),
                        Rodillo3Velocidad = dr["Rodillo3Velocidad"].ToString(),
                        RodilloDeArrastre = dr["RodilloDeArrastre"].ToString(),
                        IzqRodillo12Der = dr["IzqRodillo12Der"].ToString(),
                        IzqRodillo23Der = dr["IzqRodillo23Der"].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroMaquina;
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

        public static proParametroMaquina BuscarPorFechaMaquinaTurno(DateTime pFecha, int pIdMaquina, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroMaquina " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroMaquina _ParametroMaquina = new proParametroMaquina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PresionDePreformado = dr["PresionDePreformado"].ToString() != "" ? decimal.Parse(dr["PresionDePreformado"].ToString()) : (decimal?)null,
                        PresionDeFormacion = dr["PresionDeFormacion"].ToString() != "" ? decimal.Parse(dr["PresionDeFormacion"].ToString()) : (decimal?)null,
                        PresionDeSoplado = dr["PresionDeSoplado"].ToString() != "" ? decimal.Parse(dr["PresionDeSoplado"].ToString()) : (decimal?)null,
                        Velocidad = dr["Velocidad"].ToString() != "" ? decimal.Parse(dr["Velocidad"].ToString()) : (decimal?)null,
                        PresionDeVacio = dr["PresionDeVacio"].ToString() != "" ? decimal.Parse(dr["PresionDeVacio"].ToString()) : (decimal?)null,
                        PotenciaDeTornillo = dr["PotenciaDeTornillo"].ToString() != "" ? decimal.Parse(dr["PotenciaDeTornillo"].ToString()) : (decimal?)null,
                        VelocidadDeArrastre = dr["VelocidadDeArrastre"].ToString() != "" ? decimal.Parse(dr["VelocidadDeArrastre"].ToString()) : (decimal?)null,
                        VelocidadDeCorte = dr["VelocidadDeCorte"].ToString() != "" ? decimal.Parse(dr["VelocidadDeCorte"].ToString()) : (decimal?)null,
                        Zona1 = dr["Zona1"].ToString() != "" ? decimal.Parse(dr["Zona1"].ToString()) : (decimal?)null,
                        Zona2 = dr["Zona2"].ToString() != "" ? decimal.Parse(dr["Zona2"].ToString()) : (decimal?)null,
                        Zona3 = dr["Zona3"].ToString() != "" ? decimal.Parse(dr["Zona3"].ToString()) : (decimal?)null,
                        Zona4 = dr["Zona4"].ToString() != "" ? decimal.Parse(dr["Zona4"].ToString()) : (decimal?)null,
                        Zona5 = dr["Zona5"].ToString() != "" ? decimal.Parse(dr["Zona5"].ToString()) : (decimal?)null,
                        Zona6 = dr["Zona6"].ToString() != "" ? decimal.Parse(dr["Zona6"].ToString()) : (decimal?)null,
                        Zona7 = dr["Zona7"].ToString() != "" ? decimal.Parse(dr["Zona7"].ToString()) : (decimal?)null,
                        Zona8 = dr["Zona8"].ToString() != "" ? decimal.Parse(dr["Zona8"].ToString()) : (decimal?)null,
                        Zona9 = dr["Zona9"].ToString() != "" ? decimal.Parse(dr["Zona9"].ToString()) : (decimal?)null,
                        Zona10 = dr["Zona10"].ToString() != "" ? decimal.Parse(dr["Zona10"].ToString()) : (decimal?)null,
                        Zona11 = dr["Zona11"].ToString() != "" ? decimal.Parse(dr["Zona11"].ToString()) : (decimal?)null,
                        Zona12 = dr["Zona12"].ToString() != "" ? decimal.Parse(dr["Zona12"].ToString()) : (decimal?)null,
                        Zona13 = dr["Zona13"].ToString() != "" ? decimal.Parse(dr["Zona13"].ToString()) : (decimal?)null,
                        CiclosPorMinuto = dr["ciclosPorMinuto"].ToString() != "" ? decimal.Parse(dr["ciclosPorMinuto"].ToString()) : (decimal?)null,
                        TiempoDeProduccion = dr["TiempoDeProduccion"].ToString() != "" ? decimal.Parse(dr["TiempoDeProduccion"].ToString()) : (decimal?)null,
                        CiclosDeProduccion = dr["CiclosDeProduccion"].ToString() != "" ? decimal.Parse(dr["CiclosDeProduccion"].ToString()) : (decimal?)null,
                        CantidadDeVasos = dr["CantidadDeVasos"].ToString() != "" ? decimal.Parse(dr["CantidadDeVasos"].ToString()) : (decimal?)null,
                        PresionRedDeAire = dr["PresionRedDeAire"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAire"].ToString()) : (decimal?)null,
                        PresionAireDeMoldeo = dr["PresionAireDeMoldeo"].ToString() != "" ? decimal.Parse(dr["PresionAireDeMoldeo"].ToString()) : (decimal?)null,
                        PresionPisadorPrincipal = dr["PresionPisadorPrincipal"].ToString() != "" ? decimal.Parse(dr["PresionPisadorPrincipal"].ToString()) : (decimal?)null,
                        PresionPisadorInicial = dr["PresionPisadorInicial"].ToString() != "" ? decimal.Parse(dr["PresionPisadorInicial"].ToString()) : (decimal?)null,
                        PresionCilindroFuelle = dr["PresionCilindroFuelle"].ToString() != "" ? decimal.Parse(dr["PresionCilindroFuelle"].ToString()) : (decimal?)null,
                        PresionRedDeAgua = dr["PresionRedDeAgua"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAgua"].ToString()) : (decimal?)null,
                        TemperaturaRedAgua = dr["TemperaturaRedAgua"].ToString() != "" ? decimal.Parse(dr["TemperaturaRedAgua"].ToString()) : (decimal?)null,
                        TemperaturaEntradaMolde = dr["TemperaturaEntradaMolde"].ToString() != "" ? decimal.Parse(dr["TemperaturaEntradaMolde"].ToString()) : (decimal?)null,
                        TemperaturaMoldeSuperiorSalida = dr["TemperaturaMoldeSuperiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeSuperiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaMoldeInferiorSalida = dr["TemperaturaMoldeInferiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeInferiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaFondo = dr["TemperaturaFondo"].ToString() != "" ? decimal.Parse(dr["TemperaturaFondo"].ToString()) : (decimal?)null,
                        TemperaturaRieles = dr["TemperaturaRieles"].ToString() != "" ? decimal.Parse(dr["TemperaturaRieles"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        PistonSuperiorCon = dr["PistonSuperiorCon"].ToString(),
                        AireDeMoldeoCon = dr["AireDeMoldeoCon"].ToString(),
                        PisadorCon = dr["PisadorCon"].ToString(),
                        ExpulsorSopladoCon = dr["ExpulsorAireSopladoCon"].ToString(),
                        VacioCon = dr["VacioCon"].ToString(),
                        ExpulsorAdelanteCon = dr["ExpulsorHaciaAdelanteCon"].ToString(),
                        ExpulsorAtrasCon = dr["ExpulsorHaciaAtrasCon"].ToString(),
                        PresionDeMoldeoCon = dr["PresionDeMoldeoCon"].ToString(),
                        PresionDePisadorCon = dr["PresionDePisadorCon"].ToString(),
                        PistonSuperiorDesc = dr["PistonSuperiorDesc"].ToString(),
                        AireDeMoldeoDesc = dr["AireDeMoldeoDesc"].ToString(),
                        PisadorDesc = dr["PisadorDesc"].ToString(),
                        ExpulsorSopladoDesc = dr["ExpulsorSopladoDesc"].ToString(),
                        VacioDesc = dr["VacioDesc"].ToString(),
                        AireDeMoldeoDespues = dr["AireDeMoldeoDespues"].ToString(),
                        AlturaDelPiston = dr["AlturaDelPiston"].ToString(),
                        VelocidadHaciaArriba = dr["VelocidadHaciaArriba"].ToString(),
                        VelocidadHaciaAbajo = dr["VelocidadHaciaAbajo"].ToString(),
                        UnoSuperiorCalefaccion = dr["UnoSuperiorCalefaccion"].ToString(),
                        DosSuperiorCalefaccion = dr["DosSuperiorCalefaccion"].ToString(),
                        TresSuperiorCalefaccion = dr["TresSuperiorCalefaccion"].ToString(),
                        CuatroSuperiorCalefaccion = dr["CuatroSuperiorCalefaccion"].ToString(),
                        CincoSuperiorCalefaccion = dr["CincoSuperiorCalefaccion"].ToString(),
                        SeisSuperiorCalefaccion = dr["SeisSuperiorCalefaccion"].ToString(),
                        SieteSuperiorCalefaccion = dr["SieteSuperiorCalefaccion"].ToString(),
                        OchoSuperiorCalefaccion = dr["OchoSuperiorCalefaccion"].ToString(),
                        NueveSuperiorCalefaccion = dr["NueveSuperiorCalefaccion"].ToString(),
                        UnoInferiorCalefaccion = dr["UnoInferiorCalefaccion"].ToString(),
                        DosInferiorCalefaccion = dr["DosInferiorCalefaccion"].ToString(),
                        TresInferiorCalefaccion = dr["TresInferiorCalefaccion"].ToString(),
                        CuatroInferiorCalefaccion = dr["CuatroInferiorCalefaccion"].ToString(),
                        CincoInferiorCalefaccion = dr["CincoInferiorCalefaccion"].ToString(),
                        SeisInferiorCalefaccion = dr["SeisInferiorCalefaccion"].ToString(),
                        SieteInferiorCalefaccion = dr["SieteInferiorCalefaccion"].ToString(),
                        OchoInferiorCalefaccion = dr["OchoInferiorCalefaccion"].ToString(),
                        NueveInferiorCalefaccion = dr["NueveInferiorCalefaccion"].ToString(),
                        TemperaturaDeAguaCalefaccion = dr["TemperaturaDeAguaCalefaccion"].ToString(),
                        PresionDeAguaCalefaccion = dr["PresionDeAguaCalefaccion"].ToString(),
                        CargaMM = dr["CargaMM"].ToString(),
                        EsperaMM = dr["EsperaMM"].ToString(),
                        VelocidadPorcentaje = dr["VelocidadPorcentaje"].ToString(),
                        DescargaMM = dr["DescargaMM"].ToString(),
                        Rodillo1 = dr["Rodillo1"].ToString(),
                        Rodillo2 = dr["Rodillo2"].ToString(),
                        Refaccion = dr["Refaccion"].ToString(),
                        CiclosDeArranque = dr["CiclosDeArranque"].ToString(),
                        LongitudDeAvance = dr["LongitudDeAvance"].ToString(),
                        VelocidadDeAvance = dr["VelocidadDeAvance"].ToString(),
                        RegulacionDeMesaDespues = dr["RegulacionDeMesaSuperior"].ToString(),
                        SectorDeMoldeoAngulo = dr["SectorDeMoldeoAngulo"].ToString(),
                        HaciaAbajoAngulo = dr["HaciaAbajoAngulo"].ToString(),
                        BascularAngulo = dr["BascularAngulo"].ToString(),
                        HaciaArribaAngulo = dr["HaciaArribaAngulo"].ToString(),
                        CerrarAngulo = dr["CerrarAngulo"].ToString(),
                        FinAngulo = dr["FinAngulo"].ToString(),
                        SectorDeMoldeoVelocidad = dr["SectorDeMoldeoVelocidad"].ToString(),
                        HaciaAbajoVelocidad = dr["HaciaAbajoVelocidad"].ToString(),
                        BascularVelocidad = dr["BascularVelocidad"].ToString(),
                        HaciaArribaVelocidad = dr["HaciaArribaVelocidad"].ToString(),
                        CerrarVelocidad = dr["CerrarVelocidad"].ToString(),
                        FinVelocidad = dr["FinVelocidad"].ToString(),
                        Proporcion = dr["Proporcion"].ToString(),
                        VelocidadDeMotorPrincipal = dr["VelocidadDeMotorPrincipal"].ToString(),
                        VelicidadDeBombaDeEngranaje = dr["VelicidadDeBombaDeEngranaje"].ToString(),
                        Entrada01 = dr["Entrada01"].ToString(),
                        Tornillo1x = dr["Tornillo1x"].ToString(),
                        Filtro2x = dr["Filtro2x"].ToString(),
                        Bomba3x = dr["Bomba3x"].ToString(),
                        Cabezal4x = dr["Cabezal4x"].ToString(),
                        Rodillo1Temperatura = dr["Rodillo1Temperatura"].ToString(),
                        Rodillo2Temperatura = dr["Rodillo2Temperatura"].ToString(),
                        Rodillo3Temperatura = dr["Rodillo3Temperatura"].ToString(),
                        Rodillo1Velocidad = dr["Rodillo1Velocidad"].ToString(),
                        Rodillo2Velocidad = dr["Rodillo2Velocidad"].ToString(),
                        Rodillo3Velocidad = dr["Rodillo3Velocidad"].ToString(),
                        RodilloDeArrastre = dr["RodilloDeArrastre"].ToString(),
                        IzqRodillo12Der = dr["IzqRodillo12Der"].ToString(),
                        IzqRodillo23Der = dr["IzqRodillo23Der"].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroMaquina;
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

        public static List<proParametroMaquina> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proParametroMaquina> _ParametroMaquinas = new List<proParametroMaquina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proParametroMaquina " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proParametroMaquina _ParametroMaquina = new proParametroMaquina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdProduccion = dr["IdProduccion"].ToString() != "" ? int.Parse(dr["IdProduccion"].ToString()) : (int?)null,
                        PresionDePreformado = dr["PresionDePreformado"].ToString() != "" ? decimal.Parse(dr["PresionDePreformado"].ToString()) : (decimal?)null,
                        PresionDeFormacion = dr["PresionDeFormacion"].ToString() != "" ? decimal.Parse(dr["PresionDeFormacion"].ToString()) : (decimal?)null,
                        PresionDeSoplado = dr["PresionDeSoplado"].ToString() != "" ? decimal.Parse(dr["PresionDeSoplado"].ToString()) : (decimal?)null,
                        Velocidad = dr["Velocidad"].ToString() != "" ? decimal.Parse(dr["Velocidad"].ToString()) : (decimal?)null,
                        PresionDeVacio = dr["PresionDeVacio"].ToString() != "" ? decimal.Parse(dr["PresionDeVacio"].ToString()) : (decimal?)null,
                        PotenciaDeTornillo = dr["PotenciaDeTornillo"].ToString() != "" ? decimal.Parse(dr["PotenciaDeTornillo"].ToString()) : (decimal?)null,
                        VelocidadDeArrastre = dr["VelocidadDeArrastre"].ToString() != "" ? decimal.Parse(dr["VelocidadDeArrastre"].ToString()) : (decimal?)null,
                        VelocidadDeCorte = dr["VelocidadDeCorte"].ToString() != "" ? decimal.Parse(dr["VelocidadDeCorte"].ToString()) : (decimal?)null,
                        Zona1 = dr["Zona1"].ToString() != "" ? decimal.Parse(dr["Zona1"].ToString()) : (decimal?)null,
                        Zona2 = dr["Zona2"].ToString() != "" ? decimal.Parse(dr["Zona2"].ToString()) : (decimal?)null,
                        Zona3 = dr["Zona3"].ToString() != "" ? decimal.Parse(dr["Zona3"].ToString()) : (decimal?)null,
                        Zona4 = dr["Zona4"].ToString() != "" ? decimal.Parse(dr["Zona4"].ToString()) : (decimal?)null,
                        Zona5 = dr["Zona5"].ToString() != "" ? decimal.Parse(dr["Zona5"].ToString()) : (decimal?)null,
                        Zona6 = dr["Zona6"].ToString() != "" ? decimal.Parse(dr["Zona6"].ToString()) : (decimal?)null,
                        Zona7 = dr["Zona7"].ToString() != "" ? decimal.Parse(dr["Zona7"].ToString()) : (decimal?)null,
                        Zona8 = dr["Zona8"].ToString() != "" ? decimal.Parse(dr["Zona8"].ToString()) : (decimal?)null,
                        Zona9 = dr["Zona9"].ToString() != "" ? decimal.Parse(dr["Zona9"].ToString()) : (decimal?)null,
                        Zona10 = dr["Zona10"].ToString() != "" ? decimal.Parse(dr["Zona10"].ToString()) : (decimal?)null,
                        Zona11 = dr["Zona11"].ToString() != "" ? decimal.Parse(dr["Zona11"].ToString()) : (decimal?)null,
                        Zona12 = dr["Zona12"].ToString() != "" ? decimal.Parse(dr["Zona12"].ToString()) : (decimal?)null,
                        Zona13 = dr["Zona13"].ToString() != "" ? decimal.Parse(dr["Zona13"].ToString()) : (decimal?)null,
                        CiclosPorMinuto = dr["ciclosPorMinuto"].ToString() != "" ? decimal.Parse(dr["ciclosPorMinuto"].ToString()) : (decimal?)null,
                        TiempoDeProduccion = dr["TiempoDeProduccion"].ToString() != "" ? decimal.Parse(dr["TiempoDeProduccion"].ToString()) : (decimal?)null,
                        CiclosDeProduccion = dr["CiclosDeProduccion"].ToString() != "" ? decimal.Parse(dr["CiclosDeProduccion"].ToString()) : (decimal?)null,
                        CantidadDeVasos = dr["CantidadDeVasos"].ToString() != "" ? decimal.Parse(dr["CantidadDeVasos"].ToString()) : (decimal?)null,
                        PresionRedDeAire = dr["PresionRedDeAire"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAire"].ToString()) : (decimal?)null,
                        PresionAireDeMoldeo = dr["PresionAireDeMoldeo"].ToString() != "" ? decimal.Parse(dr["PresionAireDeMoldeo"].ToString()) : (decimal?)null,
                        PresionPisadorPrincipal = dr["PresionPisadorPrincipal"].ToString() != "" ? decimal.Parse(dr["PresionPisadorPrincipal"].ToString()) : (decimal?)null,
                        PresionPisadorInicial = dr["PresionPisadorInicial"].ToString() != "" ? decimal.Parse(dr["PresionPisadorInicial"].ToString()) : (decimal?)null,
                        PresionCilindroFuelle = dr["PresionCilindroFuelle"].ToString() != "" ? decimal.Parse(dr["PresionCilindroFuelle"].ToString()) : (decimal?)null,
                        PresionRedDeAgua = dr["PresionRedDeAgua"].ToString() != "" ? decimal.Parse(dr["PresionRedDeAgua"].ToString()) : (decimal?)null,
                        TemperaturaRedAgua = dr["TemperaturaRedAgua"].ToString() != "" ? decimal.Parse(dr["TemperaturaRedAgua"].ToString()) : (decimal?)null,
                        TemperaturaEntradaMolde = dr["TemperaturaEntradaMolde"].ToString() != "" ? decimal.Parse(dr["TemperaturaEntradaMolde"].ToString()) : (decimal?)null,
                        TemperaturaMoldeSuperiorSalida = dr["TemperaturaMoldeSuperiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeSuperiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaMoldeInferiorSalida = dr["TemperaturaMoldeInferiorSalida"].ToString() != "" ? decimal.Parse(dr["TemperaturaMoldeInferiorSalida"].ToString()) : (decimal?)null,
                        TemperaturaFondo = dr["TemperaturaFondo"].ToString() != "" ? decimal.Parse(dr["TemperaturaFondo"].ToString()) : (decimal?)null,
                        TemperaturaRieles = dr["TemperaturaRieles"].ToString() != "" ? decimal.Parse(dr["TemperaturaRieles"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        PistonSuperiorCon = dr["PistonSuperiorCon"].ToString(),
                        AireDeMoldeoCon = dr["AireDeMoldeoCon"].ToString(),
                        PisadorCon = dr["PisadorCon"].ToString(),
                        ExpulsorSopladoCon = dr["ExpulsorAireSopladoCon"].ToString(),
                        VacioCon = dr["VacioCon"].ToString(),
                        ExpulsorAdelanteCon = dr["ExpulsorHaciaAdelanteCon"].ToString(),
                        ExpulsorAtrasCon = dr["ExpulsorHaciaAtrasCon"].ToString(),
                        PresionDeMoldeoCon = dr["PresionDeMoldeoCon"].ToString(),
                        PresionDePisadorCon = dr["PresionDePisadorCon"].ToString(),
                        PistonSuperiorDesc = dr["PistonSuperiorDesc"].ToString(),
                        AireDeMoldeoDesc = dr["AireDeMoldeoDesc"].ToString(),
                        PisadorDesc = dr["PisadorDesc"].ToString(),
                        ExpulsorSopladoDesc = dr["ExpulsorSopladoDesc"].ToString(),
                        VacioDesc = dr["VacioDesc"].ToString(),
                        AireDeMoldeoDespues = dr["AireDeMoldeoDespues"].ToString(),
                        AlturaDelPiston = dr["AlturaDelPiston"].ToString(),
                        VelocidadHaciaArriba = dr["VelocidadHaciaArriba"].ToString(),
                        VelocidadHaciaAbajo = dr["VelocidadHaciaAbajo"].ToString(),
                        UnoSuperiorCalefaccion = dr["UnoSuperiorCalefaccion"].ToString(),
                        DosSuperiorCalefaccion = dr["DosSuperiorCalefaccion"].ToString(),
                        TresSuperiorCalefaccion = dr["TresSuperiorCalefaccion"].ToString(),
                        CuatroSuperiorCalefaccion = dr["CuatroSuperiorCalefaccion"].ToString(),
                        CincoSuperiorCalefaccion = dr["CincoSuperiorCalefaccion"].ToString(),
                        SeisSuperiorCalefaccion = dr["SeisSuperiorCalefaccion"].ToString(),
                        SieteSuperiorCalefaccion = dr["SieteSuperiorCalefaccion"].ToString(),
                        OchoSuperiorCalefaccion = dr["OchoSuperiorCalefaccion"].ToString(),
                        NueveSuperiorCalefaccion = dr["NueveSuperiorCalefaccion"].ToString(),
                        UnoInferiorCalefaccion = dr["UnoInferiorCalefaccion"].ToString(),
                        DosInferiorCalefaccion = dr["DosInferiorCalefaccion"].ToString(),
                        TresInferiorCalefaccion = dr["TresInferiorCalefaccion"].ToString(),
                        CuatroInferiorCalefaccion = dr["CuatroInferiorCalefaccion"].ToString(),
                        CincoInferiorCalefaccion = dr["CincoInferiorCalefaccion"].ToString(),
                        SeisInferiorCalefaccion = dr["SeisInferiorCalefaccion"].ToString(),
                        SieteInferiorCalefaccion = dr["SieteInferiorCalefaccion"].ToString(),
                        OchoInferiorCalefaccion = dr["OchoInferiorCalefaccion"].ToString(),
                        NueveInferiorCalefaccion = dr["NueveInferiorCalefaccion"].ToString(),
                        TemperaturaDeAguaCalefaccion = dr["TemperaturaDeAguaCalefaccion"].ToString(),
                        PresionDeAguaCalefaccion = dr["PresionDeAguaCalefaccion"].ToString(),
                        CargaMM = dr["CargaMM"].ToString(),
                        EsperaMM = dr["EsperaMM"].ToString(),
                        VelocidadPorcentaje = dr["VelocidadPorcentaje"].ToString(),
                        DescargaMM = dr["DescargaMM"].ToString(),
                        Rodillo1 = dr["Rodillo1"].ToString(),
                        Rodillo2 = dr["Rodillo2"].ToString(),
                        Refaccion = dr["Refaccion"].ToString(),
                        CiclosDeArranque = dr["CiclosDeArranque"].ToString(),
                        LongitudDeAvance = dr["LongitudDeAvance"].ToString(),
                        VelocidadDeAvance = dr["VelocidadDeAvance"].ToString(),
                        RegulacionDeMesaDespues = dr["RegulacionDeMesaSuperior"].ToString(),
                        SectorDeMoldeoAngulo = dr["SectorDeMoldeoAngulo"].ToString(),
                        HaciaAbajoAngulo = dr["HaciaAbajoAngulo"].ToString(),
                        BascularAngulo = dr["BascularAngulo"].ToString(),
                        HaciaArribaAngulo = dr["HaciaArribaAngulo"].ToString(),
                        CerrarAngulo = dr["CerrarAngulo"].ToString(),
                        FinAngulo = dr["FinAngulo"].ToString(),
                        SectorDeMoldeoVelocidad = dr["SectorDeMoldeoVelocidad"].ToString(),
                        HaciaAbajoVelocidad = dr["HaciaAbajoVelocidad"].ToString(),
                        BascularVelocidad = dr["BascularVelocidad"].ToString(),
                        HaciaArribaVelocidad = dr["HaciaArribaVelocidad"].ToString(),
                        CerrarVelocidad = dr["CerrarVelocidad"].ToString(),
                        FinVelocidad = dr["FinVelocidad"].ToString(),
                        Proporcion = dr["Proporcion"].ToString(),
                        VelocidadDeMotorPrincipal = dr["VelocidadDeMotorPrincipal"].ToString(),
                        VelicidadDeBombaDeEngranaje = dr["VelicidadDeBombaDeEngranaje"].ToString(),
                        Entrada01 = dr["Entrada01"].ToString(),
                        Tornillo1x = dr["Tornillo1x"].ToString(),
                        Filtro2x = dr["Filtro2x"].ToString(),
                        Bomba3x = dr["Bomba3x"].ToString(),
                        Cabezal4x = dr["Cabezal4x"].ToString(),
                        Rodillo1Temperatura = dr["Rodillo1Temperatura"].ToString(),
                        Rodillo2Temperatura = dr["Rodillo2Temperatura"].ToString(),
                        Rodillo3Temperatura = dr["Rodillo3Temperatura"].ToString(),
                        Rodillo1Velocidad = dr["Rodillo1Velocidad"].ToString(),
                        Rodillo2Velocidad = dr["Rodillo2Velocidad"].ToString(),
                        Rodillo3Velocidad = dr["Rodillo3Velocidad"].ToString(),
                        RodilloDeArrastre = dr["RodilloDeArrastre"].ToString(),
                        IzqRodillo12Der = dr["IzqRodillo12Der"].ToString(),
                        IzqRodillo23Der = dr["IzqRodillo23Der"].ToString(),
                        Usuario = dr["usuario"].ToString()
                    };
                    _ParametroMaquinas.Add(_ParametroMaquina);
                }
                return _ParametroMaquinas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}