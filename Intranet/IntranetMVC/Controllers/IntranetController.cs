using Microsoft.AspNetCore.Mvc;
using Modelo.Ventas;
using System;
using static IntranetMVC.Utilidades;

namespace IntranetMVC.Controllers
{
    public class IntranetController : Controller
    {
        public IActionResult Inicio()
        {
            ViewData.Add("Modulo", "Inicio");
            ViewData.Add("Opcion", "");
            return View();

            //DateTime hoy = DateTime.Today;

            //venCuotasPorCategoriasViewModel cuotasPorCategoria = new venCuotasPorCategoriasViewModel();
            //cuotasPorCategoria.Ano = hoy.Year;
            //cuotasPorCategoria.Mes = ((Mes)(100 + hoy.Month)).ToString();

            //return View("~/Views/Ventas/Cuotas/CuotasPorCategorias.cshtml", cuotasPorCategoria);
        }
    }
}