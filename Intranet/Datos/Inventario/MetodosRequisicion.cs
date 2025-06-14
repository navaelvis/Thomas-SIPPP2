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
    public partial class MetodosRequisicion
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(invRequisicion pRequisicion, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invRequisicion (idTurno, " +
                                                                                  "fecha, codigoRequisicion, requisicionDevolucion, idPlanta, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pRequisicion.IdTurno + ", " +
                                                               "'" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pRequisicion.CodigoRequisicion + "', " +
                                                               "" + (pRequisicion.RequisicionDevolucion ? "1" : "0") + ", " +
                                                               "" + pRequisicion.IdPlanta + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRequisicion.Usuario + "')", pConexion.ConexionZupla);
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
                pConexion.CancelarTransaccionZupla();
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicion.IdTurno, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invRequisicion pRequisicion, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invRequisicion " +
                                                       "set idTurno = " + pRequisicion.IdTurno + ", " +
                                                               "fecha = '" + pRequisicion.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "requisicionDevolucion = " + (pRequisicion.RequisicionDevolucion ? "1" : "0") + ", " +
                                                               "idPlanta = " + pRequisicion.IdPlanta + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pRequisicion.Usuario + "' " +
                                                       "where id = " + pRequisicion.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicion.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicion " +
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

        public static invRequisicion Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicion " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static invRequisicion BuscarRequisicionPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicion " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 1 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static invRequisicion BuscarRequisicionPorCodigo(string pCodigoRequisicion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicion " +
                                                       "where codigoRequisicion = '" + pCodigoRequisicion + "' and requisicionDevolucion = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Requisicion;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invRequisicion BuscarDevolucionPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicion " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 0 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _Requisicion;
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

        public static invRequisicion BuscarDevolucionPorCodigo(string pCodigoRequisicion, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicion " +
                                                       "where codigoRequisicion = '" + pCodigoRequisicion + "' and requisicionDevolucion = 0 ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _Requisicion;
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicion> ObtenerTodos()
        {
            List<invRequisicion> _movimientos = new List<invRequisicion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicion", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Requisicion);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicion> ObtenerTodos(Conexion pConexion)
        {
            List<invRequisicion> _movimientos = new List<invRequisicion>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicion", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invRequisicion _Requisicion = new invRequisicion
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicion = dr["codigoRequisicion"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        RequisicionDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_Requisicion);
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