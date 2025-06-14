using Dominio.Inventario;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace Datos.Inventario
{
    public partial class MetodosTrasladoMateriaPrima
    {
        #region Métodos públicos
        public static bool Insertar(invTrasladoMateriaPrima pTrasladoMateriaPrima, Conexion pConexion, bool pEnTransaccion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into invTrasladoMateriaPrima (idTurno, " +
                                                                                  "fecha, codigoTrasladoMateriaPrima, idAlmacenorigen, idAlmacenDestino, idPlanta, " +
                                                                                  "fechaCreacion, usuario) " +
                                                       "values (" + pTrasladoMateriaPrima.IdTurno + ", " +
                                                               "'" + pTrasladoMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "'" + pTrasladoMateriaPrima.CodigoTrasladoMateriaPrima + "', " +
                                                               "" + pTrasladoMateriaPrima.IdAlmacenOrigen + ", " +
                                                               "" + pTrasladoMateriaPrima.IdAlmacenDestino + ", " +
                                                               "" + pTrasladoMateriaPrima.IdPlanta + ", " +
                                                               "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                               "'" + pTrasladoMateriaPrima.Usuario + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pTrasladoMateriaPrima.CodigoTrasladoMateriaPrima, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed &&
                    !pEnTransaccion)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(invTrasladoMateriaPrima pTrasladoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update invTrasladoMateriaPrima " +
                                                       "set idTurno = " + pTrasladoMateriaPrima.IdTurno + ", " +
                                                               "fecha = '" + pTrasladoMateriaPrima.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                               "idAlmacenOrigen = " + pTrasladoMateriaPrima.IdAlmacenOrigen + ", " +
                                                               "idAlmacenDestino = " + pTrasladoMateriaPrima.IdAlmacenDestino + ", " +
                                                               "idPlanta = " + pTrasladoMateriaPrima.IdPlanta + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "usuario = '" + pTrasladoMateriaPrima.Usuario + "' " +
                                                       "where id = " + pTrasladoMateriaPrima.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pTrasladoMateriaPrima.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from invTrasladoMateriaPrima " +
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

        public static invTrasladoMateriaPrima Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTrasladoMateriaPrima " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTrasladoMateriaPrima _TrasladoMateriaPrima = new invTrasladoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoTrasladoMateriaPrima = dr["codigoTrasladoMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["IdAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["IdAlmacenDestino"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TrasladoMateriaPrima;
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

        public static invTrasladoMateriaPrima BuscarTrasladoMateriaPrimaPorFechaTurnoPlanta(DateTime pFecha, int pIdTurno, int pIdPlanta, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTrasladoMateriaPrima " +
                                                       "where idTurno = " + pIdTurno + " and idPlanta = " + pIdPlanta + " and " +
                                                             "fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTrasladoMateriaPrima _TrasladoMateriaPrima = new invTrasladoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoTrasladoMateriaPrima = dr["codigoTrasladoMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["IdAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["IdAlmacenDestino"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _TrasladoMateriaPrima;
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

        public static invTrasladoMateriaPrima BuscarTrasladoMateriaPrimaPorCodigo(string pCodigoTrasladoMateriaPrima, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from invTrasladoMateriaPrima " +
                                                       "where codigoTrasladoMateriaPrima = '" + pCodigoTrasladoMateriaPrima + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    invTrasladoMateriaPrima _TrasladoMateriaPrima = new invTrasladoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoTrasladoMateriaPrima = dr["codigoTrasladoMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["IdAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["IdAlmacenDestino"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    dr.Close();
                    if (!pConexion.EnTransaccion) pConexion.ConexionZupla.Close();
                    return _TrasladoMateriaPrima;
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

        public static List<invTrasladoMateriaPrima> ObtenerTodos(Conexion pConexion)
        {
            List<invTrasladoMateriaPrima> _movimientos = new List<invTrasladoMateriaPrima>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from invTrasladoMateriaPrima", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    invTrasladoMateriaPrima _TrasladoMateriaPrima = new invTrasladoMateriaPrima
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        CodigoTrasladoMateriaPrima = dr["codigoTrasladoMateriaPrima"].ToString(),
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        IdAlmacenOrigen = int.Parse(dr["IdAlmacenOrigen"].ToString()),
                        IdAlmacenDestino = int.Parse(dr["IdAlmacenDestino"].ToString()),
                        IdPlanta = int.Parse(dr["idPlanta"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        Usuario = dr["usuario"].ToString()
                    };
                    _movimientos.Add(_TrasladoMateriaPrima);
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