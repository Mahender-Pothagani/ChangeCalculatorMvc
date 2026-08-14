using ChangeCalculatorMvc.Models;
using ChangeCalculatorMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChangeCalculatorMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChangeCalculatorService _changeCalculatorService;

        public HomeController(ChangeCalculatorService changeCalculatorService)
        {
            _changeCalculatorService = changeCalculatorService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ChangeCalculatorViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ChangeCalculatorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.AmountGiven < model.ProductPrice)
            {
                model.ErrorMessage =
                    "Amount given must be greater than or equal to the product price.";

                return View(model);
            }

            decimal change =
                model.AmountGiven.Value - model.ProductPrice.Value;

            model.ChangeAmount = change;

            if (change == 0)
            {
                model.Denominations.Add("No change required.");
                return View(model);
            }

            model.Denominations =
                _changeCalculatorService.CalculateChange(
                    model.AmountGiven.Value,
                    model.ProductPrice.Value);

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}