using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TodoList.Models;
using UseCases;

namespace TodoList.Controllers
{
    public class HomeController : Controller
    {
        private readonly TodoListManager _listManger;
        private readonly ILogger<HomeController> _logger;
        public HomeController(TodoListManager listManager, ILogger<HomeController> logger)
        {
            _listManger = listManager;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var todoItems = _listManger.getItems();
            return View(new TodoListViewModel()
            {
                Items = todoItems.Select(ti => new Item()
                {
                    Id = ti.Id,
                    Text = ti.Text,
                    IsCompleted = ti.IsComplete
                })
            });
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        public IActionResult Add(Item item)
        {
            var items = _listManger.getItems();
            int maxId = items.Any() ? items.Max(i => i.Id) : 0;
            int newId = maxId + 1;  
            _listManger.Add(new ToDoItem()
            {
                Id = newId,
                Text = item.Text,
                IsComplete = false
            });
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _listManger.Delete(id);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Complete(int id)
        {
            _listManger.MarkComplete(id);
            return RedirectToAction("Index");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
