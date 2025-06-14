using Dominio.SAP;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Datos.Ventas
{
    public partial class MetodosSAPFactura
    {
        private static ConexionSAP _conexionSAP = new ConexionSAP();

        public static List<OINV> ObtenerFacturasParaMes(int ano, int mes)
        {
            List<OINV> facturas = new List<OINV>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[CardCode], T0.[U_ORN_NCON], T0.[TaxDate], T0.[U_ORN_RUTAS_VENTAS] FROM OINV T0 WHERE T0.[DocDate] BETWEEN '{mes.ToString().PadLeft(2, '0') + "/01/" + ano}' AND '{mes.ToString().PadLeft(2, '0') + "/" + DateTime.DaysInMonth(ano, mes) + "/" + ano}'";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    facturas.Add(new OINV
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
                        CardCode = reader["CardCode"].ToString(),
                        U_ORN_NCON = reader["U_ORN_NCON"].ToString(),
                        TaxDate = DateTime.Parse(reader["TaxDate"].ToString()),
                        U_ORN_RUTAS_VENTAS = reader["U_ORN_RUTAS_VENTAS"].ToString()
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return facturas;
        }

        public static List<INV1> ObtenerDetallesDeFacturasParaDocEntrys(List<int> docEntrys)
        {
            List<INV1> detalles = new List<INV1>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[ItemCode], T0.[Quantity] FROM INV1 T0";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    detalles.Add(new INV1
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
                        ItemCode = reader["ItemCode"].ToString(),
                        Quantity = decimal.Parse(reader["Quantity"].ToString())
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return detalles;
        }

        public static List<ORIN> ObtenerNotasDeCreditoParaMes(int ano, int  mes)
        {
            List<ORIN> notasDeCredito = new List<ORIN>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[CardCode], T0.[U_ORN_NCON], T0.[TaxDate], T0.[U_ORN_RUTAS_VENTAS] FROM ORIN T0 WHERE T0.[DocDate] BETWEEN '{mes.ToString().PadLeft(2, '0') + "/01/" + ano}' AND '{mes.ToString().PadLeft(2, '0') + "/" + DateTime.DaysInMonth(ano, mes) + "/" + ano}'";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    notasDeCredito.Add(new ORIN
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
                        CardCode = reader["CardCode"].ToString(),
                        U_ORN_NCON = reader["U_ORN_NCON"].ToString(),
                        TaxDate = DateTime.Parse(reader["TaxDate"].ToString()),
                        U_ORN_RUTAS_VENTAS = reader["U_ORN_RUTAS_VENTAS"].ToString()
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return notasDeCredito;
        }

        public static List<RIN1> ObtenerDetallesDeNotasDeCreditoParaDocEntrys(List<int> docsEntry)
        {
            List<RIN1> detalles = new List<RIN1>();

            _conexionSAP.Comando = $"SELECT T0.[DocEntry], T0.[ItemCode], T0.[Quantity] FROM RIN1 T0";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    detalles.Add(new RIN1
                    {
                        DocEntry = int.Parse(reader["DocEntry"].ToString()),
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
