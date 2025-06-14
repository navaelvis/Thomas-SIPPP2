using Dominio.Compras;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Compras
{
    public partial class MetodosProveedor
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comProveedor pProveedor, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comProveedor (nombreProveedor, razonSocial, direccion, telefonos, faxs, sitioWeb, fechaIngreso, " +
                                                                                "rif, nit, activo, critico, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pProveedor.NombreProveedor + "', " +
                                                               "'" + pProveedor.RazonSocial + "', " +
                                                               "'" + pProveedor.Direccion + "', " +
                                                               "'" + pProveedor.Telefonos + "', " +
                                                               "'" + pProveedor.Faxs + "', " +
                                                               "'" + pProveedor.SitioWeb + "', " +
                                                               "" + (pProveedor.FechaCreacion.HasValue ? "'" + pProveedor.FechaIngreso.Value.ToString("yyyy-MM-dd") + "'" : "null") + ", " +
                                                               "'" + pProveedor.Rif + "', " +
                                                               "'" + pProveedor.Nit + "', " +
                                                               "" + (pProveedor.Activo ? 1 : 0) + ", " +
                                                               "" + (pProveedor.Critico ? 1 : 0) + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pProveedor.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProveedor.NombreProveedor, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comProveedor pProveedor, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comProveedor " +
                                                       "set nombreProveedor = '" + pProveedor.NombreProveedor + "', " +
                                                           "razonSocial = '" + pProveedor.RazonSocial + "', " +
                                                           "direccion = '" + pProveedor.Direccion + "', " +
                                                           "telefonos = '" + pProveedor.Telefonos + "', " +
                                                           "faxs = '" + pProveedor.Faxs + "', " +
                                                           "sitioWeb = '" + pProveedor.SitioWeb + "', " +
                                                           "fechaIngreso = " + (pProveedor.FechaIngreso.HasValue ? "'" + pProveedor.FechaIngreso.Value.ToString("yyyy-MM-dd") + "'" : "null") + ", " +
                                                           "rif = '" + pProveedor.Rif + "', " +
                                                           "nit = '" + pProveedor.Nit + "', " +
                                                           "activo = " + (pProveedor.Activo ? 1 : 0) + ", " +
                                                           "critico = " + (pProveedor.Critico ? 1 : 0) + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pProveedor.Usuario + "' " +
                                                       "where id = " + pProveedor.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProveedor.NombreProveedor, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comProveedor " +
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

        public static comProveedor Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedor " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proveedor;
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

        public static comProveedor Buscar(int pId)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedor " +
                                                       "where id = " + pId, _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    dr.Close();
                    _conexion.ConexionZupla.Close();
                    return _Proveedor;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static comProveedor BuscarPorNombre(string pNombreProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedor " +
                                                       "where nombreProveedor = '" + pNombreProveedor + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    //comProveedor _Proveedor = new comProveedor
                    //{
                    //    Id = Int32.Parse(dr["id"].ToString()),
                    //    NombreProveedor = dr["nombreProveedor"].ToString(),
                    //    RazonSocial = dr["razonSocial"].ToString(),
                    //    Direccion = dr["direccion"].ToString(),
                    //    Telefonos = dr["telefonos"].ToString(),
                    //    Faxs = dr["faxs"].ToString(),
                    //    SitioWeb = dr["sitioWeb"].ToString(),
                    //    FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : (DateTime?)null,
                    //    Rif = dr["rif"].ToString(),
                    //    Nit = dr["nit"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proveedor;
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

        public static comProveedor BuscarPorTipoProveedor(int pIdTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedor " +
                                                       "where idTipoProveedor = " + pIdTipoProveedor, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    //comProveedor _Proveedor = new comProveedor
                    //{
                    //    Id = Int32.Parse(dr["id"].ToString()),
                    //    NombreProveedor = dr["nombreProveedor"].ToString(),
                    //    RazonSocial = dr["razonSocial"].ToString(),
                    //    Direccion = dr["direccion"].ToString(),
                    //    Telefonos = dr["telefonos"].ToString(),
                    //    Faxs = dr["faxs"].ToString(),
                    //    SitioWeb = dr["sitioWeb"].ToString(),
                    //    FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : (DateTime?)null,
                    //    Rif = dr["rif"].ToString(),
                    //    Nit = dr["nit"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proveedor;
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

        public static comProveedor BuscarPorGrupoProveedor(int pIdTipoProveedor, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comProveedor " +
                                                       "where idGrupoProveedor = " + pIdTipoProveedor, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    //comProveedor _Proveedor = new comProveedor
                    //{
                    //    Id = Int32.Parse(dr["id"].ToString()),
                    //    NombreProveedor = dr["nombreProveedor"].ToString(),
                    //    RazonSocial = dr["razonSocial"].ToString(),
                    //    Direccion = dr["direccion"].ToString(),
                    //    Telefonos = dr["telefonos"].ToString(),
                    //    Faxs = dr["faxs"].ToString(),
                    //    SitioWeb = dr["sitioWeb"].ToString(),
                    //    FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : (DateTime?)null,
                    //    Rif = dr["rif"].ToString(),
                    //    Nit = dr["nit"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Proveedor;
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

        public static List<comProveedor> ObtenerActivos(Conexion pConexion)
        {
            List<comProveedor> _proveedores = new List<comProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedor " +
                "where activo = 1", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    //comProveedor _Proveedor = new comProveedor
                    //{
                    //    Id = Int32.Parse(dr["id"].ToString()),
                    //    NombreProveedor = dr["nombreProveedor"].ToString(),
                    //    RazonSocial = dr["razonSocial"].ToString(),
                    //    Direccion = dr["direccion"].ToString(),
                    //    Telefonos = dr["telefonos"].ToString(),
                    //    Faxs = dr["faxs"].ToString(),
                    //    SitioWeb = dr["sitioWeb"].ToString(),
                    //    FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : (DateTime?)null,
                    //    Rif = dr["rif"].ToString(),
                    //    Nit = dr["nit"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    _proveedores.Add(_Proveedor);
                }
                return _proveedores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedor> ObtenerTodos(Conexion pConexion)
        {
            List<comProveedor> _proveedores = new List<comProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedor", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    //comProveedor _Proveedor = new comProveedor
                    //{
                    //    Id = Int32.Parse(dr["id"].ToString()),
                    //    NombreProveedor = dr["nombreProveedor"].ToString(),
                    //    RazonSocial = dr["razonSocial"].ToString(),
                    //    Direccion = dr["direccion"].ToString(),
                    //    Telefonos = dr["telefonos"].ToString(),
                    //    Faxs = dr["faxs"].ToString(),
                    //    SitioWeb = dr["sitioWeb"].ToString(),
                    //    FechaIngreso = dr["fechaIngreso"].ToString() != "" ? DateTime.Parse(dr["fechaIngreso"].ToString()) : (DateTime?)null,
                    //    Rif = dr["rif"].ToString(),
                    //    Nit = dr["nit"].ToString(),
                    //    Activo = dr["activo"].ToString() == "True" ? true : false,
                    //    FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                    //    FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                    //    Usuario = dr["usuario"].ToString()
                    //};
                    _proveedores.Add(_Proveedor);
                }
                return _proveedores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedor> ObtenerTodos()
        {
            List<comProveedor> _proveedores = new List<comProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedor", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    _proveedores.Add(_Proveedor);
                }
                return _proveedores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comProveedor> BuscarCoincidenciasPorNombre(string pProveedor, Conexion pConexion)
        {
            List<comProveedor> _proveedores = new List<comProveedor>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comProveedor " +
                "where nombreProveedor like '%" + pProveedor + "%'", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comProveedor _Proveedor = new comProveedor();
                    MapearProveedor(ref _Proveedor, dr);
                    _proveedores.Add(_Proveedor);
                }
                return _proveedores;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos privados
        private static void MapearProveedor(ref comProveedor pComProveedor, MySqlDataReader pDr)
        {
            pComProveedor.Id = Int32.Parse(pDr["id"].ToString());
            pComProveedor.NombreProveedor = pDr["nombreProveedor"].ToString();
            pComProveedor.RazonSocial = pDr["razonSocial"].ToString();
            pComProveedor.Direccion = pDr["direccion"].ToString();
            pComProveedor.Telefonos = pDr["telefonos"].ToString();
            pComProveedor.Faxs = pDr["faxs"].ToString();
            pComProveedor.SitioWeb = pDr["sitioWeb"].ToString();
            pComProveedor.FechaIngreso = pDr["fechaIngreso"].ToString() != "" ? DateTime.Parse(pDr["fechaIngreso"].ToString()) : (DateTime?)null;
            pComProveedor.Rif = pDr["rif"].ToString();
            pComProveedor.Nit = pDr["nit"].ToString();
            pComProveedor.Activo = pDr["activo"].ToString() == "True" ? true : false;
            pComProveedor.Critico = pDr["critico"].ToString() == "True" ? true : false;
            pComProveedor.FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null;
            pComProveedor.FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null;
            pComProveedor.Usuario = pDr["usuario"].ToString();
        }

        private static void MapearProveedor(ref comProveedor pComProveedor, DataRow pDr)
        {
            pComProveedor.Id = Int32.Parse(pDr["id"].ToString());
            pComProveedor.NombreProveedor = pDr["nombreProveedor"].ToString();
            pComProveedor.RazonSocial = pDr["razonSocial"].ToString();
            pComProveedor.Direccion = pDr["direccion"].ToString();
            pComProveedor.Telefonos = pDr["telefonos"].ToString();
            pComProveedor.Faxs = pDr["faxs"].ToString();
            pComProveedor.SitioWeb = pDr["sitioWeb"].ToString();
            pComProveedor.FechaIngreso = pDr["fechaIngreso"].ToString() != "" ? DateTime.Parse(pDr["fechaIngreso"].ToString()) : (DateTime?)null;
            pComProveedor.Rif = pDr["rif"].ToString();
            pComProveedor.Nit = pDr["nit"].ToString();
            pComProveedor.Activo = pDr["activo"].ToString() == "True" ? true : false;
            pComProveedor.Critico = pDr["critico"].ToString() == "True" ? true : false;
            pComProveedor.FechaCreacion = pDr["fechaCreacion"].ToString() != "" ? DateTime.Parse(pDr["fechaCreacion"].ToString()) : (DateTime?)null;
            pComProveedor.FechaModificacion = pDr["fechaModificacion"].ToString() != "" ? DateTime.Parse(pDr["fechaModificacion"].ToString()) : (DateTime?)null;
            pComProveedor.Usuario = pDr["usuario"].ToString();
        }
        #endregion
    }
}