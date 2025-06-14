using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosTutor
    {
        #region Métodos públicos
        public static bool Insertar(rrhhTutor pTutor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhTutor (nombreDeTutor, descripcion, activo, idEmpresa, fechaCreacion, usuario) " +
                                                       "values ('" + pTutor.NombreDeTutor + "', " +
                                                                "'" + pTutor.Descripcion + "', " +
                                                                "" + (pTutor.Activo ? "1" : "0") + ", " +
                                                                "" + (pTutor.IdEmpresa.HasValue ? pTutor.IdEmpresa.Value.ToString() : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pTutor.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTutor.NombreDeTutor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhTutor pTutor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhTutor " +
                "set nombreDeTutor = '" + pTutor.NombreDeTutor + "', " +
                    "descripcion = '" + pTutor.Descripcion + "', " +
                    "activo = " + (pTutor.Activo ? "1" : "0") + ", " +
                    "IdEmpresa = " + (pTutor.IdEmpresa.HasValue ? pTutor.IdEmpresa.Value.ToString() : "null") + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pTutor.Usuario + "' " +
                "where id = " + pTutor.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTutor.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhTutor " +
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

        public static rrhhTutor Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhTutor " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhTutor _factor = new rrhhTutor();
                    MapearCampos(dr, out _factor);
                    //{
                    //    Id = int.Parse(dr["id"].ToString()),
                    //    Descripcion = dr["Descripcion"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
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

        public static List<rrhhTutor> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhTutor> _factores = new List<rrhhTutor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhTutor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhTutor _factor = new rrhhTutor();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhTutor pTutor)
        {
            pTutor = new rrhhTutor
            {
                Id = int.Parse(pDr["id"].ToString()),
                NombreDeTutor = pDr["NombreDeTutor"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                IdEmpresa = pDr["IdEmpresa"].ToString() != "" ? int.Parse(pDr["IdEmpresa"].ToString()) : (int?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhTutor pTutor)
        {
            pTutor = new rrhhTutor
            {
                Id = int.Parse(pDr["id"].ToString()),
                NombreDeTutor = pDr["NombreDeTutor"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                IdEmpresa = pDr["IdEmpresa"].ToString() != "" ? int.Parse(pDr["IdEmpresa"].ToString()) : (int?)null,
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}