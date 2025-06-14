using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Transversal.Enums;

namespace Datos.Ventas
{
    public partial class MetodosCotizacionDetalle
    {
        private static Conexion _conexion = new Conexion(TipoBaseDatos.MySql);

        public static List<venCotizacionDetalle> ObtenerCotizacionesDetallesParaMes(int ano, int mes)
        {
            List<venCotizacionDetalle> cotizacionDetalles = new List<venCotizacionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select numepedi, codiprod, codiclie, fecha, cajas from ventoradm001.tcotizab where year(fecha) = " + ano + " and month(fecha) = " + mes, _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCotizacionDetalle detalle = new venCotizacionDetalle
                    {
                        NumePedi = int.Parse(dr["NumePedi"].ToString()),
                        CodiProd = dr["CodiProd"].ToString(),
                        CodiClie = dr["CodiClie"].ToString(),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Cajas = int.Parse(dr["Cajas"].ToString()),
                    };
                    cotizacionDetalles.Add(detalle);
                }
                return cotizacionDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<venCotizacionDetalle> ObtenerCotizacionesDetallesParaMesRuta(int ano, int mes, string ruta)
        {
            List<venCotizacionDetalle> cotizacionDetalles = new List<venCotizacionDetalle>();
            MySqlDataAdapter da = new MySqlDataAdapter("select numepedi, codiprod, codiclie, fecha, cajas from ventoradm001.tcotizab where year(fecha) = " + ano + " and month(fecha) = " + mes + " and codiruta = '" + ruta + "'", _conexion.ConexionVentor);
            try
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    venCotizacionDetalle detalle = new venCotizacionDetalle
                    {
                        NumePedi = int.Parse(dr["NumePedi"].ToString()),
                        CodiProd = dr["CodiProd"].ToString(),
                        CodiClie = dr["CodiClie"].ToString(),
                        Fecha = DateTime.Parse(dr["Fecha"].ToString()),
                        Cajas = int.Parse(dr["Cajas"].ToString()),
                    };
                    cotizacionDetalles.Add(detalle);
                }
                return cotizacionDetalles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
