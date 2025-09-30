using Microsoft.AspNetCore.Mvc;
using MVC_Contactos.Models;
using System.Linq;
using System.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MVC_Contactos.Controllers
{
    public class TBLempleadoController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }


        public ActionResult Nuevo()
        {
            return View();
        }
    }

   
}
