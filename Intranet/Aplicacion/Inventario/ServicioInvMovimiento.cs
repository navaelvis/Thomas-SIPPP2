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
    /// Descripción breve de ServicioInvMovimiento
    /// </summary>
    public partial class ServicioInvMovimiento
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static void GenerarMovimientoAprobadoDeEntradaPorCompra(int pIdAlmacen, int pIdArticulo, comRecepcion pRecepcion, double pCostoUnitario, string pObservacion, bool pEnTransaccion)
        {
            invMovimiento _movimiento = new invMovimiento
            {
                IdTipoMovimiento = 6,
                IdAlmacen = pIdAlmacen,
                IdArticulo = pIdArticulo,
                Cantidad = pRecepcion.Cantidad,
                Aprobado = true,
                Fecha = pRecepcion.Fecha,
                Observacion = pObservacion,
                CostoUnitario = pCostoUnitario,
                IdLote = MetodosLote.BuscarPorNumero(pRecepcion.NumeroDeLote, conZupla).Id,
                UsuarioQueAprueba = pRecepcion.Usuario,
                Usuario = pRecepcion.Usuario
            };
            MetodosMovimiento.Insertar(_movimiento, conZupla, pEnTransaccion);
        }

        public static void GenerarMovimientoAprobadoDeTransferencia(int pIdAlmacenOrigen, int pIdAlmacenDestino, int pIdArticulo,
            decimal pCantidad, DateTime pFecha, string pObservacion, string pUsuario, bool pEnTransaccion)
        {
            invMovimiento _movimientoSalida = new invMovimiento
            {
                IdTipoMovimiento = 5,
                IdAlmacen = pIdAlmacenOrigen,
                IdArticulo = pIdArticulo,
                Cantidad = pCantidad,
                Aprobado = true,
                Fecha = pFecha,
                Observacion = pObservacion,
                UsuarioQueAprueba = pUsuario,
                Usuario = pUsuario
            };
            MetodosMovimiento.Insertar(_movimientoSalida, conZupla, pEnTransaccion);

            invMovimiento _movimientoEntrada = new invMovimiento
            {
                IdTipoMovimiento = 4,
                IdAlmacen = pIdAlmacenDestino,
                IdArticulo = pIdArticulo,
                Cantidad = pCantidad,
                Aprobado = true,
                Fecha = pFecha,
                Observacion = pObservacion,
                UsuarioQueAprueba = pUsuario,
                Usuario = pUsuario
            };
            MetodosMovimiento.Insertar(_movimientoEntrada, conZupla, pEnTransaccion);
        }
        
        public static void GenerarRequisicionCartonesBolsas(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicion == null)
            {
                _requisicion = new invRequisicion
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicion = _codigoRequisicion,
                    RequisicionDevolucion = true,
                    IdPlanta = pIdPlanta,
                    Usuario = pUsuario
                };
                MetodosRequisicion.Insertar(_requisicion, conZupla, pEnTransaccion);
            }
            
            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                //// procesa el carton
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    //// verifica si existe el lote indicado en el carton, de lo contrario, lo crea
                    if (_productoCartonBolsa.IdCarton > 0 && !ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteCajas))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _productoCartonBolsa.LoteCajas,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoRequisicionCarton = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionCarton = new invMovimiento
                    {
                        IdArticulo = _productoCartonBolsa.IdCarton,
                        IdAlmacen = pIdAlmacen,
                        Ubicacion = _productoCartonBolsa.Ubicacion,
                        Cantidad = _productoCartonBolsa.Cajas,
                        Aprobado = true,
                        IdTipoMovimiento = 7,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        CodigoMovimiento = _codigoRequisicionCarton,
                        IdLote = _productoCartonBolsa.LoteCajas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteCajas, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoDeRequisicionCarton, conZupla, pEnTransaccion);
                    invRequisicionDetalle _detalle1 = new invRequisicionDetalle
                    {
                        IdRequisicion = MetodosRequisicion.BuscarRequisicionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionCarton.CodigoMovimiento, conZupla).Id
                    };
                    MetodosRequisicionDetalle.Insertar(_detalle1, conZupla, pEnTransaccion);
                }

                //// procesa la caja
                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {
                    //// verifica si existe el lote indicado en la bolsa, de lo contrario, lo crea
                    if (_productoCartonBolsa.IdBolsa > 0 && !ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteBolsas))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _productoCartonBolsa.LoteBolsas,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionBolsa = new invMovimiento
                    {
                        IdArticulo = _productoCartonBolsa.IdBolsa,
                        IdAlmacen = pIdAlmacen,
                        Ubicacion = _productoCartonBolsa.Ubicacion,
                        Cantidad = _productoCartonBolsa.Bolsas,
                        Aprobado = true,
                        IdTipoMovimiento = 7,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        CodigoMovimiento = _codigoRequisicionBolsa,
                        IdLote = _productoCartonBolsa.LoteBolsas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteBolsas, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoDeRequisicionBolsa, conZupla, pEnTransaccion);
                    invRequisicionDetalle _detalle2 = new invRequisicionDetalle
                    {
                        IdRequisicion = MetodosRequisicion.BuscarRequisicionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionBolsa.CodigoMovimiento, conZupla).Id
                    };
                    MetodosRequisicionDetalle.Insertar(_detalle2, conZupla, pEnTransaccion);
                }
            }
        }

        public static void ActualizarRequisicionCartonesBolsas(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
                MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
                new List<invRequisicionDetalle>();
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);

            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    invMovimiento _movimientoDeRequisicionCarton = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdCarton).First();
                    _movimientoDeRequisicionCarton.Cantidad = _productoCartonBolsa.Cajas;
                    _movimientoDeRequisicionCarton.IdLote = _productoCartonBolsa.LoteCajas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteCajas, conZupla).Id : (int?)null;
                    _movimientoDeRequisicionCarton.Usuario = pUsuario;
                    
                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionCarton, conZupla);
                }

                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {

                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionBolsa = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdBolsa).First();
                    _movimientoDeRequisicionBolsa.Cantidad = _productoCartonBolsa.Bolsas;
                    _movimientoDeRequisicionBolsa.IdLote = _productoCartonBolsa.LoteBolsas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteBolsas, conZupla).Id : (int?)null;
                    _movimientoDeRequisicionBolsa.Usuario = pUsuario;

                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionBolsa, conZupla);
                }
            }
        }

        public static void ActualizarRequisicionCartonesBolsasConLote(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
                MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
                new List<invRequisicionDetalle>();
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);
            List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);

            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    //invMovimiento _movimientoDeRequisicionCarton = _movimientos.FirstOrDefault(mov =>
                    //    ((mov.IdArticulo == _productoCartonBolsa.IdCarton && mov.Id == _productoCartonBolsa.idMovimientoCarton) ||
                    //     (mov.IdArticulo == _productoCartonBolsa.IdBolsa && mov.Id == _productoCartonBolsa.idMovimientoBolsa)) &&
                    //    mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteCajas).Single().Id
                    //    );
                    invMovimiento _movimientoDeRequisicionCarton = _movimientos.FirstOrDefault(mov =>
                        ((mov.IdArticulo == _productoCartonBolsa.IdCarton && mov.Id == _productoCartonBolsa.idMovimientoCarton)) &&
                        mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteCajas).Single().Id
                        );

                    if (_movimientoDeRequisicionCarton == null)
                        _movimientoDeRequisicionCarton = new invMovimiento();

                    _movimientoDeRequisicionCarton.Cantidad = _productoCartonBolsa.Cajas;
                    _movimientoDeRequisicionCarton.IdLote = _productoCartonBolsa.LoteCajas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteCajas, conZupla).Id : (int?)null;
                    _movimientoDeRequisicionCarton.Usuario = pUsuario;

                    if (_movimientoDeRequisicionCarton.Id <= 0)
                    {
                        invLote _lote = new invLote();
                        if (!ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteBolsas))
                        {
                            _lote = new invLote
                            {
                                NumeroLote = _productoCartonBolsa.LoteBolsas,
                                Usuario = pUsuario
                            };
                            MetodosLote.Insertar(_lote, conZupla);
                        }
                        _lote = MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteCajas, conZupla);
                        _movimientoDeRequisicionCarton.CodigoMovimiento = _codigoMovimiento;
                        _movimientoDeRequisicionCarton.IdTipoMovimiento = 7;
                        _movimientoDeRequisicionCarton.IdAlmacen = 5;
                        _movimientoDeRequisicionCarton.IdArticulo = _productoCartonBolsa.IdCarton;
                        _movimientoDeRequisicionCarton.IdLote = _lote.Id;
                        _movimientoDeRequisicionCarton.Fecha = _requisicion.Fecha;
                        _movimientoDeRequisicionCarton.Usuario = pUsuario;
                        _movimientoDeRequisicionCarton.UsuarioQueAprueba = pUsuario;
                        _movimientoDeRequisicionCarton.Aprobado = true;
                        MetodosMovimiento.Insertar(_movimientoDeRequisicionCarton, conZupla, false);

                        invRequisicionDetalle _detalle2 = new invRequisicionDetalle
                        {
                            IdRequisicion = _requisicion.Id,
                            IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionCarton.CodigoMovimiento, conZupla).Id
                        };
                        MetodosRequisicionDetalle.Insertar(_detalle2, conZupla, pEnTransaccion);
                    }
                    else
                        MetodosMovimiento.Actualizar(_movimientoDeRequisicionCarton, conZupla);
                }

                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {

                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    //invMovimiento _movimientoDeRequisicionBolsa = _movimientos.FirstOrDefault(mov =>
                    //    ((mov.IdArticulo == _productoCartonBolsa.IdCarton && mov.Id == _productoCartonBolsa.idMovimientoCarton) ||
                    //     (mov.IdArticulo == _productoCartonBolsa.IdBolsa && mov.Id == _productoCartonBolsa.idMovimientoBolsa)) &&
                    //    mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteCajas).Single().Id
                    //    );
                    invMovimiento _movimientoDeRequisicionBolsa = _movimientos.FirstOrDefault(mov =>
                        ((mov.IdArticulo == _productoCartonBolsa.IdBolsa && mov.Id == _productoCartonBolsa.idMovimientoBolsa)) &&
                        mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteBolsas).Single().Id
                        );

                    if (_movimientoDeRequisicionBolsa == null)
                        _movimientoDeRequisicionBolsa = new invMovimiento();

                    _movimientoDeRequisicionBolsa.Cantidad = _productoCartonBolsa.Bolsas;
                    _movimientoDeRequisicionBolsa.IdLote = _productoCartonBolsa.LoteBolsas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteBolsas, conZupla).Id : (int?)null;
                    _movimientoDeRequisicionBolsa.Usuario = pUsuario;

                    if (_movimientoDeRequisicionBolsa.Id <= 0)
                    {
                        invLote _lote = new invLote();
                        if (!ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteBolsas))
                        {
                            _lote = new invLote
                            {
                                NumeroLote = _productoCartonBolsa.LoteBolsas,
                                Usuario = pUsuario
                            };
                            MetodosLote.Insertar(_lote, conZupla);
                        }
                        _lote = MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteBolsas, conZupla);
                        _movimientoDeRequisicionBolsa.CodigoMovimiento = _codigoRequisicionBolsa;
                        _movimientoDeRequisicionBolsa.IdTipoMovimiento = 7;
                        _movimientoDeRequisicionBolsa.IdAlmacen = 5;
                        _movimientoDeRequisicionBolsa.IdArticulo = _productoCartonBolsa.IdBolsa;
                        _movimientoDeRequisicionBolsa.IdLote = _lote.Id;
                        _movimientoDeRequisicionBolsa.Fecha = _requisicion.Fecha;
                        _movimientoDeRequisicionBolsa.Usuario = pUsuario;
                        _movimientoDeRequisicionBolsa.UsuarioQueAprueba = pUsuario;
                        _movimientoDeRequisicionBolsa.Aprobado = true;
                        MetodosMovimiento.Insertar(_movimientoDeRequisicionBolsa, conZupla, false);

                        invRequisicionDetalle _detalle2 = new invRequisicionDetalle
                        {
                            IdRequisicion = _requisicion.Id,
                            IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionBolsa.CodigoMovimiento, conZupla).Id
                        };
                        MetodosRequisicionDetalle.Insertar(_detalle2, conZupla, pEnTransaccion);
                    }

                    else
                        MetodosMovimiento.Actualizar(_movimientoDeRequisicionBolsa, conZupla);
                }
            }
        }

        public static void GenerarDevolucionCartonesBolsas(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarDevolucionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicion == null)
            {
                _requisicion = new invRequisicion
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicion = _codigoRequisicion,
                    RequisicionDevolucion = false,
                    IdPlanta = pIdPlanta,
                    Usuario = pUsuario
                };
                MetodosRequisicion.Insertar(_requisicion, conZupla, pEnTransaccion);
            }

            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    //// verifica si existe el lote indicado en el carton, de lo contrario, lo crea
                    if (_productoCartonBolsa.IdCarton > 0 && !ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteCajas))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _productoCartonBolsa.LoteCajas,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoRequisicionCarton = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionCarton = new invMovimiento
                    {
                        IdArticulo = _productoCartonBolsa.IdCarton,
                        IdAlmacen = pIdAlmacen,
                        Cantidad = _productoCartonBolsa.Cajas,
                        Ubicacion = _productoCartonBolsa.Ubicacion,
                        Aprobado = true,
                        IdTipoMovimiento = 8,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        CodigoMovimiento = _codigoRequisicionCarton,
                        IdLote = _productoCartonBolsa.LoteCajas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteCajas, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoDeRequisicionCarton, conZupla, pEnTransaccion);
                    invRequisicionDetalle _detalle1 = new invRequisicionDetalle
                    {
                        IdRequisicion = MetodosRequisicion.BuscarDevolucionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionCarton.CodigoMovimiento, conZupla).Id
                    };
                    MetodosRequisicionDetalle.Insertar(_detalle1, conZupla, pEnTransaccion);
                }

                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {
                    //// verifica si existe el lote indicado en la bolsa, de lo contrario, lo crea
                    if (_productoCartonBolsa.IdBolsa > 0 && !ServicioInvLote.ExisteNumeroLote(_productoCartonBolsa.LoteBolsas))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _productoCartonBolsa.LoteBolsas,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionBolsa = new invMovimiento
                    {
                        IdArticulo = _productoCartonBolsa.IdBolsa,
                        IdAlmacen = pIdAlmacen,
                        Cantidad = _productoCartonBolsa.Bolsas,
                        Ubicacion = _productoCartonBolsa.Ubicacion,
                        Aprobado = true,
                        IdTipoMovimiento = 8,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        CodigoMovimiento = _codigoRequisicionBolsa,
                        IdLote = _productoCartonBolsa.LoteBolsas != "" ? MetodosLote.BuscarPorNumero(_productoCartonBolsa.LoteBolsas, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoDeRequisicionBolsa, conZupla, pEnTransaccion);
                    invRequisicionDetalle _detalle2 = new invRequisicionDetalle
                    {
                        IdRequisicion = MetodosRequisicion.BuscarDevolucionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionBolsa.CodigoMovimiento, conZupla).Id
                    };
                    MetodosRequisicionDetalle.Insertar(_detalle2, conZupla, pEnTransaccion);
                }
            }
        }

        public static void ActualizarDevolucionCartonesBolsas(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
                MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
                new List<invRequisicionDetalle>();
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);

            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    invMovimiento _movimientoDeRequisicionCarton = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdCarton).First();
                    _movimientoDeRequisicionCarton.Cantidad = _productoCartonBolsa.Cajas;
                    _movimientoDeRequisicionCarton.Usuario = pUsuario;

                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionCarton, conZupla);
                }

                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {

                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionBolsa = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdBolsa).First();
                    _movimientoDeRequisicionBolsa.Cantidad = _productoCartonBolsa.Bolsas;
                    _movimientoDeRequisicionBolsa.Usuario = pUsuario;

                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionBolsa, conZupla);
                }
            }
        }

        public static void ActualizarDevolucionCartonesBolsasConLote(DateTime pFecha, int pIdTurno, int pIdPlanta, List<DTOProductoCartonBolsa> pProductosCartonBolsa, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
                MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
                new List<invRequisicionDetalle>();
            List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);
            List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);

            foreach (DTOProductoCartonBolsa _productoCartonBolsa in pProductosCartonBolsa)
            {
                if (_productoCartonBolsa.IdCarton > 0 && _productoCartonBolsa.Cajas > 0)
                {
                    invMovimiento _movimientoDeRequisicionCarton = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdCarton && mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteCajas).Single().Id).First();
                    _movimientoDeRequisicionCarton.Cantidad = _productoCartonBolsa.Cajas;
                    _movimientoDeRequisicionCarton.Usuario = pUsuario;

                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionCarton, conZupla);
                }

                if (_productoCartonBolsa.IdBolsa > 0 && _productoCartonBolsa.Bolsas > 0)
                {
                    string _codigoRequisicionBolsa = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoDeRequisicionBolsa = _movimientos.Where(mov => mov.IdArticulo == _productoCartonBolsa.IdBolsa && mov.IdLote.Value == _lotes.Where(lot => lot.NumeroLote == _productoCartonBolsa.LoteCajas).Single().Id).First();
                    _movimientoDeRequisicionBolsa.Cantidad = _productoCartonBolsa.Bolsas;
                    _movimientoDeRequisicionBolsa.Usuario = pUsuario;

                    MetodosMovimiento.Actualizar(_movimientoDeRequisicionBolsa, conZupla);
                }
            }
        }
        
        public static bool BorrarDetalleDeMovimientoDeBobinaPorFechaTurnoPlantaTipoDeMovimiento(DateTime pFecha, int pIdTurno, int pIdPlanta, int pIdTipoDeMovimiento, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                conZupla.IniciarTransaccionZupla();

            List<invMovimientoBobina> _movs = MetodosMovimientoBobina.BuscarPorFechaTurnoPlantaTipoDeMovimiento(pFecha, pIdTurno, pIdPlanta, pIdTipoDeMovimiento, conZupla, pEnTransaccion);

            if (pIdTipoDeMovimiento == 16 || pIdTipoDeMovimiento == 17)
            {
                foreach (invMovimientoBobina _movimiento in _movs)
                {
                    proProduccionBobinasDetalle _detalle = MetodosProduccionBobinasDetalle.BuscarPorCodigoDeBobina(_movimiento.CodigoDeBobina, conZupla, pEnTransaccion);
                    _detalle.Utilizada = false;

                    MetodosProduccionBobinasDetalle.Actualizar(_detalle, conZupla, pEnTransaccion);
                }
            }

            MetodosMovimientoBobina.BorrarPorIdsMovimientoBobina(_movs.Select(mov => mov.Id).ToList(), conZupla, pEnTransaccion);

            if (pEnTransaccion)
                conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool BorrarMovimientoDeRequisicion(int pIdMovimiento, bool pEnTransaccion)
        {
            try
            {
                if (pEnTransaccion)
                    conZupla.IniciarTransaccionZupla();

                MetodosMovimiento.Borrar(pIdMovimiento, conZupla, pEnTransaccion);
                MetodosRequisicionDetalle.BorrarPorMovimiento(pIdMovimiento, conZupla, pEnTransaccion);

                if (pEnTransaccion)
                    conZupla.CerrarTrasaccionZupla();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool AgregarDetalleDeRequisicion(int pIdRequisicion, int pIdAlmacen, int pIdArticulo, string pUbicacion, decimal pCantidad, string pNumeroDeLote, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                throw new Exception("Ejecución de transacciones no implementada");

            invLote _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            if(_lote == null)
            {
                MetodosLote.Insertar(new invLote { NumeroLote = pNumeroDeLote, Usuario = pUsuario }, conZupla, pEnTransaccion);
                _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            }

            invRequisicion _requisicion = MetodosRequisicion.Buscar(pIdRequisicion, conZupla);

            string _codigoRequisicionDetalle = DateTime.Now.ToString("yyyyMMddHHmmssff");
            invMovimiento _movimientoDeRequisicionDetalle = new invMovimiento
            {
                IdArticulo = pIdArticulo,
                IdAlmacen = pIdAlmacen,
                Ubicacion = pUbicacion,
                Cantidad = pCantidad,
                Aprobado = true,
                IdTipoMovimiento = 7,
                Fecha = _requisicion.Fecha,
                Usuario = pUsuario,
                UsuarioQueAprueba = pUsuario,
                CodigoMovimiento = _codigoRequisicionDetalle,
                IdLote = _lote.Id
            };
            MetodosMovimiento.Insertar(_movimientoDeRequisicionDetalle, conZupla, pEnTransaccion);
            invRequisicionDetalle _detalle = new invRequisicionDetalle
            {
                IdRequisicion = MetodosRequisicion.BuscarRequisicionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionDetalle.CodigoMovimiento, conZupla).Id
            };
            return MetodosRequisicionDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
        }

        public static bool AgregarDetalleDeDevolucion(int pIdRequisicion, int pIdAlmacen, int pIdArticulo, string pUbicacion, decimal pCantidad, string pNumeroDeLote, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                throw new Exception("Ejecución de transacciones no implementada");

            invLote _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            if (_lote == null)
            {
                MetodosLote.Insertar(new invLote { NumeroLote = pNumeroDeLote, Usuario = pUsuario }, conZupla, pEnTransaccion);
                _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            }

            invRequisicion _requisicion = MetodosRequisicion.Buscar(pIdRequisicion, conZupla);

            string _codigoRequisicionDetalle = DateTime.Now.ToString("yyyyMMddHHmmssff");
            invMovimiento _movimientoDeRequisicionDetalle = new invMovimiento
            {
                IdArticulo = pIdArticulo,
                IdAlmacen = pIdAlmacen,
                Ubicacion = pUbicacion,
                Cantidad = pCantidad,
                Aprobado = true,
                IdTipoMovimiento = 8,
                Fecha = _requisicion.Fecha,
                Usuario = pUsuario,
                UsuarioQueAprueba = pUsuario,
                CodigoMovimiento = _codigoRequisicionDetalle,
                IdLote = _lote.Id
            };
            MetodosMovimiento.Insertar(_movimientoDeRequisicionDetalle, conZupla, pEnTransaccion);
            invRequisicionDetalle _detalle = new invRequisicionDetalle
            {
                IdRequisicion = MetodosRequisicion.BuscarDevolucionPorCodigo(_requisicion.CodigoRequisicion, conZupla).Id,
                IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoDeRequisicionDetalle.CodigoMovimiento, conZupla).Id
            };
            return MetodosRequisicionDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
        }

        public static bool ActualizarDetalleDeRequisicion(int pIdRequisicion, int pIdAlmacen, int pIdMovimiento, int pIdArticulo, string pUbicacion, decimal pCantidad, string pNumeroDeLote, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                throw new Exception("Ejecución de transacciones no implementada");

            invLote _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            if (_lote == null)
            {
                MetodosLote.Insertar(new invLote { NumeroLote = pNumeroDeLote, Usuario = pUsuario }, conZupla, pEnTransaccion);
                _lote = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla, pEnTransaccion);
            }

            invRequisicion _requisicion = MetodosRequisicion.Buscar(pIdRequisicion, conZupla);

            invMovimiento _movimientoDeRequisicionDetalle = MetodosMovimiento.Buscar(pIdMovimiento, conZupla, pEnTransaccion);
            _movimientoDeRequisicionDetalle.IdArticulo = pIdArticulo;
            _movimientoDeRequisicionDetalle.Ubicacion = pUbicacion;
            _movimientoDeRequisicionDetalle.Cantidad = pCantidad;
            _movimientoDeRequisicionDetalle.Usuario = pUsuario;
            _movimientoDeRequisicionDetalle.UsuarioQueAprueba = pUsuario;
            _movimientoDeRequisicionDetalle.IdLote = _lote.Id;

            return MetodosMovimiento.Actualizar(_movimientoDeRequisicionDetalle, conZupla, pEnTransaccion);
        }

        public static bool GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeEntrada(string pCodigoDeAlmacen, string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, int pIdArticulo, decimal pCantidad, string pNumeroDeLote, string pUsuario)
        {
            invExistenciaBolsaCarton _existencia = MetodosExistenciaBolsaCarton.BuscarPorUbicacion(string.Format("{0}{1}{2}", pCodigoDePasillo, pCodigoDeNivel, pCodigoDePosicion), conZupla);

            conZupla.IniciarTransaccionZupla();

            invMovimientoBolsaCarton _movimiento = new invMovimientoBolsaCarton();
            _movimiento.CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
            _movimiento.Completa = false;
            _movimiento.IdAlmacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacen, conZupla).Id;
            _movimiento.IdPasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDeAlmacen, conZupla).Id;
            _movimiento.IdNivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla).Id;
            _movimiento.IdPosicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla).Id;
            _movimiento.IdArticulo = pIdArticulo;
            _movimiento.Cantidad = pCantidad;
            _movimiento.NumeroDeLote = pNumeroDeLote;
            _movimiento.Ubicacion = string.Format("{0}{1}{2}", pCodigoDePasillo, pCodigoDeNivel, pCodigoDePosicion);
            _movimiento.IdTipoDeMovimiento = 20;
            _movimiento.Aprobado = true;
            _movimiento.Usuario = pUsuario;
            MetodosMovimientoBolsaCarton.Insertar(_movimiento, conZupla, true);
            
            //// registra la existencia
            if (_existencia == null)
            {
                _existencia = new invExistenciaBolsaCarton
                {
                    IdArticulo = pIdArticulo,
                    Ubicacion = _movimiento.Ubicacion,
                    Completa = false,
                    NumeroDeLote = pNumeroDeLote,
                    Cantidad = pCantidad,
                    Usuario = pUsuario
                };
                MetodosExistenciaBolsaCarton.Insertar(_existencia, conZupla, true);
            }
            else
            {
                if (_existencia.IdArticulo != pIdArticulo)
                {
                    conZupla.CancelarTransaccionZupla();
                    return false;
                }
                else
                {
                    _existencia.Cantidad += pCantidad;
                    _existencia.NumeroDeLote = pNumeroDeLote;
                    MetodosExistenciaBolsaCarton.Actualizar(_existencia, conZupla, true);
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeSalida(string pCodigoDeAlmacen, string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, decimal pCantidad, string pUsuario)
        {
            invExistenciaBolsaCarton _existencia = MetodosExistenciaBolsaCarton.BuscarPorUbicacion(string.Format("{0}{1}{2}", pCodigoDePasillo, pCodigoDeNivel, pCodigoDePosicion), conZupla);
            if (_existencia == null)
                return false;
            
            conZupla.IniciarTransaccionZupla();

            invMovimientoBolsaCarton _movimiento = new invMovimientoBolsaCarton();
            _movimiento.CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
            _movimiento.Completa = false;
            _movimiento.IdAlmacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacen, conZupla).Id;
            _movimiento.IdPasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDeAlmacen, conZupla).Id;
            _movimiento.IdNivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla).Id;
            _movimiento.IdPosicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla).Id;
            _movimiento.IdArticulo = _existencia.IdArticulo;
            _movimiento.Cantidad = pCantidad;
            _movimiento.NumeroDeLote = _existencia.NumeroDeLote;
            _movimiento.Ubicacion = string.Format("{0}{1}{2}", pCodigoDePasillo, pCodigoDeNivel, pCodigoDePosicion);
            _movimiento.IdTipoDeMovimiento = 21;
            _movimiento.Aprobado = true;
            _movimiento.Usuario = pUsuario;
            MetodosMovimientoBolsaCarton.Insertar(_movimiento, conZupla, true);

            //// registra la existencia
            _existencia.Cantidad = _existencia.Cantidad - pCantidad;
            if (_existencia.Cantidad == 0)
                MetodosExistenciaBolsaCarton.Borrar(_existencia.Id, conZupla, true);
            else
                MetodosExistenciaBolsaCarton.Actualizar(_existencia, conZupla, true);

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarMovimientoDeTrasladoDeBolsaCartonAprobado(
            string pCodigoDeAlmacenOrigen, string pCodigoDePasilloOrigen, string pCodigoDeNivelOrigen, string pCodigoDePosicionOrigen, int pIdArticulo, int pCantidad,
            string pCodigoDeAlmacenDestino, string pCodigoDePasilloDestino, string pCodigoDeNivelDestino, string pCodigoDePosicionDestino,
            string pUsuario
            )
        {
            invExistenciaBolsaCarton _existencia = MetodosExistenciaBolsaCarton.BuscarPorUbicacion(string.Format("0", pCodigoDeAlmacenOrigen, pCodigoDePasilloOrigen, pCodigoDeNivelOrigen, pCodigoDePosicionOrigen), conZupla);

            return
                GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeSalida(pCodigoDeAlmacenDestino, pCodigoDePasilloDestino, pCodigoDeNivelDestino, pCodigoDePosicionDestino, pCantidad, pUsuario) &&
                GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeEntrada(pCodigoDeAlmacenOrigen, pCodigoDePasilloOrigen, pCodigoDeNivelOrigen, pCodigoDePosicionOrigen, pIdArticulo, pCantidad, _existencia.NumeroDeLote, pUsuario);
        }

        public static bool ExisteMovimientoDeBobinaUtilizada(string pCodigoDeBobina)
        {
            invMovimientoBobina _mov = MetodosMovimientoBobina.BuscarUtilizadaPorCodigo(pCodigoDeBobina, conZupla);
            return _mov != null;
        }
    }
}