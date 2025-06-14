using Datos;
using Datos.Inventario;
using Dominio.Inventario;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Inventario;
using Transversal.DTOs.Operaciones;
using Transversal.Enums;

namespace Servicios.Inventario
{
    [ServiceContract]
    public partial class Almacen
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public List<DTOUbicacion> ObtenerUbicaciones()
        {
            List<DTOUbicacion> _ubicaciones = new List<DTOUbicacion>();

            List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen.HasValue && pas.IdAlmacen.Value == 13).ToList();
            List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            foreach (invPasillo _pasillo in _pasillos)
            {
                foreach (invNivel _nivel in _niveles)
                {
                    foreach (invPosicion _posicion in _posiciones)
                    {
                        _ubicaciones.Add(new DTOUbicacion
                        {
                            Ubicacion = _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion
                        });
                    }
                }
            }

            return _ubicaciones;
        }

        [OperationContract]
        public List<DTOPasillo> ObtenerPasillos(string almacen)
        {
            IEnumerable<DTOPasillo> pasillos =
                from pasillo in MetodosPasillo.ObtenerTodos(conZupla)
                where pasillo.CodigoDePasillo.StartsWith(almacen)
                select new DTOPasillo { CodigoDePasillo = pasillo.CodigoDePasillo };

            return pasillos.ToList();
        }
    }
}