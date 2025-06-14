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
    public partial class MetodosMaquinaProducto
    {
        private static Conexion pConexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static bool Insertar(proMaquinaProducto pMaquinaProducto, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proMaquinaProducto (idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, velocidadTrabajo, fechaCreacion) " +
                                                       "values (" + pMaquinaProducto.IdMaquina + ", " +
                                                                "" + pMaquinaProducto.IdProducto + ", " +
                                                                "" + pMaquinaProducto.CapacidadT1 + ", " +
                                                                "" + pMaquinaProducto.CapacidadT2 + ", " +
                                                                "" + pMaquinaProducto.CapacidadT3 + ", " +
                                                                "" + (pMaquinaProducto.VelocidadTrabajo.HasValue ? pMaquinaProducto.VelocidadTrabajo.ToString().Replace(',', '.') : "null") + ", " +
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pMaquinaProducto.IdMaquina + "-" + pMaquinaProducto.IdProducto, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proMaquinaProducto pMaquinaProducto, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proMaquinaProducto " +
                                                       "set capacidadT1 = " + pMaquinaProducto.CapacidadT1 + ", " +
                                                           "capacidadT2 = " + pMaquinaProducto.CapacidadT2 + ", " +
                                                           "capacidadT3 = " + pMaquinaProducto.CapacidadT3 + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "velocidadTrabajo = " + (pMaquinaProducto.VelocidadTrabajo.HasValue ? pMaquinaProducto.VelocidadTrabajo.Value.ToString().Replace(',', '.') : "null") + " " +
                                                       "where idMaquina = " + pMaquinaProducto.IdMaquina + " and " +
                                                             "idProducto = " + pMaquinaProducto.IdProducto + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pMaquinaProducto.IdMaquina + "-" + pMaquinaProducto.IdProducto, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proMaquinaProducto " +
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

        public static bool BorrarPorMaquinaProducto(int pIdMaquina, int pIdProducto, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proMaquinaProducto " +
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

        public static proMaquinaProducto Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProducto " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProducto _MaquinaProducto = new proMaquinaProducto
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
                    return _MaquinaProducto;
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

        public static List<proMaquinaProducto> BuscarPorIdsMaquina(List<int> pIdsMaquina)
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

            List<proMaquinaProducto> _maquinasProductos = new List<proMaquinaProducto>();
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProducto " +
                                                       "where idMaquina in " + _ids, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProducto _MaquinaProducto = new proMaquinaProducto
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
                    _maquinasProductos.Add(_MaquinaProducto);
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

        public static List<proMaquinaProducto> BuscarPorIdsMaquina(List<int> pIdsMaquina, Conexion pConexion)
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

            List<proMaquinaProducto> _maquinasProductos = new List<proMaquinaProducto>();
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProducto " +
                                                       "where idMaquina in " + _ids, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProducto _MaquinaProducto = new proMaquinaProducto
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
                    _maquinasProductos.Add(_MaquinaProducto);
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

        public static List<proMaquinaProducto> BuscarPorIdProducto(int pIdProducto, Conexion pConexion)
        {
            List<proMaquinaProducto> _maquinasProductos = new List<proMaquinaProducto>();
            MySqlCommand comBuscar = new MySqlCommand("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProducto " +
                                                       "where idProducto = " + pIdProducto, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proMaquinaProducto _MaquinaProducto = new proMaquinaProducto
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
                    _maquinasProductos.Add(_MaquinaProducto);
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

        public static List<proMaquinaProducto> ObtenerTodos(Conexion pConexion)
        {
            List<proMaquinaProducto> _MaquinaProductos = new List<proMaquinaProducto>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idMaquina, idProducto, capacidadT1, capacidadT2, capacidadT3, fechaCreacion, fechaModificacion, velocidadTrabajo from proMaquinaProducto", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach(DataRow dr in dt.Rows)
                {
                    proMaquinaProducto _MaquinaProducto = new proMaquinaProducto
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
                    _MaquinaProductos.Add(_MaquinaProducto);
                }
                return _MaquinaProductos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}