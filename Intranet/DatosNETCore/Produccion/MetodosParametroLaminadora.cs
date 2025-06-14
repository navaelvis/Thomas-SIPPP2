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
    public partial class MetodosParametroLaminadora
    {
        #region Métodos públicos
        public static bool Insertar(proParametroLaminadora pParametroLaminadora, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proParametroLaminadora (fecha, idTurno, idLaminadora, numeroDeBobina, idProducto, " +
                                                                                        "velocidadDePulido, velocidadDeGoma, velocidadDeBomba, " +
                                                                                        "presionDeBomba, potenciaDeMotor, " +
                                                                                        "entrada, cilindro, filtro, bomba, cabezal, labioTobera, cilindro1, cilindro2, cilindro3, " +
                                                                                        "proporcionDePP2, velocidadDeMotorDePP2, velocidadDeBombaDePP2, temperaturaDeEntrada01DePP2, TemperaturaDeTornilloDePP2, " +
                                                                                        "temperaturaDeFiltro2xDePP2, temperaturaDeBombaDePP2, temperaturaDeCabezal4xDePP2, temperaturaDeRodillo1DePP2, " +
                                                                                        "temperaturaDeRodillo2DePP2, temperaturaDeRodillo3DePP2, temperaturaDeRodilloDeArrastreDePP2, " +
                                                                                        "velocidadDeRodillo1DePP2, velocidadDeRodillo2DePP2, velocidadDeRodillo3DePP2, " +
                                                                                        "velocidadDeRodilloDeArrastreDePP2, espaciamiento12Izq, espaciamiento12Der, espaciamiento23Izq, espaciamiento23Der, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pParametroLaminadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pParametroLaminadora.IdTurno + ", " +
                                                                "" + pParametroLaminadora.IdLaminadora + ", " +
                                                                "" + (pParametroLaminadora.NumeroBobina.HasValue ? pParametroLaminadora.NumeroBobina.Value.ToString() : "null") + ", " +
                                                                "" + (pParametroLaminadora.IdProducto.HasValue ? pParametroLaminadora.IdProducto.Value.ToString() : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDePulido.HasValue ? pParametroLaminadora.VelocidadDePulido.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeGoma.HasValue ? pParametroLaminadora.VelocidadDeGoma.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeBomba.HasValue ? pParametroLaminadora.VelocidadDeBomba.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.PresionDeBomba.HasValue ? pParametroLaminadora.PresionDeBomba.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.PotenciaDeMotor.HasValue ? pParametroLaminadora.PotenciaDeMotor.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + pParametroLaminadora.Entrada + "', " +
                                                                "'" + pParametroLaminadora.Cilindro + "', " +
                                                                "'" + pParametroLaminadora.Filtro + "', " +
                                                                "'" + pParametroLaminadora.Bomba + "', " +
                                                                "'" + pParametroLaminadora.Cabezal + "', " +
                                                                "'" + pParametroLaminadora.LabioTobera + "', " +
                                                                "" + (pParametroLaminadora.Cilindro1.HasValue ? pParametroLaminadora.Cilindro1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Cilindro2.HasValue ? pParametroLaminadora.Cilindro2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Cilindro3.HasValue ? pParametroLaminadora.Cilindro3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + pParametroLaminadora.ProporcionDePP2 + "', " +
                                                                "" + (pParametroLaminadora.VelocidadDeMotorDePP2.HasValue ? pParametroLaminadora.VelocidadDeMotorDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeBombaDePP2.HasValue ? pParametroLaminadora.VelocidadDeBombaDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeEntrada01DePP2.HasValue ? pParametroLaminadora.TemperaturaDeEntrada01DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeTornilloDePP2.HasValue ? pParametroLaminadora.TemperaturaDeTornilloDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeFiltro2xDePP2.HasValue ? pParametroLaminadora.TemperaturaDeFiltro2xDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeBombaDePP2.HasValue ? pParametroLaminadora.TemperaturaDeBombaDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeCabezal4xDePP2.HasValue ? pParametroLaminadora.TemperaturaDeCabezal4xDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeRodillo1DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo1DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeRodillo2DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo2DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeRodillo3DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo3DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.TemperaturaDeRodilloDeArrastreDePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodilloDeArrastreDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeRodillo1DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo1DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeRodillo2DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo2DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeRodillo3DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo3DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.VelocidadDeRodilloDeArrastreDePP2.HasValue ? pParametroLaminadora.VelocidadDeRodilloDeArrastreDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Espaciamiento12Izq.HasValue ? pParametroLaminadora.Espaciamiento12Izq.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Espaciamiento12Der.HasValue ? pParametroLaminadora.Espaciamiento12Der.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Espaciamiento23Izq.HasValue ? pParametroLaminadora.Espaciamiento23Izq.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pParametroLaminadora.Espaciamiento23Der.HasValue ? pParametroLaminadora.Espaciamiento23Der.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pParametroLaminadora.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pParametroLaminadora.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proParametroLaminadora pParametroLaminadora, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proParametroLaminadora " +
                                                       "set fecha = '" + pParametroLaminadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pParametroLaminadora.IdTurno + ", " +
                                                           "idLaminadora = " + pParametroLaminadora.IdLaminadora + ", " +
                                                           "numeroDeBobina = " + (pParametroLaminadora.NumeroBobina.HasValue ? pParametroLaminadora.NumeroBobina.Value.ToString() : "null") + ", " +
                                                           "idProducto = " + (pParametroLaminadora.IdProducto.HasValue ? pParametroLaminadora.IdProducto.Value.ToString() : "null") + ", " +
                                                           "velocidadDePulido = " + (pParametroLaminadora.VelocidadDePulido.HasValue ? pParametroLaminadora.VelocidadDePulido.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "velocidadDeGoma = " + (pParametroLaminadora.VelocidadDeGoma.HasValue ? pParametroLaminadora.VelocidadDeGoma.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "velocidadDeBomba = " + (pParametroLaminadora.VelocidadDeBomba.HasValue ? pParametroLaminadora.VelocidadDeBomba.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "presionDeBomba = " + (pParametroLaminadora.PresionDeBomba.HasValue ? pParametroLaminadora.PresionDeBomba.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "potenciaDeMotor = " + (pParametroLaminadora.PotenciaDeMotor.HasValue ? pParametroLaminadora.PotenciaDeMotor.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Entrada = '" + pParametroLaminadora.Entrada + "', " +
                                                           "Cilindro = '" + pParametroLaminadora.Cilindro + "', " +
                                                           "Filtro = '" + pParametroLaminadora.Filtro + "', " +
                                                           "Bomba = '" + pParametroLaminadora.Bomba + "', " +
                                                           "Cabezal = '" + pParametroLaminadora.Cabezal + "', " +
                                                           "LabioTobera = '" + pParametroLaminadora.LabioTobera + "', " +
                                                           "Cilindro1 = " + (pParametroLaminadora.Cilindro1.HasValue ? pParametroLaminadora.Cilindro1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Cilindro2 = " + (pParametroLaminadora.Cilindro2.HasValue ? pParametroLaminadora.Cilindro2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "Cilindro3 = " + (pParametroLaminadora.Cilindro3.HasValue ? pParametroLaminadora.Cilindro3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "ProporcionDePP2 = '" + pParametroLaminadora.ProporcionDePP2 + "', " +
                                                            "VelocidadDeMotorDePP2 = " + (pParametroLaminadora.VelocidadDeMotorDePP2.HasValue ? pParametroLaminadora.VelocidadDeMotorDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "VelocidadDeBombaDePP2 = " + (pParametroLaminadora.VelocidadDeBombaDePP2.HasValue ? pParametroLaminadora.VelocidadDeBombaDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "TemperaturaDeEntrada01DePP2 = " + (pParametroLaminadora.TemperaturaDeEntrada01DePP2.HasValue ? pParametroLaminadora.TemperaturaDeEntrada01DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "TemperaturaDeTornilloDePP2 = " + (pParametroLaminadora.TemperaturaDeTornilloDePP2.HasValue ? pParametroLaminadora.TemperaturaDeTornilloDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "TemperaturaDeFiltro2xDePP2 = " + (pParametroLaminadora.TemperaturaDeFiltro2xDePP2.HasValue ? pParametroLaminadora.TemperaturaDeFiltro2xDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeBombaDePP2 = " + (pParametroLaminadora.TemperaturaDeBombaDePP2.HasValue ? pParametroLaminadora.TemperaturaDeBombaDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeCabezal4xDePP2 = " + (pParametroLaminadora.TemperaturaDeCabezal4xDePP2.HasValue ? pParametroLaminadora.TemperaturaDeCabezal4xDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeRodillo1DePP2 = " + (pParametroLaminadora.TemperaturaDeRodillo1DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo1DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeRodillo2DePP2 = " + (pParametroLaminadora.TemperaturaDeRodillo2DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo2DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeRodillo3DePP2 = " + (pParametroLaminadora.TemperaturaDeRodillo3DePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodillo3DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "TemperaturaDeRodilloDeArrastreDePP2 = " + (pParametroLaminadora.TemperaturaDeRodilloDeArrastreDePP2.HasValue ? pParametroLaminadora.TemperaturaDeRodilloDeArrastreDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "VelocidadDeRodillo1DePP2 = " + (pParametroLaminadora.VelocidadDeRodillo1DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo1DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "VelocidadDeRodillo2DePP2 = " + (pParametroLaminadora.VelocidadDeRodillo2DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo2DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "VelocidadDeRodillo3DePP2 = " + (pParametroLaminadora.VelocidadDeRodillo3DePP2.HasValue ? pParametroLaminadora.VelocidadDeRodillo3DePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "VelocidadDeRodilloDeArrastreDePP2 = " + (pParametroLaminadora.VelocidadDeRodilloDeArrastreDePP2.HasValue ? pParametroLaminadora.VelocidadDeRodilloDeArrastreDePP2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "Espaciamiento12Izq = " + (pParametroLaminadora.Espaciamiento12Izq.HasValue ? pParametroLaminadora.Espaciamiento12Izq.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "Espaciamiento12Der = " + (pParametroLaminadora.Espaciamiento12Der.HasValue ? pParametroLaminadora.Espaciamiento12Der.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "Espaciamiento23Izq = " + (pParametroLaminadora.Espaciamiento23Izq.HasValue ? pParametroLaminadora.Espaciamiento23Izq.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                            "Espaciamiento23Der = " + (pParametroLaminadora.Espaciamiento23Der.HasValue ? pParametroLaminadora.Espaciamiento23Der.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pParametroLaminadora.Usuario + "' " +
                                                       "where id = " + pParametroLaminadora.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pParametroLaminadora.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proParametroLaminadora " +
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

        public static proParametroLaminadora Buscar(int pIdParametroLaminadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroLaminadora " +
                                                       "where idParametroLaminadora = " + pIdParametroLaminadora, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto = dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroLaminadora;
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

        public static proParametroLaminadora BuscarPorFechaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto= dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroLaminadora;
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

        public static proParametroLaminadora BuscarPorFechaLaminadoraTurnoNumeroDeBobina(DateTime pFecha, int pIdLaminadora, int pIdTurno, int pNumeroDeBobina, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "numeroDeBobina = " + pNumeroDeBobina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto = dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroLaminadora;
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
        
        public static proParametroLaminadora BuscarPorFechaLaminadoraTurnoNumeroDeBobinaProducto(DateTime pFecha, int pIdLaminadora, int pIdTurno, int pNumeroDeBobina, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proParametroLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idProducto = " + pIdProducto + " and " +
                                                             "numeroDeBobina = " + pNumeroDeBobina + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto = dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ParametroLaminadora;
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

        public static List<proParametroLaminadora> BuscarPorFechaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            List<proParametroLaminadora> _ParametroLaminadoras = new List<proParametroLaminadora>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proParametroLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto = dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ParametroLaminadoras.Add(_ParametroLaminadora);
                }
                return _ParametroLaminadoras;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.StackTrace);
            }
        }

        public static List<proParametroLaminadora> ObtenerTodos(Conexion pConexion)
        {
            List<proParametroLaminadora> _ParametroLaminadoras = new List<proParametroLaminadora>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proParametroLaminadora", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proParametroLaminadora _ParametroLaminadora = new proParametroLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        NumeroBobina = dr["numeroDeBobina"].ToString() != "" ? int.Parse(dr["numeroDeBobina"].ToString()) : (int?)null,
                        IdProducto = dr["IdProducto"].ToString() != "" ? int.Parse(dr["IdProducto"].ToString()) : (int?)null,
                        VelocidadDePulido = dr["velocidadDePulido"].ToString() != "" ? decimal.Parse(dr["velocidadDePulido"].ToString()) : (decimal?)null,
                        VelocidadDeGoma = dr["VelocidadDeGoma"].ToString() != "" ? decimal.Parse(dr["VelocidadDeGoma"].ToString()) : (decimal?)null,
                        VelocidadDeBomba = dr["VelocidadDeBomba"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBomba"].ToString()) : (decimal?)null,
                        PresionDeBomba = dr["PresionDeBomba"].ToString() != "" ? decimal.Parse(dr["PresionDeBomba"].ToString()) : (decimal?)null,
                        PotenciaDeMotor = dr["PotenciaDeMotor"].ToString() != "" ? decimal.Parse(dr["PotenciaDeMotor"].ToString()) : (decimal?)null,
                        Entrada = dr["entrada"].ToString(),
                        Cilindro = dr["cilindro"].ToString(),
                        Filtro = dr["filtro"].ToString(),
                        Bomba = dr["bomba"].ToString(),
                        Cabezal = dr["cabezal"].ToString(),
                        LabioTobera = dr["labioTobera"].ToString(),
                        Cilindro1 = dr["cilindro1"].ToString() != "" ? decimal.Parse(dr["cilindro1"].ToString()) : (decimal?)null,
                        Cilindro2 = dr["cilindro2"].ToString() != "" ? decimal.Parse(dr["cilindro2"].ToString()) : (decimal?)null,
                        Cilindro3 = dr["cilindro3"].ToString() != "" ? decimal.Parse(dr["cilindro3"].ToString()) : (decimal?)null,
                        ProporcionDePP2 = dr["ProporcionDePP2"].ToString(),
                        VelocidadDeMotorDePP2 = dr["VelocidadDeMotorDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeMotorDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeBombaDePP2 = dr["VelocidadDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeEntrada01DePP2 = dr["TemperaturaDeEntrada01DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeEntrada01DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeTornilloDePP2 = dr["TemperaturaDeTornilloDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeTornilloDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeFiltro2xDePP2 = dr["TemperaturaDeFiltro2xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeFiltro2xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeBombaDePP2 = dr["TemperaturaDeBombaDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeBombaDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeCabezal4xDePP2 = dr["TemperaturaDeCabezal4xDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeCabezal4xDePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo1DePP2 = dr["TemperaturaDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo2DePP2 = dr["TemperaturaDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodillo3DePP2 = dr["TemperaturaDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        TemperaturaDeRodilloDeArrastreDePP2 = dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["TemperaturaDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo1DePP2 = dr["VelocidadDeRodillo1DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo1DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo2DePP2 = dr["VelocidadDeRodillo2DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo2DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodillo3DePP2 = dr["VelocidadDeRodillo3DePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodillo3DePP2"].ToString()) : (decimal?)null,
                        VelocidadDeRodilloDeArrastreDePP2 = dr["VelocidadDeRodilloDeArrastreDePP2"].ToString() != "" ? decimal.Parse(dr["VelocidadDeRodilloDeArrastreDePP2"].ToString()) : (decimal?)null,
                        Espaciamiento12Izq = dr["Espaciamiento12Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Izq"].ToString()) : (decimal?)null,
                        Espaciamiento12Der = dr["Espaciamiento12Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento12Der"].ToString()) : (decimal?)null,
                        Espaciamiento23Izq = dr["Espaciamiento23Izq"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Izq"].ToString()) : (decimal?)null,
                        Espaciamiento23Der = dr["Espaciamiento23Der"].ToString() != "" ? decimal.Parse(dr["Espaciamiento23Der"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _ParametroLaminadoras.Add(_ParametroLaminadora);
                }
                return _ParametroLaminadoras;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}