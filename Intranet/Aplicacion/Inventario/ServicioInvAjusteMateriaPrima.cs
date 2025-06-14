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
    /// Descripción breve de ServicioInvAjusteMateriaPrimaMateriaPrima
    /// </summary>
    public partial class ServicioInvAjusteMateriaPrima
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        //private static Conexion conSysman = new Conexion("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=B:\\SYSman Base de datos\\SysMan_V7.smn", TipoBaseDatos.Access);

        public static void GenerarAjusteMateriaPrimaDeEntrada(int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            string _codigoAjusteMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
            //// genera el encabezado
            invAjusteMateriaPrima _ajuste = new invAjusteMateriaPrima
            {
                IdTipoMovimiento = 2,
                IdAlmacen = pIdAlmacen,
                Fecha = pFecha,
                Observacion = pObservacion,
                Aprobado = false,
                Usuario = pUsuario,
                CodigoAjusteMateriaPrima = _codigoAjusteMateriaPrima
            };
            MetodosAjusteMateriaPrima.Insertar(_ajuste, conZupla, pEnTransaccion);

            //// genera los movimientos detalles del ajuste
            foreach (DTOArticuloCantidad _detalle in pDetalles)
            {
                //// verifica si existe el lote indicado, de lo contrario, lo crea
                if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = _detalle.NumeroDeLote,
                        Usuario = pUsuario
                    }, conZupla);

                string _codigoMovimientoMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoEntradaMateriaPrima = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 2,
                    IdAlmacen = pIdAlmacen,
                    IdTipoMateriaPrima = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Referencia = _ajuste.Id.ToString(),
                    Usuario = pUsuario,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrima,
                    IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoEntradaMateriaPrima, pConexion, pEnTransaccion);

                invAjusteMateriaPrimaDetalle _ajusteDetalle = new invAjusteMateriaPrimaDetalle
                {
                    IdAjusteMateriaPrima = MetodosAjusteMateriaPrima.BuscarPorCodigo(_ajuste.CodigoAjusteMateriaPrima, conZupla).Id,
                    IdMovimientoMateriaPrima = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoEntradaMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                };
                MetodosAjusteMateriaPrimaDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
            }

            //conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarAjusteMateriaPrimaDeEntrada(int pIdAjusteMateriaPrima, int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            //// elimina los datos anteriores de ajuste, ajusteDetalle y movimiento
            try
            {
                foreach (invAjusteMateriaPrimaDetalle _detalle in MetodosAjusteMateriaPrimaDetalle.BuscarPorAjusteMateriaPrima(pIdAjusteMateriaPrima, pConexion))
                {
                    MetodosMovimientoMateriaPrima.Borrar(_detalle.IdMovimientoMateriaPrima, pConexion);
                };
                MetodosAjusteMateriaPrimaDetalle.Borrar(pIdAjusteMateriaPrima, pConexion);

                //// actualiza el encabezado
                invAjusteMateriaPrima _ajuste = MetodosAjusteMateriaPrima.Buscar(pIdAjusteMateriaPrima, pConexion);
                _ajuste.Observacion = pObservacion;
                MetodosAjusteMateriaPrima.Actualizar(_ajuste, conZupla);

                //// genera los movimientos y detalles del ajuste
                foreach (DTOArticuloCantidad _detalle in pDetalles)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _detalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoMovimientoMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimientoMateriaPrima _movimientoEntradaMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMovimiento = 2,
                        IdAlmacen = pIdAlmacen,
                        IdTipoMateriaPrima = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Referencia = _ajuste.Id.ToString(),
                        Usuario = pUsuario,
                        CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrima,
                        IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoEntradaMateriaPrima, pConexion, pEnTransaccion);

                    invAjusteMateriaPrimaDetalle _ajusteDetalle = new invAjusteMateriaPrimaDetalle
                    {
                        IdAjusteMateriaPrima = MetodosAjusteMateriaPrima.BuscarPorCodigo(_ajuste.CodigoAjusteMateriaPrima, conZupla).Id,
                        IdMovimientoMateriaPrima = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoEntradaMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                    };
                    MetodosAjusteMateriaPrimaDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
                }

                //conZupla.CerrarTrasaccionZupla();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void GenerarAjusteMateriaPrimaDeSalida(int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            string _codigoAjusteMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
            //// genera el encabezado
            invAjusteMateriaPrima _ajuste = new invAjusteMateriaPrima
            {
                IdTipoMovimiento = 3,
                IdAlmacen = pIdAlmacen,
                Fecha = pFecha,
                Observacion = pObservacion,
                Aprobado = false,
                Usuario = pUsuario,
                CodigoAjusteMateriaPrima = _codigoAjusteMateriaPrima
            };
            MetodosAjusteMateriaPrima.Insertar(_ajuste, conZupla, pEnTransaccion);

            //// genera los movimientos detalles del ajuste
            foreach (DTOArticuloCantidad _detalle in pDetalles)
            {
                //// verifica si existe el lote indicado, de lo contrario, lo crea
                if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = _detalle.NumeroDeLote,
                        Usuario = pUsuario
                    }, conZupla);

                string _codigoMovimientoMateriaPrima = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimientoMateriaPrima _movimientoSalidaMateriaPrima = new invMovimientoMateriaPrima
                {
                    IdTipoMovimiento = 3,
                    IdAlmacen = pIdAlmacen,
                    IdTipoMateriaPrima = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Referencia = _ajuste.Id.ToString(),
                    Usuario = pUsuario,
                    CodigoMovimientoMateriaPrima = _codigoMovimientoMateriaPrima,
                    IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                };
                MetodosMovimientoMateriaPrima.Insertar(_movimientoSalidaMateriaPrima, pConexion, pEnTransaccion);

                invAjusteMateriaPrimaDetalle _ajusteDetalle = new invAjusteMateriaPrimaDetalle
                {
                    IdAjusteMateriaPrima = MetodosAjusteMateriaPrima.BuscarPorCodigo(_ajuste.CodigoAjusteMateriaPrima, conZupla).Id,
                    IdMovimientoMateriaPrima = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoSalidaMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                };
                MetodosAjusteMateriaPrimaDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
            }

            //conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarAjusteMateriaPrimaDeSalida(int pIdAjusteMateriaPrima, int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            //// elimina los datos anteriores de ajuste, ajusteDetalle y movimiento
            try
            {
                foreach (invAjusteMateriaPrimaDetalle _detalle in MetodosAjusteMateriaPrimaDetalle.BuscarPorAjusteMateriaPrima(pIdAjusteMateriaPrima, pConexion))
                {
                    MetodosMovimientoMateriaPrima.Borrar(_detalle.IdMovimientoMateriaPrima, pConexion);
                };
                MetodosAjusteMateriaPrimaDetalle.Borrar(pIdAjusteMateriaPrima, pConexion);

                //// actualiza el encabezado
                invAjusteMateriaPrima _ajuste = MetodosAjusteMateriaPrima.Buscar(pIdAjusteMateriaPrima, pConexion);
                _ajuste.Observacion = pObservacion;
                MetodosAjusteMateriaPrima.Actualizar(_ajuste, conZupla);

                //// genera los movimientos y detalles del ajuste
                foreach (DTOArticuloCantidad _detalle in pDetalles)
                {
                    //// verifica si existe el lote indicado, de lo contrario, lo crea
                    if (!ServicioInvLote.ExisteNumeroLote(_detalle.NumeroDeLote))
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _detalle.NumeroDeLote,
                            Usuario = pUsuario
                        }, conZupla);

                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimientoMateriaPrima _movimientoSalidaMateriaPrima = new invMovimientoMateriaPrima
                    {
                        IdTipoMovimiento = 3,
                        IdAlmacen = pIdAlmacen,
                        IdTipoMateriaPrima = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Referencia = _ajuste.Id.ToString(),
                        Usuario = pUsuario,
                        CodigoMovimientoMateriaPrima = _codigoMovimiento,
                        IdLote = _detalle.NumeroDeLote != "" ? MetodosLote.BuscarPorNumero(_detalle.NumeroDeLote, conZupla).Id : (int?)null
                    };
                    MetodosMovimientoMateriaPrima.Insertar(_movimientoSalidaMateriaPrima, pConexion, pEnTransaccion);

                    invAjusteMateriaPrimaDetalle _ajusteDetalle = new invAjusteMateriaPrimaDetalle
                    {
                        IdAjusteMateriaPrima = MetodosAjusteMateriaPrima.BuscarPorCodigo(_ajuste.CodigoAjusteMateriaPrima, conZupla).Id,
                        IdMovimientoMateriaPrima = MetodosMovimientoMateriaPrima.BuscarPorCodigo(_movimientoSalidaMateriaPrima.CodigoMovimientoMateriaPrima, conZupla).Id
                    };
                    MetodosAjusteMateriaPrimaDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
                }

                //conZupla.CerrarTrasaccionZupla();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void AprobarAjusteMateriaPrima(int pIdAjusteMateriaPrima, string pUsuarioQueAprueba, Conexion pConexion)
        {
            invAjusteMateriaPrima _ajuste = MetodosAjusteMateriaPrima.Buscar(pIdAjusteMateriaPrima, conZupla);
            _ajuste.UsuarioQueAprueba = pUsuarioQueAprueba;
            _ajuste.Usuario = pUsuarioQueAprueba;
            MetodosAjusteMateriaPrima.Aprobar(_ajuste, conZupla);

            foreach (invAjusteMateriaPrimaDetalle _detalle in MetodosAjusteMateriaPrimaDetalle.BuscarPorAjusteMateriaPrima(pIdAjusteMateriaPrima, pConexion))
            {
                invMovimientoMateriaPrima _movimientoMateriaPrima = MetodosMovimientoMateriaPrima.Buscar(_detalle.IdMovimientoMateriaPrima, pConexion);
                _movimientoMateriaPrima.UsuarioQueAprueba = pUsuarioQueAprueba;
                _movimientoMateriaPrima.Usuario = pUsuarioQueAprueba;
                MetodosMovimientoMateriaPrima.Aprobar(_movimientoMateriaPrima, pConexion);
            };

        }
    }
}