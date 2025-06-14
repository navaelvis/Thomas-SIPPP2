using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    /// <summary>
    /// Descripción breve de MetodosPesoPromedio
    /// </summary>
    public partial class MetodosPesoPromedio
    {
        #region Métodos públicos
        public static bool Insertar(proPesoPromedio pPesoPromedio, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proPesoPromedio (idProduccion, pesaje, peso, fechaCreacion) " +
                                                       "values (" + pPesoPromedio.IdProduccion + ", " +
                                                                "" + pPesoPromedio.Pesaje + ", " +
                                                                "" + pPesoPromedio.Peso.ToString().Replace(',', '.') + ", " +
                                                                "'" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "'" + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pPesoPromedio.IdProduccion + "-" + pPesoPromedio.Pesaje, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proPesoPromedio pPesoPromedio, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proPesoPromedio " +
                                                       "set peso = " + pPesoPromedio.Peso.ToString().Replace(',', '.') + ", " +
                                                           "fechaModificacion = '" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "', " +
                                                           "funparm = " + (pPesoPromedio.Funparm.HasValue ? (pPesoPromedio.Funparm.Value == true ? "1" : "0") : "null") + ", " +
                                                       "where idProduccion = " + pPesoPromedio.IdProduccion + " and " +
                                                             "pesaje = " + pPesoPromedio.Pesaje + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pPesoPromedio.IdProduccion + "-" + pPesoPromedio.Pesaje, ex.Message));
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
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromedio " +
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

        public static bool BorrarPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proPesoPromedio " +
                                                       "where idProduccion = " + pIdProduccion, pConexion.ConexionZupla);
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
        
        public static proPesoPromedio Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idProduccion, pesaje, peso, funparm from proPesoPromedio " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromedio _PesoPromedio = new proPesoPromedio
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        Pesaje = Int32.Parse(dr[1].ToString()),
                        Peso = decimal.Parse(dr[2].ToString()),
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _PesoPromedio;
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

        public static List<proPesoPromedio> BuscarPorProduccion(int pIdProduccion, Conexion pConexion)
        {
            List<proPesoPromedio> _pesoPromedio = new List<proPesoPromedio>();
            MySqlCommand comBuscar = new MySqlCommand("select idProduccion, pesaje, peso, funparm from proPesoPromedio " +
                                                       "where idProduccion = " + pIdProduccion, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proPesoPromedio _PesoPromedio = new proPesoPromedio
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        Pesaje = Int32.Parse(dr[1].ToString()),
                        Peso = decimal.Parse(dr[2].ToString()),
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _pesoPromedio.Add(_PesoPromedio);
                }
                if (!dr.IsClosed)
                    dr.Close();
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                return _pesoPromedio;
            }
            catch (Exception ex)
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
                throw new Exception(ex.Message);
            }
        }

        public static List<proPesoPromedio> ObtenerTodos(Conexion pConexion)
        {
            List<proPesoPromedio> _PesoPromedios = new List<proPesoPromedio>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccion, pesaje, peso, funparm from proPesoPromedio", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proPesoPromedio _PesoPromedio = new proPesoPromedio
                    {
                        IdProduccion = Int32.Parse(dr[0].ToString()),
                        Pesaje = Int32.Parse(dr[1].ToString()),
                        Peso = decimal.Parse(dr[2].ToString()),
                        Funparm = dr["funparm"].ToString() == "1" ? true : false
                    };
                    _PesoPromedios.Add(_PesoPromedio);
                }
                return _PesoPromedios;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }

}