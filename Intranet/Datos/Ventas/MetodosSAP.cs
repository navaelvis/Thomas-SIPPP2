using Dominio.SAP;
using System.Collections.Generic;

namespace Datos.Ventas
{
    public class MetodosSAP
    {
        public static List<object> Cotizaciones()
        {
            List<OQUT> cotizaciones = new List<OQUT>();

            List<object> datos = new List<object>();

            System.Data.SqlClient.SqlConnection sqlConnection = new System.Data.SqlClient.SqlConnection();
            sqlConnection.ConnectionString = "Server=172.16.5.187;Database=ZUPLA_PRODUCTIVA;User Id=sa;Password=B1Admin;";
            sqlConnection.Open();

            try
            {
                System.Data.SqlClient.SqlCommand cmdSAP = new System.Data.SqlClient.SqlCommand();
                cmdSAP.Connection = sqlConnection;
                cmdSAP.CommandText = "SELECT T0.[CardCode], T1.[ItemCode], T1.[Quantity] FROM OQUT T0  INNER JOIN QUT1 T1 ON T0.[DocEntry] = T1.[DocEntry]";

                System.Data.SqlClient.SqlDataAdapter daCot = new System.Data.SqlClient.SqlDataAdapter(cmdSAP);

                System.Data.DataTable dtCot = new System.Data.DataTable();
                daCot.Fill(dtCot);

                foreach (var row in dtCot.Rows)
                {
                    cotizaciones.Add(new OQUT
                    {
                        
                    });
                    
                    datos.Add(row.ToString());
                }
            }
            finally
            {
                sqlConnection.Close();
            }

            return datos;
        }
    }
}
