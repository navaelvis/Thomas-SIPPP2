using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosCargo
    {
        #region Métodos públicos
        public static bool Insertar(rrhhCargo pCargo, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhCargo (codigoDeCargo, descripcion, activo, idNivel, fechaCreacion, usuario) " +
                                                       "values ('" + pCargo.CodigoDeCargo + "', " +
                                                                "'" + pCargo.Descripcion + "', " +
                                                                "" + (pCargo.Activo ? "1" : "0") + ", " +
                                                                "" + pCargo.IdNivel + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pCargo.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pCargo.CodigoDeCargo, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhCargo pCargo, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhCargo " +
                "set codigoDeCargo = '" + pCargo.CodigoDeCargo + "', " +
                    "descripcion = '" + pCargo.Descripcion + "', " +
                    "activo = " + (pCargo.Activo ? "1" : "0") + ", " +
                    "idNivel = " + pCargo.IdNivel + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pCargo.Usuario + "' " +
                "where id = " + pCargo.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pCargo.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhCargo " +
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

        public static rrhhCargo Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhCargo " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhCargo _cargo = new rrhhCargo();
                    MapearCampos(dr, out _cargo);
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
                    return _cargo;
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

        public static List<rrhhCargo> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhCargo> _cargos = new List<rrhhCargo>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhCargo", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhCargo _cargo = new rrhhCargo();
                    MapearCampos(dr, out _cargo);
                    _cargos.Add(_cargo);
                }
                return _cargos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearCampos(MySqlDataReader pDr, out rrhhCargo pCargo)
        {
            pCargo = new rrhhCargo
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeCargo = pDr["CodigoDeCargo"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhCargo pCargo)
        {
            pCargo = new rrhhCargo
            {
                Id = int.Parse(pDr["id"].ToString()),
                CodigoDeCargo = pDr["CodigoDeCargo"].ToString(),
                Descripcion = pDr["Descripcion"].ToString(),
                Activo = pDr["activo"].ToString() == "True" ? true : false,
                IdNivel = int.Parse(pDr["IdNivel"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}