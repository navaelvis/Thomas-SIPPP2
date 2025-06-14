using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplicacion.Compras;
using Datos.Compras;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.Inventario;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Compras;
using Transversal.DTOs.Inventario;

namespace ServiciosWebAPI.Controllers.Compras
{
    [Route("Compras/[controller]/[action]")]
    [ApiController]
    public class comOrdenDeCompraController : ControllerBase
    {
        [HttpGet]
        public List<DTOOrdenDeCompraParaAprobar> OrdenesDeCompraParaConsulta()
        {
            List<DTOOrdenDeCompraParaAprobar> ocs = new List<DTOOrdenDeCompraParaAprobar>();
            List<comProveedor> proveedor = MetodosProveedor.ObtenerTodos();
            List<comOrdenCompraDetalle> detalle = MetodosOrdenCompraDetalle.ObtenerTodos();

            foreach (comOrdenCompra ordenCompra in MetodosOrdenCompra.ObtenerTodos()
                .Where(oc => oc.Fecha >= DateTime.Now.AddMonths(-12))
                .OrderByDescending(oc => oc.NumeroOrdenCompra))
            {
                ocs.Add(new DTOOrdenDeCompraParaAprobar
                {
                    Id = ordenCompra.Id,
                    NumeroDeOC = ordenCompra.NumeroOrdenCompra,
                    Fecha = ordenCompra.Fecha,
                    Proveedor = proveedor.First(pro => pro.Id == ordenCompra.IdProveedor).NombreProveedor,
                    Observacion = ordenCompra.Observacion,
                    Solicitante = ordenCompra.Solictante,
                    Total = detalle.Where(det => det.IdOrdenCompra == ordenCompra.Id).Sum(det => (double)det.Cantidad * det.PrecioUnitario),
                    Aprobada = ordenCompra.Aprobada
                });
            }

            return ocs;
        }

        [HttpGet]
        public List<DTOOrdenDeCompraParaAprobar> OrdenesDeCompraPorAprobar()
        {
            return ServicioComCompra.ObtenerOrdenesPorAprobar();
        }

        [HttpGet("{idOrdenDeCompra}")]
        public DTOOrdenDeCompraParaAprobar BuscarDetalleDeOrdenDeCompra(int idOrdenDeCompra)
        {
            DTOOrdenDeCompraParaAprobar dtoOC = new DTOOrdenDeCompraParaAprobar();

            List<invArticulo> articulos = MetodosArticulo.ObtenerTodos();
            List<comProveedor> proveedores = MetodosProveedor.ObtenerTodos();

            comOrdenCompra oc = MetodosOrdenCompra.Buscar(idOrdenDeCompra);

            dtoOC.Id = oc.Id;
            dtoOC.NumeroDeOC = oc.NumeroOrdenCompra;
            dtoOC.Proveedor = proveedores.First(pro => pro.Id == oc.IdProveedor).NombreProveedor;
            dtoOC.Fecha = oc.Fecha;
            dtoOC.Observacion = oc.Observacion;
            dtoOC.Solicitante = oc.Solictante;

            double total = 0;
            foreach (comOrdenCompraDetalle item in MetodosOrdenCompraDetalle.BuscarPorIdOrdenCompra(idOrdenDeCompra))
            {
                dtoOC.Articulos.Add(
                    new DTOOrdenDeCompraDetalle
                    {
                        Id = item.Id,
                        NumeroDeItem = item.NumeroItem,
                        IdArticulo = item.IdArticulo,
                        Articulo = articulos.First(art => art.Id == item.IdArticulo).Descripcion,
                        Cantidad = item.Cantidad,
                        Precio = item.PrecioUnitario,
                        Excento = articulos.First(art => art.Id == item.IdArticulo).Excento
                    });

                total = articulos.First(art => art.Id == item.IdArticulo).Excento ?
                    (double)item.Cantidad * item.PrecioUnitario :
                    (double)item.Cantidad * (item.PrecioUnitario + (item.PrecioUnitario * 0.16));
            }

            dtoOC.Total = total;

            return dtoOC;
        }

        [HttpGet("{datos}")]
        public bool AprobarOrdenDeCompra(string datos)
        {
            return ServicioComCompra.AprobarOrdenDeCompra(int.Parse(datos.Split('-').ElementAt(0)), datos.Split('-').ElementAt(1));
        }

        [HttpPost]
        public string CrearOrdenDeCompra([FromBody] DTOOrdenDeCompra oc)
        {
            comOrdenCompra ordenDeCompra = new comOrdenCompra();
            if (oc.Id > 0)
                ordenDeCompra = MetodosOrdenCompra.Buscar(oc.Id);

            ordenDeCompra.Fecha = DateTime.Now;
            ordenDeCompra.NumeroDeCotizacion = oc.NumeroDeCotizacion;
            ordenDeCompra.Solictante = oc.Solicitante;
            ordenDeCompra.IdProveedor = oc.IdProveedor;
            ordenDeCompra.IdGrupoProveedor = oc.IdGrupoDeProveedor;
            ordenDeCompra.IdCondicionPago = 1;
            ordenDeCompra.TasaDeCambio = oc.TasaDeCambio;
            ordenDeCompra.Observacion = oc.Observacion;
            ordenDeCompra.Completa = oc.Completa;
            ordenDeCompra.Usuario = oc.Usuario;

            List<comOrdenCompraDetalle> detalle = new List<comOrdenCompraDetalle>();
            for (int item = 0; item < oc.Articulos.Count; item++)
            {
                detalle.Add(new comOrdenCompraDetalle
                {
                    NumeroItem = item + 1,
                    IdArticulo = oc.Articulos[item].IdArticulo,
                    CodigoArticulo = oc.Articulos[item].CodigoDeArticulo,
                    Cantidad = oc.Articulos[item].Cantidad,
                    PrecioUnitario = (double)oc.Articulos[item].Precio,
                    MultiplicadorDePrecio = oc.Articulos[item].MultiplicadorDePrecio
                });
            }

            ServicioComCompra.GenerarActualizarOrdenDeCompra(ref ordenDeCompra, detalle);

            return ordenDeCompra.NumeroOrdenCompra;
        }

        [HttpGet("{numeroDeOrdenDeCompra}")]
        public DTOOrdenDeCompra BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden(string numeroDeOrdenDeCompra)
        {
            return ServicioComCompra.BuscarDetalleDeOrdenDeCompraPorNumeroDeOrden(numeroDeOrdenDeCompra);
        }

        [HttpGet("{fecha}/{numeroDeOrden}/{proveedor}")]
        public List<DTOOrdenDeCompraParaAprobar> BuscarOrdenesDeCompraPorCoincidencia(string fecha, string numeroDeOrden, string proveedor)
        {
            if (fecha == "0" && numeroDeOrden == "0" && proveedor == "0")
                return OrdenesDeCompraParaConsulta();

            List<DTOOrdenDeCompraParaAprobar> ordenes = new List<DTOOrdenDeCompraParaAprobar>();

            List<comOrdenCompra> ocs = MetodosOrdenCompra.ObtenerTodos();
            List<comProveedor> proveedores = MetodosProveedor.ObtenerTodos();
            List<comOrdenCompraDetalle> detalle = MetodosOrdenCompraDetalle.ObtenerTodos();

            List<comOrdenCompra> ocsParaFecha = fecha != "0" ? ocs.Where(oc => oc.Fecha == DateTime.Parse(fecha)).ToList() : new List<comOrdenCompra>();
            if (fecha != "0" &&
                numeroDeOrden != "0" &&
                proveedor != "0")
                ocs = ocs.Where(oc => oc.Fecha == DateTime.Parse(fecha) && oc.NumeroOrdenCompra.Contains(numeroDeOrden) && proveedores.Where(pro => pro.NombreProveedor.ToLower().Contains(proveedor.ToLower()) || pro.RazonSocial.ToLower().Contains(proveedor.ToLower())).Select(prop => prop.Id).Contains(oc.IdProveedor)).ToList();
            else if(fecha != "0" &&
                numeroDeOrden != "0")
                ocs = ocs.Where(oc => oc.Fecha == DateTime.Parse(fecha) && oc.NumeroOrdenCompra.Contains(numeroDeOrden)).ToList();
            else if (fecha != "0")
                ocs = ocs.Where(oc => oc.Fecha == DateTime.Parse(fecha) && oc.NumeroOrdenCompra.Contains(numeroDeOrden)).ToList();
            else if (numeroDeOrden != "0" &&
                proveedor != "0")
                ocs = ocs.Where(oc => oc.NumeroOrdenCompra.Contains(numeroDeOrden) && proveedores.Where(pro => pro.NombreProveedor.ToLower().Contains(proveedor.ToLower()) || pro.RazonSocial.ToLower().Contains(proveedor.ToLower())).Select(prop => prop.Id).Contains(oc.IdProveedor)).ToList();
            else if (numeroDeOrden != "0")
                ocs = ocs.Where(oc => oc.NumeroOrdenCompra.Contains(numeroDeOrden)).ToList();
            else if (proveedor != "0")
                ocs = ocs.Where(oc => proveedores.Where(pro => pro.NombreProveedor.ToLower().Contains(proveedor.ToLower()) || pro.RazonSocial.ToLower().Contains(proveedor.ToLower())).Select(prop => prop.Id).Contains(oc.IdProveedor)).ToList();

            foreach (comOrdenCompra ordenCompra in ocs
                .OrderByDescending(oc => oc.Fecha))
            {
                ordenes.Add(new DTOOrdenDeCompraParaAprobar
                {
                    Id = ordenCompra.Id,
                    NumeroDeOC = ordenCompra.NumeroOrdenCompra,
                    Fecha = ordenCompra.Fecha,
                    Proveedor = proveedores.First(pro => pro.Id == ordenCompra.IdProveedor).NombreProveedor,
                    Observacion = ordenCompra.Observacion,
                    Solicitante = ordenCompra.Solictante,
                    Total = detalle.Where(det => det.IdOrdenCompra == ordenCompra.Id).Sum(det => (double)det.Cantidad * det.PrecioUnitario),
                    Aprobada = ordenCompra.Aprobada
                });
            }

            return ordenes;
        }

        [HttpGet]
        public List<DTOOrdenDeCompraParaAprobar> ObtenerOrdenesEnProceso()
        {
            return ServicioComCompra.ObtenerOrdenesEnProceso();
        }

        [HttpGet("{id}/{motivoDeCierre}/{usuario}")]
        public bool CerrarOrdenDeCompra(int id, string motivoDeCierre, string usuario)
        {
            return ServicioComCompra.CerrarOrdenDeCompra(id, motivoDeCierre, usuario);
        }
    }
}