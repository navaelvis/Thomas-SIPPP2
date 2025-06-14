using Microsoft.AspNetCore.Mvc;

namespace ServiciosWebAPI.Controllers.Inventario
{
    [Route("Inventario/[controller]/[action]")]
    [ApiController]
    public class invMovimientoInsumoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
