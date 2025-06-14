using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionBobinas
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccionBobinas pProduccionBobinas, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionBobinas (fechaCreacion, fecha, molido, virgen, " +
                                                                                         "observacion, " +
                                                                                         "idLaminadora, idOperador, idOperador2, idOperador3, idTipoMateriaPrima, estibasSacadas, sacosUtilizados, sacosColorante, usuario, idTurno) " +
                                                       "values ('" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                                "'" + pProduccionBobinas.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                                "" + (pProduccionBobinas.Molido.HasValue ? "" + pProduccionBobinas.Molido.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinas.Virgen.HasValue ? "" + pProduccionBobinas.Virgen.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + pProduccionBobinas.Observacion + "', " +
                                                                "" + pProduccionBobinas.IdLaminadora + ", " +
                                                                "" + pProduccionBobinas.IdOperador + ", " +
                                                                "" + (pProduccionBobinas.IdOperador2.HasValue ? pProduccionBobinas.IdOperador2.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinas.IdOperador3.HasValue ? pProduccionBobinas.IdOperador3.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinas.IdTipoMateriaPrima.HasValue ? pProduccionBobinas.IdTipoMateriaPrima.Value.ToString() : "null") + ", " +
                                                                "" + (pProduccionBobinas.EstibasSacadas.HasValue ? "" + pProduccionBobinas.EstibasSacadas.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinas.SacosUtilizados.HasValue ? "" + pProduccionBobinas.SacosUtilizados.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionBobinas.SacosColorante.HasValue ? "" + pProduccionBobinas.SacosColorante.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "'" + pProduccionBobinas.Usuario + "', " +
                                                                "" + pProduccionBobinas.IdTurno + ")", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                int i = comAgregar.ExecuteNonQuery();
                if (i > 0)
                    return true;
            }
            catch (Exception ex)
            {
                pConexion.ConexionZupla.Close();
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionBobinas.Id, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionBobinas pProduccionBobinas, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionBobinas " +
                                                       "set fecha = '" + pProduccionBobinas.Fecha.ToString("yyyy-MM-dd") + "', " +
                                                           "idLaminadora = " + pProduccionBobinas.IdLaminadora + ", " +
                                                           "idOperador = " + pProduccionBobinas.IdOperador + ", " +
                                                           "IdOperador2 = " + (pProduccionBobinas.IdOperador2.HasValue ? pProduccionBobinas.IdOperador2.Value.ToString() : "null") + ", " +
                                                           "IdOperador3 = " + (pProduccionBobinas.IdOperador3.HasValue ? pProduccionBobinas.IdOperador3.Value.ToString() : "null") + ", " +
                                                           "IdTipoMateriaPrima = " + (pProduccionBobinas.IdTipoMateriaPrima.HasValue ? pProduccionBobinas.IdTipoMateriaPrima.Value.ToString() : "null") + ", " +
                                                           "idTurno = " + pProduccionBobinas.IdTurno + ", " +
                                                           "estibasSacadas = " + (pProduccionBobinas.EstibasSacadas.HasValue ? "" + pProduccionBobinas.EstibasSacadas.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "sacosUtilizados = " + (pProduccionBobinas.SacosUtilizados.HasValue ? "" + pProduccionBobinas.SacosUtilizados.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "sacosColorante = " + (pProduccionBobinas.SacosColorante.HasValue ? "" + pProduccionBobinas.SacosColorante.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "usuario = '" + pProduccionBobinas.Usuario + "', " +
                                                           "molido = " + (pProduccionBobinas.Molido.HasValue ? "" + pProduccionBobinas.Molido.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "virgen = " + (pProduccionBobinas.Virgen.HasValue ? "" + pProduccionBobinas.Virgen.Value.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                           "Observacion = '" + pProduccionBobinas.Observacion + "', " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "' " +
                                                       "where id = " + pProduccionBobinas.Id, pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionBobinas.Id, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionBobinas " +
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

        public static proProduccionBobinas Buscar(int pIdProduccionBobinas, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where idProduccionBobinas = " + pIdProduccionBobinas, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinas;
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

        public static proProduccionBobinas BuscarPorFechaLaminadoraTurno(DateTime pFecha, int pIdLaminadora, int pIdTurno, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + " and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinas;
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

        public static List<proProduccionBobinas> BuscarPorFechaTurno(DateTime pFecha, int pIdTurno, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idTurno = " + pIdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> BuscarPorFecha(DateTime pFecha, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static proProduccionBobinas BuscarPorFechaLaminadoraTurno(proProduccionBobinas pProduccionBobinas, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where fecha = '" + pProduccionBobinas.Fecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pProduccionBobinas.IdLaminadora + " and " +
                                                             "idTurno = " + pProduccionBobinas.IdTurno + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionBobinas;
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

        public static List<proProduccionBobinas> BuscarPorFechaLaminadora(DateTime pFecha, int pIdLaminadora, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where fecha = '" + pFecha.ToString("yyyy-MM-dd") + "' and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> BuscarPorAnoLaminadora(int pAno, int pIdLaminadora, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where year(fecha) = " + pAno + " and " +
                                                             "idLaminadora = " + pIdLaminadora + "", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> BuscarPorMesLaminadora(int pAno, int pMes, int pIdLaminadora, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + pMes + " and " +
                                                             "idLaminadora = " + pIdLaminadora + "", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> BuscarPorMesLaminadora(int pAno, int pMes, int pIdLaminadora)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();

            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where year(fecha) = " + pAno + " and month(fecha) = " + pMes + " and " +
                                                             "idLaminadora = " + pIdLaminadora + "", _conexion.ConexionZupla);
            try
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Open)
                    _conexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (_conexion.ConexionZupla.State != ConnectionState.Closed)
                    _conexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> BuscarPorRangoFechaLaminadora(DateTime pFechaDesde, DateTime pFechaHasta, int pIdLaminadora, Conexion pConexion)
        {
            List<proProduccionBobinas> _produccionBobinas = new List<proProduccionBobinas>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proProduccionBobinas " +
                                                       "where idLaminadora = " + pIdLaminadora + " and fecha between '" + pFechaDesde.ToString("yyyy-MM-dd") + "' and '" + pFechaHasta.ToString("yyyy-MM-dd") + "'", pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        Fecha = DateTime.Parse(dr["fecha"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _produccionBobinas.Add(_ProduccionBobinas);
                }
                dr.Close();
                return _produccionBobinas;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionBobinas> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionBobinas> _ProduccionBobinass = new List<proProduccionBobinas>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from proProduccionBobinas", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionBobinas _ProduccionBobinas = new proProduccionBobinas
                    {
                        Id = int.Parse(dr["id"].ToString()),
                        IdLaminadora = int.Parse(dr["idLaminadora"].ToString()),
                        IdOperador = int.Parse(dr["idOperador"].ToString()),
                        IdOperador2 = dr["idOperador2"].ToString() != "" ? int.Parse(dr["idOperador2"].ToString()) : (int?)null,
                        IdOperador3 = dr["idOperador3"].ToString() != "" ? int.Parse(dr["idOperador3"].ToString()) : (int?)null,
                        IdTipoMateriaPrima = dr["idTipoMateriaPrima"].ToString() != "" ? int.Parse(dr["idTipoMateriaPrima"].ToString()) : (int?)null,
                        IdTurno = int.Parse(dr["idTurno"].ToString()),
                        Fecha = DateTime.Parse(dr["peso"].ToString()),
                        EstibasSacadas = dr["estibasSacadas"].ToString() != "" ? decimal.Parse(dr["estibasSacadas"].ToString()) : (decimal?)null,
                        SacosUtilizados = dr["sacosUtilizados"].ToString() != "" ? decimal.Parse(dr["sacosUtilizados"].ToString()) : (decimal?)null,
                        SacosColorante = dr["sacosColorante"].ToString() != "" ? decimal.Parse(dr["sacosColorante"].ToString()) : (decimal?)null,
                        Molido = dr["molido"].ToString() != "" ? decimal.Parse(dr["molido"].ToString()) : (decimal?)null,
                        Virgen = dr["virgen"].ToString() != "" ? decimal.Parse(dr["virgen"].ToString()) : (decimal?)null,
                        Observacion = dr["Observacion"].ToString()
                    };
                    _ProduccionBobinass.Add(_ProduccionBobinas);
                }
                return _ProduccionBobinass;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}