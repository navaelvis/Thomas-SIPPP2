using Dominio.SAP;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Datos.SAP
{
    public partial class MetodosSAPCotizacion
    {
        private static ConexionSAP _conexionSAP = new ConexionSAP();

        public static List<OQUT> ObtenerCotizacionesParaMes(int ano, int mes)
        {
            List<OQUT> cotizaciones = new List<OQUT>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[CardCode], T0.[DocDate] FROM OQUT T0 WHERE T0.[DocDate] BETWEEN '{mes.ToString().PadLeft(2, '0') + "/01/" + ano}' AND '{mes.ToString().PadLeft(2, '0') + "/" + DateTime.DaysInMonth(ano, mes) + "/" + ano}'";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    cotizaciones.Add(new OQUT
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
                        CardCode = reader["CardCode"].ToString(),
                        DocDate = DateTime.Parse(reader["DocDate"].ToString())
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return cotizaciones;
        }

        public static List<QUT1> ObtenerDetallesCotizacionesParaDocEntrys(List<int> docEntrys)
        {
            List<QUT1> detalles = new List<QUT1>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[DocDate], T0.[ItemCode], T0.[Quantity] FROM QUT1 T0 WHERE T0.[DocEntry] in ({string.Join(", ", docEntrys)})";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    detalles.Add(new QUT1
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
                        DocDate = DateTime.Parse(reader["DocDate"].ToString()),
                        ItemCode = reader["ItemCode"].ToString(),
                        Quantity = decimal.Parse(reader["Quantity"].ToString())
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return detalles;
        }
    }
}
