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
    public partial class MetodosContacto
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(comContacto pContacto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into comContacto (nombreContacto, cargo, telefonos, ext, correoElectronico, idProveedor, cedula, " +
                                                                                "fechaCreacion, usuario) " +
                                                       "values ('" + pContacto.NombreContacto + "', " +
                                                               "'" + pContacto.Cargo + "', " +
                                                               "'" + pContacto.Telefonos + "', " +
                                                               "'" + pContacto.Ext + "', " +
                                                               "'" + pContacto.CorreoElectronico + "', " +
                                                               "" + pContacto.IdProveedor + ", " +
                                                               "'" + pContacto.Cedula + "', " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pContacto.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pContacto.NombreContacto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(comContacto pContacto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update comContacto " +
                                                       "set nombreContacto = '" + pContacto.NombreContacto + "', " +
                                                           "cargo = '" + pContacto.Cargo + "', " +
                                                           "telefonos = '" + pContacto.Telefonos + "', " +
                                                           "ext = '" + pContacto.Ext + "', " +
                                                           "correoElectronico = '" + pContacto.CorreoElectronico + "', " +
                                                           "idProveedor = " + pContacto.IdProveedor + ", " +
                                                           "cedula = '" + pContacto.Cedula + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pContacto.Usuario + "' " +
                                                       "where id = " + pContacto.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pContacto.NombreContacto, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from comContacto " +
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

        public static comContacto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from comContacto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    comContacto _Contacto = new comContacto
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        NombreContacto = dr["nombreContacto"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Telefonos = dr["telefonos"].ToString(),
                        Ext = dr["ext"].ToString(),
                        CorreoElectronico = dr["correoElectronico"].ToString(),
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        Cedula = dr["cedula"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Contacto;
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

        public static List<comContacto> ObtenerTodos()
        {
            List<comContacto> _pConexiontactos = new List<comContacto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comContacto", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    comContacto _Contacto = new comContacto
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        NombreContacto = dr["nombreContacto"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Telefonos = dr["telefonos"].ToString(),
                        Ext = dr["ext"].ToString(),
                        CorreoElectronico = dr["correoElectronico"].ToString(),
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        Cedula = dr["cedula"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _pConexiontactos.Add(_Contacto);
                }
                return _pConexiontactos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<comContacto> ObtenerTodos(Conexion pConexion)
        {
            List<comContacto> _pConexiontactos = new List<comContacto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from comContacto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    comContacto _Contacto = new comContacto
                    {
                        Id = Int32.Parse(dr["id"].ToString()),
                        NombreContacto = dr["nombreContacto"].ToString(),
                        Cargo = dr["cargo"].ToString(),
                        Telefonos = dr["telefonos"].ToString(),
                        Ext = dr["ext"].ToString(),
                        CorreoElectronico = dr["correoElectronico"].ToString(),
                        IdProveedor = int.Parse(dr["idProveedor"].ToString()),
                        Cedula = dr["cedula"].ToString(),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _pConexiontactos.Add(_Contacto);
                }
                return _pConexiontactos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}