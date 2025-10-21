using Microsoft.AspNetCore.Mvc;

namespace Test.Controllers
{
    public class ReverseController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                ViewBag.Result = "Please enter a word!";
            }
            else
            {
                // Membalikkan string
                char[] charArray = input.ToCharArray();
                Array.Reverse(charArray);
                ViewBag.Result = new string(charArray);
            }

            ViewBag.Input = input;
            return View();
        }
    }
}
