using Aplicacion.Ventas;
using Datos.Inventario;
using Dominio.Ventas;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Ventas;

namespace ServiciosWebAPI.Controllers.Ventas
{
    [Route("Ventas/[controller]/[action]")]
    [ApiController]
    public class venProductoController : ControllerBase
    {
        [HttpGet]
        public List<DTOVenProducto> ObtenerTodos()
        {
            return ServicioVenProducto.ObtenerProductos()
                .Select(pro => new DTOVenProducto
                {
                    CodiProd = pro.CodiProd,
                    DescProd = pro.DescProd,
                    CodiSubg = pro.CodiSubg,
                    CodiQuak = pro.CodiQuak
                })
                .ToList();
        }

        [HttpGet("{ano}/{mes}")]
        public List<DTOVenProducto> ObtenerTodos(int ano, int mes)
        {
            if (new DateTime(ano, mes, 1) < new DateTime(2021, 8, 1))
                return ServicioVenProducto.ObtenerProductos()
                    .Select(pro => new DTOVenProducto
                    {
                        CodiProd = pro.CodiProd,
                        DescProd = pro.DescProd,
                        CodiSubg = pro.CodiSubg,
                        CodiQuak = pro.CodiQuak
                    })
                    .ToList();
            else
                return MetodosSAPArticulo.ObtenerArticulos()
                    .Where(art => art.SellItem == "Y")
                    .Select(art => new DTOVenProducto
                    {
                        CodiProd = art.ItemCode,
                        DescProd = art.ItemName
                    })
                    .ToList();
        }
    }
}
