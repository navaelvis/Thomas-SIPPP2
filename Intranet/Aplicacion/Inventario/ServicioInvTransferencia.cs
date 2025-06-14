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
    /// Descripción breve de ServicioInvTransferencia
    /// </summary>
    public partial class ServicioInvTransferencia
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static void GenerarTransferencia(int pIdAlmacenOrigen, int pIdAlmacenDestino, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            string _codigoTransferencia = DateTime.Now.ToString("yyyyMMddHHmmssff");
            //// genera el encabezado
            invTransferencia _transferencia = new invTransferencia
            {
                IdAlmacenOrigen = pIdAlmacenOrigen,
                IdAlmacenDestino = pIdAlmacenDestino,
                Fecha = pFecha,
                Observacion = pObservacion,
                Aprobado = false,
                Usuario = pUsuario,
                CodigoTransferencia = _codigoTransferencia
            };
            MetodosTransferencia.Insertar(_transferencia, conZupla, pEnTransaccion);
            _transferencia = MetodosTransferencia.BuscarPorCodigo(_transferencia.CodigoTransferencia, conZupla);

            //// genera los movimientos detalles del transferencia de entrada
            foreach (DTOArticuloCantidad _detalle in pDetalles)
            {
                if (_detalle.NumeroDeLote != "" && !ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = _detalle.NumeroDeLote,
                        Usuario = pUsuario
                    }, conZupla);

                string _codigoMovimientoEntrada = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimiento _movimientoEntrada = new invMovimiento
                {
                    IdTipoMovimiento = 4,
                    IdAlmacen = pIdAlmacenDestino,
                    IdArticulo = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Usuario = pUsuario,
                    CodigoMovimiento = _codigoMovimientoEntrada,
                    IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                };
                MetodosMovimiento.Insertar(_movimientoEntrada, pConexion, pEnTransaccion);

                invTransferenciaDetalle _transferenciaDetalleEntrada = new invTransferenciaDetalle
                {
                    IdTransferencia = MetodosTransferencia.BuscarPorCodigo(_transferencia.CodigoTransferencia, conZupla).Id,
                    IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoEntrada.CodigoMovimiento, conZupla).Id
                };
                MetodosTransferenciaDetalle.Insertar(_transferenciaDetalleEntrada, conZupla, pEnTransaccion);

                string _codigoMovimientoSalida = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimiento _movimientoSalida = new invMovimiento
                {
                    IdTipoMovimiento = 5,
                    IdAlmacen = pIdAlmacenOrigen,
                    IdArticulo = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Usuario = pUsuario,
                    CodigoMovimiento = _codigoMovimientoSalida,
                    IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                };
                MetodosMovimiento.Insertar(_movimientoSalida, pConexion, pEnTransaccion);

                invTransferenciaDetalle _transferenciaDetalleSalida = new invTransferenciaDetalle
                {
                    IdTransferencia = MetodosTransferencia.BuscarPorCodigo(_transferencia.CodigoTransferencia, conZupla).Id,
                    IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoSalida.CodigoMovimiento, conZupla).Id
                };
                MetodosTransferenciaDetalle.Insertar(_transferenciaDetalleSalida, conZupla, pEnTransaccion);
            }

            //conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarTransferencia(int pIdTransferencia, int pIdAlmacenOrigen, int pIdAlmacenDestino, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            //// elimina los datos anteriores de transferencia, transferenciaDetalle y movimiento
            try
            {
                foreach (invTransferenciaDetalle _detalle in MetodosTransferenciaDetalle.BuscarPorTransferencia(pIdTransferencia, pConexion))
                {
                    MetodosMovimiento.Borrar(_detalle.IdMovimiento, pConexion);
                };
                MetodosTransferenciaDetalle.Borrar(pIdTransferencia, pConexion);

                //// actualiza el encabezado
                invTransferencia _transferencia = MetodosTransferencia.Buscar(pIdTransferencia, pConexion);
                _transferencia.Observacion = pObservacion;
                MetodosTransferencia.Actualizar(_transferencia, conZupla);

                //// genera los movimientos y detalles del transferencia
                foreach (DTOArticuloCantidad _detalle in pDetalles)
                {
                    if (_detalle.NumeroDeLote != "" && !ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _detalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoMovimientoEntrada = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoEntrada = new invMovimiento
                    {
                        IdTipoMovimiento = 4,
                        IdAlmacen = pIdAlmacenDestino,
                        IdArticulo = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Usuario = pUsuario,
                        CodigoMovimiento = _codigoMovimientoEntrada,
                        IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoEntrada, pConexion, pEnTransaccion);

                    invTransferenciaDetalle _transferenciaDetalleEntrada = new invTransferenciaDetalle
                    {
                        IdTransferencia = MetodosTransferencia.BuscarPorCodigo(_transferencia.CodigoTransferencia, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoEntrada.CodigoMovimiento, conZupla).Id
                    };
                    MetodosTransferenciaDetalle.Insertar(_transferenciaDetalleEntrada, conZupla, pEnTransaccion);

                    string _codigoMovimientoSalida = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoSalida = new invMovimiento
                    {
                        IdTipoMovimiento = 5,
                        IdAlmacen = pIdAlmacenOrigen,
                        IdArticulo = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Usuario = pUsuario,
                        CodigoMovimiento = _codigoMovimientoSalida,
                        IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimiento.Insertar(_movimientoSalida, pConexion, pEnTransaccion);

                    invTransferenciaDetalle _transferenciaDetalleSalida = new invTransferenciaDetalle
                    {
                        IdTransferencia = MetodosTransferencia.BuscarPorCodigo(_transferencia.CodigoTransferencia, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoSalida.CodigoMovimiento, conZupla).Id
                    };
                    MetodosTransferenciaDetalle.Insertar(_transferenciaDetalleSalida, conZupla, pEnTransaccion);
                }

                //conZupla.CerrarTrasaccionZupla();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void AprobarTransferencia(int pIdTransferencia, string pUsuarioQueAprueba, Conexion pConexion)
        {
            invTransferencia _transferencia = MetodosTransferencia.Buscar(pIdTransferencia, conZupla);
            _transferencia.UsuarioQueAprueba = pUsuarioQueAprueba;
            _transferencia.Usuario = pUsuarioQueAprueba;
            MetodosTransferencia.Aprobar(_transferencia, conZupla);

            foreach (invTransferenciaDetalle _detalle in MetodosTransferenciaDetalle.BuscarPorTransferencia(pIdTransferencia, pConexion))
            {
                invMovimiento _movimiento = MetodosMovimiento.Buscar(_detalle.IdMovimiento, pConexion);
                _movimiento.UsuarioQueAprueba = pUsuarioQueAprueba;
                _movimiento.Usuario = pUsuarioQueAprueba;
                MetodosMovimiento.Aprobar(_movimiento, pConexion);
            };

        }
    }
}