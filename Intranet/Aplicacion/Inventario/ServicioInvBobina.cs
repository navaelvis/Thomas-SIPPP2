using Datos;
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
    /// Descripción breve de ServicioInvMovimientoBobina
    /// </summary>
    public partial class ServicioInvBobina
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static List<DTOBobinaExistencia> ObtenerExistencias(DateTime pFecha)
        {
            List<DTOBobinaExistencia> _existencias = new List<DTOBobinaExistencia>();
            List<invMovimientoBobina> _movimientos = MetodosMovimientoBobina.BuscarAprobados(conZupla).Where(mov => mov.Fecha <= pFecha).ToList();
            List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
            List<invAlmacen> _almacen = MetodosAlmacen.ObtenerTodos(conZupla);

            List<invMovimientoBobina> _movimientosDeEntrada = _movimientos.Where(mov => mov.IdTipoMovimiento == 15 && mov.Cantidad > 0)
                //List<invMovimientoBobina> _movimientosDeEntrada = _movimientos.Where(mov => mov.IdTipoMovimiento == 15 && mov.IdProducto == 27)
                //    .Where(mov => mov.Fecha == new DateTime(2016,7,20))
                .OrderBy(mov => mov.IdProducto).ThenBy(mov => mov.IdAlmacen).ToList();
            List<invMovimientoBobina> _movimientosDeSalida = _movimientos.Where(mov => (mov.IdTipoMovimiento == 16 || mov.IdTipoMovimiento == 17))
                //List<invMovimientoBobina> _movimientosDeSalida = _movimientos.Where(mov => (mov.IdTipoMovimiento == 16 || mov.IdTipoMovimiento == 17) && mov.IdProducto == 27)
                .OrderBy(mov => mov.Fecha).ThenBy(mov => mov.IdProducto).ThenBy(mov => mov.IdAlmacen).ToList();
            var x1 = _movimientosDeSalida.OrderBy(mov => mov.Fecha).Select(mov => mov.Fecha).ToList();
            for (int i = 0; i < _movimientosDeSalida.OrderBy(mov => mov.Fecha).ToList().Count; i++)
            {
                if (_movimientosDeSalida[i].CodigoDeBobina == "2018110221373256")
                {

                }
                if (_movimientosDeSalida[i].Fecha == new DateTime(2018, 11, 2))
                {

                }

                if (_movimientosDeEntrada.Any(mov => mov.CodigoDeBobina == _movimientosDeSalida[i].CodigoDeBobina))
                    _movimientosDeEntrada.Remove(_movimientosDeEntrada.Find(mov => mov.CodigoDeBobina == _movimientosDeSalida[i].CodigoDeBobina));
            }

            foreach (invMovimientoBobina _movimientoDeEntrada in _movimientosDeEntrada)
            {
                _existencias.Add(new DTOBobinaExistencia
                {
                    IdProducto = _movimientoDeEntrada.IdProducto,
                    CodigoDeProducto = _productos.Where(pro => pro.Id == _movimientoDeEntrada.IdProducto).First().CodigoProducto,
                    IdAlmacen = _movimientoDeEntrada.IdAlmacen,
                    CodigoDeAlmacen = _almacen.Where(alm => alm.Id == _movimientoDeEntrada.IdAlmacen).First().CodigoAlmacen,
                    FechaDeBobina = _movimientoDeEntrada.Fecha,
                    NumeroDeBobina = MetodosProduccionBobinasDetalle.BuscarPorCodigoDeBobina(_movimientoDeEntrada.CodigoDeBobina, conZupla).NumeroBobina,
                    Cantidad = 1,
                    Existencia = _movimientoDeEntrada.Cantidad
                });
            }

            return _existencias;
        }
    }
}