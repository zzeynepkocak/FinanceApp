using Microsoft.AspNetCore.Mvc;
using FinanceApp.Data; // Varsayımsal ad alanınız
using FinanceApp.Models; // Expense modeliniz
using System.Threading.Tasks;
using FinanceApp.Data.Service;
using System.Reflection.Metadata.Ecma335; // IExpenseServices arayüzünüzün bulunduğu yer

namespace FinanceApp.Controllers
{
    public class ExpensesController : Controller
    {
        // Alan adı tekil olarak tanımlandı.
        public readonly IExpensesService _expensesService;

        // Yapıcı metot (Constructor) ve parametre adı, alan adı ile tutarlı hale getirildi.
        public ExpensesController(IExpensesService expensesServices)
        {
            _expensesService = expensesServices;
        }

        public async Task<IActionResult> Index()
        {
           
            var expenses = await _expensesService.GetAll();
            return View(expenses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Expense expense)
        {
           
            if (ModelState.IsValid)
            {
                await _expensesService.Add(expense);

                return RedirectToAction("Index");
            }

            return View(expense);
        }
        public IActionResult GetChart()
        {
            var data = _expensesService.GetChartData();
            return Json(data);
        }
    }
}