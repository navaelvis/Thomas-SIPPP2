using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Transversal.App_GlobalResources;
using Transversal.Enums;

namespace Datos.Ventas
{
    /// <summary>
    /// Descripción breve de MetodosGrupoCliente
    /// </summary>
    public partial class MetodosGrupoCliente
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venGrupoCliente> ObtenerTodos()
        {
            List<venGrupoCliente> _grupos = new List<venGrupoCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tclib", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venGrupoCliente _cliente = new venGrupoCliente
                    {
                        CodiGcli = dr["codiGcli"].ToString(),
                        GrupClie = dr["grupClie"].ToString()
                    };
                    _grupos.Add(_cliente);
                }

                return _grupos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venGrupoCliente> ObtenerTodos(Conexion pConexion)
        {
            List<venGrupoCliente> _grupos = new List<venGrupoCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tclib", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venGrupoCliente _cliente = new venGrupoCliente
                    {
                        CodiGcli = dr["codiGcli"].ToString(),
                        GrupClie = dr["grupClie"].ToString()
                    };
                    _grupos.Add(_cliente);
                }

                return _grupos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}