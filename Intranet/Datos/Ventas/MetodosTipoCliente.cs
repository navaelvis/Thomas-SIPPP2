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
    /// Descripción breve de MetodosTipoCliente
    /// </summary>
    public partial class MetodosTipoCliente
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venTipoCliente> ObtenerTodos()
        {
            List<venTipoCliente> clientes = new List<venTipoCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tclia", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venTipoCliente cliente = new venTipoCliente
                    {
                        NombreTipoCliente = dr["descTipo"].ToString(),
                        TipoClie = dr["tipoClie"].ToString()
                    };
                    clientes.Add(cliente);
                }

                return clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venTipoCliente> ObtenerTodos(Conexion pConexion)
        {
            List<venTipoCliente> _clientes = new List<venTipoCliente>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.tclia", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venTipoCliente _cliente = new venTipoCliente
                    {
                        NombreTipoCliente = dr["descTipo"].ToString(),
                        TipoClie = dr["tipoClie"].ToString()
                    };
                    _clientes.Add(_cliente);
                }

                return _clientes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}