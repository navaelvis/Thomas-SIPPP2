using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public partial class ConexionSAP
    {
        public ConexionSAP()
        {
            _comando.Connection = _conexion;
        }

        private SqlConnection _conexion = new SqlConnection("Server=sapb1.zupla.com.ve;Database=SBO_ZUPLA_PRODUCTIVA;User Id=sbo_readonly;Password=B1Admin;");

        private SqlCommand _comando = new SqlCommand();
        public string Comando
        {
            get { return _comando.CommandText; }
            set { _comando.CommandText = value; }
        }

        public SqlDataReader ObtenerReader()
        {
            if (_conexion.State != ConnectionState.Open)
                _conexion.Open();

            return _comando.ExecuteReader();
        }

        public void CerrarConexion()
        {
            if (_conexion.State != ConnectionState.Closed)
                _conexion.Close();
        }
    }
}
