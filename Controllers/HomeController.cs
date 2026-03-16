using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using task5.Models; // Sizin model qovluğunuz

namespace task5.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // 1. Taskları yaddaşda saxlamaq üçün statik siyahı yaradırıq
        private static List<TodoItem> _todoList = new List<TodoItem>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // 2. Index metodu siyahını View-a göndərməlidir
        public IActionResult Index()
        {
            return View(_todoList);
        }

        // 3. Yeni task əlavə etmək üçün metod
        [HttpPost]
        public IActionResult Add(string title, string description)
        {
            if (!string.IsNullOrEmpty(title))
            {
                var newItem = new TodoItem
                {
                    Id = _todoList.Count + 1,
                    Title = title,
                    Description = description
                };
                _todoList.Add(newItem);
            }
            return RedirectToAction("Index");
        }

        // 4. Taskı silmək üçün metod
        public IActionResult Delete(int id)
        {
            var item = _todoList.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _todoList.Remove(item);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}