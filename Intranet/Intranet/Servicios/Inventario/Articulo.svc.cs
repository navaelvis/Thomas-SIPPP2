using Datos;
using Datos.Inventario;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.Enums;

namespace Servicios.Inventario
{
    [ServiceContract]
    public partial class Articulo
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public List<string> ObtenerArticulosCoincidentes(string pCriterio)
        {
            return MetodosArticulo.BuscarPorCoincidencia(pCriterio, conZupla)
                .Select(art => art.CodigoArticulo).ToList();
        }
    }
}
