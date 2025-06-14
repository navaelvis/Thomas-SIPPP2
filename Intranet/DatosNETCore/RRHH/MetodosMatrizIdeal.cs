using Dominio.RRHH;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.RRHH
{
    public partial class MetodosMatrizIdeal
    {
        #region Métodos públicos
        public static bool Insertar(rrhhMatrizIdeal pMatrizIdeal, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into rrhhMatrizIdeal (fecha, idCargo, idFactor, valorIdeal, fechaCreacion, usuario) " +
                                                       "values ('" + pMatrizIdeal.Fecha.ToString("yyy-MM-dd") + "', " +
                                                                "" + pMatrizIdeal.IdCargo + ", " +
                                                                "" + pMatrizIdeal.IdFactor + ", " +
                                                                "" + pMatrizIdeal.ValorIdeal + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pMatrizIdeal.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMatrizIdeal.IdFactor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(rrhhMatrizIdeal pMatrizIdeal, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update rrhhMatrizIdeal " +
                "set idCargo = " + pMatrizIdeal.IdCargo + ", " +
                    "Fecha = '" + pMatrizIdeal.Fecha.ToString("yyy-MM-dd") + "', " +
                    "idFactor = " + pMatrizIdeal.IdFactor + ", " +
                    "valorIdeal = " + pMatrizIdeal.ValorIdeal + ", " +
                    "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                    "usuario = '" + pMatrizIdeal.Usuario + "' " +
                "where id = " + pMatrizIdeal.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMatrizIdeal.IdCargo, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from rrhhMatrizIdeal " +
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

        public static rrhhMatrizIdeal Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from rrhhMatrizIdeal " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    rrhhMatrizIdeal _cargo = new rrhhMatrizIdeal();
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

        public static List<rrhhMatrizIdeal> ObtenerTodos(Conexion pConexion)
        {
            List<rrhhMatrizIdeal> _cargos = new List<rrhhMatrizIdeal>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from rrhhMatrizIdeal", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    rrhhMatrizIdeal _cargo = new rrhhMatrizIdeal();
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
        private static void MapearCampos(MySqlDataReader pDr, out rrhhMatrizIdeal pMatrizIdeal)
        {
            pMatrizIdeal = new rrhhMatrizIdeal
            {
                Id = int.Parse(pDr["id"].ToString()),
                Fecha = DateTime.Parse(pDr["fecha"].ToString()),
                IdCargo = int.Parse(pDr["idCargo"].ToString()),
                IdFactor = int.Parse(pDr["idFactor"].ToString()),
                ValorIdeal = decimal.Parse(pDr["valorIdeal"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }

        private static void MapearCampos(DataRow pDr, out rrhhMatrizIdeal pMatrizIdeal)
        {
            pMatrizIdeal = new rrhhMatrizIdeal
            {
                Id = int.Parse(pDr["id"].ToString()),
                Fecha = DateTime.Parse(pDr["fecha"].ToString()),
                IdCargo = int.Parse(pDr["idCargo"].ToString()),
                IdFactor = int.Parse(pDr["idFactor"].ToString()),
                ValorIdeal = decimal.Parse(pDr["valorIdeal"].ToString()),
                FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null,
                FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null,
                Usuario = pDr["usuario"].ToString()
            };
        }
        #endregion
    }
}