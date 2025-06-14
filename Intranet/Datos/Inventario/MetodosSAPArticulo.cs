using Dominio.SAP;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Inventario
{
    public partial class MetodosSAPArticulo
    {
        private static ConexionSAP _conexionSAP = new ConexionSAP();

        public static List<OITM> ObtenerArticulos()
        {
            List<OITM> articulos = new List<OITM>();

            _conexionSAP.Comando = $"SELECT T0.[ItemCode], T0.[ItemName], T0.[UgpEntry], T0.[SellItem] FROM OITM T0";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    articulos.Add(new OITM
                    {
                        ItemCode = reader["ItemCode"].ToString(),
                        ItemName = reader["ItemName"].ToString(),
                        UgpEntry = int.Parse(reader["UgpEntry"].ToString()),
                        SellItem = reader["SellItem"].ToString()
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return articulos;
        }

        public static List<OUGP> ObtenerGruposDeUnidadDeMedida()
        {
            List<OUGP> ugps = new List<OUGP>();

            _conexionSAP.Comando = $"SELECT T0.[UgpEntry], T0.[UgpCode], T0.[UgpName] FROM OUGP T0";

            SqlDataReader reader = _conexionSAP.ObtenerReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    ugps.Add(new OUGP
                    {
                        UgpEntry = int.Parse(reader["UgpEntry"].ToString()),
                        UgpCode = reader["UgpCode"].ToString(),
                        UgpName = reader["UgpName"].ToString()
                    });
                }
            }
            reader.Close();

            _conexionSAP.CerrarConexion();

            return ugps;
        }
    }
}
