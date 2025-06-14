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
    public partial class MetodosTemperaturaLaminadora
    {
        #region Métodos públicos
        public static bool Insertar(proTemperaturaLaminadora pTemperaturaLaminadora, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proTemperaturaLaminadora (fecha, idTurno, idLaminadora, " +
                                                                                        "tunelZona1, tunelZona2, tunelZona3, tunelZona4, tunelZona5, " +
                                                                                        "platoZona1, platoZona2, platoZona3, platoZona4, platoZona5, " +
                                                                                        "cabezalZona1, cabezalZona2, cabezalZona3, cabezalZona4, cabezalZona5, " +
                                                                                        "fechaCreacion,  usuario) " +
                                                       "values ('" + pTemperaturaLaminadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pTemperaturaLaminadora.IdTurno + ", " +
                                                                "" + pTemperaturaLaminadora.IdLaminadora + ", " +
                                                                "" + (pTemperaturaLaminadora.TunelZona1.HasValue ? pTemperaturaLaminadora.TunelZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.TunelZona2.HasValue ? pTemperaturaLaminadora.TunelZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.TunelZona3.HasValue ? pTemperaturaLaminadora.TunelZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.TunelZona4.HasValue ? pTemperaturaLaminadora.TunelZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.TunelZona5.HasValue ? pTemperaturaLaminadora.TunelZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.PlatoZona1.HasValue ? pTemperaturaLaminadora.PlatoZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.PlatoZona2.HasValue ? pTemperaturaLaminadora.PlatoZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.PlatoZona3.HasValue ? pTemperaturaLaminadora.PlatoZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.PlatoZona4.HasValue ? pTemperaturaLaminadora.PlatoZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.PlatoZona5.HasValue ? pTemperaturaLaminadora.PlatoZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.CabezalZona1.HasValue ? pTemperaturaLaminadora.CabezalZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.CabezalZona2.HasValue ? pTemperaturaLaminadora.CabezalZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.CabezalZona3.HasValue ? pTemperaturaLaminadora.CabezalZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.CabezalZona4.HasValue ? pTemperaturaLaminadora.CabezalZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "" + (pTemperaturaLaminadora.CabezalZona5.HasValue ? pTemperaturaLaminadora.CabezalZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pTemperaturaLaminadora.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTemperaturaLaminadora.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proTemperaturaLaminadora pTemperaturaLaminadora, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proTemperaturaLaminadora " +
                                                       "set fecha = '" + pTemperaturaLaminadora.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idTurno = " + pTemperaturaLaminadora.IdTurno + ", " +
                                                           "idLaminadora = " + pTemperaturaLaminadora.IdLaminadora + ", " +
                                                           "tunelZona1 = " + (pTemperaturaLaminadora.TunelZona1.HasValue ? pTemperaturaLaminadora.TunelZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "tunelZona2 = " + (pTemperaturaLaminadora.TunelZona2.HasValue ? pTemperaturaLaminadora.TunelZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "tunelZona3 = " + (pTemperaturaLaminadora.TunelZona3.HasValue ? pTemperaturaLaminadora.TunelZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "tunelZona4 = " + (pTemperaturaLaminadora.TunelZona4.HasValue ? pTemperaturaLaminadora.TunelZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "tunelZona5 = " + (pTemperaturaLaminadora.TunelZona5.HasValue ? pTemperaturaLaminadora.TunelZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "platoZona1 = " + (pTemperaturaLaminadora.PlatoZona1.HasValue ? pTemperaturaLaminadora.PlatoZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "platoZona2 = " + (pTemperaturaLaminadora.PlatoZona2.HasValue ? pTemperaturaLaminadora.PlatoZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "platoZona3 = " + (pTemperaturaLaminadora.PlatoZona3.HasValue ? pTemperaturaLaminadora.PlatoZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "platoZona4 = " + (pTemperaturaLaminadora.PlatoZona4.HasValue ? pTemperaturaLaminadora.PlatoZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "platoZona5 = " + (pTemperaturaLaminadora.PlatoZona5.HasValue ? pTemperaturaLaminadora.PlatoZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "cabezalZona1 = " + (pTemperaturaLaminadora.CabezalZona1.HasValue ? pTemperaturaLaminadora.CabezalZona1.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "cabezalZona2 = " + (pTemperaturaLaminadora.CabezalZona2.HasValue ? pTemperaturaLaminadora.CabezalZona2.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "cabezalZona3 = " + (pTemperaturaLaminadora.CabezalZona3.HasValue ? pTemperaturaLaminadora.CabezalZona3.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "cabezalZona4 = " + (pTemperaturaLaminadora.CabezalZona4.HasValue ? pTemperaturaLaminadora.CabezalZona4.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "cabezalZona5 = " + (pTemperaturaLaminadora.CabezalZona5.HasValue ? pTemperaturaLaminadora.CabezalZona5.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTemperaturaLaminadora.Usuario + "' " +
                                                       "where id = " + pTemperaturaLaminadora.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTemperaturaLaminadora.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proTemperaturaLaminadora " +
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

        public static proTemperaturaLaminadora Buscar(int pIdTemperaturaLaminadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proTemperaturaLaminadora " +
                                                       "where idTemperaturaLaminadora = " + pIdTemperaturaLaminadora, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proTemperaturaLaminadora _TemperaturaLaminadora = new proTemperaturaLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        TunelZona1 = dr["TunelZona1"].ToString() != "" ? decimal.Parse(dr["TunelZona1"].ToString()) : (decimal?)null,
                        TunelZona2 = dr["TunelZona2"].ToString() != "" ? decimal.Parse(dr["TunelZona2"].ToString()) : (decimal?)null,
                        TunelZona3 = dr["TunelZona3"].ToString() != "" ? decimal.Parse(dr["TunelZona3"].ToString()) : (decimal?)null,
                        TunelZona4 = dr["TunelZona4"].ToString() != "" ? decimal.Parse(dr["TunelZona4"].ToString()) : (decimal?)null,
                        TunelZona5 = dr["TunelZona5"].ToString() != "" ? decimal.Parse(dr["TunelZona5"].ToString()) : (decimal?)null,
                        PlatoZona1 = dr["PlatoZona1"].ToString() != "" ? decimal.Parse(dr["PlatoZona1"].ToString()) : (decimal?)null,
                        PlatoZona2 = dr["PlatoZona2"].ToString() != "" ? decimal.Parse(dr["PlatoZona2"].ToString()) : (decimal?)null,
                        PlatoZona3 = dr["PlatoZona3"].ToString() != "" ? decimal.Parse(dr["PlatoZona3"].ToString()) : (decimal?)null,
                        PlatoZona4 = dr["PlatoZona4"].ToString() != "" ? decimal.Parse(dr["PlatoZona4"].ToString()) : (decimal?)null,
                        PlatoZona5 = dr["PlatoZona5"].ToString() != "" ? decimal.Parse(dr["PlatoZona5"].ToString()) : (decimal?)null,
                        CabezalZona1 = dr["CabezalZona1"].ToString() != "" ? decimal.Parse(dr["CabezalZona1"].ToString()) : (decimal?)null,
                        CabezalZona2 = dr["CabezalZona2"].ToString() != "" ? decimal.Parse(dr["CabezalZona2"].ToString()) : (decimal?)null,
                        CabezalZona3 = dr["CabezalZona3"].ToString() != "" ? decimal.Parse(dr["CabezalZona3"].ToString()) : (decimal?)null,
                        CabezalZona4 = dr["CabezalZona4"].ToString() != "" ? decimal.Parse(dr["CabezalZona4"].ToString()) : (decimal?)null,
                        CabezalZona5 = dr["CabezalZona5"].ToString() != "" ? decimal.Parse(dr["CabezalZona5"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TemperaturaLaminadora;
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

        public static proTemperaturaLaminadora BuscarPorFechaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proTemperaturaLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proTemperaturaLaminadora _TemperaturaLaminadora = new proTemperaturaLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        TunelZona1 = dr["TunelZona1"].ToString() != "" ? decimal.Parse(dr["TunelZona1"].ToString()) : (decimal?)null,
                        TunelZona2 = dr["TunelZona2"].ToString() != "" ? decimal.Parse(dr["TunelZona2"].ToString()) : (decimal?)null,
                        TunelZona3 = dr["TunelZona3"].ToString() != "" ? decimal.Parse(dr["TunelZona3"].ToString()) : (decimal?)null,
                        TunelZona4 = dr["TunelZona4"].ToString() != "" ? decimal.Parse(dr["TunelZona4"].ToString()) : (decimal?)null,
                        TunelZona5 = dr["TunelZona5"].ToString() != "" ? decimal.Parse(dr["TunelZona5"].ToString()) : (decimal?)null,
                        PlatoZona1 = dr["PlatoZona1"].ToString() != "" ? decimal.Parse(dr["PlatoZona1"].ToString()) : (decimal?)null,
                        PlatoZona2 = dr["PlatoZona2"].ToString() != "" ? decimal.Parse(dr["PlatoZona2"].ToString()) : (decimal?)null,
                        PlatoZona3 = dr["PlatoZona3"].ToString() != "" ? decimal.Parse(dr["PlatoZona3"].ToString()) : (decimal?)null,
                        PlatoZona4 = dr["PlatoZona4"].ToString() != "" ? decimal.Parse(dr["PlatoZona4"].ToString()) : (decimal?)null,
                        PlatoZona5 = dr["PlatoZona5"].ToString() != "" ? decimal.Parse(dr["PlatoZona5"].ToString()) : (decimal?)null,
                        CabezalZona1 = dr["CabezalZona1"].ToString() != "" ? decimal.Parse(dr["CabezalZona1"].ToString()) : (decimal?)null,
                        CabezalZona2 = dr["CabezalZona2"].ToString() != "" ? decimal.Parse(dr["CabezalZona2"].ToString()) : (decimal?)null,
                        CabezalZona3 = dr["CabezalZona3"].ToString() != "" ? decimal.Parse(dr["CabezalZona3"].ToString()) : (decimal?)null,
                        CabezalZona4 = dr["CabezalZona4"].ToString() != "" ? decimal.Parse(dr["CabezalZona4"].ToString()) : (decimal?)null,
                        CabezalZona5 = dr["CabezalZona5"].ToString() != "" ? decimal.Parse(dr["CabezalZona5"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TemperaturaLaminadora;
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

        public static proTemperaturaLaminadora BuscarPorFechaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proTemperaturaLaminadora " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proTemperaturaLaminadora _TemperaturaLaminadora = new proTemperaturaLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        TunelZona1 = dr["TunelZona1"].ToString() != "" ? decimal.Parse(dr["TunelZona1"].ToString()) : (decimal?)null,
                        TunelZona2 = dr["TunelZona2"].ToString() != "" ? decimal.Parse(dr["TunelZona2"].ToString()) : (decimal?)null,
                        TunelZona3 = dr["TunelZona3"].ToString() != "" ? decimal.Parse(dr["TunelZona3"].ToString()) : (decimal?)null,
                        TunelZona4 = dr["TunelZona4"].ToString() != "" ? decimal.Parse(dr["TunelZona4"].ToString()) : (decimal?)null,
                        TunelZona5 = dr["TunelZona5"].ToString() != "" ? decimal.Parse(dr["TunelZona5"].ToString()) : (decimal?)null,
                        PlatoZona1 = dr["PlatoZona1"].ToString() != "" ? decimal.Parse(dr["PlatoZona1"].ToString()) : (decimal?)null,
                        PlatoZona2 = dr["PlatoZona2"].ToString() != "" ? decimal.Parse(dr["PlatoZona2"].ToString()) : (decimal?)null,
                        PlatoZona3 = dr["PlatoZona3"].ToString() != "" ? decimal.Parse(dr["PlatoZona3"].ToString()) : (decimal?)null,
                        PlatoZona4 = dr["PlatoZona4"].ToString() != "" ? decimal.Parse(dr["PlatoZona4"].ToString()) : (decimal?)null,
                        PlatoZona5 = dr["PlatoZona5"].ToString() != "" ? decimal.Parse(dr["PlatoZona5"].ToString()) : (decimal?)null,
                        CabezalZona1 = dr["CabezalZona1"].ToString() != "" ? decimal.Parse(dr["CabezalZona1"].ToString()) : (decimal?)null,
                        CabezalZona2 = dr["CabezalZona2"].ToString() != "" ? decimal.Parse(dr["CabezalZona2"].ToString()) : (decimal?)null,
                        CabezalZona3 = dr["CabezalZona3"].ToString() != "" ? decimal.Parse(dr["CabezalZona3"].ToString()) : (decimal?)null,
                        CabezalZona4 = dr["CabezalZona4"].ToString() != "" ? decimal.Parse(dr["CabezalZona4"].ToString()) : (decimal?)null,
                        CabezalZona5 = dr["CabezalZona5"].ToString() != "" ? decimal.Parse(dr["CabezalZona5"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TemperaturaLaminadora;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proTemperaturaLaminadora> ObtenerTodos(Conexion pConexion)
        {
            List<proTemperaturaLaminadora> _TemperaturaLaminadoras = new List<proTemperaturaLaminadora>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proTemperaturaLaminadora", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proTemperaturaLaminadora _TemperaturaLaminadora = new proTemperaturaLaminadora
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        TunelZona1 = dr["TunelZona1"].ToString() != "" ? decimal.Parse(dr["TunelZona1"].ToString()) : (decimal?)null,
                        TunelZona2 = dr["TunelZona2"].ToString() != "" ? decimal.Parse(dr["TunelZona2"].ToString()) : (decimal?)null,
                        TunelZona3 = dr["TunelZona3"].ToString() != "" ? decimal.Parse(dr["TunelZona3"].ToString()) : (decimal?)null,
                        TunelZona4 = dr["TunelZona4"].ToString() != "" ? decimal.Parse(dr["TunelZona4"].ToString()) : (decimal?)null,
                        TunelZona5 = dr["TunelZona5"].ToString() != "" ? decimal.Parse(dr["TunelZona5"].ToString()) : (decimal?)null,
                        PlatoZona1 = dr["PlatoZona1"].ToString() != "" ? decimal.Parse(dr["PlatoZona1"].ToString()) : (decimal?)null,
                        PlatoZona2 = dr["PlatoZona2"].ToString() != "" ? decimal.Parse(dr["PlatoZona2"].ToString()) : (decimal?)null,
                        PlatoZona3 = dr["PlatoZona3"].ToString() != "" ? decimal.Parse(dr["PlatoZona3"].ToString()) : (decimal?)null,
                        PlatoZona4 = dr["PlatoZona4"].ToString() != "" ? decimal.Parse(dr["PlatoZona4"].ToString()) : (decimal?)null,
                        PlatoZona5 = dr["PlatoZona5"].ToString() != "" ? decimal.Parse(dr["PlatoZona5"].ToString()) : (decimal?)null,
                        CabezalZona1 = dr["CabezalZona1"].ToString() != "" ? decimal.Parse(dr["CabezalZona1"].ToString()) : (decimal?)null,
                        CabezalZona2 = dr["CabezalZona2"].ToString() != "" ? decimal.Parse(dr["CabezalZona2"].ToString()) : (decimal?)null,
                        CabezalZona3 = dr["CabezalZona3"].ToString() != "" ? decimal.Parse(dr["CabezalZona3"].ToString()) : (decimal?)null,
                        CabezalZona4 = dr["CabezalZona4"].ToString() != "" ? decimal.Parse(dr["CabezalZona4"].ToString()) : (decimal?)null,
                        CabezalZona5 = dr["CabezalZona5"].ToString() != "" ? decimal.Parse(dr["CabezalZona5"].ToString()) : (decimal?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _TemperaturaLaminadoras.Add(_TemperaturaLaminadora);
                }
                return _TemperaturaLaminadoras;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}