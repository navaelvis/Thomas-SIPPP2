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
    public partial class MetodosMaquina
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proMaquina pMaquina, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMaquina (nombre, idPlanta, fechaCreacion, capacidadInstalada, tolerancia) " +
                                                       "values ('" + pMaquina.Nombre + "', " +
                                                                "" + (pMaquina.IdPlanta != null ? "" + pMaquina.IdPlanta + "" : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pMaquina.CapacidadInstalada + ", " +
                                                                "" + (pMaquina.Tolerancia.HasValue ? pMaquina.Tolerancia.Value.ToString().Replace(',', '.') : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMaquina.Nombre, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMaquina pMaquina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMaquina " +
                                                       "set nombre = '" + pMaquina.Nombre + "', " +
                                                           "idPlanta = " + (pMaquina.IdPlanta != null ? "" + pMaquina.IdPlanta + "" : "null") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "capacidadInstalada = " + (pMaquina.CapacidadInstalada.HasValue ? pMaquina.CapacidadInstalada.Value.ToString().Replace(',', '.') : "null") + ", " +
                                                           "tolerancia = " + (pMaquina.Tolerancia.HasValue ? pMaquina.Tolerancia.Value.ToString().Replace(',', '.') : "null") + " " +
                                                       "where id = " + pMaquina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMaquina.Nombre, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proMaquina " +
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

        public static proMaquina Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, idplanta, fechaCreacion, fechaModificacion, capacidadInstalada, tolerancia from proMaquina " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquina _Maquina = new proMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr["nombre"].ToString(),
                        IdPlanta = dr["idPlanta"].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CapacidadInstalada = dr["capacidadInstalada"].ToString() != "" ? int.Parse(dr["capacidadInstalada"].ToString()) : (int?)null,
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Maquina;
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

        public static proMaquina BuscarPorNombre(string pNombre, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select id, nombre, idplanta, fechaCreacion, fechaModificacion, capacidadInstalada, tolerancia from proMaquina " +
                                                       "where nombre = '" + pNombre + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquina _Maquina = new proMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr["nombre"].ToString(),
                        IdPlanta = dr["idPlanta"].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CapacidadInstalada = dr["capacidadInstalada"].ToString() != "" ? int.Parse(dr["capacidadInstalada"].ToString()) : (int?)null,
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Maquina;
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

        public static List<proMaquina> ObtenerTodos(Conexion pConexion)
        {
            List<proMaquina> _Maquinas = new List<proMaquina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, nombre, idplanta, fechaCreacion, fechaModificacion, capacidadInstalada, tolerancia from proMaquina", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMaquina _Maquina = new proMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr[1].ToString(),
                        IdPlanta = dr[2].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CapacidadInstalada = dr["capacidadInstalada"].ToString() != "" ? int.Parse(dr["capacidadInstalada"].ToString()) : (int?)null,
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _Maquinas.Add(_Maquina);
                }
                return _Maquinas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proMaquina> ObtenerTodos()
        {
            List<proMaquina> _Maquinas = new List<proMaquina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select id, nombre, idplanta, fechaCreacion, fechaModificacion, capacidadInstalada, tolerancia from proMaquina", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proMaquina _Maquina = new proMaquina
                    {
                        Id = Int32.Parse(dr[0].ToString()),
                        Nombre = dr[1].ToString(),
                        IdPlanta = dr[2].ToString() != "" ? Int32.Parse(dr[2].ToString()) : (int?)null,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        CapacidadInstalada = dr["capacidadInstalada"].ToString() != "" ? int.Parse(dr["capacidadInstalada"].ToString()) : (int?)null,
                        Tolerancia = dr["tolerancia"].ToString() != "" ? decimal.Parse(dr["tolerancia"].ToString()) : (decimal?)null
                    };
                    _Maquinas.Add(_Maquina);
                }
                return _Maquinas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}