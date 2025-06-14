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
    /// Descripción breve de ServicioInvMovimientoMateriaPrima
    /// </summary>
    public partial class ServicioInvMateriaPrima
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static void GenerarMovimientoMateriaPrimaAprobadoDeEntradaPorCompra(int pIdAlmacen, int pIdTipoMateriaPrima, comRecepcion pRecepcion, double pCostoUnitario, string pObservacion, bool pEnTransaccion)
        {
            comOrdenCompra _oc = MetodosOrdenCompra.Buscar(pRecepcion.IdOrdenCompra, conZupla);
            invMovimientoMateriaPrima _movimiento = new invMovimientoMateriaPrima
            {
                IdTipoMovimiento = 6,
                IdAlmacen = pIdAlmacen,
                IdTipoMateriaPrima = pIdTipoMateriaPrima,
                Cantidad = pRecepcion.Cantidad,
                Aprobado = true,
                Fecha = pRecepcion.Fecha,
                Observacion = pObservacion,
                CostoUnitario = pCostoUnitario,
                IdLote = MetodosLote.BuscarPorNumero(pRecepcion.NumeroDeLote, conZupla).Id,
                Referencia = _oc.NumeroOrdenCompra,
                UsuarioQueAprueba = pRecepcion.Usuario,
                Usuario = pRecepcion.Usuario
            };
            MetodosMovimientoMateriaPrima.Insertar(_movimiento, conZupla, pEnTransaccion);
        }

        public static int GenerarTrasladoEntreAlmacenesConRetornoDeIdTraslado(DateTime pFecha, int pIdPlanta, int pIdAlmacenOrigen, int pIdAlmacenDestino, int pIdTurno, List<DTOTrasladoMateriaPrimaDetalle> pDetalles, string pUsuario, bool pEnTransaccion)
        {
            invTrasladoMateriaPrima _traslado = MetodosTrasladoMateriaPrima.BuscarTrasladoMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoTrasladoMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");

            if (_traslado == null || _traslado.IdAlmacenOrigen != pIdAlmacenOrigen || _traslado.IdAlmacenDestino != pIdAlmacenDestino)
            {
                _traslado = new invTrasladoMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    IdAlmacenOrigen = pIdAlmacenOrigen,
                    IdAlmacenDestino = pIdAlmacenDestino,
                    IdPlanta = pIdPlanta,
                    CodigoTrasladoMateriaPrima = _codigoTrasladoMateriaPrima,
                    Usuario = pUsuario
                };
            }
            MetodosTrasladoMateriaPrima.Insertar(_traslado, conZupla, false);

            _traslado = MetodosTrasladoMateriaPrima.BuscarTrasladoMateriaPrimaPorCodigo(_codigoTrasladoMateriaPrima, conZupla);

            foreach (DTOTrasladoMateriaPrimaDetalle _detalle in pDetalles)
            {
                //// verifica si existe el lote indicado, de lo contrario, lo crea
                if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroLote))
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = _detalle.NumeroLote,
                        Usuario = pUsuario
                    }, conZupla);

                // mivmiento de entrada
                string _codigoMovimientoMateriaPrimaEntrada = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoMateriaPrimaEntrada = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 11,
                    IdAlmacen = pIdAlmacenDestino,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    Cantidad = _detalle.Cantidad,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    CostoUnitario = _detalle.CostoUnitario,
                    Aprobado = true,
                    Fecha = pFecha,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrimaEntrada,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id,
                    Referencia = _traslado.Id.ToString(),
                    Usuario = pUsuario,
                    UsuarioQueAprueba = pUsuario
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrimaEntrada, conZupla, false);

                // mivmiento de salida
                string _codigoMovimientoMateriaPrimaSalida = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoMateriaPrimaSalida = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 12,
                    IdAlmacen = pIdAlmacenOrigen,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    Cantidad = _detalle.Cantidad,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    CostoUnitario = _detalle.CostoUnitario,
                    Aprobado = true,
                    Fecha = pFecha,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrimaSalida,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id,
                    Referencia = _traslado.Id.ToString(),
                    Usuario = pUsuario,
                    UsuarioQueAprueba = pUsuario
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrimaSalida, conZupla, false);

                //// genera el registro del detalle
                invTrasladoMateriaPrimaDetalle _trasladoDetalle = new invTrasladoMateriaPrimaDetalle
                {
                    IdTrasladoMateriaPrima = _traslado.Id,
                    IdMovimientoMateriaPrimaEntrada = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrimaEntrada.CodigoMovimientoMateriaPrima, conZupla).Id,
                    IdMovimientoMateriaPrimaSalida = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrimaSalida.CodigoMovimientoMateriaPrima, conZupla).Id,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    NumeroItem = pDetalles.IndexOf(_detalle) + 1,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    Cantidad = _detalle.Cantidad,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id
                };
                MetodosTrasladoMateriaPrimaDetalle.Insertar(_trasladoDetalle, conZupla, false);
            }

            return _traslado.Id;
        }

        public static void GenerarTrasladoEntreAlmacenes(DateTime pFecha, int pIdPlanta, int pIdAlmacenOrigen, int pIdAlmacenDestino, int pIdTurno, List<DTOTrasladoMateriaPrimaDetalle> pDetalles, string pUsuario, bool pEnTransaccion)
        {
            invTrasladoMateriaPrima _traslado = MetodosTrasladoMateriaPrima.BuscarTrasladoMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoTrasladoMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_traslado != null)
            {
                return;
            }
            else
            {
                _traslado = new invTrasladoMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    IdAlmacenOrigen = pIdAlmacenOrigen,
                    IdAlmacenDestino = pIdAlmacenDestino,
                    IdPlanta = pIdPlanta,
                    CodigoTrasladoMateriaPrima = _codigoTrasladoMateriaPrima,
                    Usuario = pUsuario
                };
            }
            MetodosTrasladoMateriaPrima.Insertar(_traslado, conZupla, false);

            _traslado = MetodosTrasladoMateriaPrima.BuscarTrasladoMateriaPrimaPorCodigo(_codigoTrasladoMateriaPrima, conZupla);

            foreach (DTOTrasladoMateriaPrimaDetalle _detalle in pDetalles)
            {
                //// verifica si existe el lote indicado, de lo contrario, lo crea
                if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroLote))
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = _detalle.NumeroLote,
                        Usuario = pUsuario
                    }, conZupla);

                // mivmiento de entrada
                string _codigoMovimientoMateriaPrimaEntrada = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoMateriaPrimaEntrada = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 11,
                    IdAlmacen = pIdAlmacenDestino,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    Cantidad = _detalle.Cantidad,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    CostoUnitario = _detalle.CostoUnitario,
                    Aprobado = true,
                    Fecha = pFecha,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrimaEntrada,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id,
                    Referencia = _traslado.Id.ToString(),
                    Usuario = pUsuario,
                    UsuarioQueAprueba = pUsuario
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrimaEntrada, conZupla, false);

                // mivmiento de salida
                string _codigoMovimientoMateriaPrimaSalida = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoMateriaPrimaSalida = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 12,
                    IdAlmacen = pIdAlmacenOrigen,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    Cantidad = _detalle.Cantidad,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    CostoUnitario = _detalle.CostoUnitario,
                    Aprobado = true,
                    Fecha = pFecha,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrimaSalida,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id,
                    Referencia = _traslado.Id.ToString(),
                    Usuario = pUsuario,
                    UsuarioQueAprueba = pUsuario
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrimaSalida, conZupla, false);

                //// genera el registro del detalle
                invTrasladoMateriaPrimaDetalle _trasladoDetalle = new invTrasladoMateriaPrimaDetalle
                {
                    IdTrasladoMateriaPrima = _traslado.Id,
                    IdMovimientoMateriaPrimaEntrada = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrimaEntrada.CodigoMovimientoMateriaPrima, conZupla).Id,
                    IdMovimientoMateriaPrimaSalida = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrimaSalida.CodigoMovimientoMateriaPrima, conZupla).Id,
                    IdTipoMateriaPrima = _detalle.IdTipoMateriaPrima,
                    NumeroItem = pDetalles.IndexOf(_detalle) + 1,
                    Estibas = _detalle.Estibas,
                    Sacos = _detalle.Sacos,
                    Cubigbag = _detalle.Cubigbag,
                    Cantidad = _detalle.Cantidad,
                    IdLote = MetodosLote.BuscarPorNumero(_detalle.NumeroLote, conZupla).Id
                };
                MetodosTrasladoMateriaPrimaDetalle.Insertar(_trasladoDetalle, conZupla, false);
            }
        }

        public static void GenerarRequisicionMateriaPrima(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicionMateriaPrima == null)
            {
                _requisicionMateriaPrima = new invRequisicionMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicionMateriaPrima = _codigoRequisicion,
                    RequisicionMateriaPrimaDevolucion = true,
                    IdPlanta = pIdPlanta,
                    IdOperador = pIdOperador,
                    Usuario = pUsuario
                };
                MetodosRequisicionMateriaPrima.Insertar(_requisicionMateriaPrima, conZupla, pEnTransaccion);
            }

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");

                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMateriaPrima = _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima,
                        IdAlmacen = pIdAlmacen,
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Aprobado = true,
                        IdTipoMovimiento = 9,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        Referencia = _requisicionMateriaPrima.Id.ToString(),
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, conZupla).Id,
                        IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                    };
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
                }
            }
        }

        public static void GenerarRequisicionMateriaPrima(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, Conexion pConexion, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, pConexion, pEnTransaccion);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicionMateriaPrima == null)
            {
                _requisicionMateriaPrima = new invRequisicionMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicionMateriaPrima = _codigoRequisicion,
                    RequisicionMateriaPrimaDevolucion = true,
                    IdPlanta = pIdPlanta,
                    IdOperador = pIdOperador,
                    Usuario = pUsuario
                };
                MetodosRequisicionMateriaPrima.Insertar(_requisicionMateriaPrima, pConexion, pEnTransaccion);
            }

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");

                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, pConexion);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMateriaPrima = _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima,
                        IdAlmacen = pIdAlmacen,
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Aprobado = true,
                        IdTipoMovimiento = 9,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        Referencia = _requisicionMateriaPrima.Id.ToString(),
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, pConexion).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, pConexion, pEnTransaccion);
                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle();
                    _detalle.IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, pConexion).Id;
                    _detalle.IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, pConexion).Id;
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, pConexion, pEnTransaccion);
                }
            }
        }

        public static void ActualizarRequisicionMateriaPrima(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            _requisicionMateriaPrima.IdOperador = pIdOperador;
            _requisicionMateriaPrima.Usuario = pUsuario;
            MetodosRequisicionMateriaPrima.Actualizar(_requisicionMateriaPrima, conZupla);

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Actualizar(_movimientoMateriaPrima, conZupla);
                }
            }
        }

        public static void ActualizarRequisicionMateriaPrimaDesdePalanta(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pDetalles, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            _requisicionMateriaPrima.IdOperador = pIdOperador;
            _requisicionMateriaPrima.Usuario = pUsuario;
            MetodosRequisicionMateriaPrima.Actualizar(_requisicionMateriaPrima, conZupla);
            List<invRequisicionDetalle> _detalles = MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicionMateriaPrima.Id, conZupla);
            List<invMovimientoMateriaPrima> _movs = MetodosMovimientoMateriaPrima.BuscarPorIdsMovimientoMateriaPrima(_detalles.Select(det => det.IdMovimiento).ToList(), conZupla);

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pDetalles)
            {
                if (!_movs.Any(mov => mov.IdTipoMateriaPrima == _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima))
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Actualizar(_movimientoMateriaPrima, conZupla);
                }
                else
                {
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, conZupla, false);

                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, conZupla).Id,
                        IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                    };
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
                }
            }
        }

        public static void GenerarDevolucionMateriaPrima(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                conZupla.IniciarTransaccionZupla();

            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla, pEnTransaccion);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicionMateriaPrima == null)
            {
                _requisicionMateriaPrima = new invRequisicionMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicionMateriaPrima = _codigoRequisicion,
                    RequisicionMateriaPrimaDevolucion = false,
                    IdPlanta = pIdPlanta,
                    IdOperador = pIdOperador,
                    Usuario = pUsuario
                };
                MetodosRequisicionMateriaPrima.Insertar(_requisicionMateriaPrima, conZupla, pEnTransaccion);
            }

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");

                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote, pEnTransaccion))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla, pEnTransaccion);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMateriaPrima = _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima,
                        IdAlmacen = pIdAlmacen,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Aprobado = true,
                        IdTipoMovimiento = 10,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        Referencia = _requisicionMateriaPrima.Id.ToString(),
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla, pEnTransaccion).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, conZupla, pEnTransaccion).Id,
                        IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, conZupla, pEnTransaccion).Id
                    };
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
                }
            }

            if (pEnTransaccion)
                conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarDevolucionMateriaPrima(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                conZupla.IniciarTransaccionZupla();

            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla, pEnTransaccion);
            _requisicionMateriaPrima.IdOperador = pIdOperador;
            _requisicionMateriaPrima.Usuario = pUsuario;
            MetodosRequisicionMateriaPrima.Actualizar(_requisicionMateriaPrima, conZupla, pEnTransaccion);

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote, pEnTransaccion))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla, pEnTransaccion);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = MetodosMovimientoMateriaPrima.Buscar(_materiaPrimaRequisicionDetalle.idMovimientoMateriaPrima, conZupla, pEnTransaccion);
                        _movimientoMateriaPrima.Cantidad = _materiaPrimaRequisicionDetalle.Cantidad;
                        _movimientoMateriaPrima.Estibas = _materiaPrimaRequisicionDetalle.Estibas;
                        _movimientoMateriaPrima.Sacos = _materiaPrimaRequisicionDetalle.Sacos;
                        _movimientoMateriaPrima.Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag;
                        _movimientoMateriaPrima.Usuario = pUsuario;
                        _movimientoMateriaPrima.UsuarioQueAprueba = pUsuario;
                        _movimientoMateriaPrima.IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla, pEnTransaccion).Id : (int?)null;
                    MetodosMovimientoMateriaPrima.Actualizar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                }
            }

            if (pEnTransaccion)
                conZupla.CerrarTrasaccionZupla();
        }

        public static void GenerarRequisicionMateriaPrimaTemporal(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicionMateriaPrima == null)
            {
                _requisicionMateriaPrima = new invRequisicionMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicionMateriaPrima = _codigoRequisicion,
                    RequisicionMateriaPrimaDevolucion = true,
                    IdPlanta = pIdPlanta,
                    IdOperador = pIdOperador,
                    Usuario = pUsuario
                };
                MetodosRequisicionMateriaPrima.Insertar(_requisicionMateriaPrima, conZupla, pEnTransaccion);
            }

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");

                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMateriaPrima = _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima,
                        IdAlmacen = pIdAlmacen,
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Aprobado = true,
                        IdTipoMovimiento = 9,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        Referencia = _requisicionMateriaPrima.Id.ToString(),
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, conZupla).Id,
                        IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                    };
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
                }
            }
        }

        public static void ActualizarRequisicionMateriaPrimaTemporal(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla);
            _requisicionMateriaPrima.IdOperador = pIdOperador;
            _requisicionMateriaPrima.Usuario = pUsuario;
            MetodosRequisicionMateriaPrima.Actualizar(_requisicionMateriaPrima, conZupla);

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        Estibas = _materiaPrimaRequisicionDetalle.Estibas,
                        Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag,
                        Sacos = _materiaPrimaRequisicionDetalle.Sacos,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Actualizar(_movimientoMateriaPrima, conZupla);
                }
            }
        }

        public static void GenerarDevolucionMateriaPrimaTemporal(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                conZupla.IniciarTransaccionZupla();

            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla, pEnTransaccion);

            string _codigoRequisicion = DateTime.Now.ToString("yyyyMMddHHmmssff");
            if (_requisicionMateriaPrima == null)
            {
                _requisicionMateriaPrima = new invRequisicionMateriaPrima
                {
                    Fecha = pFecha,
                    IdTurno = pIdTurno,
                    CodigoRequisicionMateriaPrima = _codigoRequisicion,
                    RequisicionMateriaPrimaDevolucion = false,
                    IdPlanta = pIdPlanta,
                    IdOperador = pIdOperador,
                    Usuario = pUsuario
                };
                MetodosRequisicionMateriaPrima.Insertar(_requisicionMateriaPrima, conZupla, pEnTransaccion);
            }

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");

                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote, pEnTransaccion))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla, pEnTransaccion);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMateriaPrima = _materiaPrimaRequisicionDetalle.IdTipoMateriaPrima,
                        IdAlmacen = pIdAlmacen,
                        Cantidad = _materiaPrimaRequisicionDetalle.Cantidad,
                        Aprobado = true,
                        IdTipoMovimiento = 10,
                        Fecha = pFecha,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario,
                        Referencia = _requisicionMateriaPrima.Id.ToString(),
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla, pEnTransaccion).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                    invRequisicionMateriaPrimaDetalle _detalle = new invRequisicionMateriaPrimaDetalle
                    {
                        IdRequisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorCodigo(_requisicionMateriaPrima.CodigoRequisicionMateriaPrima, conZupla, pEnTransaccion).Id,
                        IdMovimiento = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoMateriaPrima.CodigoMovimientoMateriaPrima, conZupla, pEnTransaccion).Id
                    };
                    MetodosRequisicionMateriaPrimaDetalle.Insertar(_detalle, conZupla, pEnTransaccion);
                }
            }

            if (pEnTransaccion)
                conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarDevolucionMateriaPrimaTemporal(DateTime pFecha, int pIdTurno, int pIdOperador, int pIdPlanta, List<DTOMateriaPrimaRequisicionDetalle> pMateriaPrimaRequisicionDetalle, int pIdAlmacen, string pUsuario, bool pEnTransaccion)
        {
            if (pEnTransaccion)
                conZupla.IniciarTransaccionZupla();

            invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarDevolucionMateriaPrimaPorFechaTurnoPlanta(pFecha, pIdTurno, pIdPlanta, conZupla, pEnTransaccion);
            _requisicionMateriaPrima.IdOperador = pIdOperador;
            _requisicionMateriaPrima.Usuario = pUsuario;
            MetodosRequisicionMateriaPrima.Actualizar(_requisicionMateriaPrima, conZupla, pEnTransaccion);

            foreach (DTOMateriaPrimaRequisicionDetalle _materiaPrimaRequisicionDetalle in pMateriaPrimaRequisicionDetalle)
            {
                //// procesa el detalle
                if (_materiaPrimaRequisicionDetalle.Cantidad > 0)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_materiaPrimaRequisicionDetalle.NumeroDeLote, pEnTransaccion))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _materiaPrimaRequisicionDetalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla, pEnTransaccion);

                    invMovimientoMateriaPrima _movimientoMateriaPrima = MetodosMovimientoMateriaPrima.Buscar(_materiaPrimaRequisicionDetalle.idMovimientoMateriaPrima, conZupla, pEnTransaccion);
                    _movimientoMateriaPrima.Cantidad = _materiaPrimaRequisicionDetalle.Cantidad;
                    _movimientoMateriaPrima.Estibas = _materiaPrimaRequisicionDetalle.Estibas;
                    _movimientoMateriaPrima.Sacos = _materiaPrimaRequisicionDetalle.Sacos;
                    _movimientoMateriaPrima.Cubigbag = _materiaPrimaRequisicionDetalle.Cubigbag;
                    _movimientoMateriaPrima.Usuario = pUsuario;
                    _movimientoMateriaPrima.UsuarioQueAprueba = pUsuario;
                    _movimientoMateriaPrima.IdLote = _materiaPrimaRequisicionDetalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_materiaPrimaRequisicionDetalle.NumeroDeLote, conZupla, pEnTransaccion).Id : (int?)null;
                    MetodosMovimientoMateriaPrima.Actualizar(_movimientoMateriaPrima, conZupla, pEnTransaccion);
                }
            }

            if (pEnTransaccion)
                conZupla.CerrarTrasaccionZupla();
        }

        public static decimal ObtenerExistenciaDeArticuloParaAlmacen(int pIdTipoMateriaPrima, int pIdAlmacen)
        {
            List<invMovimientoMateriaPrima> _movimientosMateriaPrima = MetodosMovimientoMateriaPrima.BuscarAprobadosParaArticulo(pIdTipoMateriaPrima, pIdAlmacen, conZupla);
            List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);

            return _movimientosMateriaPrima.Sum(mov => mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1));
        }

        public static List<DTOTipoMateriaPrimaExistencia> ObtenerExistenciasEnAlmacen(int pIdAlmacen)
        {
            List<DTOTipoMateriaPrimaExistencia> _existencias = new List<DTOTipoMateriaPrimaExistencia>();
            List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
            List<invMovimientoMateriaPrima> _movimientos = MetodosMovimientoMateriaPrima.BuscarAprobadosParaAlmacen(pIdAlmacen, conZupla);
            List<invTipoMovimiento> _tiposDeMovimientos = MetodosTipoMovimiento.ObtenerTodos(conZupla);

            foreach (invTipoMateriaPrima _tipoMateriaPrima in _tiposMateriaPrima)
            {
                _existencias.Add(new DTOTipoMateriaPrimaExistencia
                {
                    IdTipoMateriaPrima = _tipoMateriaPrima.Id,
                    CodigoTipoMateriaPrima = _tipoMateriaPrima.CodigoTipoMateriaPrima,
                    Existencia = _movimientos.Where(mov => mov.IdTipoMateriaPrima == _tipoMateriaPrima.Id)
                                             .Sum(mov => mov.Cantidad * (decimal)(_tiposDeMovimientos.Where(tip => tip.Id == mov.IdTipoMovimiento).First().EntradaSalida ? 1 : -1))
                });
            }

            return _existencias;
        }
    }
}