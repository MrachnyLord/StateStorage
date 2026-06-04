using Microsoft.AspNetCore.Mvc;
using StateStorage.Models;
using System.Diagnostics;

namespace StateStorage.Controllers
{
    public class HomeController : Controller
    {
        private static int _onlineUsersCount = 0;

        public IActionResult Index()
        {
            Console.WriteLine("----> Метод Index викликано!");

            if (HttpContext.Session.GetString("UserHasVisited") == null)
            {
                Console.WriteLine("----> Це новий користувач (сесія порожня). Збільшуємо лічильник.");
                HttpContext.Session.SetString("UserHasVisited", "true");
                _onlineUsersCount++;
            }
            else
            {
                Console.WriteLine("----> Цей користувач вже є в сесії. Лічильник НЕ збільшуємо.");
            }

            ViewBag.OnlineUsers = _onlineUsersCount;
            Console.WriteLine($"----> Поточна кількість: {_onlineUsersCount}");

            return View();
        }

    }
}
