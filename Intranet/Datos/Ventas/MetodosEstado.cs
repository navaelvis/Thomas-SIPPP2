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
    /// Descripción breve de MetodosEstado
    /// </summary>
    public partial class MetodosEstado
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        #region Métodos públicos
        public static List<venEstado> ObtenerTodos()
        {
            List<venEstado> _estados = new List<venEstado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.testa", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venEstado _estado = new venEstado
                    {
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        NombEsta = dr["nombEsta"].ToString()
                    };
                    _estados.Add(_estado);
                }

                return _estados;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venEstado> ObtenerTodos(Conexion pConexion)
        {
            List<venEstado> _estados = new List<venEstado>();
            MySqlDataAdapter da = new MySqlDataAdapter("select * from ventoradm001.testa", pConexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venEstado _estado = new venEstado
                    {
                        CodiEsta = dr["codiEsta"].ToString().Trim(),
                        NombEsta = dr["nombEsta"].ToString()
                    };
                    _estados.Add(_estado);
                }

                return _estados;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}