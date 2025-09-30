using Microsoft.AspNetCore.Mvc;


namespace MVC_Contactos.Controllers
{
    public class PrincipalController : Controller
    {
        //GET:Principal
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Ayuda()
        {
            return View();
        }

        public IActionResult Acerca()
        {
            return View();
        }

        public IActionResult Contacto()
        {
            return View();
        }
    }
}
