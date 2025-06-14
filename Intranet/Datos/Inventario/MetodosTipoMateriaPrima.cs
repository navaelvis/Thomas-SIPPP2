using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Inventario
{
    public partial class MetodosTipoMateriaPrima
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invTipoMateriaPrima pTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTipoMateriaPrima (codigoTipoMateriaPrima, descripcion, caracteristicaDelEmpaque, " +
                                                                                "sacosPorEstiba, pesoPorSaco, pesoPorEstiba, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pTipoMateriaPrima.CodigoTipoMateriaPrima + "', " +
                                                               "'" + pTipoMateriaPrima.Descripcion + "', " +
                                                               "'" + pTipoMateriaPrima.CaracteristicasDelEmpaque + "', " +
                                                               "" + pTipoMateriaPrima.SacosPorEstiba + ", " +
                                                               "" + pTipoMateriaPrima.PesoPorSaco.ToString().Replace(",", ".") + ", " +
                                                               "" + pTipoMateriaPrima.PesoPorEstiba.ToString().Replace(",", ".") + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTipoMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTipoMateriaPrima.CodigoTipoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invTipoMateriaPrima pTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTipoMateriaPrima " +
                                                       "set codigoTipoMateriaPrima = '" + pTipoMateriaPrima.CodigoTipoMateriaPrima + "', " +
                                                           "descripcion = '" + pTipoMateriaPrima.Descripcion + "', " +
                                                           "caracteristicaDelEmpaque = '" + pTipoMateriaPrima.CaracteristicasDelEmpaque + "', " +
                                                           "sacosPorEstiba = " + pTipoMateriaPrima.SacosPorEstiba + ", " +
                                                           "pesoPorSaco = " + pTipoMateriaPrima.PesoPorSaco.ToString().Replace(",", ".") + ", " +
                                                           "pesoPorEstiba = " + pTipoMateriaPrima.PesoPorEstiba.ToString().Replace(",", ".") + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTipoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pTipoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTipoMateriaPrima.CodigoTipoMateriaPrima, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invTipoMateriaPrima " +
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

        public static invTipoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTipoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTipoMateriaPrima _TipoMateriaPrima = new invTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMateriaPrima = dr["codigoTipoMateriaPrima"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        CaracteristicasDelEmpaque = dr["CaracteristicaDelEmpaque"].ToString(),
                        SacosPorEstiba = int.Parse(dr["SacosPorEstiba"].ToString()),
                        PesoPorSaco = decimal.Parse(dr["PesoPorSaco"].ToString()),
                        PesoPorEstiba = decimal.Parse(dr["PesoPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoMateriaPrima;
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

        public static invTipoMateriaPrima BuscarPorCodigo(string pCodigoTipoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTipoMateriaPrima " +
                                                       "where codigoTipoMateriaPrima = '" + pCodigoTipoMateriaPrima + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTipoMateriaPrima _TipoMateriaPrima = new invTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMateriaPrima = dr["codigoTipoMateriaPrima"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        CaracteristicasDelEmpaque = dr["CaracteristicaDelEmpaque"].ToString(),
                        SacosPorEstiba = int.Parse(dr["SacosPorEstiba"].ToString()),
                        PesoPorSaco = decimal.Parse(dr["PesoPorSaco"].ToString()),
                        PesoPorEstiba = decimal.Parse(dr["PesoPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TipoMateriaPrima;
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

        public static List<invTipoMateriaPrima> ObtenerTodos()
        {
            List<invTipoMateriaPrima> _movimientos = new List<invTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTipoMateriaPrima", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invTipoMateriaPrima _TipoMateriaPrima = new invTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMateriaPrima = dr["codigoTipoMateriaPrima"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        CaracteristicasDelEmpaque = dr["CaracteristicaDelEmpaque"].ToString(),
                        SacosPorEstiba = int.Parse(dr["SacosPorEstiba"].ToString()),
                        PesoPorSaco = decimal.Parse(dr["PesoPorSaco"].ToString()),
                        PesoPorEstiba = decimal.Parse(dr["PesoPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_TipoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invTipoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invTipoMateriaPrima> _movimientos = new List<invTipoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTipoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTipoMateriaPrima _TipoMateriaPrima = new invTipoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        CodigoTipoMateriaPrima = dr["codigoTipoMateriaPrima"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        CaracteristicasDelEmpaque = dr["CaracteristicaDelEmpaque"].ToString(),
                        SacosPorEstiba = int.Parse(dr["SacosPorEstiba"].ToString()),
                        PesoPorSaco = decimal.Parse(dr["PesoPorSaco"].ToString()),
                        PesoPorEstiba = decimal.Parse(dr["PesoPorEstiba"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_TipoMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}