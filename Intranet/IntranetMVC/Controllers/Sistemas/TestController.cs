using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dominio.RRHH;
using Dominio.Sistemas;
using Microsoft.AspNetCore.Mvc;
using Modelo.Sistemas;

namespace IntranetMVC.Controllers.Sistemas
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return View("~/Views/Sistemas/Test.cshtml");
        }
    }
}