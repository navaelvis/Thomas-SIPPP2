using Datos;
using Datos.Inventario;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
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
    }
}