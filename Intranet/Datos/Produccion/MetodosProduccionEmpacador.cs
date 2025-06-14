using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Produccion
{
    public partial class MetodosProduccionEmpacador
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proProduccionEmpacador pProduccionEmpacador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionEmpacador (idProduccion, idTrabajador, cajasProducidas, fechaCreacion) " +
                                                       "values (" + pProduccionEmpacador.IdProduccion + ", " +
                                                                "" + pProduccionEmpacador.IdTrabajador + ", " +
                                                                "" + (pProduccionEmpacador.CajasProducidas != null ? "" + pProduccionEmpacador.CajasProducidas.ToString().Replace(',', '.') + "" : "null") + ", " +
                                                                "" + (pProduccionEmpacador.FechaCreacion.HasValue ? "'" + pProduccionEmpacador.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionEmpacador.IdProduccion + ":" + pProduccionEmpacador.IdTrabajador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionEmpacador pProduccionEmpacador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionEmpacador " +
                                                       "set cajasProducidas = '" + (pProduccionEmpacador.CajasProducidas != null ? "" + pProduccionEmpacador.CajasProducidas.ToString().Replace(',', '.') + "" : "null") + "' " +
                                                       "where idProduccion = " + pProduccionEmpacador.IdProduccion + " and " +
                                                             "idTrabajador = " + pProduccionEmpacador.IdTrabajador + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionEmpacador.IdProduccion + ":" + pProduccionEmpacador.IdTrabajador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdProduccion, int pIdTrabajador, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionEmpacador " +
                                                       "where idProduccion = " + pIdProduccion + " and " +
                                                             "idTrabajador = " + pIdTrabajador + "", pConexion.ConexionZupla);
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

        public static proProduccionEmpacador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionEmpacador;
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

        public static List<proProduccionEmpacador> BuscarEmpacadoresPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proProduccionEmpacador> _ProduccionEmpacadors = new List<proProduccionEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador " +
                                                       "where idProduccion = " + pIdProduccion + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    _ProduccionEmpacadors.Add(_ProduccionEmpacador);
                }
                return _ProduccionEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacador> BuscarPorIdsProduccion(List<int> pIdsProduccion, Conexion pConexion)
        {
            if (pIdsProduccion.Count <= 0)
                return new List<proProduccionEmpacador>();

            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionEmpacador> _ProduccionEmpacadors = new List<proProduccionEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador " +
                                                       "where idProduccion in " + _ids + "", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    _ProduccionEmpacadors.Add(_ProduccionEmpacador);
                }
                return _ProduccionEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacador> BuscarPorIdsProduccion(List<int> pIdsProduccion)
        {
            string _ids = "";
            foreach (int _id in pIdsProduccion)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionEmpacador> _ProduccionEmpacadors = new List<proProduccionEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador " +
                                                       "where idProduccion in " + _ids + "", _conexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    _ProduccionEmpacadors.Add(_ProduccionEmpacador);
                }
                return _ProduccionEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacador> BuscarPorIdsEmpacadores(List<int> pIdsEmpacadores, Conexion pConexion)
        {
            string _ids = "";
            foreach (int _id in pIdsEmpacadores)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionEmpacador> _ProduccionEmpacadors = new List<proProduccionEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador " +
                                                       "where idTrabajador in " + _ids + "", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    _ProduccionEmpacadors.Add(_ProduccionEmpacador);
                }
                return _ProduccionEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionEmpacador> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionEmpacador> _ProduccionEmpacadors = new List<proProduccionEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, idTrabajador, cajasProducidas from proProduccionEmpacador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionEmpacador _ProduccionEmpacador = new proProduccionEmpacador
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        IdTrabajador = Int32.Parse(dr[1].ToString()),
                        CajasProducidas = dr[2].ToString() != "" ? decimal.Parse(dr[2].ToString()) : (decimal?)null
                    };
                    _ProduccionEmpacadors.Add(_ProduccionEmpacador);
                }
                return _ProduccionEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}