using System.Collections.Generic;
using System.Linq;
using Aplicacion.Inventario;
using Dominio.Inventario;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.Inventario;

namespace ServiciosWebAPI.Controllers.Inventario
{
    [Route("Inventario/[controller]/[action]")]
    [ApiController]
    public class invArticuloController : ControllerBase
    {
        [HttpGet("{criterio}")]
        public List<DTOArticuloParaOrdenDeCompra> BuscarArticulosPorCoincidencia(string criterio)
        {
            List<DTOArticuloParaOrdenDeCompra> dtoArticulos = new List<DTOArticuloParaOrdenDeCompra>();

            foreach (invArticulo articulo in ServicioInvArticulo.BuscarArticulosPorCoincidencia(criterio))
            {
                dtoArticulos.Add(new DTOArticuloParaOrdenDeCompra
                {
                    IdArticulo = articulo.Id,
                    CodigoDeArticulo = articulo.CodigoArticulo,
                    Descripcion = articulo.Descripcion,
                    Excento = articulo.Excento,
                    Precio = articulo.PrecioReferencia.GetValueOrDefault(0)
                });
            }

            return dtoArticulos;
        }

        [HttpGet()]
        public List<DTOArticuloParaOrdenDeCompra> ObtenerTodosParaOrdenDeCompra()
        {
            return ServicioInvArticulo.ObtenerTodosParaOrdenDeCompra();
        }

        [HttpGet]
        public List<DTOArticuloExistencia> ObtenerArticulosBolsasCartones()
        {
            

            return ServicioInvArticulo.ObtenerArticulosBolsasCartones().Select(art => new DTOArticuloExistencia
            {
                IdArticulo = art.Id,
                CodigoArticulo = art.CodigoArticulo,
                Descripcion = art.Descripcion
            }).ToList();
        }
    }
}