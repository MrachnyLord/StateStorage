using Microsoft.AspNetCore.Mvc;
using StateStorageTask2.Models;
using System.Diagnostics;

namespace StateStorageTask2.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SetCookie(string cookieValue, DateTime expirationDate)
        {
            if (expirationDate > DateTime.Now)
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = expirationDate
                };

                Response.Cookies.Append("UserCustomCookie", cookieValue, options);
            }

            return RedirectToAction("Check");
        }

        [HttpGet]
        public IActionResult Check()
        {
            string savedCookie = Request.Cookies["UserCustomCookie"];

            ViewBag.CookieValue = savedCookie;

            return View();
        }
    }
}
