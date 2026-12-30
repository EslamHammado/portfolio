using EslamHammado.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EslamHammado.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index() => View("Index", SiteContent.English);

        [HttpGet("/ar")]
        public IActionResult Arabic() => View("Index", SiteContent.Arabic);

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
