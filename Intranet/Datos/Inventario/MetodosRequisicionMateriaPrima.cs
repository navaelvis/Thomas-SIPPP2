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
    public partial class MetodosRequisicionMateriaPrima
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Actualizar(invRequisicionMateriaPrima pRequisicionMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invRequisicionMateriaPrima " +
                                                       "set idTurno = " + pRequisicionMateriaPrima.IdTurno + ", " +
                                                               "fecha = '" + pRequisicionMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "requisicionDevolucion = " + (pRequisicionMateriaPrima.RequisicionMateriaPrimaDevolucion ? "1" : "0") + ", " +
                                                               "idPlanta = " + pRequisicionMateriaPrima.IdPlanta + ", " +
                                                               "IdOperador = " + pRequisicionMateriaPrima.IdOperador + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pRequisicionMateriaPrima.Usuario + "' " +
                                                       "where id = " + pRequisicionMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicionMateriaPrima.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionMateriaPrima " +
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

        public static invRequisicionMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static invRequisicionMateriaPrima BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 1 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static invRequisicionMateriaPrima BuscarRequisicionMateriaPrimaPorCodigo(string pCodigoRequisicionMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where codigoRequisicionMateriaPrima = '" + pCodigoRequisicionMateriaPrima + "' and requisicionDevolucion = 1", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static invRequisicionMateriaPrima BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 0 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static invRequisicionMateriaPrima BuscarDevolucionPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 0 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static invRequisicionMateriaPrima BuscarDevolucionMateriaPrimaPorCodigo(string pCodigoRequisicionMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where codigoRequisicionMateriaPrima = '" + pCodigoRequisicionMateriaPrima + "' and requisicionDevolucion = 0 ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if (!dr.IsClosed) dr.Close();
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

        public static List<invRequisicionMateriaPrima> ObtenerTodos()
        {
            List<invRequisicionMateriaPrima> _movimientos = new List<invRequisicionMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrima", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_RequisicionMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<invRequisicionMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invRequisicionMateriaPrima> _movimientos = new List<invRequisicionMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invRequisicionMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_RequisicionMateriaPrima);
                }
                return _movimientos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Métodos públicos con transacción
        public static bool Insertar(invRequisicionMateriaPrima pRequisicionMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invRequisicionMateriaPrima (idTurno, " +
                                                                                  "fecha, codigoRequisicionMateriaPrima, requisicionDevolucion, idPlanta, idOperador, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pRequisicionMateriaPrima.IdTurno + ", " +
                                                               "'" + pRequisicionMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pRequisicionMateriaPrima.CodigoRequisicionMateriaPrima + "', " +
                                                               "" + (pRequisicionMateriaPrima.RequisicionMateriaPrimaDevolucion ? "1" : "0") + ", " +
                                                               "" + pRequisicionMateriaPrima.IdPlanta + ", " +
                                                               "" + pRequisicionMateriaPrima.IdOperador + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pRequisicionMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close(); 
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pRequisicionMateriaPrima.IdTurno, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Actualizar(invRequisicionMateriaPrima pRequisicionMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invRequisicionMateriaPrima " +
                                                       "set idTurno = " + pRequisicionMateriaPrima.IdTurno + ", " +
                                                               "fecha = '" + pRequisicionMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "requisicionDevolucion = " + (pRequisicionMateriaPrima.RequisicionMateriaPrimaDevolucion ? "1" : "0") + ", " +
                                                               "idPlanta = " + pRequisicionMateriaPrima.IdPlanta + ", " +
                                                               "IdOperador = " + pRequisicionMateriaPrima.IdOperador + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pRequisicionMateriaPrima.Usuario + "' " +
                                                       "where id = " + pRequisicionMateriaPrima.Id, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comActualizar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pRequisicionMateriaPrima.Id, ex.Message));
            }
            finally
            {
            }
            return false;
        }

        public static bool Borrar(int pId, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from invRequisicionMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comBorrar.ExecuteNonQuery();
                if (!pEnTransaccion)
                    pConexion.ConexionZupla.Close();
                if (i > 0)
                    return true;

            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ImposibleEliminar, pId, ex.Message));
            }
            return false;
        }

        public static invRequisicionMateriaPrima BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 0 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                return null;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invRequisicionMateriaPrima BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and requisicionDevolucion = 1 and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                if(!dr.IsClosed) dr.Close();
                return null;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static invRequisicionMateriaPrima BuscarDevolucionMateriaPrimaPorCodigo(string pCodigoRequisicionMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invRequisicionMateriaPrima " +
                                                       "where codigoRequisicionMateriaPrima = '" + pCodigoRequisicionMateriaPrima + "' and requisicionDevolucion = 0 ", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invRequisicionMateriaPrima _RequisicionMateriaPrima = new invRequisicionMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        CodigoRequisicionMateriaPrima = dr["codigoRequisicionMateriaPrima"].ToString(),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdOperador = int.Parse(dr["IdOperador"].ToString()),
                        RequisicionMateriaPrimaDevolucion = dr["requisicionDevolucion"].ToString() == "True" ? true : false,
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pEnTransaccion)
                        pConexion.ConexionZupla.Close();
                    return _RequisicionMateriaPrima;
                }
                return null;
            }
            catch (Exception ex)
            {
                if (pEnTransaccion)
                    pConexion.CancelarTransaccionZupla();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}