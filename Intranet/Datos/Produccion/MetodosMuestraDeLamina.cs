using Datos;
using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Produccion
{
    public partial class MetodosMuestraDeLamina
    {
        #region Métodos públicos
        public static bool Insertar(proMuestraDeLamina pMuestraDeLamina, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMuestraDeLamina (idPlanta, fecha, idTurno, idMaquina, idOperador, " +
                                                                                          "horaDeMuestra, espesor1, espesor2, ancho, " +
                                                                                          "fechaCreacion, usuario) " +
                                                       "values (" + pMuestraDeLamina.IdPlanta + ", " + 
                                                                "'" + pMuestraDeLamina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + pMuestraDeLamina.IdTurno + ", " +
                                                                "" + pMuestraDeLamina.IdMaquina + ", " +
                                                                "" + pMuestraDeLamina.IdOperador + ", " +
                                                                "'" + pMuestraDeLamina.HoraDeMuestra.ToString() + "', " +
                                                                "" + pMuestraDeLamina.Espesor1.ToString().Replace(',', '.') + ", " +
                                                                "" + pMuestraDeLamina.Espesor2.ToString().Replace(',', '.') + ", " +
                                                                "" + pMuestraDeLamina.Ancho.ToString().Replace(',', '.') + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pMuestraDeLamina.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMuestraDeLamina.Id, "MetodosMuestraDeLamina_Insertar " + ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMuestraDeLamina pMuestraDeLamina, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMuestraDeLamina " +
                                                       "set IdPlanta = " + pMuestraDeLamina.IdPlanta + ", " +
                                                            "Fecha = '" + pMuestraDeLamina.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "IdTurno = " + pMuestraDeLamina.IdTurno + ", " +
                                                                "IdMaquina = " + pMuestraDeLamina.IdMaquina + ", " +
                                                                "IdOperador = " + pMuestraDeLamina.IdOperador + ", " +
                                                                "HoraDeMuestra = '" + pMuestraDeLamina.HoraDeMuestra.ToString("") + "', " +
                                                                "Espesor1 = " + pMuestraDeLamina.Espesor1.ToString().Replace(',', '.') + ", " +
                                                                "Espesor2 = " + pMuestraDeLamina.Espesor2.ToString().Replace(',', '.') + ", " +
                                                                "Ancho = " + pMuestraDeLamina.Ancho.ToString().Replace(',', '.') + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pMuestraDeLamina.Usuario + "' " +
                                                       "where id = " + pMuestraDeLamina.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMuestraDeLamina.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proMuestraDeLamina " +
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

        public static proMuestraDeLamina Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proMuestraDeLamina " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMuestraDeLamina _ProduccionTemporal = new proMuestraDeLamina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        HoraDeMuestra = TimeSpan.Parse(dr["HoraDeMuestra"].ToString()),
                        Espesor1 = decimal.Parse(dr["Espesor1"].ToString()),
                        Espesor2 = decimal.Parse(dr["Espesor2"].ToString()),
                        Ancho = decimal.Parse(dr["Ancho"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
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

        public static List<proMuestraDeLamina> BuscarPorFechaPlanta(DateTime pFecha, int pIdPlanta, Conexion pConexion)
        {
            List<proMuestraDeLamina> _ProduccionTemporals = new List<proMuestraDeLamina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proMuestraDeLamina " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMuestraDeLamina _ProduccionTemporal = new proMuestraDeLamina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        HoraDeMuestra = TimeSpan.Parse(dr["HoraDeMuestra"].ToString()),
                        Espesor1 = decimal.Parse(dr["Espesor1"].ToString()),
                        Espesor2 = decimal.Parse(dr["Espesor2"].ToString()),
                        Ancho = decimal.Parse(dr["Ancho"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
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

        public static List<proMuestraDeLamina> BuscarPorFechaPlantaTurno(DateTime pFecha, int pIdPlanta, int pIdTurno, Conexion pConexion)
        {
            List<proMuestraDeLamina> _ProduccionTemporals = new List<proMuestraDeLamina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proMuestraDeLamina " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proMuestraDeLamina _ProduccionTemporal = new proMuestraDeLamina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        HoraDeMuestra = TimeSpan.Parse(dr["HoraDeMuestra"].ToString()),
                        Espesor1 = decimal.Parse(dr["Espesor1"].ToString()),
                        Espesor2 = decimal.Parse(dr["Espesor2"].ToString()),
                        Ancho = decimal.Parse(dr["Ancho"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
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

        public static List<proMuestraDeLamina> BuscarPorFechaPlantaTurnoMaquina(DateTime pFecha, int pIdPlanta, int pIdTurno, int pIdMaquina, Conexion pConexion)
        {
            List<proMuestraDeLamina> _ProduccionTemporals = new List<proMuestraDeLamina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proMuestraDeLamina " +
                                                       "where idPlanta = " + pIdPlanta + " and " +
                                                             "idTurno = " + pIdTurno + " and " +
                                                             "idMaquina = " + pIdMaquina + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proMuestraDeLamina _ProduccionTemporal = new proMuestraDeLamina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        HoraDeMuestra = TimeSpan.Parse(dr["HoraDeMuestra"].ToString()),
                        Espesor1 = decimal.Parse(dr["Espesor1"].ToString()),
                        Espesor2 = decimal.Parse(dr["Espesor2"].ToString()),
                        Ancho = decimal.Parse(dr["Ancho"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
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

        public static List<proMuestraDeLamina> ObtenerTodos(Conexion pConexion)
        {
            List<proMuestraDeLamina> _ProduccionTemporals = new List<proMuestraDeLamina>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proMuestraDeLamina", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proMuestraDeLamina _ProduccionTemporal = new proMuestraDeLamina
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdPlanta = int.Parse(dr["IdPlanta"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdMaquina = int.Parse(dr["idMaquina"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        HoraDeMuestra = TimeSpan.Parse(dr["HoraDeMuestra"].ToString()),
                        Espesor1 = decimal.Parse(dr["Espesor1"].ToString()),
                        Espesor2 = decimal.Parse(dr["Espesor2"].ToString()),
                        Ancho = decimal.Parse(dr["Ancho"].ToString()),
                        FechaCreacion = DateTime.Parse(dr["fechaCreacion"].ToString()),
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