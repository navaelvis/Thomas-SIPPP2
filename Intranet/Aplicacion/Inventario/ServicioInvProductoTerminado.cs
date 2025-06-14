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
    /// Descripción breve de ServicioInvProductoTerminado
    /// </summary>
    public partial class ServicioInvProductoTerminado
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [Obsolete("Usar sin pCodigoDeAlmacen")]
        public static bool GenerarMovimientoProductoTerminadoAprobadoDeEntradaPorProduccion(
            string pCodigoDeAlmacen, string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pNumeroDeLote, string pUsuario)
        {
            invAlmacen _almacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacen, conZupla);
            invPasillo _pasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDeAlmacen, conZupla);
            invNivel _nivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla);
            invPosicion _posicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla);

            invExistencia _existencia = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}{3}", _almacen.CodigoAlmacen, _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el movimiento
            invMovimientoProductoTerminado _movimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacen.Id,
                IdPasillo = _pasillo.Id,
                IdNivel = _nivel.Id,
                IdPosicion = _posicion.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}{3}", _almacen.CodigoAlmacen, _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = pNumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 18
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimiento, conZupla, true);

            //// registra la existencia
            if (_existencia == null)
            {
                _existencia = new invExistencia
                {
                    IdProducto = pIdProducto,
                    Ubicacion = string.Format("{0}{1}{2}{3}", _almacen.CodigoAlmacen, _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                    IdEstibado = _estibado.Id,
                    Completa = pEstibaCompleta,
                    NumeroDeLote = pNumeroDeLote,
                    Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad
                };
                MetodosExistencia.Insertar(_existencia, conZupla, true);
            }
            else
            {
                if (_existencia.IdProducto != pIdProducto || _existencia.IdEstibado != pIdEstibado)
                {
                    conZupla.CancelarTransaccionZupla();
                    return false;
                }
                else
                {
                    _existencia.Cantidad += pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad;
                    _existencia.Completa = pEstibaCompleta;
                    _existencia.NumeroDeLote = pNumeroDeLote;
                    MetodosExistencia.Actualizar(_existencia, conZupla, true);
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarMovimientoProductoTerminadoAprobadoDeEntradaPorProduccion(
            string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pNumeroDeLote, string pUsuario)
        {
            invPasillo _pasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDePasillo.Substring(0, 3), conZupla);
            if (!_pasillo.Activo)
                throw new Exception("El pasillo esta inhabilitado para almacenar producto.");

            invAlmacen _almacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDePasillo.Substring(0, 3), conZupla);
            invNivel _nivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla);
            invPosicion _posicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla);
            if(_posicion.CodigoDePosicion == "E01" && new string[] { "A03P36", "A03P37", "A03P38", "A03P48" }.Contains(_pasillo.CodigoDePasillo) ||
                _posicion.CodigoDePosicion == "E02" && new string[] { "A03P48" }.Contains(_pasillo.CodigoDePasillo)
                )
                throw new Exception("La posición esta inhabilitada para almacenar producto.");

            invExistencia _existencia = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}", _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el movimiento
            invMovimientoProductoTerminado _movimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacen.Id,
                IdPasillo = _pasillo.Id,
                IdNivel = _nivel.Id,
                IdPosicion = _posicion.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}", _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = pNumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 18
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimiento, conZupla, true);

            //// registra la existencia
            if (_existencia == null)
            {
                _existencia = new invExistencia
                {
                    IdProducto = pIdProducto,
                    Ubicacion = string.Format("{0}{1}{2}", _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                    IdEstibado = _estibado.Id,
                    Completa = pEstibaCompleta,
                    NumeroDeLote = pNumeroDeLote,
                    Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad
                };
                MetodosExistencia.Insertar(_existencia, conZupla, true);
            }
            else
            {
                if (_existencia.IdProducto != pIdProducto || _existencia.IdEstibado != pIdEstibado)
                {
                    conZupla.CancelarTransaccionZupla();
                    return false;
                }
                else
                {
                    _existencia.Cantidad += pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad;
                    _existencia.Completa = pEstibaCompleta;
                    _existencia.NumeroDeLote = pNumeroDeLote;
                    MetodosExistencia.Actualizar(_existencia, conZupla, true);
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        [Obsolete("Usar sin pCodigoDeAlmacen")]
        public static bool GenerarMovimientoProductoTerminadoAprobadoDeDespacho(
            string pCodigoDeAlmacen, string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pNumeroDeLote, string pUsuario)
        {
            invAlmacen _almacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacen, conZupla);
            invPasillo _pasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDeAlmacen, conZupla);
            invNivel _nivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla);
            invPosicion _posicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla);

            invExistencia _existencia = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}{3}", _almacen.CodigoAlmacen, _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el movimiento
            invMovimientoProductoTerminado _movimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacen.Id,
                IdPasillo = _pasillo.Id,
                IdNivel = _nivel.Id,
                IdPosicion = _posicion.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}{3}", _almacen.CodigoAlmacen, _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = pNumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 19
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimiento, conZupla, true);

            //// registra la existencia
            if (_existencia.IdProducto != pIdProducto || _existencia.IdEstibado != pIdEstibado)
            {
                conZupla.CancelarTransaccionZupla();
                return false;
            }
            else
            {
                if (pEstibaCompleta)
                    MetodosExistencia.Borrar(_existencia.Id, conZupla, true);
                else
                {
                    _existencia.Cantidad -= pCantidad;
                    _existencia.NumeroDeLote = pNumeroDeLote;
                    _existencia.Completa = _estibado.CajasPorEstiba == pCantidad;
                    if (_existencia.Cantidad == 0)
                        MetodosExistencia.Borrar(_existencia.Id, conZupla, true);
                    else
                        MetodosExistencia.Actualizar(_existencia, conZupla, true);
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarMovimientoProductoTerminadoAprobadoDeDespacho(
            string pCodigoDePasillo, string pCodigoDeNivel, string pCodigoDePosicion, int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pNumeroDeLote, string pUsuario)
        {
            invAlmacen _almacen = MetodosAlmacen.BuscarPorCodigo(pCodigoDePasillo.Substring(0, 3), conZupla);
            invPasillo _pasillo = MetodosPasillo.BuscarPorCodigo(pCodigoDePasillo, pCodigoDePasillo.Substring(0, 3), conZupla);
            invNivel _nivel = MetodosNivel.BuscarPorCodigo(pCodigoDeNivel, conZupla);
            invPosicion _posicion = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicion, conZupla);

            invExistencia _existencia = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}", _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el movimiento
            invMovimientoProductoTerminado _movimiento = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacen.Id,
                IdPasillo = _pasillo.Id,
                IdNivel = _nivel.Id,
                IdPosicion = _posicion.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}", _pasillo.CodigoDePasillo, _nivel.CodigoDeNivel, _posicion.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = pNumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 19
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimiento, conZupla, true);

            //// registra la existencia
            if (_existencia.IdProducto != pIdProducto || _existencia.IdEstibado != pIdEstibado)
            {
                conZupla.CancelarTransaccionZupla();
                return false;
            }
            else
            {
                if (pEstibaCompleta)
                    MetodosExistencia.Borrar(_existencia.Id, conZupla, true);
                else
                {
                    _existencia.Cantidad -= pCantidad;
                    _existencia.NumeroDeLote = pNumeroDeLote;
                    _existencia.Completa = _estibado.CajasPorEstiba == pCantidad;
                    if (_existencia.Cantidad == 0)
                        MetodosExistencia.Borrar(_existencia.Id, conZupla, true);
                    else
                        MetodosExistencia.Actualizar(_existencia, conZupla, true);
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        [Obsolete("Usar sin pCodigoDeAlmacen")]
        public static bool GenerarMovimientoProductoTerminadoAprobadoDeTraslado(
            string pCodigoDeAlmacenOrigen, string pCodigoDePasilloOrigen, string pCodigoDeNivelOrigen, string pCodigoDePosicionOrigen,
            string pCodigoDeAlmacenDestino, string pCodigoDePasilloDestino, string pCodigoDeNivelDestino, string pCodigoDePosicionDestino,
            int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pUsuario)
        {
            invAlmacen _almacenOrigen = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacenOrigen, conZupla);
            invPasillo _pasilloOrigen = MetodosPasillo.BuscarPorCodigo(pCodigoDePasilloOrigen, pCodigoDeAlmacenOrigen, conZupla);
            invNivel _nivelOrigen = MetodosNivel.BuscarPorCodigo(pCodigoDeNivelOrigen, conZupla);
            invPosicion _posicionOrigen = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicionOrigen, conZupla);

            invAlmacen _almacenDestino = MetodosAlmacen.BuscarPorCodigo(pCodigoDeAlmacenDestino, conZupla);
            invPasillo _pasilloDestino = MetodosPasillo.BuscarPorCodigo(pCodigoDePasilloDestino, pCodigoDeAlmacenDestino, conZupla);
            invNivel _nivelDestino = MetodosNivel.BuscarPorCodigo(pCodigoDeNivelDestino, conZupla);
            invPosicion _posicionDestino = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicionDestino, conZupla);

            invExistencia _existenciaOrigen = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}{3}", _almacenOrigen.CodigoAlmacen, _pasilloOrigen.CodigoDePasillo, _nivelOrigen.CodigoDeNivel, _posicionOrigen.CodigoDePosicion), conZupla);
            invExistencia _existenciaDestino = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}{3}", _almacenDestino.CodigoAlmacen, _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el traslado de salida
            invMovimientoProductoTerminado _movimientoTrasladoDeSalida = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacenOrigen.Id,
                IdPasillo = _pasilloOrigen.Id,
                IdNivel = _nivelOrigen.Id,
                IdPosicion = _posicionOrigen.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}{3}", _almacenOrigen.CodigoAlmacen, _pasilloOrigen.CodigoDePasillo, _nivelOrigen.CodigoDeNivel, _posicionOrigen.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = _existenciaOrigen.NumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 12
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimientoTrasladoDeSalida, conZupla, true);

            //// registra el traslado de entrada
            invMovimientoProductoTerminado _movimientoTrasladoDeEntrada = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacenDestino.Id,
                IdPasillo = _pasilloDestino.Id,
                IdNivel = _nivelDestino.Id,
                IdPosicion = _posicionDestino.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}{3}", _almacenDestino.CodigoAlmacen, _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = _existenciaOrigen.NumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 11
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimientoTrasladoDeEntrada, conZupla, true);

            //// registra la existencia
            if (_existenciaOrigen.IdProducto != pIdProducto || _existenciaOrigen.IdEstibado != pIdEstibado)
            {
                conZupla.CancelarTransaccionZupla();
                return false;
            }
            else
            {
                if (pEstibaCompleta)
                {
                    MetodosExistencia.Borrar(_existenciaOrigen.Id, conZupla, true);
                    if (_existenciaDestino == null)
                    {
                        _existenciaOrigen.Ubicacion = string.Format("{0}{1}{2}{3}", _almacenDestino.CodigoAlmacen, _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion);
                        MetodosExistencia.Insertar(_existenciaOrigen, conZupla, true);
                    }
                    else
                    {
                        _existenciaDestino.Cantidad += pCantidad;
                        _existenciaDestino.Completa = _estibado.CajasPorEstiba == pCantidad;
                        _existenciaDestino.NumeroDeLote = _existenciaOrigen.NumeroDeLote;
                        MetodosExistencia.Actualizar(_existenciaDestino, conZupla, true);
                    }
                }
                else
                {
                    _existenciaOrigen.Cantidad -= pCantidad;
                    _existenciaOrigen.Completa = _estibado.CajasPorEstiba == pCantidad;
                    if (_existenciaOrigen.Cantidad == 0)
                        MetodosExistencia.Borrar(_existenciaOrigen.Id, conZupla, true);
                    else
                        MetodosExistencia.Actualizar(_existenciaOrigen, conZupla, true);

                    if (_existenciaDestino == null)
                    {
                        _existenciaOrigen.Cantidad += pCantidad;
                        _existenciaOrigen.Ubicacion = string.Format("{0}{1}{2}{3}", _almacenDestino.CodigoAlmacen, _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion);
                        MetodosExistencia.Insertar(_existenciaOrigen, conZupla, true);
                    }
                    else
                    {
                        _existenciaDestino.Cantidad += pCantidad;
                        _existenciaDestino.Completa = _estibado.CajasPorEstiba == pCantidad;
                        _existenciaDestino.NumeroDeLote = _existenciaOrigen.NumeroDeLote;
                        MetodosExistencia.Actualizar(_existenciaDestino, conZupla, true);
                    }
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarMovimientoProductoTerminadoAprobadoDeTraslado(
            string pCodigoDePasilloOrigen, string pCodigoDeNivelOrigen, string pCodigoDePosicionOrigen,
            string pCodigoDePasilloDestino, string pCodigoDeNivelDestino, string pCodigoDePosicionDestino,
            int pIdProducto, int pIdEstibado, bool pEstibaCompleta, int pCantidad, string pUsuario)
        {
            invAlmacen _almacenOrigen = MetodosAlmacen.BuscarPorCodigo(pCodigoDePasilloOrigen.Substring(0, 3), conZupla);
            invPasillo _pasilloOrigen = MetodosPasillo.BuscarPorCodigo(pCodigoDePasilloOrigen, pCodigoDePasilloOrigen.Substring(0, 3), conZupla);
            invNivel _nivelOrigen = MetodosNivel.BuscarPorCodigo(pCodigoDeNivelOrigen, conZupla);
            invPosicion _posicionOrigen = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicionOrigen, conZupla);

            invAlmacen _almacenDestino = MetodosAlmacen.BuscarPorCodigo(pCodigoDePasilloDestino.Substring(0, 3), conZupla);
            invPasillo _pasilloDestino = MetodosPasillo.BuscarPorCodigo(pCodigoDePasilloDestino, pCodigoDePasilloDestino.Substring(0, 3), conZupla);
            invNivel _nivelDestino = MetodosNivel.BuscarPorCodigo(pCodigoDeNivelDestino, conZupla);
            invPosicion _posicionDestino = MetodosPosicion.BuscarPorCodigo(pCodigoDePosicionDestino, conZupla);

            invExistencia _existenciaOrigen = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}", _pasilloOrigen.CodigoDePasillo, _nivelOrigen.CodigoDeNivel, _posicionOrigen.CodigoDePosicion), conZupla);
            invExistencia _existenciaDestino = MetodosExistencia.BuscarPorUbicacion(string.Format("{0}{1}{2}", _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion), conZupla);
            invEstibado _estibado = MetodosEstibado.Buscar(pIdEstibado, conZupla);

            conZupla.IniciarTransaccionZupla();

            //// registra el traslado de salida
            invMovimientoProductoTerminado _movimientoTrasladoDeSalida = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacenOrigen.Id,
                IdPasillo = _pasilloOrigen.Id,
                IdNivel = _nivelOrigen.Id,
                IdPosicion = _posicionOrigen.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}", _pasilloOrigen.CodigoDePasillo, _nivelOrigen.CodigoDeNivel, _posicionOrigen.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = _existenciaOrigen.NumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 12
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimientoTrasladoDeSalida, conZupla, true);

            //// registra el traslado de entrada
            invMovimientoProductoTerminado _movimientoTrasladoDeEntrada = new invMovimientoProductoTerminado
            {
                IdAlmacen = _almacenDestino.Id,
                IdPasillo = _pasilloDestino.Id,
                IdNivel = _nivelDestino.Id,
                IdPosicion = _posicionDestino.Id,
                IdProducto = pIdProducto,
                IdEstibado = _estibado.Id,
                Ubicacion = string.Format("{0}{1}{2}", _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion),
                Completa = pEstibaCompleta,
                Cantidad = pEstibaCompleta ? _estibado.CajasPorEstiba : pCantidad,
                NumeroDeLote = _existenciaOrigen.NumeroDeLote,
                CodigoMovimiento = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                IdTipoDeMovimiento = 11
            };
            MetodosMovimientoProductoTerminado.Insertar(_movimientoTrasladoDeEntrada, conZupla, true);

            //// registra la existencia
            if (_existenciaOrigen.IdProducto != pIdProducto || _existenciaOrigen.IdEstibado != pIdEstibado)
            {
                conZupla.CancelarTransaccionZupla();
                return false;
            }
            else
            {
                if (pEstibaCompleta)
                {
                    MetodosExistencia.Borrar(_existenciaOrigen.Id, conZupla, true);
                    if (_existenciaDestino == null)
                    {
                        _existenciaOrigen.Ubicacion = string.Format("{0}{1}{2}", _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion);
                        MetodosExistencia.Insertar(_existenciaOrigen, conZupla, true);
                    }
                    else
                    {
                        _existenciaDestino.Cantidad += pCantidad;
                        _existenciaDestino.Completa = _estibado.CajasPorEstiba == pCantidad;
                        _existenciaDestino.NumeroDeLote = _existenciaOrigen.NumeroDeLote;
                        MetodosExistencia.Actualizar(_existenciaDestino, conZupla, true);
                    }
                }
                else
                {
                    _existenciaOrigen.Cantidad -= pCantidad;
                    _existenciaOrigen.Completa = _estibado.CajasPorEstiba == pCantidad;
                    if (_existenciaOrigen.Cantidad == 0)
                        MetodosExistencia.Borrar(_existenciaOrigen.Id, conZupla, true);
                    else
                        MetodosExistencia.Actualizar(_existenciaOrigen, conZupla, true);

                    if (_existenciaDestino == null)
                    {
                        _existenciaOrigen.Cantidad += pCantidad;
                        _existenciaOrigen.Ubicacion = string.Format("{0}{1}{2}", _pasilloDestino.CodigoDePasillo, _nivelDestino.CodigoDeNivel, _posicionDestino.CodigoDePosicion);
                        MetodosExistencia.Insertar(_existenciaOrigen, conZupla, true);
                    }
                    else
                    {
                        _existenciaDestino.Cantidad += pCantidad;
                        _existenciaDestino.Completa = _estibado.CajasPorEstiba == pCantidad;
                        _existenciaDestino.NumeroDeLote = _existenciaOrigen.NumeroDeLote;
                        MetodosExistencia.Actualizar(_existenciaDestino, conZupla, true);
                    }
                }
            }

            conZupla.CerrarTrasaccionZupla();

            return true;
        }

        public static bool GenerarRegistroDeConteo(string pUbicacion, int pIdProducto, int pCantidad, string pLote, string pUsuario)
        {
            List<invTeorico> _teoricos = MetodosTeorico.ObtenerTodos(conZupla);

            invTeorico _teorico = _teoricos.First(teo => teo.CodigoDeUbicacionTeorico == pUbicacion && teo.IdProductoTeorico == pIdProducto);

            if(_teorico != null)
            {
                _teorico.IdProductoFisico = pIdProducto;
                _teorico.CantidadFisico = pCantidad;
                _teorico.NumeroDeLoteTeorico = pLote;
                _teorico.Usuario = pUsuario;

                return MetodosTeorico.Actualizar(_teorico, conZupla);
            }
            else
            {
                _teorico = new invTeorico
                {
                    CodigoDeUbicacionTeorico = pUbicacion,
                    IdProductoTeorico = pIdProducto,
                    CantidadTeorico = 0,
                    IdProductoFisico = pIdProducto,
                    CantidadFisico = pCantidad,
                    NumeroDeLoteTeorico = pLote,
                    Usuario = pUsuario,
                };

                return MetodosTeorico.Insertar(_teorico, conZupla, false);
            }
        }

        public static List<DTOPasillos> ObtenerPasillosParaRegistrarMovimimientos(int pIdAlmacen)
        {
            List<DTOPasillos> _pasillosParaRegistros = new List<DTOPasillos>();

            List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen == pIdAlmacen).ToList();
            List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            foreach (invPasillo _pasillo in _pasillos)
            {
                foreach (invNivel _nivel in _niveles)
                {
                    foreach (invPosicion _posicion in _posiciones)
                    {
                        _pasillosParaRegistros.Add(new DTOPasillos
                        {
                            CodigoDePasillo = _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
                            IdPasillo = _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
                        });
                    }
                }
            }

            return _pasillosParaRegistros;
        }

        public static List<DTOPasillos> ObtenerPasillosParaRegistrarMovimimientosPorNivel(int pIdAlmacen)
        {
            List<DTOPasillos> _pasillosParaRegistros = new List<DTOPasillos>();

            List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen == pIdAlmacen).ToList();
            List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            foreach (invPasillo _pasillo in _pasillos)
            {
                foreach (invNivel _nivel in _niveles)
                {
                    _pasillosParaRegistros.Add(new DTOPasillos
                    {
                        CodigoDePasillo = _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel,
                        IdPasillo = _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel
                    });
                }
            }

            return _pasillosParaRegistros;
        }
    }
}