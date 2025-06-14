using Datos;
using Datos.Compras;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.Compras;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

namespace Aplicacion.Inventario
{
    /// <summary>
    /// Descripción breve de ServicioInvArticulo
    /// </summary>
    public partial class ServicioInvArticulo
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        private static Conexion conSysman = new Conexion(TipoBaseDatos.Access);

        public static List<invArticulo> ObtenerArticulosBolsasCartones()
        {
            List<invProductoCartonBolsa> productosCartonBolsas = MetodosProductoCartonBolsa.ObtenerTodos();
            HashSet<int> ids = new HashSet<int>();
            productosCartonBolsas.ForEach(p =>
            {
                ids.Add(p.IdBolsa);
                ids.Add(p.IdCarton);
            });

            return MetodosArticulo.ObtenerTodos().Where(a => ids.Contains(a.Id)).ToList();
        }

        public static void ProcesarListaDeMaterialesSysman()
        {

        }

        public static decimal ObtenerExistenciaDeArticuloParaAlmacen(int pIdArticulo, int pIdAlmacen)
        {
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobadosParaArticulo(pIdArticulo, pIdAlmacen, conZupla);
            List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);

            return _movimientos.Sum(mov => mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1));
        }

        public static List<DTOArticuloExistencia> ObtenerExistenciasEnAlmacen(int pIdAlmacen)
        {
            List<DTOArticuloExistencia> _existencias = new List<DTOArticuloExistencia>();
            List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarAprobadosParaAlmacen(pIdAlmacen, conZupla);
            List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);

            foreach (invArticulo _articulo in _articulos)
            {
                _existencias.Add(new DTOArticuloExistencia
                {
                    IdArticulo = _articulo.Id,
                    CodigoArticulo = _articulo.CodigoArticulo,
                    Descripcion = _articulo.Descripcion,
                    Existencia = _movimientos.Where(mov => mov.IdArticulo == _articulo.Id)
                                             .Sum(mov => mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1))
                });
            }

            return _existencias;
        }

        public static List<invArticulo> BuscarArticulosPorCoincidencia(string criterio)
        {
            List<invArticulo> _articulos = new List<invArticulo>();

            foreach (invArticulo _articulo in MetodosArticulo.ObtenerTodos(conZupla))
            {
                if (_articulo.CodigoArticulo.ToLower().Contains(criterio) || _articulo.Descripcion.ToLower().Contains(criterio))
                    _articulos.Add(_articulo);
            }

            return _articulos;
        }
        
        public static List<DTOArticuloParaOrdenDeCompra> ObtenerTodosParaOrdenDeCompra()
        {
            List<DTOArticuloParaOrdenDeCompra> articulos = new List<DTOArticuloParaOrdenDeCompra>();
            List<comTipoProveedor> tiposDeProveedor = MetodosTipoProveedor.ObtenerTodos();

            foreach (invArticulo articulo in MetodosArticulo.ObtenerTodos())
            {
                if (!articulo.IdTipoProveedor.HasValue)
                    continue;

                articulos.Add(new DTOArticuloParaOrdenDeCompra
                {
                    IdArticulo = articulo.Id,
                    CodigoDeArticulo = articulo.CodigoArticulo,
                    Descripcion = articulo.Descripcion,
                    Excento = articulo.Excento,
                    Precio = articulo.PrecioReferencia.HasValue ? articulo.PrecioReferencia.Value : 0,
                    MultiplicadorDePrecio = articulo.MultiplicadorDePrecio,
                    IdGrupoDeProveedor = tiposDeProveedor.First(tip => tip.Id == articulo.IdTipoProveedor).IdGrupoProveedor.Value
                });
            }

            return articulos;
        }
    }
}