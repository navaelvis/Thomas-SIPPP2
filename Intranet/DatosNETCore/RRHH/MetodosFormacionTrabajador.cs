using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosFormacionTrabajador
    {
        #region Métodos públicos
        public static bool Insertar(rrhhFormacionTrabajador pFormacionTrabajador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhFormacionTrabajador (idFormacion, idTrabajador, cargo, asistio, aprobo, comentarios, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pFormacionTrabajador.IdFormacion.ToString() + ", " +
                                                                "" + pFormacionTrabajador.IdTrabajador.ToString() + ", " +
                                                                "'" + pFormacionTrabajador.Cargo + "', " +
                                                                "" + (pFormacionTrabajador.Asistio ? "1" : "0") + ", " +
                                                                "" + (pFormacionTrabajador.Aprobo ? "1" : "0") + ", " +
                                                                "'" + pFormacionTrabajador.Comentarios + "', " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pFormacionTrabajador.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pFormacionTrabajador.Comentarios, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhFormacionTrabajador pFormacionTrabajador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionTrabajador " +
                "set IdFormacion = " + pFormacionTrabajador.IdFormacion.ToString() + ", " +
                    "IdTrabajador = " + pFormacionTrabajador.IdTrabajador.ToString() + ", " +
                    "Cargo = '" + pFormacionTrabajador.Cargo + "', " +
                    "Asistio = " + (pFormacionTrabajador.Asistio ? "1" : "0") + ", " +
                    "Aprobo = " + (pFormacionTrabajador.Aprobo ? "1" : "0") + ", " +
                    "Comentarios = '" + pFormacionTrabajador.Comentarios + "', " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pFormacionTrabajador.Usuario + "' " +
                "where id = " + pFormacionTrabajador.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pFormacionTrabajador.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionTrabajador " +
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

        public static bool BorrarPorIdFormacion(int pIdFormacion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhFormacionTrabajador " +
                                                       "where idFormacion = " + pIdFormacion + " and id > 0", pConexion.ConexionZupla);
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

        public static rrhhFormacionTrabajador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionTrabajador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionTrabajador _factor = new rrhhFormacionTrabajador();
                    MapearCampos(dr, out _factor);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _factor;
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

        public static bool RegistrarAsistencia(int pId, bool pAsistio, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhFormacionTrabajador " +
                "set Asistio = " + (pAsistio ? "1" : "0") + " " +
                "where id = " + pId, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pId, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static rrhhFormacionTrabajador BuscarPorIdFormacionIdTrabajador(int pIdFormacion, int pIdTrabajador, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhFormacionTrabajador " +
                "where idFormacion = " + pIdFormacion + " and idTrabajador = " + pIdTrabajador, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhFormacionTrabajador _factor = new rrhhFormacionTrabajador();
                    MapearCampos(dr, out _factor);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _factor;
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

        public static List<rrhhFormacionTrabajador> BuscarPorIdFormacion(int pIdFormacion, Conexion pConexion)
        {
            List<rrhhFormacionTrabajador> _factores = new List<rrhhFormacionTrabajador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionTrabajador " +
                "where idFormacion = " + pIdFormacion, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionTrabajador _factor = new rrhhFormacionTrabajador();
                    MapearCampos(dr, out _factor);
                    _factores.Add(_factor);
                }
                return _factores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<rrhhFormacionTrabajador> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhFormacionTrabajador> _factores = new List<rrhhFormacionTrabajador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhFormacionTrabajador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhFormacionTrabajador _factor = new rrhhFormacionTrabajador();
                    MapearCampos(dr, out _factor);
                    _factores.Add(_factor);
                }
                return _factores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhFormacionTrabajador pFormacionTrabajador)
        {
            pFormacionTrabajador = new rrhhFormacionTrabajador
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFormacion = int.Parse(pDr["IdFormacion"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Cargo = pDr["Cargo"].ToString(),
                Asistio = pDr["Asistio"].ToString() == "True",
                Aprobo = pDr["Asistio"].ToString() == "True",
                Comentarios = pDr["Comentarios"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhFormacionTrabajador pFormacionTrabajador)
        {
            pFormacionTrabajador = new rrhhFormacionTrabajador
            {
                Id = int.Parse(pDr["id"].ToString()),
                IdFormacion = int.Parse(pDr["IdFormacion"].ToString()),
                IdTrabajador = int.Parse(pDr["IdTrabajador"].ToString()),
                Cargo = pDr["Cargo"].ToString(),
                Asistio = pDr["Asistio"].ToString() == "True",
                Aprobo = pDr["Asistio"].ToString() == "True",
                Comentarios = pDr["Comentarios"].ToString(),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        #endregion
    }
}