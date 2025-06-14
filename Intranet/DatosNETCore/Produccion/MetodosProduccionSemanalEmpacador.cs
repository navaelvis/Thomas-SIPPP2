using Dominio.Produccion;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;

namespace DatosNETCore.Produccion
{
    public partial class MetodosProduccionSemanalEmpacador
    {
        #region Métodos públicos
        public static bool Insertar(proProduccionSemanalEmpacador pProduccionSemanalEmpacador, Conexion pConexion)
        {
            MySqlCommand comAgregar = new MySqlCommand("insert into proProduccionSemanalEmpacador (idProduccionSemanal, idEmpacador, cajasProgramadas, fechaCreacion) " +
                                                       "values (" + pProduccionSemanalEmpacador.IdProduccionSemanal + ", " +
                                                                "" + pProduccionSemanalEmpacador.IdEmpacador + ", " +
                                                                "" + pProduccionSemanalEmpacador.CajasProgramadas.ToString().Replace(',', '.') + ", " +
                                                                "" + (pProduccionSemanalEmpacador.FechaCreacion.HasValue ? "'" + pProduccionSemanalEmpacador.FechaCreacion.Value.ToString("yyyy-MM-dd") + "'" : "null") + ")", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorInsertandoRegistro, pProduccionSemanalEmpacador.IdProduccionSemanal + ":" + pProduccionSemanalEmpacador.IdEmpacador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Actualizar(proProduccionSemanalEmpacador pProduccionSemanalEmpacador, Conexion pConexion)
        {
            MySqlCommand comActualizar = new MySqlCommand("update proProduccionSemanalEmpacador " +
                                                       "set cajasProgramadas = " + pProduccionSemanalEmpacador.CajasProgramadas.ToString().Replace(',', '.') + " " +
                                                       "where idProduccionSemanal = " + pProduccionSemanalEmpacador.IdProduccionSemanal + " and " +
                                                             "idEmpacador = " + pProduccionSemanalEmpacador.IdEmpacador + "", pConexion.ConexionZupla);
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
                throw new Exception(string.Format(Recursos.ErrorActualizandoRegistro, pProduccionSemanalEmpacador.IdProduccionSemanal + ":" + pProduccionSemanalEmpacador.IdEmpacador, ex.Message));
            }
            finally
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Closed)
                    pConexion.ConexionZupla.Close();
            }
            return false;
        }

        public static bool Borrar(int pIdProduccionSemanal, int pIdEmpacador, Conexion pConexion)
        {
            MySqlCommand comBorrar = new MySqlCommand("delete from proProduccionSemanalEmpacador " +
                                                       "where idProduccionSemanal = " + pIdProduccionSemanal + " and " +
                                                             "idEmpacador = " + pIdEmpacador + "", pConexion.ConexionZupla);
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

        public static proProduccionSemanalEmpacador Buscar(int pId, Conexion pConexion)
        {
            MySqlCommand comBuscar = new MySqlCommand("select idProduccionSemanal, idEmpacador, cajasProgramadas from proProduccionSemanalEmpacador " +
                                                       "where id = " + pId, pConexion.ConexionZupla);
            try
            {
                if (pConexion.ConexionZupla.State != ConnectionState.Open)
                    pConexion.ConexionZupla.Open();
                MySqlDataReader dr = comBuscar.ExecuteReader();
                while (dr.Read())
                {
                    proProduccionSemanalEmpacador _ProduccionSemanalEmpacador = new proProduccionSemanalEmpacador
                    {
                        IdProduccionSemanal = Int32.Parse(dr[0].ToString()),
                        IdEmpacador = Int32.Parse(dr[1].ToString()),
                        CajasProgramadas = decimal.Parse(dr[2].ToString())
                    };
                    dr.Close();
                    pConexion.ConexionZupla.Close();
                    return _ProduccionSemanalEmpacador;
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

        public static List<proProduccionSemanalEmpacador> BuscarPorIdsProduccionSemanal(List<int> pIdsProduccionSemanal, Conexion pConexion)
        {
            if (pIdsProduccionSemanal.Count == 0)
                return new List<proProduccionSemanalEmpacador>();

            string _ids = "";
            foreach (int _id in pIdsProduccionSemanal)
            {
                if (_ids == "")
                    _ids += "(" + _id.ToString();
                else
                    _ids += ", " + _id.ToString();
            }
            _ids += ")";

            List<proProduccionSemanalEmpacador> _ProduccionSemanalEmpacadors = new List<proProduccionSemanalEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccionSemanal, idEmpacador, cajasProgramadas from proProduccionSemanalEmpacador " +
                                                       "where idProduccionSemanal in " + _ids, pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionSemanalEmpacador _ProduccionSemanalEmpacador = new proProduccionSemanalEmpacador
                    {
                        IdProduccionSemanal = Int32.Parse(dr[0].ToString()),
                        IdEmpacador = Int32.Parse(dr[1].ToString()),
                        CajasProgramadas = decimal.Parse(dr[2].ToString())
                    };
                    _ProduccionSemanalEmpacadors.Add(_ProduccionSemanalEmpacador);
                }
                return _ProduccionSemanalEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<proProduccionSemanalEmpacador> ObtenerTodos(Conexion pConexion)
        {
            List<proProduccionSemanalEmpacador> _ProduccionSemanalEmpacadors = new List<proProduccionSemanalEmpacador>();
            MySqlDataAdapter da = new MySqlDataAdapter("select idProduccionSemanal, idEmpacador, cajasProgramadas from proProduccionSemanalEmpacador", pConexion.ConexionZupla);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    proProduccionSemanalEmpacador _ProduccionSemanalEmpacador = new proProduccionSemanalEmpacador
                    {
                        IdProduccionSemanal = Int32.Parse(dr[0].ToString()),
                        IdEmpacador = Int32.Parse(dr[1].ToString()),
                        CajasProgramadas = decimal.Parse(dr[2].ToString())
                    };
                    _ProduccionSemanalEmpacadors.Add(_ProduccionSemanalEmpacador);
                }
                return _ProduccionSemanalEmpacadors;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}