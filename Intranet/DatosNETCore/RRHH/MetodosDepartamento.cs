using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosDepartamento
    {
        #region Métodos públicos
        public static bool Insertar(rrhhDepartamento pDepartamento, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhDepartamento (nombre, descripcion, activo, fechaCreacion, usuario) " +
                                                       "values ('" + pDepartamento.Nombre + "', " +
                                                               "'" + pDepartamento.Descripcion + "', " +
                                                               "" + (pDepartamento.Activo ? "1" : "0") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pDepartamento.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pDepartamento.Nombre, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhDepartamento pDepartamento, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhDepartamento " +
                "set nombre = '" + pDepartamento.Nombre + "', " +
                    "descripcion = '" + pDepartamento.Descripcion + "', " +
                    "activo = " + (pDepartamento.Activo ? "1" : "0") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pDepartamento.Usuario + "' " +
                "where id = " + pDepartamento.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pDepartamento.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhDepartamento " +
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

        public static rrhhDepartamento Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhDepartamento " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhDepartamento _departamento = new rrhhDepartamento();
                    MapearCampos(dr, out _departamento);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _departamento;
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

        public static List<rrhhDepartamento> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhDepartamento> _departamentos = new List<rrhhDepartamento>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhDepartamento", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhDepartamento _departamento = new rrhhDepartamento();
                    MapearCampos(dr, out _departamento);
                    _departamentos.Add(_departamento);
                }
                return _departamentos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhDepartamento pDepartamento)
        {
            pDepartamento = new rrhhDepartamento
            {
                Id = int.Parse(pDr["id"].ToString()),
                Nombre = pDr["nombre"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhDepartamento pDepartamento)
        {
            pDepartamento = new rrhhDepartamento
            {
                Id = int.Parse(pDr["id"].ToString()),
                Nombre = pDr["nombre"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}