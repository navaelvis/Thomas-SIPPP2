using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosMaquinaProductoPrograma
    {
        #region Métodos públicos
        public static bool Insertar(proMaquinaProductoPrograma pMaquinaProductoPrograma, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMaquinaProductoPrograma (idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, velocidadTrabajo, fechaCreacion) " +
                                                       "values (" + pMaquinaProductoPrograma.IdMaquina + ", " +
                                                                "" + pMaquinaProductoPrograma.IdProducto + ", " +
                                                                "" + pMaquinaProductoPrograma.CapacidadT1 + ", " +
                                                                "" + pMaquinaProductoPrograma.CapacidadT2 + ", " +
                                                                "" + pMaquinaProductoPrograma.CapacidadT3 + ", " +
                                                                "" + (pMaquinaProductoPrograma.VelocidadTrabajo.HasValue ? pMaquinaProductoPrograma.VelocidadTrabajo.ToString().Replace(',', '.') : "null") + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "')", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMaquinaProductoPrograma.IdMaquina + "-" + pMaquinaProductoPrograma.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMaquinaProductoPrograma pMaquinaProductoPrograma, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMaquinaProductoPrograma " +
                                                       "set capacidadT1 = " + pMaquinaProductoPrograma.CapacidadT1 + ", " +
                                                           "capacidadT2 = " + pMaquinaProductoPrograma.CapacidadT2 + ", " +
                                                           "capacidadT3 = " + pMaquinaProductoPrograma.CapacidadT3 + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "velocidadTrabajo = " + (pMaquinaProductoPrograma.VelocidadTrabajo.HasValue ? pMaquinaProductoPrograma.VelocidadTrabajo.Value.ToString().Replace(',', '.') : "null") + " " +
                                                       "where idMaquina = " + pMaquinaProductoPrograma.IdMaquina + " and " +
                                                             "idProducto = " + pMaquinaProductoPrograma.IdProducto + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMaquinaProductoPrograma.IdMaquina + "-" + pMaquinaProductoPrograma.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool BorrarPorMaquina(int pIdMaquina, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proMaquinaProductoPrograma " +
                                                       "where idMaquina = " + pIdMaquina + "", pConexion.ConexionZupla);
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

        public static bool BorrarPorMaquinaProductoPrograma(int pIdMaquina, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proMaquinaProductoPrograma " +
                                                       "where idMaquina = " + pIdMaquina + " and " +
                                                             "idProducto = " + pIdProducto + "", pConexion.ConexionZupla);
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

        public static proMaquinaProductoPrograma Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProductoPrograma " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProductoPrograma _MaquinaProductoPrograma = new proMaquinaProductoPrograma
                    {
                        IdMaquina = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        CapacidadT1 = Int32.Parse(dr[2].ToString()),
                        CapacidadT2 = Int32.Parse(dr["capacidadT2"].ToString()),
                        CapacidadT3 = Int32.Parse(dr["capacidadT3"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        VelocidadTrabajo = dr["velocidadTrabajo"].ToString() != "" ? decimal.Parse(dr["velocidadTrabajo"].ToString()) : (decimal?)null
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _MaquinaProductoPrograma;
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

        public static List<proMaquinaProductoPrograma> BuscarPorIdsMaquina(List<int> pIdsMaquina, Conexion pConexion)
        {
            string _ids = "";
            foreach (int _id in pIdsMaquina)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proMaquinaProductoPrograma> _maquinasProductos = new List<proMaquinaProductoPrograma>();
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProductoPrograma " +
                                                       "where idMaquina in " + _ids, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProductoPrograma _MaquinaProductoPrograma = new proMaquinaProductoPrograma
                    {
                        IdMaquina = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        CapacidadT1 = Int32.Parse(dr[2].ToString()),
                        CapacidadT2 = Int32.Parse(dr["capacidadT2"].ToString()),
                        CapacidadT3 = Int32.Parse(dr["capacidadT3"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        VelocidadTrabajo = dr["velocidadTrabajo"].ToString() != "" ? decimal.Parse(dr["velocidadTrabajo"].ToString()) : (decimal?)null
                    };
                    _maquinasProductos.Add(_MaquinaProductoPrograma);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _maquinasProductos;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proMaquinaProductoPrograma> BuscarPorIdMaquina(int pIdMaquina, Conexion pConexion)
        {
            List<proMaquinaProductoPrograma> _maquinasProductos = new List<proMaquinaProductoPrograma>();
            MySqlCommand comBuscar = new MySqlCommand("select * from proMaquinaProductoPrograma " +
                                                       "where idMaquina = " + pIdMaquina, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProductoPrograma _MaquinaProductoPrograma = new proMaquinaProductoPrograma
                    {
                        IdMaquina = Int32.Parse(dr["idMaquina"].ToString()),
                        IdProducto = Int32.Parse(dr["IdProducto"].ToString()),
                        CapacidadT1 = Int32.Parse(dr["capacidadT1"].ToString()),
                        CapacidadT2 = Int32.Parse(dr["capacidadT2"].ToString()),
                        CapacidadT3 = Int32.Parse(dr["capacidadT3"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        VelocidadTrabajo = dr["velocidadTrabajo"].ToString() != "" ? decimal.Parse(dr["velocidadTrabajo"].ToString()) : (decimal?)null
                    };
                    _maquinasProductos.Add(_MaquinaProductoPrograma);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _maquinasProductos;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }
        
        public static List<proMaquinaProductoPrograma> BuscarPorIdProducto(int pIdProducto, Conexion pConexion)
        {
            List<proMaquinaProductoPrograma> _maquinasProductos = new List<proMaquinaProductoPrograma>();
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProductoPrograma " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProductoPrograma _MaquinaProductoPrograma = new proMaquinaProductoPrograma
                    {
                        IdMaquina = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        CapacidadT1 = Int32.Parse(dr[2].ToString()),
                        CapacidadT2 = Int32.Parse(dr["capacidadT2"].ToString()),
                        CapacidadT3 = Int32.Parse(dr["capacidadT3"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        VelocidadTrabajo = dr["velocidadTrabajo"].ToString() != "" ? decimal.Parse(dr["velocidadTrabajo"].ToString()) : (decimal?)null
                    };
                    _maquinasProductos.Add(_MaquinaProductoPrograma);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _maquinasProductos;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proMaquinaProductoPrograma> ObtenerTodos(Conexion pConexion)
        {
            List<proMaquinaProductoPrograma> _MaquinaProductoProgramas = new List<proMaquinaProductoPrograma>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProductoPrograma", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMaquinaProductoPrograma _MaquinaProductoPrograma = new proMaquinaProductoPrograma
                    {
                        IdMaquina = Int32.Parse(dr[0].ToString()),
                        IdProducto = Int32.Parse(dr[1].ToString()),
                        CapacidadT1 = Int32.Parse(dr[2].ToString()),
                        CapacidadT2 = Int32.Parse(dr["capacidadT2"].ToString()),
                        CapacidadT3 = Int32.Parse(dr["capacidadT3"].ToString()),
                        FechaCreacion = dr["fechaCreacion"].ToString() != "" ? DateTime.Parse(dr["fechaCreacion"].ToString()) : (DateTime?)null,
                        FechaModificacion = dr["fechaModificacion"].ToString() != "" ? DateTime.Parse(dr["fechaModificacion"].ToString()) : (DateTime?)null,
                        VelocidadTrabajo = dr["velocidadTrabajo"].ToString() != "" ? decimal.Parse(dr["velocidadTrabajo"].ToString()) : (decimal?)null
                    };
                    _MaquinaProductoProgramas.Add(_MaquinaProductoPrograma);
                }
                return _MaquinaProductoProgramas;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}