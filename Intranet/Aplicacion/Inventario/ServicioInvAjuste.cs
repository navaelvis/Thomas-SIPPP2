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
    /// Descripción breve de ServicioInvAjuste
    /// </summary>
    public partial class ServicioInvAjuste
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
        //private static Conexion conSysman = new Conexion("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=B:\\SYSman Base de datos\\SysMan_V7.smn", TipoBaseDatos.Access);

        public static void GenerarAjusteDeEntrada(int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            string _codigoAjuste = DateTime.Now.ToString("yyyyMMddHHmmssff");
            //// genera el encabezado
            invAjuste _ajuste = new invAjuste
            {
                IdTipoMovimiento = 2,
                IdAlmacen = pIdAlmacen,
                Fecha = pFecha,
                Observacion = pObservacion,
                Aprobado = false,
                Usuario = pUsuario,
                CodigoAjuste = _codigoAjuste
            };
            MetodosAjuste.Insertar(_ajuste, conZupla, pEnTransaccion);

            //// genera los movimientos detalles del ajuste
            foreach (DTOArticuloCantidad _detalle in pDetalles)
            {
                string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimiento _movimientoEntrada = new invMovimiento
                {
                    IdTipoMovimiento = 2,
                    IdAlmacen = pIdAlmacen,
                    IdArticulo = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Usuario = pUsuario,
                    CodigoMovimiento = _codigoMovimiento
                };
                MetodosMovimiento.Insertar(_movimientoEntrada, pConexion, pEnTransaccion);

                invAjusteDetalle _ajusteDetalle = new invAjusteDetalle
                {
                    IdAjuste = MetodosAjuste.BuscarPorCodigo(_ajuste.CodigoAjuste, conZupla).Id,
                    IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoEntrada.CodigoMovimiento, conZupla).Id
                };
                MetodosAjusteDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
            }

            //conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarAjusteDeEntrada(int pIdAjuste, int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            //// elimina los datos anteriores de ajuste, ajusteDetalle y movimiento
            try
            {
                foreach (invAjusteDetalle _detalle in MetodosAjusteDetalle.BuscarPorAjuste(pIdAjuste, pConexion))
                {
                    MetodosMovimiento.Borrar(_detalle.IdMovimiento, pConexion);
                };
                MetodosAjusteDetalle.Borrar(pIdAjuste, pConexion);

                //// actualiza el encabezado
                invAjuste _ajuste = MetodosAjuste.Buscar(pIdAjuste, pConexion);
                _ajuste.Observacion = pObservacion;
                _ajuste.Fecha = pFecha;
                _ajuste.IdAlmacen = pIdAlmacen;
                MetodosAjuste.Actualizar(_ajuste, conZupla);

                //// genera los movimientos y detalles del ajuste
                foreach (DTOArticuloCantidad _detalle in pDetalles)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoEntrada = new invMovimiento
                    {
                        IdTipoMovimiento = 2,
                        IdAlmacen = pIdAlmacen,
                        IdArticulo = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Usuario = pUsuario,
                        CodigoMovimiento = _codigoMovimiento
                    };
                    MetodosMovimiento.Insertar(_movimientoEntrada, pConexion, pEnTransaccion);

                    invAjusteDetalle _ajusteDetalle = new invAjusteDetalle
                    {
                        IdAjuste = MetodosAjuste.BuscarPorCodigo(_ajuste.CodigoAjuste, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoEntrada.CodigoMovimiento, conZupla).Id
                    };
                    MetodosAjusteDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
                }

                //conZupla.CerrarTrasaccionZupla();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void GenerarAjusteDeSalida(int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            string _codigoAjuste = DateTime.Now.ToString("yyyyMMddHHmmssff");
            //// genera el encabezado
            invAjuste _ajuste = new invAjuste
            {
                IdTipoMovimiento = 3,
                IdAlmacen = pIdAlmacen,
                Fecha = pFecha,
                Observacion = pObservacion,
                Aprobado = false,
                Usuario = pUsuario,
                CodigoAjuste = _codigoAjuste
            };
            MetodosAjuste.Insertar(_ajuste, conZupla, pEnTransaccion);

            //// genera los movimientos detalles del ajuste
            foreach (DTOArticuloCantidad _detalle in pDetalles)
            {
                string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                invMovimiento _movimientoSalida = new invMovimiento
                {
                    IdTipoMovimiento = 3,
                    IdAlmacen = pIdAlmacen,
                    IdArticulo = _detalle.IdArticulo,
                    Cantidad = _detalle.Cantidad,
                    Aprobado = false,
                    Fecha = pFecha,
                    Observacion = pObservacion,
                    Usuario = pUsuario,
                    CodigoMovimiento = _codigoMovimiento
                };
                MetodosMovimiento.Insertar(_movimientoSalida, pConexion, pEnTransaccion);

                invAjusteDetalle _ajusteDetalle = new invAjusteDetalle
                {
                    IdAjuste = MetodosAjuste.BuscarPorCodigo(_ajuste.CodigoAjuste, conZupla).Id,
                    IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoSalida.CodigoMovimiento, conZupla).Id
                };
                MetodosAjusteDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
            }

            //conZupla.CerrarTrasaccionZupla();
        }

        public static void ActualizarAjusteDeSalida(int pIdAjuste, int pIdAlmacen, DateTime pFecha, string pObservacion, List<DTOArticuloCantidad> pDetalles, string pUsuario, bool pEnTransaccion, Conexion pConexion)
        {
            //conZupla.IniciarTransaccionZupla();

            //// elimina los datos anteriores de ajuste, ajusteDetalle y movimiento
            try
            {
                foreach (invAjusteDetalle _detalle in MetodosAjusteDetalle.BuscarPorAjuste(pIdAjuste, pConexion))
                {
                    MetodosMovimiento.Borrar(_detalle.IdMovimiento, pConexion);
                };
                MetodosAjusteDetalle.Borrar(pIdAjuste, pConexion);

                //// actualiza el encabezado
                invAjuste _ajuste = MetodosAjuste.Buscar(pIdAjuste, pConexion);
                _ajuste.Fecha = pFecha;
                _ajuste.IdAlmacen = pIdAlmacen;
                _ajuste.Observacion = pObservacion;
                MetodosAjuste.Actualizar(_ajuste, conZupla);

                //// genera los movimientos y detalles del ajuste
                foreach (DTOArticuloCantidad _detalle in pDetalles)
                {
                    string _codigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff");
                    invMovimiento _movimientoSalida = new invMovimiento
                    {
                        IdTipoMovimiento = 3,
                        IdAlmacen = pIdAlmacen,
                        IdArticulo = _detalle.IdArticulo,
                        Cantidad = _detalle.Cantidad,
                        Aprobado = false,
                        Fecha = pFecha,
                        Observacion = pObservacion,
                        Usuario = pUsuario,
                        CodigoMovimiento = _codigoMovimiento
                    };
                    MetodosMovimiento.Insertar(_movimientoSalida, pConexion, pEnTransaccion);

                    invAjusteDetalle _ajusteDetalle = new invAjusteDetalle
                    {
                        IdAjuste = MetodosAjuste.BuscarPorCodigo(_ajuste.CodigoAjuste, conZupla).Id,
                        IdMovimiento = MetodosMovimiento.BuscarPorCodigo(_movimientoSalida.CodigoMovimiento, conZupla).Id
                    };
                    MetodosAjusteDetalle.Insertar(_ajusteDetalle, conZupla, pEnTransaccion);
                }

                //conZupla.CerrarTrasaccionZupla();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void AprobarAjuste(int pIdAjuste, string pUsuarioQueAprueba, Conexion pConexion)
        {
            invAjuste _ajuste = MetodosAjuste.Buscar(pIdAjuste, conZupla);
            _ajuste.UsuarioQueAprueba = pUsuarioQueAprueba;
            _ajuste.Usuario = pUsuarioQueAprueba;
            MetodosAjuste.Aprobar(_ajuste, conZupla);

            foreach (invAjusteDetalle _detalle in MetodosAjusteDetalle.BuscarPorAjuste(pIdAjuste, pConexion))
            {
                invMovimiento _movimiento = MetodosMovimiento.Buscar(_detalle.IdMovimiento, pConexion);
                _movimiento.UsuarioQueAprueba = pUsuarioQueAprueba;
                _movimiento.Usuario = pUsuarioQueAprueba;
                MetodosMovimiento.Aprobar(_movimiento, pConexion);
            };

        }
    }
}