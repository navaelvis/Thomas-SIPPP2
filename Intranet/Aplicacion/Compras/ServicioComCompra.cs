using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Compras;
using Transversal.DTOs.Inventario;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Aplicacion.Compras
{
    /// <summary>
    /// Descripción breve de ServicioComCompra
    /// </summary>
    public partial class ServicioComCompra
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static void GenerarEvaluacion(int pIdAspecto, int pCalificacion, comRecepcion pRecepcion, bool pEnTransaccion)
        {
            invArticulo _articulo = MetodosArticulo.BuscarPorCodigo(pRecepcion.CodigoArticulo, conZupla);
            comAspectoTipoProveedor _aspectoTipoProveedor = MetodosAspectoTipoProveedor.BuscarPorIdAspecto(pIdAspecto, conZupla).First(asp => asp.IdTipoProveedor == _articulo.IdTipoProveedor);

            comEvaluacion _evaluacion = new comEvaluacion
            {
                IdAspecto = pIdAspecto,
                Calificacion = pCalificacion,
                PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico,
                IdOrdenCompra = pRecepcion.IdOrdenCompra,
                NumeroItem = pRecepcion.NumeroItem,
                FechaCreacion = DateTime.Now,
                Usuario = pRecepcion.Usuario
            };

            List<comEvaluacion> _evaluacionesParaElNumeroItem = MetodosEvaluacion.BuscarPorIdOrdenCompraNumeroItem(_evaluacion.IdOrdenCompra.Value, _evaluacion.NumeroItem, conZupla);
            if (_evaluacionesParaElNumeroItem.Any(eva => eva.IdAspecto == _evaluacion.IdAspecto))
            {
                _evaluacion.Id = _evaluacionesParaElNumeroItem.Where(eva => eva.IdAspecto == _evaluacion.IdAspecto).Single().Id;
                _evaluacion.PesoEspecifico = _aspectoTipoProveedor.PesoEspecifico;
                MetodosEvaluacion.Actualizar(_evaluacion, conZupla, pEnTransaccion);
            }
            else
                MetodosEvaluacion.Insertar(_evaluacion, conZupla, pEnTransaccion);
        }

        public static void RecibirItem(comOrdenCompraDetalle pDetalle, decimal pCantidad, bool pEnTransaccion)
        {
            pDetalle.CantidadRecibida += pCantidad;
            MetodosOrdenCompraDetalle.Actualizar(pDetalle, conZupla, pEnTransaccion);
        }

        public static bool GenerarActualizarOrdenDeCompra(ref comOrdenCompra oc, List<comOrdenCompraDetalle> detalle)
        {
            if (oc.Id == 0)
            {
                int correlativo = MetodosOrdenCompra.BuscarCorrelativoSiguiente(conZupla);
                correlativo = correlativo <= 6000 ? 6001 : correlativo;
                oc.NumeroOrdenCompra = correlativo.ToString().PadLeft(6, '0');
                oc.Correlativo = correlativo;
                oc.CodigoOrdenCompra = DateTime.Now.ToString("yyyyMMddHHmmss") + oc.IdProveedor.ToString();
                if (MetodosOrdenCompra.Insertar(oc, conZupla))
                {
                    oc = MetodosOrdenCompra.BuscarPorCodigoOrdenCompra(oc.CodigoOrdenCompra, conZupla);
                    foreach (comOrdenCompraDetalle item in detalle)
                    {
                        item.IdOrdenCompra = oc.Id;

                        MetodosOrdenCompraDetalle.Insertar(item, conZupla);
                    }
                }
                else
                    return false;
            }
            else
            {
                if (MetodosOrdenCompra.Actualizar(oc, conZupla))
                {
                    MetodosOrdenCompraDetalle.BorrarPorIdOrdenCompra(oc.Id, conZupla);
                    foreach (comOrdenCompraDetalle _detalle in detalle)
                    {
                        _detalle.IdOrdenCompra = oc.Id;
                        MetodosOrdenCompraDetalle.Insertar(_detalle, conZupla);
                    }
                }
                else
                    return false;
            }

            if (oc.Completa) Utilidades.EnviarCorreoDeOrdenDeCompraNueva(
                 "eapedraja@zupla.com.ve",
                 oc.Id.ToString(),
                 oc.NumeroOrdenCompra,
                 oc.Solictante,
                 MetodosProveedor.Buscar(oc.IdProveedor, conZupla).NombreProveedor,
                 string.Format("{0:n2}", detalle.Sum(det => MetodosArticulo.Buscar(det.IdArticulo, conZupla).Excento ? (det.PrecioUnitario * (double)det.Cantidad) :
                 (det.PrecioUnitario * (double)det.Cantidad) * (1 + (double)(MetodosImpuesto.ObtenerTodos(conZupla).OrderByDescending(fec => fec.Vigencia).First().Valor) / 100))),
                 oc.Observacion
                 );

            return true;
        }

        public static bool AprobarOrdenDeCompra(string pIdOrdenDeCompra, string pUsuario)
        {
            bool _resp = false;
            try
            {
                MetodosOrdenCompra.Aprobar(pIdOrdenDeCompra, pUsuario, conZupla);
                
                //// actualiza el precio de referencia de los artículos de la orden
                foreach (comOrdenCompraDetalle _detallesOrdenCompra in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(int.Parse(pIdOrdenDeCompra), conZupla))
                {
                    MetodosArticulo.ActualizarPrecioRefecencia(_detallesOrdenCompra.IdArticulo, _detallesOrdenCompra.PrecioUnitario, conZupla);
                }

                _resp = true;
            }
            catch
            {
                _resp = false;
            }
            return _resp;
        }

        public static bool AprobarOrdenDeCompra(int pIdOrdenDeCompra, string pUsuario)
        {
            bool _resp = false;
            try
            {
                MetodosOrdenCompra.Aprobar(pIdOrdenDeCompra, pUsuario);

                //// actualiza el precio de referencia de los artículos de la orden
                foreach (comOrdenCompraDetalle _detallesOrdenCompra in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(pIdOrdenDeCompra, conZupla))
                {
                    MetodosArticulo.ActualizarPrecioRefecencia(_detallesOrdenCompra.IdArticulo, _detallesOrdenCompra.PrecioUnitario, conZupla);
                }

                _resp = true;
            }
            catch
            {
                _resp = false;
            }
            return _resp;
        }

        public static bool GenerarActualizarRequisicionDeCompra(ref comRequisicionDeCompra pRequisicionDeCompra, List<comRequisicionDeCompraDetalle> pRequisicionDeCompraDetalles)
        {
            if (pRequisicionDeCompra.Id == 0)
            {
                pRequisicionDeCompra.Correlativo = MetodosRequisicionDeCompra.BuscarCorrelativoSiguiente(conZupla);
                if (MetodosRequisicionDeCompra.Insertar(pRequisicionDeCompra, conZupla))
                {
                    pRequisicionDeCompra = MetodosRequisicionDeCompra.BuscarPorCodigoRequisicionDeCompra(pRequisicionDeCompra.CodigoRequisicionDeCompra, conZupla);
                    foreach (comRequisicionDeCompraDetalle _detalle in pRequisicionDeCompraDetalles)
                    {
                        _detalle.IdRequisicion = pRequisicionDeCompra.Id;

                        MetodosRequisicionDeCompraDetalle.Insertar(_detalle, conZupla);
                    }
                }
                else
                    return false;
            }
            else
            {
                if (MetodosRequisicionDeCompra.Actualizar(pRequisicionDeCompra, conZupla))
                {
                    MetodosRequisicionDeCompraDetalle.BorrarPorIdRequisicionDeCompra(pRequisicionDeCompra.Id, conZupla);
                    foreach (comRequisicionDeCompraDetalle _detalle in pRequisicionDeCompraDetalles)
                    {
                        _detalle.IdRequisicion = pRequisicionDeCompra.Id;
                        MetodosRequisicionDeCompraDetalle.Insertar(_detalle, conZupla);
                    }
                }
                else
                    return false;
            }

            return true;
        }

        public static bool AprobarRequisicionDeCompra(string pIdRequisicionDeCompra, string pUsuario)
        {
            bool _resp = false;
            try
            {
                MetodosRequisicionDeCompra.Aprobar(pIdRequisicionDeCompra, pUsuario, conZupla);

                _resp = true;
            }
            catch
            {
                _resp = false;
            }
            return _resp;
        }

        public static List<DTOOrdenDeCompraParaAprobar> ObtenerOrdenesPorAprobar()
        {
            List<comOrdenCompra> ordenesPorAprobar = MetodosOrdenCompra.BuscarOrdenesPorAprobar(conZupla).Where(oc => !oc.Cancelada).OrderByDescending(oc => oc.NumeroOrdenCompra).ToList();
            List<comOrdenCompraDetalle> detalles = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(ordenesPorAprobar.Select(oc => oc.Id).ToList());
            List<comProveedor> proveedores = MetodosProveedor.ObtenerTodos();

            List<DTOOrdenDeCompraParaAprobar> dtos = new List<DTOOrdenDeCompraParaAprobar>();
                dtos.AddRange(
                    ordenesPorAprobar.Select(oc => new DTOOrdenDeCompraParaAprobar
                    {
                        Id = oc.Id,
                        Fecha = oc.Fecha,
                        NumeroDeOC = oc.NumeroOrdenCompra,
                        Observacion = oc.Observacion,
                        Proveedor = proveedores.First(pro => pro.Id == oc.IdProveedor).NombreProveedor,
                        Total = Math.Round(detalles.Where(det => det.IdOrdenCompra == oc.Id).Sum(det => (double)det.Cantidad * det.PrecioUnitario), 2)
                    })
                    );

            return dtos;
        }

        public static DTOOrdenDeCompra BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden(string numeroDeOrdenDeCompra)
        {
            DTOOrdenDeCompra oc = new DTOOrdenDeCompra();

            comOrdenCompra ordenDeCompra = MetodosOrdenCompra.BuscarPorNumeroOrdenCompra(numeroDeOrdenDeCompra);
            if (ordenDeCompra.Aprobada)
                return null;

            List<comOrdenCompraDetalle> detalle = MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(ordenDeCompra.Id);
            List<invArticulo> articulos = MetodosArticulo.ObtenerTodos();
            comProveedor proveedor = MetodosProveedor.Buscar(ordenDeCompra.IdProveedor);
            List<comTipoProveedor> tiposDeProveedor = MetodosTipoProveedor.ObtenerTodos();

            oc.Id = ordenDeCompra.Id;
            oc.NumeroDeOrdenDeCompra = ordenDeCompra.NumeroOrdenCompra;
            oc.NumeroDeCotizacion = ordenDeCompra.NumeroDeCotizacion;
            oc.IdProveedor = ordenDeCompra.IdProveedor;
            oc.Proveedor = proveedor.NombreProveedor;
            oc.Rif = proveedor.Rif;
            oc.Direccion = proveedor.Direccion;
            oc.Telefono = proveedor.Telefonos;
            oc.PersonaDeContacto = MetodosContacto.ObtenerTodos().Where(con => con.IdProveedor == proveedor.Id).FirstOrDefault()?.NombreContacto;
            oc.IdGrupoDeProveedor = ordenDeCompra.IdGrupoProveedor.Value;
            oc.GrupoDeProveedor = MetodosGrupoProveedor.Buscar(ordenDeCompra.IdGrupoProveedor.Value).CodigoGrupoProveedor;
            oc.TasaDeCambio = ordenDeCompra.TasaDeCambio;
            oc.Observacion = ordenDeCompra.Observacion;
            oc.Solicitante = ordenDeCompra.Solictante;
            oc.Completa = ordenDeCompra.Completa;
            oc.AlicuotaDeIVA = MetodosImpuesto.ObtenerTodos().OrderByDescending(imp => imp.Vigencia).First().Valor;
            
            foreach (comOrdenCompraDetalle item in detalle)
            {
                DTOArticuloParaOrdenDeCompra dto = new DTOArticuloParaOrdenDeCompra();
                dto.NumeroDeItem = item.NumeroItem;
                dto.IdArticulo = item.IdArticulo;
                dto.CodigoDeArticulo = articulos.First(art => art.Id == item.IdArticulo).CodigoArticulo;
                dto.Descripcion = articulos.First(art => art.Id == item.IdArticulo).Descripcion;
                dto.Excento = articulos.First(art => art.Id == item.IdArticulo).Excento;
                dto.MultiplicadorDePrecio = articulos.First(art => art.Id == item.IdArticulo).MultiplicadorDePrecio;
                dto.Cantidad = item.Cantidad;
                dto.IdGrupoDeProveedor = tiposDeProveedor.First(tip => tip.Id == articulos.First(art => art.Id == item.IdArticulo).IdTipoProveedor).IdGrupoProveedor.Value;
                dto.Precio = (decimal)item.PrecioUnitario;

                oc.Articulos.Add(dto);
            }

            return oc;
        }

        public static bool CerrarOrdenDeCompra(int idOrdenDeCompra, string motivoDeCierre, string usuario)
        {
            return MetodosOrdenCompra.Cerrar(idOrdenDeCompra, motivoDeCierre, usuario);
        }

        public static List<DTOOrdenDeCompraParaAprobar> ObtenerOrdenesEnProceso()
        {
            List<DTOOrdenDeCompraParaAprobar> ordenes = new List<DTOOrdenDeCompraParaAprobar>();

            List<comOrdenCompra> ocs = MetodosOrdenCompra.BuscarOrdenesAbiertasAprobadas();
            List<comOrdenCompraDetalle> detalles = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(ocs.Select(oc => oc.Id).ToList());
            List<comProveedor> proveedores = MetodosProveedor.ObtenerTodos();

            foreach (comOrdenCompra ordenCompra in ocs)
            {
                ordenes.Add(new DTOOrdenDeCompraParaAprobar
                {
                    Id = ordenCompra.Id,
                    Fecha = ordenCompra.Fecha,
                    NumeroDeOC = ordenCompra.NumeroOrdenCompra,
                    Observacion = ordenCompra.Observacion,
                    Proveedor = proveedores.First(pro => pro.Id == ordenCompra.IdProveedor).NombreProveedor,
                    Total = Math.Round(detalles.Where(det => det.IdOrdenCompra == ordenCompra.Id).Sum(det => (double)det.Cantidad * det.PrecioUnitario), 2)
                });
            }

            return ordenes.OrderBy(oc => oc.Fecha).ToList();
        }
    }
}